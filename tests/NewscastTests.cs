using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using HaberturkAnakumandaTicker.Data;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

internal static class NewscastTests
{
    private static string Request(int port, string command)
    {
        using (var client = new TcpClient())
        {
            client.Connect(IPAddress.Loopback, port);
            client.ReceiveTimeout = 3000;
            var stream = client.GetStream();
            var bytes = Encoding.ASCII.GetBytes(command + "\r\n");
            stream.Write(bytes, 0, 4);
            stream.Write(bytes, 4, bytes.Length - 4);
            using (var reader = new StreamReader(stream))
                return reader.ReadLine();
        }
    }

    public static void Run()
    {
        int calls = 0;
        using (var tcp = new NewscastTcp(() => { System.Threading.Interlocked.Increment(ref calls); return true; }, 0))
        {
            if (Request(tcp.BoundPort, "NEWSCAST/1 PING") != "PONG" ||
                Request(tcp.BoundPort, "SEND SOMETHING") != "INVALID" || calls != 0 ||
                Request(tcp.BoundPort, "NEWSCAST/1 REFRESH") != "QUEUED" || calls != 1)
                throw new Exception("TCP bildirimi");
        }
        var parsed = new Dictionary<MessageType,List<TickerMessage>>();
        NewscastFeed.Add(parsed, "KJSonDakika", "[\"\\u00dcst\"]", "[\"Alt\"]");
        if (parsed[MessageType.SD_KJ].Single().Text1 != "Üst") throw new Exception("KJ metni");
        var az = NewscastFeed.AzSonra(null, "AzSonraLogolu", "[\"\u00dcst\"]", null);
        if (az.Scene != SceneConfig.AzSonraScenes[1][0] || az.Top != "Üst" || az.Bottom != "" ||
            !az.SameAs(NewscastFeed.AzSonra(null, "AzSonraLogolu", "Üst", "[\"\"]")) ||
            az.SameAs(NewscastFeed.AzSonra(null, "AzSonraCanli", "Üst", null)))
            throw new Exception("Az sonra kaydı");
        foreach (var bad in new Action[] { () => NewscastFeed.AzSonra(az, "AzSonraCanli", "İkinci", null),
            () => NewscastFeed.AzSonra(null, "AzSonraVideo", "Video", null), () => NewscastFeed.AzSonra(null, "AzSonraLogolu", " ", null) })
            try { bad(); throw new Exception("Geçersiz az sonra kaydı kabul edildi"); }
            catch (InvalidOperationException) { }
        var listener = new NewscastListener();
        var state = new Dictionary<MessageType,List<TickerMessage>>();
        var actions = new List<string>();
        bool fail = false, enabled = true;
        Action poll = () => listener.ApplyAsync(state, (type, rows) => {
            if (fail) throw new Exception("Viz yok");
            actions.Add("VER " + type + " " + rows.Count);
            return Task.CompletedTask;
        }, type => {
            actions.Add("AL " + type);
            return Task.CompletedTask;
        }, () => enabled).GetAwaiter().GetResult();
        poll();
        NewscastFeed.Add(state, "SonDakikaTicker", "[\"Haber 1\",\"Haber 2\"]", null);
        enabled = false;
        poll();
        enabled = true;
        fail = true;
        try { poll(); throw new Exception("Viz hatası kayboldu"); }
        catch (Exception e) when (e.Message == "Viz yok") { }
        fail = false;
        poll();
        poll();
        state.Clear();
        NewscastFeed.Add(state, "SD_TEK", "[\"Haber 1\",\"Haber 2\"]", null);
        poll();
        state.Clear();
        NewscastFeed.Add(state, "SD_TEK", "Değişen", null);
        poll();
        try { NewscastFeed.Add(state, "BirazdanTicker", "Çakışma", null); throw new Exception("Katman çakışması"); }
        catch (InvalidOperationException) { }
        state.Clear();
        NewscastFeed.Add(state, "BirazdanTicker", "Birazdan", null);
        poll();
        NewscastFeed.Add(state, "KJSonDakika", "Üst", "Alt");
        poll();
        state.Remove(MessageType.BIRAZDAN);
        poll();
        state.Clear();
        poll();
        poll();
        NewscastFeed.Add(state, "SD_CIFT", "Eski kayıt", null);
        if (state.Count != 0) throw new Exception("Eski SD Çift kaydı işleme alındı.");
        NewscastFeed.Add(state, "KJSonDakika", "Manuel", null);
        poll();
        listener.ForgetOwner(SceneConfig.SdKj.ElementSource);
        state.Clear();
        poll();
        if (!actions.SequenceEqual(new[] { "VER SD_TEK 2", "VER SD_TEK 1", "VER BIRAZDAN 1",
            "VER SD_KJ 1", "AL BIRAZDAN", "AL SD_KJ", "VER SD_KJ 1" }))
            throw new Exception(string.Join(", ", actions));
    }
}
