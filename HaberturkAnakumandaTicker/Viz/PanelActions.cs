using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.Viz
{
    internal static partial class PanelActions
    {
        internal static readonly string[] Operations = { "HAZIR", "START", "CONTINUE", "CONTINUE REVERSE", "STOP", "SHOW", "TEXT", "ACTIVE", "SHM", "BEKLE", "IMAGE", "MATERIAL", "POSITION", "SCALING", "ROTATION", "PLUGIN" };
        internal static readonly string[] Layers = { "MAIN_SCENE", "FRONT_SCENE", "BACK_SCENE" };
        internal static readonly string[] Logos = { "LOGO VER", "LOGO AL", "REKLAM LOGO" };
        internal static readonly string[] Presets = Logos.Concat(SceneConfig.Graphics
            .Where(g => g.Key != SceneConfig.GraphicSmartSignKey)
            .SelectMany(g => new[] { g.Label + " VER", g.Label + " AL" })).ToArray();

        internal static SceneConfig.GraphicDef Graphic(string name)
        {
            return SceneConfig.Graphics.FirstOrDefault(g => name == g.Label + " VER" || name == g.Label + " AL");
        }

        private static void Check(bool valid, string message)
        {
            if (!valid) throw new InvalidOperationException(message);
        }

        internal static void Validate(PanelTile tile)
        {
            Check(!string.IsNullOrWhiteSpace(tile.Title) && tile.Title.Length <= 44 &&
                !tile.Title.Any(char.IsControl), "Butona kısa bir ad verin.");
            ValidateSequence(tile.Steps);
            if (tile.OutSteps.Count > 0) ValidateSequence(tile.OutSteps);
        }

        private static void ValidateSequence(List<PanelStep> steps)
        {
            Check(steps.Count >= 1 && steps.Count <= 32, "1–32 adım ekleyin.");
            int wait = 0;
            foreach (var step in steps)
            {
                ValidateStep(step);
                if (step.Operation == "BEKLE") wait += int.Parse(step.Value, CultureInfo.InvariantCulture);
            }
            Check(wait <= 60000 && steps.Any(s => s.Operation != "BEKLE"),
                "En az bir işlem gerekli. Toplam bekleme en fazla 60 saniye.");
        }

        internal static void ValidateStep(PanelStep s)
        {
            Check(s != null && Operations.Contains(s.Operation) && Layers.Contains(s.Layer) &&
                s.Target != null && s.Value != null && s.Value.Length <= 500 &&
                !s.Value.Any(char.IsControl) && !s.Value.Contains(";"), "Geçersiz adım veya değer.");
            Check(!s.Read || Container(s.Operation), "Bu işlem GET desteklemiyor.");
            switch (s.Operation)
            {
                case "BEKLE":
                    Check(int.TryParse(s.Value, NumberStyles.None, CultureInfo.InvariantCulture, out int ms)
                        && ms > 0 && ms <= 30000, "Bekleme 1–30000 ms olmalı.");
                    return;
                case "HAZIR":
                    Check(Presets.Contains(s.Target), "Hazır işlev seçin.");
                    var g = Graphic(s.Target);
                    if (g?.TextPath != null && s.Target.EndsWith(" VER") && string.IsNullOrWhiteSpace(g.DefaultText))
                        Check(!string.IsNullOrWhiteSpace(s.Value), "Bu grafik için metin girin.");
                    return;
                case "SHM":
                    Check(Regex.IsMatch(s.Target, @"\A/[\p{L}0-9_./-]{1,180}\z"), "Anahtar / ile başlamalı.");
                    return;
            }
            CheckScene(s);
            if (Container(s.Operation)) { ValidateContainer(s); return; }
            Check(Regex.IsMatch(s.Target, @"\A[\p{L}0-9_$.-]{1,180}\z"), "Director adını kontrol edin.");
            if (s.Operation == "SHOW")
                Check(decimal.TryParse(s.Value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal time)
                    && time >= 0 && time <= 86400, "SHOW için saniye girin. Örneğin 1.5");
        }

        internal static string[] Directors(Broadcaster b, string layer, out string scene)
        {
            Check(Layers.Contains(layer) && b != null && b.Viz.IsConnected, "Viz bağlantısını kontrol edin.");
            scene = b.LayerSceneName(layer);
            Check(scene != "" && (layer != "MAIN_SCENE" || scene == SceneConfig.SceneName), "Katman boş veya V03 yüklü değil.");
            return b.Viz.Send(layer + "*STAGE*DIRECTOR GET").Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
                .Distinct().OrderBy(d => d).ToArray();
        }

        private static void Guard(Broadcaster b)
        {
            Check(b.Viz.IsLocal && b.Viz.IsConnected, "Özel buton yalnızca bağlı yerel Viz üzerinde çalışır.");
            b.EnsureEngine();
            b.EnsureRemoteIpsLocal();
        }

        internal static async Task RunAsync(PanelTile tile, Broadcaster b, CancellationToken cancel, Action<int> progress, bool takeOut = false, Action<string> result = null, Action<string> receive = null)
        {
            Validate(tile);
            var sequence = takeOut ? tile.OutSteps : tile.Steps;
            Check(sequence.Count > 0, "AL adımı tanımlanmamış.");
            await RunSequenceAsync(sequence, b, cancel, 0, b.PanelExits.Track(tile, takeOut),
                null, progress, result, receive);
        }

        // F12 resumes the saved AL sequence with the same write, scene and script-IP guards.
        internal static async Task RunSequenceAsync(List<PanelStep> sequence, Broadcaster b,
            CancellationToken cancel, int first, Action<int> completed, HashSet<string> sent,
            Action<int> progress = null, Action<string> result = null, Action<string> receive = null)
        {
            cancel.ThrowIfCancellationRequested();
            Guard(b);
            foreach (var step in sequence.Skip(first).Where(s => UsesLayer(s.Operation)))
                VerifyScene(b,step);
            // Two widgets may share an exit. Repeated cues within one authored sequence
            // (e.g. CONTINUE past two stop points) are intentional.
            var encountered = sent == null ? null : new HashSet<string>();
            for (int i = first; i < sequence.Count; i++)
            {
                cancel.ThrowIfCancellationRequested();
                var s = sequence[i];
                progress?.Invoke(i + 1);
                if (sent != null && PanelExits.Excluded(s))
                {
                    completed?.Invoke(i + 1);
                    continue;
                }
                if (s.Operation == "BEKLE")
                {
                    await Task.Delay(int.Parse(s.Value, CultureInfo.InvariantCulture), cancel);
                    completed?.Invoke(i + 1);
                    continue;
                }
                if (i > first) Guard(b);
                if (UsesLayer(s.Operation)) VerifyScene(b,s);
                switch (s.Operation)
                {
                    case "HAZIR":
                        if (s.Target == Logos[0]) b.LogoIn();
                        else if (s.Target == Logos[1]) b.LogoOut();
                        else if (s.Target == Logos[2]) b.LogoReklam();
                        else
                        {
                            var g = Graphic(s.Target);
                            if (s.Target.EndsWith(" VER")) b.GraphicIn(g, s.Value == "" ? g.DefaultText : s.Value);
                            else b.GraphicOut(g);
                        }
                        break;
                    case "SHM": b.Viz.SetSharedMemory(s.Target, s.Value); break;
                    default:
                        var command = Command(s);
                        bool director = !Container(s.Operation);
                        if (director && sent != null && encountered.Add(command) && sent.Contains(command)) break;
                        var reply = b.Viz.Send(command);
                        if (director)
                        {
                            b.PanelDirectorSent(s);
                            sent?.Add(command);
                        }
                        if (s.Read)
                        {
                            result?.Invoke(s.Target+" = "+reply.Trim());
                            receive?.Invoke(reply.TrimEnd('\r','\n'));
                        }
                        break;
                }
                completed?.Invoke(i + 1);
            }
        }

        internal static bool UsesLayer(string op) => op != "HAZIR" && op != "BEKLE" && op != "SHM";
    }
}
