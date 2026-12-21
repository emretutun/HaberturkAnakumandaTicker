using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.Viz
{
    internal static partial class PanelActions
    {
        private static readonly Dictionary<string,string> Suffix = new Dictionary<string,string> {
            {"TEXT","GEOM*TEXT"}, {"IMAGE","IMAGE"}, {"ACTIVE","ACTIVE"}, {"MATERIAL","MATERIAL*COLOR"},
            {"POSITION","TRANSFORMATION*POSITION"}, {"ROTATION","TRANSFORMATION*ROTATION"},
            {"SCALING","TRANSFORMATION*SCALING"}, {"PLUGIN","FUNCTION"}
        };
        internal static bool Container(string kind) => kind != null && Suffix.ContainsKey(kind);

        private static string Path(string raw)
        {
            string path = (raw ?? "").Trim();
            if (path.StartsWith("SCENE*",StringComparison.Ordinal)) path = path.Substring(6);
            return path.Trim('/');
        }

        private static void CheckScene(PanelStep step)
        {
            string path = Path(step.Scene);
            Check(Regex.IsMatch(path, @"\A[\p{L}0-9_. -]+(?:/[\p{L}0-9_. -]+)*\z") &&
                (step.Layer != "MAIN_SCENE" || path == SceneConfig.SceneName || path == SceneConfig.ScenePath),
                "Sahne adı veya yolu geçersiz. MAIN için mevcut V03 sahnesini kullanın.");
        }

        internal static void VerifyScene(Broadcaster b, PanelStep step)
        {
            string path = Path(step.Scene);
            string name = path.Split('/').Last();
            Check(b.LayerSceneName(step.Layer) == name, "Hedef sahne yüklü değil: "+name);
            if (!path.Contains("/")) return;
            string location = Path(b.Viz.Send(step.Layer+"*LOCATION_PATH GET"));
            Check(location == path || location+"/"+name == path, "Yüklü sahnenin klasörü eşleşmedi: "+location);
        }

        internal static string ContainerName(string raw, string layer)
        {
            var name = (raw ?? "").Trim();
            string prefix = layer+"*TREE*";
            if (name.StartsWith(prefix,StringComparison.Ordinal)) name = name.Substring(prefix.Length);
            else if (name.StartsWith("TREE*",StringComparison.Ordinal)) name = name.Substring(5);
            if (name.StartsWith("$",StringComparison.Ordinal)) name = name.Substring(1);
            Check(name.Length <= 300 && Regex.IsMatch(name,@"\A[\p{L}0-9_.-]+(?:\$[\p{L}0-9_.-]+)*\z"),
                "Container yolu örneği: $Root$Baslik. Katman ve yolu kontrol edin.");
            Check(!Regex.IsMatch(name, @"(?:^|\$)(?:Reji\d+IP|tcpIP|HIDDEN_CONTROLLERS)(?:\$|$)", RegexOptions.IgnoreCase),
                "Kontrol ve bağlantı alanları değiştirilemez.");
            return name;
        }

        private static void ValidateContainer(PanelStep s)
        {
            ContainerName(s.Target,s.Layer);
            if (s.Operation == "PLUGIN")
            {
                Check(Regex.IsMatch(s.Plugin ?? "",@"\A[A-Za-z_][A-Za-z0-9_.-]{0,79}\z") &&
                    Regex.IsMatch(s.Property ?? "",@"\A[A-Za-z_][A-Za-z0-9_.-]{0,79}\z"),
                    "Plugin ve parametre adını girin. Örnek: ControlImage / input.");
                Check(!Regex.IsMatch(s.Plugin+"."+s.Property,@"script|source_code|command|tcpip|reji\d+ip|hidden_controllers",RegexOptions.IgnoreCase),
                    "Script, komut ve bağlantı alanları desteklenmiyor.");
            }
            if (s.Read)
            {
                Check(s.Operation != "IMAGE", "IMAGE yalnızca SET destekliyor.");
                return;
            }
            switch (s.Operation)
            {
                case "ACTIVE": Check(s.Value == "0" || s.Value == "1", "ACTIVE için 0 veya 1 girin."); break;
                case "IMAGE":
                    Check(Regex.IsMatch(s.Value,@"\AIMAGE\*/[\p{L}0-9_. -]+(?:/[\p{L}0-9_. -]+)*\z") &&
                        !s.Value.Contains(".."), "Görsel yolu örneği: IMAGE*/HT/Logo");
                    break;
                case "POSITION": case "ROTATION": case "SCALING": case "MATERIAL":
                    bool color = s.Operation == "MATERIAL";
                    string[] numbers = s.Value.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
                    Check((numbers.Length == 3 || color && numbers.Length == 4) &&
                        numbers.All(n => decimal.TryParse(n, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                            CultureInfo.InvariantCulture,out decimal v) && (!color || v >= 0 && v <= 1)),
                        color ? "R G B ve isteğe bağlı alfa, 0–1 aralığında." : "Boşlukla ayrılmış üç sayı girin. Örnek: 1 0.5 1");
                    break;
            }
        }

        internal static string Command(PanelStep s)
        {
            ValidateStep(s);
            if (s.Operation == "BEKLE" || s.Operation == "HAZIR") return s.ToString();
            if (s.Operation == "SHM") return "VIZ_COMMUNICATION*MAP SET_STRING_ELEMENT \""+s.Target+"\" "+s.Value;
            if (!Container(s.Operation))
                return s.Layer+"*STAGE*DIRECTOR*"+s.Target+" "+s.Operation+(s.Operation == "SHOW" ? " "+s.Value : "");
            string suffix = Suffix[s.Operation];
            if (s.Operation == "PLUGIN") suffix += "*"+s.Plugin+"*"+s.Property;
            return s.Layer+"*TREE*$"+ContainerName(s.Target,s.Layer)+"*"+suffix+(s.Read ? " GET" : " SET "+s.Value);
        }

        // TREE GET may omit collapsed branches. Do not invent parent names or resolve ambiguous paths.
        internal static string[] TreePaths(string reply)
        {
            var paths = new Dictionary<string,string>();
            foreach (Match m in Regex.Matches(reply,@"\{(\d+(?:/\d+)*)\s+\d+\s+([\p{L}0-9_.-]+)(?:\s+[01])?\}"))
            {
                string id = m.Groups[1].Value, name = m.Groups[2].Value;
                int split = id.LastIndexOf('/');
                if (split < 0) paths[id] = "$"+name;
                else if (paths.TryGetValue(id.Substring(0,split),out string parent)) paths[id] = parent+"$"+name;
            }
            return paths.Values.GroupBy(p=>p).Where(g=>g.Count()==1).Select(g=>g.Key).ToArray();
        }

        internal static string[] Functions(string reply)
        {
            return Regex.Matches(reply,@"[^\s{},]+").Cast<Match>().Select(m=>m.Value)
                .Where(n=>Regex.IsMatch(n,@"\A[A-Za-z_][A-Za-z0-9_.-]*\z")).Distinct().ToArray();
        }
    }
}
