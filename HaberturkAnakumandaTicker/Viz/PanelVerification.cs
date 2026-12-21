using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.Viz
{
    // Tek bir kullanıcı isteği boyunca aynı sahneyi ve aynı hedefi bir kez sorgula.
    // Çalıştırma yolunu çağırma. Salt okunur Engine'de de kullanılabilmeli.
    internal sealed class PanelVerification
    {
        private readonly Broadcaster _engine;
        private readonly CancellationToken _cancel;
        private readonly Dictionary<string, string> _scenes = new Dictionary<string, string>();
        private readonly Dictionary<string, Lazy<string>> _replies = new Dictionary<string, Lazy<string>>();
        private readonly List<string> _errors = new List<string>();
        private readonly List<string> _notes = new List<string>();
        private readonly List<string> _verified = new List<string>();

        internal int Verified => _verified.Count;
        internal int Failed => _errors.Count;
        internal int Skipped => _notes.Count;
        internal bool Passed => Failed == 0 && Verified > 0;
        internal string Summary => Verified + " hedef doğrulandı  •  " + Failed + " hata" +
            (Skipped == 0 ? "" : "  •  " + Skipped + " kontrol dışı");
        internal string Details => string.Join(Environment.NewLine, _errors.Concat(_notes).Concat(_verified));

        private PanelVerification(Broadcaster engine, CancellationToken cancel)
        {
            _engine = engine;
            _cancel = cancel;
            CheckConnection();
        }

        private void CheckConnection()
        {
            _cancel.ThrowIfCancellationRequested();
            if (_engine == null || !_engine.Viz.IsConnected || !_engine.Viz.IsLocal)
                throw new InvalidOperationException("Sahneyi doğrulamak için yerel Viz Engine’e bağlanın.");
        }

        internal static PanelVerification Check(Broadcaster engine, PanelTile tile,
            CancellationToken cancel = default(CancellationToken))
        {
            if (tile == null) throw new InvalidOperationException("Bir buton veya widget seçin.");
            return CheckPanel(engine, new[] { tile }, cancel);
        }

        internal static PanelVerification Check(Broadcaster engine, WidgetDefinition widget,
            CancellationToken cancel = default(CancellationToken))
        {
            if (widget == null) throw new InvalidOperationException("Bir widget seçin.");
            return Check(engine, new PanelTile { Key = "widget", Widget = widget }, cancel);
        }

        internal static PanelVerification CheckPanel(Broadcaster engine, IEnumerable<PanelTile> tiles,
            CancellationToken cancel = default(CancellationToken))
        {
            var targets = tiles.Where(t => t.Custom || t.Designed).ToArray();
            if (targets.Length == 0) throw new InvalidOperationException("Panelde özel buton veya widget yok.");
            foreach (var tile in targets)
            {
                if (tile.Designed) tile.Widget.Validate();
                else PanelActions.Validate(tile);
            }
            var report = new PanelVerification(engine, cancel);
            foreach (var tile in targets)
            {
                string prefix = string.IsNullOrEmpty(tile.Title) ? "" : tile.Title + " / ";
                if (tile.Designed) report.Widget(tile.Widget, prefix);
                else report.Button(tile, prefix);
            }
            return report;
        }

        private void Widget(WidgetDefinition widget, string prefix)
        {
            foreach (var part in widget.Parts)
            {
                // Birçok buton aynı girişleri gönderebilir. Her alanı kendi adıyla bir kez denetle.
                string label = prefix == part.Title + " / " ? part.Title : prefix + part.Title;
                if (part.Kind != "BUTTON")
                    Step(label, widget.BuildAction(part, null).Steps.Single());
                else if (part.Action != null)
                    Button(part.Action, part.Title == "VER" ? prefix : label + " / ");
            }
        }

        private void Button(PanelTile tile, string prefix)
        {
            for (int i = 0; i < tile.Steps.Count; i++)
                Step(prefix + "VER " + (i+1), tile.Steps[i]);
            for (int i = 0; i < tile.OutSteps.Count; i++)
                Step(prefix + "AL " + (i+1), tile.OutSteps[i]);
        }

        private void Step(string label, PanelStep step)
        {
            _cancel.ThrowIfCancellationRequested();
            if (step.Operation == "BEKLE" || step.Operation == "SHM")
            {
                _notes.Add("ATLANDI   " + label + "   " + step.Operation + " sahne hedefi kullanmıyor.");
                return;
            }
            if (step.Operation != "HAZIR")
            {
                Inspect(label, step);
                return;
            }

            label += " / " + step.Target;
            var graphic = PanelActions.Graphic(step.Target);
            if (graphic == null)
            {
                Inspect(label, new PanelStep { Target = step.Target == "REKLAM LOGO" ?
                    SceneConfig.DirectorReklamLogo : SceneConfig.DirectorLogo });
                return;
            }
            bool give = step.Target == graphic.Label + " VER";
            if (give && graphic.TextPath != null)
                Inspect(label, new PanelStep { Operation = "TEXT", Target = graphic.TextPath });
            if (give && graphic.ContentPath != null)
                Inspect(label, new PanelStep { Operation = "ACTIVE", Target = graphic.ContentPath });
            foreach (var target in give ? graphic.InDirectors : graphic.OutDirectors ?? graphic.InDirectors)
                Inspect(label, new PanelStep { Target = target });
        }

        private void Inspect(string label, PanelStep step)
        {
            bool container = PanelActions.Container(step.Operation);
            string kind = !container ? "Director" :
                step.Operation == "PLUGIN" ? step.Plugin + "." + step.Property : step.Operation;
            string line = label + "   " + step.Layer + " / " + step.Scene + "   " + kind + "   " + step.Target;
            try
            {
                // Özel butonların tamamı ana sahneyi gerektirir, hedef başka katmanda olsa bile.
                VerifyLayer(new PanelStep());
                VerifyLayer(step);
                if (container)
                {
                    VerifyContainer(step);
                    if (step.Operation == "IMAGE")
                        _notes.Add("ATLANDI   " + label + "   IMAGE dosyası denetlenmedi. Yalnızca container doğrulandı.");
                }
                else
                {
                    // STAGE*DIRECTOR GET yalnızca üst seviye director adlarını döndürür.
                    var value = Read(step.Layer + "*STAGE*DIRECTOR*" + step.Target + "*TIME GET");
                    if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double time) ||
                        time < 0 || double.IsNaN(time) || double.IsInfinity(time))
                        throw new InvalidOperationException("Director zamanı okunamadı.");
                }
                _verified.Add("TAMAM   " + line);
            }
            catch (InvalidOperationException ex) { _errors.Add("HATA   " + line + "   " + ex.Message); }
            catch (VizCommandException)
            {
                _errors.Add("HATA   " + line + "   " + (container ?
                    "Viz özelliği okunamadı. Yolu, özelliği ve GET desteğini kontrol edin." :
                    "Director okunamadı. Adı ve katmanı kontrol edin."));
            }
        }

        private void VerifyLayer(PanelStep step)
        {
            string key = step.Layer + "|" + step.Scene;
            if (!_scenes.TryGetValue(key, out string error))
            {
                CheckConnection();
                try { PanelActions.VerifyScene(_engine, step); }
                catch (InvalidOperationException ex) { error = step.Layer + "   " + ex.Message; }
                catch (VizCommandException) { error = step.Layer + " sahne adı veya yolu okunamadı."; }
                _scenes.Add(key, error);
            }
            if (error != null) throw new InvalidOperationException(error);
        }

        private void VerifyContainer(PanelStep step)
        {
            // TREE GET kapalı dalları atlayabilir. Doğrudan tam adresi denetle.
            string path = PanelActions.ContainerName(step.Target, step.Layer);
            string root = step.Layer + "*TREE*$" + path;
            string name;
            try { name = Read(root + "*NAME GET"); }
            catch (VizCommandException) { throw new InvalidOperationException("Container okunamadı. Viz yolunu kontrol edin."); }
            if (name != path.Split('$').Last()) throw new InvalidOperationException("Container adı eşleşmedi.");
            if (step.Operation == "IMAGE") return; // IMAGE yalnızca SET destekler.
            bool allowEmpty = step.Operation == "TEXT";
            if (step.Operation == "PLUGIN")
            {
                string[] names;
                try { names = PanelActions.Functions(Read(root + "*FUNCTION GET")); }
                catch (VizCommandException) { names = Array.Empty<string>(); }
                // Liste desteklenmiyorsa doğrudan parametreyi sorgula.
                if (names.Length > 0 && !names.Contains(step.Plugin))
                    throw new InvalidOperationException("Plugin bu container’da bulunamadı.");
                allowEmpty = names.Contains(step.Plugin);
            }
            var probe = step.Copy();
            probe.Read = true;
            probe.Value = "";
            string reply = Read(PanelActions.Command(probe));
            if ((step.Operation == "ACTIVE" && reply != "0" && reply != "1") || (reply == "" && !allowEmpty))
                throw new InvalidOperationException("Viz geçerli bir özellik değeri döndürmedi.");
        }

        private string Read(string command)
        {
            CheckConnection();
            if (!VizEngineClient.IsReadCommand(command))
                throw new InvalidOperationException("Sahne doğrulamasında yalnızca okuma yapılabilir.");
            // Aynı hatalı adresi VER ve AL adımları için tekrar Viz’e göndermeyelim.
            if (!_replies.TryGetValue(command, out var reply))
            {
                reply = new Lazy<string>(() => _engine.Viz.Send(command).Trim());
                _replies.Add(command, reply);
            }
            return reply.Value;
        }
    }
}
