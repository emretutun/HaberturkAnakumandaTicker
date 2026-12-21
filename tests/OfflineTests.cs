using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.UI;
using HaberturkAnakumandaTicker.Viz;

internal static class OfflineTests
{
    [STAThread]
    private static int Main()
    {
        try
        {
            foreach (var test in new Action[] { DesignerTests.Run, PlaylistTests.Run, NewscastTests.Run, EconomyTests.Run, TickerTests.Run,
                EconomyDisplay, Protocol, SceneGuards, EmptyLayers, GraphicFeedback, TakeOut, TransitionTimeout, AllOut, InterruptTransition, AzSonra, Sponsor, BistSponsorFlow })
            {
                test();
                Console.WriteLine("OK  " + test.Method.DeclaringType.Name + "." + test.Method.Name);
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    private static void Check(bool result, string message)
    {
        if (!result) throw new Exception(message);
    }

    private static void Rejected(Action action, string expected)
    {
        try { action(); }
        catch (VizException ex) when (ex.Message.Contains(expected)) { return; }
        throw new Exception("Beklenen Viz hatası alınmadı: " + expected);
    }

    private static void EconomyDisplay()
    {
        var i = new EconomyItem { DisplayName = "BIST", ShmBaseKey = "/economy/1604", IsActive = true,
            Value = 14300m, DecimalPlaces = 0 };
        decimal value;
        Check(TobleronControl.TryParseValue(TobleronControl.FormatValue(i), out value) && value == 14300m, "0 ondalık");
        Check(TobleronControl.TryParseValue("14.300,55", out value) && value == 14300.55m, "TR sayı");
        Check(TobleronControl.TryParseValue("48.7001", out value) && value == 48.7001m, "Noktalı sayı");
        Check(!TobleronControl.TryParseValue("48.7,001", out value), "Karışık ayraç");
        var missing = i.Clone();
        missing.Value = null;
        Check(TobleronController.PlayableItems(new[] { missing, i }).Single() == i, "Boş fiyat");
        Rejected(() => TobleronController.PlayableItems(new[] { i, i.Clone() }), "logo kodu");
    }

    private static void Protocol()
    {
        var wire = new EngineStream();
        using (var viz = new VizEngineClient(wire))
        {
            Rejected(() => viz.Send("MAIN_SCENE*NAME SET GET"), "Salt okunur");
            Rejected(() => viz.Send("VERSION\0MAIN_SCENE*NAME GET"), "NUL");
            Rejected(() => viz.Send("MAIN_SCENE*NAME GET\n"), "satır sonu");
            viz.ReadOnly = false;
            Rejected(() => viz.SetText("name", "192.0.2.1"), "IP");
            Check(wire.Commands.Count == 0, "Engellenen komut iletildi");
            wire.Reply = c => "İstanbul\n";
            Check(viz.GetText("name") == "İstanbul", "UTF-8 yanıt");
            wire.BadId = true;
            Rejected(() => viz.GetVersion(), "numarası");
            Check(!viz.IsConnected, "Yanlış numarada bağlantı korunmuş");
        }
    }

    private static void SceneGuards()
    {
        using (var f = new Fixture())
        {
            f.Wire.Reply = c => "BASKA_SAHNE";
            Rejected(f.B.EnsureSceneLoaded, "BASKA_SAHNE");
            Rejected(f.B.LogoIn, "BASKA_SAHNE");
            Check(f.Wire.Commands.All(VizEngineClient.IsReadCommand), "Onaysız sahne değişti");
            // Bağlan düğmesindeki onaydan sonra başka sahnenin yerine ticker sahnesi yüklenir.
            f.Wire.Reply = null;
            f.Wire.Main = "BASKA_SAHNE";
            Check(f.B.OtherMainScene() == "BASKA_SAHNE", "Başka sahne bildirilmedi");
            f.B.EnsureSceneLoaded(true);
            Check(f.Wire.Main == SceneConfig.SceneName && f.B.OtherMainScene() == null, "Onayla sahne yüklenmedi");
            f.Wire.Commands.Clear();
            f.Wire.Reply = c => "ERROR read failed";
            Rejected(f.B.EnsureSceneLoaded, "read failed");
            f.Wire.Reply = c => c == "MAIN_SCENE*NAME GET" ? SceneConfig.SceneName : "BASKA_SAHNE";
            Rejected(() => f.B.AzSonraIn(SceneConfig.AzSonraScenes[0][0], "", "A", ""), "Ön katmanda");
            Rejected(() => f.B.SponsorIn(SceneConfig.Sponsors.First(s => !s.NeedsData)), "Arka katmanda");
            foreach (var ip in new[] { "", "ERROR read failed", "192.0.2.1" })
            {
                f.Wire.Reply = c => c == "MAIN_SCENE*NAME GET" ? SceneConfig.SceneName : ip;
                Rejected(f.B.LogoIn, "Komut gönderilmedi");
            }
            Check(f.Wire.Commands.All(VizEngineClient.IsReadCommand), "Doğrulanmadan sahneye yazıldı");
            f.Wire.Reply = null;
            f.B.Viz.ReadOnly = true;
            Rejected(f.B.LogoIn, "Salt okunur");
            Rejected(() => f.B.SendMain(new TickerGroup[0]), "Salt okunur");
            f.B.Viz.ReadOnly = false;
            f.B.LogoIn();
            Check(f.Wire.Commands.Last().EndsWith("REKLAM_DONUS START"), "Logo ver");
            var graphic = SceneConfig.Graphics.Single(g => g.Key == "twitter");
            f.B.GraphicIn(graphic, "Türkçe");
            Check(f.Wire.Commands.Any(c => c.EndsWith("$twitter$TWITTER*ACTIVE SET 1")), "Kapalı alt grup");
        }
    }

    private static void TakeOut()
    {
        using (var f = new Fixture())
        {
            f.B.TakeOutAsync(MessageType.SD_TEK).GetAwaiter().GetResult();
            f.Wire.MainTime = "4";
            Rejected(() => f.B.TakeOutAsync(MessageType.SD_TEK).GetAwaiter().GetResult(), "başka bir grafik");
            f.Wire.SdTime = "9";
            Rejected(() => f.B.TakeOutAsync(MessageType.SD_KJ).GetAwaiter().GetResult(), "başka bir grafik");
            Check(f.Wire.Commands.All(VizEngineClient.IsReadCommand), "Yanlış grafik değişti");
            f.B.TakeOutAsync(MessageType.BIRAZDAN).GetAwaiter().GetResult();
            Check(f.Wire.MainTime == "1" && f.Wire.Commands.Any(c => c.EndsWith("GOTO_TRIO $BIRAZDAN $TICKER")),
                "Servis kapalıyken ana banda dönüş");
            f.Wire.SdTime = "9.98";
            Check(f.B.ReadLayerStates()[1] == SceneConfig.StopOut, "İkinci O durağı");
        }
    }

    private static void TransitionTimeout()
    {
        using (var f = new Fixture())
        {
            f.Wire.Reply = c => c.EndsWith("*TIME GET") ? "0" : "";
            var log = new List<string>();
            f.B.Log += log.Add;
            Rejected(() => f.B.GoLayer(SceneConfig.LayerMain, SceneConfig.MainLayerStopsByTime, SceneConfig.StopMainTicker),
                "doğrulanamadı");
            Check(log.Count == 0, "Başarısız geçiş başarılı gösterildi");
        }
    }

    private static void AllOut()
    {
        using (var f = new Fixture())
        {
            f.Wire.MainTime = "1";
            f.Wire.SdTime = "9";
            Rejected(() => f.B.TakeAllOutAsync(() => { throw new VizException("Tobleron testi"); })
                .GetAwaiter().GetResult(), "Tobleron testi");
            Check(f.Wire.MainTime == "0" && f.Wire.SdTime == "0", "Tek hata diğer katmanları engelledi");
            Check(!f.Wire.Commands.Any(c => c.Contains("*YAS_MOD") || c.Contains("*REKLAM_CONTROLLER*")), "F12 mod değiştirdi");
        }
    }

    private static void EmptyLayers()
    {
        foreach (var scene in SceneConfig.AzSonraScenes)
        using (var f = new Fixture())
        {
            f.Wire.Main = "ERROR <MAIN_SCENE*NAME GET > : object not found";
            f.B.EnsureSceneLoaded();
            Check(f.Wire.Main == SceneConfig.SceneName, "Açılışta ana sahne yüklenmedi");
            f.Wire.Front = "ERROR <FRONT_SCENE*NAME GET > : object not found";
            if (scene == SceneConfig.AzSonraScenes[1]) f.Wire.Main = "";
            f.B.AzSonraIn(scene[0], "", "Deneme", "");
            var commands = f.Wire.Commands;
            int load = commands.IndexOf("RENDERER*FRONT_LAYER SET_OBJECT SCENE*" + SceneConfig.AzSonraFolder + scene[0]);
            int verify = commands.IndexOf("FRONT_SCENE*NAME GET", load + 1);
            int write = commands.FindIndex(c => c.Contains("*GEOM*TEXT SET"));
            Check(load >= 0 && verify > load && write > verify && f.Wire.Front == scene[0] &&
                commands.Last().EndsWith("*Default START"), "Ön katman yükleme sırası");
        }
        using (var f = new Fixture())
        {
            f.Wire.Front = "ERROR <FRONT_SCENE*TREE GET > : object not found";
            Rejected(() => f.B.AzSonraIn(SceneConfig.AzSonraScenes[0][0], "", "Deneme", ""), "object not found");
            Check(f.Wire.Commands.All(VizEngineClient.IsReadCommand), "İlgisiz hata boş katman sayıldı");
            f.Wire.Back = "ERROR <BACK_SCENE*NAME GET > : object not found";
            f.Wire.Main = "";
            var clip = SceneConfig.Sponsors.First(s => !s.NeedsData);
            f.B.SponsorIn(clip);
            Check(f.Wire.Back == clip.Name, "Boş arka katmana sponsor yüklenmedi");
        }
    }

    private static void GraphicFeedback()
    {
        using (var f = new Fixture())
        using (var panel = new GraphicsControl())
        {
            panel.Initialize(f.B);
            var keys = new[] { "canli", "lokasyon", "twitter", "saat", "secimsayac", "29ekim" };
            var graphics = keys.Select(key => SceneConfig.Graphics.Single(g => g.Key == key)).ToArray();
            var labels = new[] { "Live", "Location", "Social", "Clock", "Election", "October" }
                .Select(n => panel.Controls["lbl" + n + "State"]).ToArray();
            foreach (var g in graphics) f.B.GraphicIn(g, "TEST");
            panel.RefreshStates(false);
            Check(labels.All(l => l.Text.Contains("Geçişte")), "START ilk karesi kapalı gösterildi");
            f.Wire.GraphicTime = "0.72";
            WaitForLabels(labels, "YAYINDA");
            foreach (var g in graphics) f.B.GraphicOut(g);
            panel.RefreshStates(false);
            Check(labels.All(l => l.Text.Contains("Geçişte")), "AL sonrası eski durum gösterildi");
            f.Wire.GraphicTime = "0";
            WaitForLabels(labels, "Kapalı");
            foreach (var g in graphics)
            {
                string prefix = "MAIN_SCENE*STAGE*DIRECTOR*" + g.InDirectors[0];
                Check(f.Wire.Commands.Count(c => c == prefix + " START") == 1 &&
                    f.Wire.Commands.Count(c => c == prefix + " CONTINUE REVERSE") == 1, g.Label + " komut sayısı");
            }
            f.B.GraphicIn(graphics[0], "TEST");
            f.B.GraphicOut(graphics[0]);
            Check(f.Wire.Commands.Last().EndsWith("CANLI_VER CONTINUE REVERSE"), "İlk karede AL atlandı");
            f.Wire.GraphicTime = "ERROR read failed";
            panel.RefreshStates(false);
            Check(labels.All(l => l.Text.Contains("Bilinmiyor")), "Okuma hatası kapalı gösterildi");
        }
    }

    private static void WaitForLabels(System.Windows.Forms.Control[] labels, string expected)
    {
        var elapsed = System.Diagnostics.Stopwatch.StartNew();
        while (elapsed.ElapsedMilliseconds < 2000)
        {
            System.Windows.Forms.Application.DoEvents();
            if (labels.All(l => l.Text.Contains(expected))) return;
            System.Threading.Thread.Sleep(10);
        }
        throw new Exception("İkinci komut olmadan durum yenilenmedi: " + expected);
    }

    private static void AzSonra()
    {
        using (var f = new Fixture())
        {
            f.B.AzSonraIn(SceneConfig.AzSonraScenes[0][0], "", "İlk", "");
            f.Wire.FrontTimes = new Queue<string>(new[] { "0", "0.30", "0.96", "1.20" });
            f.B.AzSonraOut();
            Check(f.Wire.FrontTimes.Count == 0 && f.Wire.Commands.Last().EndsWith("*Default CONTINUE"), "Erken AL");
        }
    }

    private static void InterruptTransition()
    {
        using (var f = new Fixture())
        {
            f.Wire.SdTime = "5.10";
            var pending = f.B.TakeOutAsync(MessageType.SD_KJ);
            Check(!pending.IsCompleted, "Geçiş sırasında bekleme UI iş parçacığını kilitledi");
            f.Wire.SdTime = "9";
            f.B.TakeAllOutAsync(null).GetAwaiter().GetResult();
            try { pending.GetAwaiter().GetResult(); }
            catch (OperationCanceledException) { }
            Check(pending.IsCanceled && f.Wire.SdTime == "0", "F12 bekleyen komutu iptal etmedi");
            Check(f.Wire.Commands.Count(c => c.Contains("GOTO_TRIO")) == 1, "F12 sonrası ikinci geçiş");
        }
    }

    private static void BistSponsorFlow()
    {
        var clip = SceneConfig.Sponsors.Single(s => s.Layout == BistLayout.Ziraat);
        var data = Enumerable.Range(1, 100).Select(i => new BistQuote {
            Symbol = "TEST" + i.ToString("000"), Last = 100 + (i % 2 == 0 ? i : -i),
            Close = 100, Volume = 1000 - i }).ToList();
        data.AddRange(Enumerable.Range(1, 4).Select(i => new BistQuote {
            Symbol = "INDEX " + i, IndexSlot = i, Last = 10, Close = 10 }));
        data[97].Last = 200;
        var rows = BistBoard.Build(data);
        Check(rows.Select(r => r.Code).SequenceEqual(new[] {1604,1603,3115,2937}.Concat(Enumerable.Range(4106,15))), "BIST kodları");
        Check(rows[4].Quote.Symbol == "TEST098" && rows[5].Quote.Symbol == "TEST100" &&
            rows[9].Quote.Symbol == "TEST099" && rows[14].Quote.Symbol == "TEST001", "BIST sıralaması");
        using (var f = new Fixture())
        {
            try { f.B.SponsorIn(clip, () => data.Skip(1).ToList()); throw new Exception("Eksik liste kabul edildi"); }
            catch (InvalidOperationException ex) when (ex.Message.Contains("100 örnek")) { }
            Check(f.Wire.Commands.Count == 0, "Eksik veride Viz komutu gönderildi");
            f.Wire.Reply = cmd => cmd.EndsWith("shmbasekey GET") ? "wrong" : f.Wire.Handle(cmd);
            Rejected(() => f.B.SponsorIn(clip, () => data), "bağlanamadı");
            Check(f.Wire.Back == SceneConfig.BackLiveSceneName && !f.Wire.Commands.Any(c => c.EndsWith("giris_jenerik START")), "Hatalı bağlantıda Ziraat");
            var keys = new Dictionary<string,string>();
            var map = new Dictionary<string,string>();
            f.Wire.Reply = cmd =>
            {
                string path = cmd.Split(new[] { "*FUNCTION*", "$orginalDisplayName" }, StringSplitOptions.None)[0];
                if (cmd.Contains("shmbasekey SET ")) keys[path] = cmd.Split(' ').Last();
                if (cmd.EndsWith("shmbasekey GET")) return keys[path];
                if (cmd.StartsWith("VIZ_COMMUNICATION*MAP SET_STRING_ELEMENT "))
                {
                    var parts = cmd.Split('"');
                    map.Add(parts[1], parts[2].Trim());
                }
                if (cmd.EndsWith("$orginalDisplayName*GEOM*TEXT GET")) return map[keys[path] + "/orginalDisplayName"];
                return f.Wire.Handle(cmd);
            };
            f.B.SponsorIn(clip, () => data);
            const string root = "/ht_ticker_demo/bist/";
            Check(keys.Count == 19 && map.Count == 114 && map.Keys.All(k => k.StartsWith(root)) &&
                map[root + "4111/change"] == "-1" && map[root + "4106/PCTCHNG"] == "100.00" &&
                f.Wire.Commands.Any(c => c.EndsWith("giris_jenerik START")), "Ziraat test alanları");
            f.B.SponsorOut();
            var others = SceneConfig.Sponsors.Where(s => s.NeedsData && s != clip).ToList();
            Check(others.Count == 6, "Piyasa sahnesi sayısı");
            foreach (var sponsor in others)
            {
                keys.Clear();
                map.Clear();
                f.Wire.Commands.Clear();
                f.B.SponsorIn(sponsor, () => data);
                int count = sponsor.Name.Contains("4LU") ? 4 : 5;
                int pages = sponsor.Name.Contains("2SAYFA") || sponsor.Name.StartsWith("BITAY") ? 2 : 1;
                Check(keys.Count == count * pages && map.Count == keys.Count * 6 &&
                    map.Keys.All(k => k.StartsWith(root)), sponsor.Name);
                for (int page = 1; page <= pages; page++)
                for (int i = 1; i <= count; i++)
                {
                    string path = "BACK_SCENE*TREE*$Root$ic_tasarim$sayfa_" + page + "$" + i + "$Root$ASHM";
                    int first = pages == 1 ? 14 : page == 1 ? 4 : 9;
                    Check(map[keys[path] + "/orginalDisplayName"] == rows[first + i - 1].Quote.Symbol, path);
                }
                Check(f.Wire.Commands.Count(c => c.EndsWith("giris_jenerik START")) == 1, sponsor.Name);
                f.B.SponsorOut();
                Check(f.Wire.Back == SceneConfig.BackLiveSceneName, "Canlıya dönüş");
            }
        }
    }

    private static void Sponsor()
    {
        using (var f = new Fixture())
        {
            var clip = SceneConfig.Sponsors.First(s => !s.NeedsData);
            f.Wire.FailBackRead = true;
            Rejected(() => f.B.SponsorIn(clip), "dönüş doğrulanamadı");
            Check(f.B.SponsorRestorePending, "Yükleme sonrası sponsor kaybedildi");
            f.Wire.FailBackRead = false;
            f.B.SponsorOut();
            Check(f.Wire.Back == SceneConfig.BackLiveSceneName && f.B.ActiveSponsor == null, "Elle kurtarma");
            f.Wire.FailStart = true;
            Rejected(() => f.B.SponsorIn(clip), "start failed");
            Check(f.Wire.Back == SceneConfig.BackLiveSceneName && f.B.ActiveSponsor == null, "Sponsor hatasında dönüş");
            f.Wire.FailStart = false;
            f.B.SponsorIn(clip);
            Check(f.B.ActiveSponsor == clip && f.Wire.Back == clip.Name, "Sponsor VER");
            f.B.SponsorOut();
            Check(f.Wire.Back == SceneConfig.BackLiveSceneName && f.B.ActiveSponsor == null, "Sponsor AL");
            f.B.SponsorIn(clip);
            f.Wire.Back = "DIGER";
            Rejected(f.B.SponsorOut, "arka katman değişmiş");
            Check(f.Wire.Back == "DIGER", "Yeni arka sahne ezildi");
        }
    }

    private sealed class Fixture : IDisposable
    {
        internal readonly EngineStream Wire = new EngineStream();
        internal readonly Broadcaster B;
        public Fixture()
        {
            var viz = new VizEngineClient(Wire) { ReadOnly = false };
            B = new Broadcaster(viz, new VizTickerManager(() => false));
        }

        public void Dispose() { B.Viz.Dispose(); B.Ticker.Dispose(); }
    }

    // Komut dizisini ve gerçek protokol ayrıştırıcısını sınar. Soket veya COM açılmaz.
    private sealed class EngineStream : MemoryStream
    {
        internal readonly List<string> Commands = new List<string>();
        internal string Main = SceneConfig.SceneName, Back = SceneConfig.BackLiveSceneName, Front = "", MainTime = "0", SdTime = "0";
        internal Queue<string> FrontTimes = new Queue<string>();
        internal string GraphicTime = "0";
        internal Func<string, string> Reply;
        internal bool BadId, FailStart, FailBackRead;

        public override void Write(byte[] buffer, int offset, int count)
        {
            var line = Encoding.UTF8.GetString(buffer, offset, count);
            Check(line.IndexOf('\0') == line.Length - 1, "Komut sonu");
            int space = line.IndexOf(' ');
            string cmd = line.Substring(space + 1, line.Length - space - 2);
            Commands.Add(cmd);
            string answer = Reply == null ? Handle(cmd) : Reply(cmd);
            string id = BadId ? "999" : line.Substring(0, space);
            var bytes = Encoding.UTF8.GetBytes(id + " " + answer + "\0");
            SetLength(0);
            base.Write(bytes, 0, bytes.Length);
            Position = 0;
        }

        internal string Handle(string cmd)
        {
            if (cmd == "MAIN_SCENE*NAME GET") return Main;
            if (cmd.StartsWith("RENDERER SET_OBJECT SCENE*")) Main = cmd.Split('/').Last();
            if (cmd == "FRONT_SCENE*NAME GET") return Front;
            if (cmd == "BACK_SCENE*NAME GET")
                return FailBackRead && Back != SceneConfig.BackLiveSceneName ? "ERROR read failed" : Back;
            if (cmd.StartsWith("RENDERER*BACK_LAYER SET_OBJECT ")) Back = cmd.Split('/').Last();
            if (cmd.StartsWith("RENDERER*FRONT_LAYER SET_OBJECT ")) Front = cmd.Split('/').Last();
            if (cmd.EndsWith("*LiveStatus*GEOM*TEXT GET") || cmd.EndsWith("$LiveStatus*GEOM*TEXT GET")) return "O";
            if (cmd.EndsWith("*GEOM*TEXT GET")) return VizEngineClient.Loopback;
            if (cmd.EndsWith("*MainTickerLayer*TIME GET")) return MainTime;
            if (cmd.EndsWith("*SonDakikaLayerContainer*TIME GET")) return SdTime;
            if (cmd.EndsWith("*Default*TIME GET")) return FrontTimes.Dequeue();
            if (cmd.EndsWith("*TIME GET")) return GraphicTime;
            if (cmd.Contains("*MainTickerLayer GOTO_TRIO ")) MainTime = cmd.EndsWith("$TICKER") ? "1" : "0";
            if (cmd.Contains("*SonDakikaLayerContainer GOTO_TRIO ")) SdTime = "0";
            if (FailStart && cmd.EndsWith("*giris_jenerik START")) return "ERROR start failed";
            return "";
        }
    }
}
