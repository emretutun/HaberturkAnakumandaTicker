using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using HaberturkAnakumandaTicker.Viz;

internal static class TickerTests
{
    public static void Run()
    {
        var bytes = Encoding.UTF8.GetBytes("* run öğe1 LCL_TOBLERON\r\n\0* run SCROLLER_EMPTY LCL_TICKER\n* run yarım");
        using (var stream = new SingleByteStream(bytes))
        {
            var events = TickerEvent.ReadEvents(stream).ToList();
            Check(events.Count == 2 && events[0].Arg == "öğe1" && events[0].Ticker == "LCL_TOBLERON", "Parçalı UTF-8");
            Check(events[1].IsScrollerEmpty && events[1].Ticker == "LCL_TICKER", "SCROLLER_EMPTY");
        }
        using (var stream = new MemoryStream(bytes))
            Check(TickerEvent.ReadEvents(stream).Count() == 2, "Bir pakette birden fazla olay");
        using (var stream = new MemoryStream(Encoding.ASCII.GetBytes(new string('x', 65537))))
            Expect<IOException>(() => TickerEvent.ReadEvents(stream).ToList());

        const string content = "Çığ & İŞ <haber> \"test\" \U0001f4f0";
        var first = Group("ilk", content);
        var xml = TickerXml.PrepareGroups(new[] { first }).Single();
        var doc = new XmlDocument();
        doc.LoadXml(xml);
        Check(xml.All(ch => ch < 128) && doc.SelectSingleNode("//value").InnerText == content, "XML dönüşümü");
        Expect<VizException>(() => TickerXml.PrepareGroups(new TickerGroup[0]));
        Expect<VizException>(() => TickerXml.PrepareGroups(new[] { first, first }));
        Expect<VizException>(() => TickerXml.PrepareGroups(new[] { first, new TickerGroup("boş") }));
        Expect<VizException>(() => TickerXml.PrepareGroups(new[] { first, Group("son", "a\0b") }));
        Expect<VizException>(() => TickerXml.PrepareGroups(new[] { first, Group("son", "a\ud800") }));

        var expected = new HashSet<string> { "a", "b" };
        Check(VizTickerManager.GroupNamesMatch(expected, new object[] { "b", "a" }) == true, "Grup listesi");
        Check(VizTickerManager.GroupNamesMatch(expected, new[] { "a", "a" }) == false, "Eksik grup");
        Check(VizTickerManager.GroupNamesMatch(expected, null) == null, "Eski servis");
        using (var manager = new VizTickerManager(() => false))
        {
            Check(!manager.IsConnected && !manager.HasData("test"), "İzinsiz hedef");
            var send = Expect<VizException>(() => manager.ReplaceAll("test", new[] { first }));
            var clear = Expect<VizException>(() => manager.Clear("test"));
            Check(send.Message.Contains("127.0.0.1") && clear.Message.Contains("127.0.0.1"), "Hedef denetimi");
        }
    }

    private static TickerGroup Group(string name, string text)
    {
        return new TickerGroup(name).Add(new TickerElement(1, "test").Value("text", text));
    }

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception("Ticker testi başarısız: " + name);
    }

    private static T Expect<T>(Action action) where T : Exception
    {
        try { action(); }
        catch (T ex) { return ex; }
        throw new Exception("Beklenen hata alınamadı: " + typeof(T).Name);
    }

    private sealed class SingleByteStream : MemoryStream
    {
        internal SingleByteStream(byte[] bytes) : base(bytes) { }
        public override int Read(byte[] buffer, int offset, int count)
        {
            return base.Read(buffer, offset, Math.Min(count, 1));
        }
    }
}
