using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;

namespace HaberturkAnakumandaTicker.UI
{
    internal static class PluginImages
    {
        internal static Bitmap ForOperation(string operation, string pluginName = null)
        {
            switch (operation)
            {
                case "TOGGLE": operation = "ACTIVE"; break;
                case "COLOR": operation = "MATERIAL"; break;
                case "LABEL": operation = "TEXT"; break;
                case "SLIDER": return Load("ControlScaling", "↔");
                case "CHOICE": return Load("ControlList", "≡");
                case "NUMBER": return Load("ControlNum", "#");
                case "BUTTON": case "DIRECTOR": case "SHOW": case "STOP":
                case "CONTINUE": case "CONTINUE REVERSE": operation = "START"; break;
            }
            switch (operation)
            {
                case "HAZIR": return Load("ControlAction", "★");
                case "TEXT": return Load("ControlText", "T");
                case "IMAGE": return Load("ControlImage", "▧");
                case "MATERIAL": return Load("ControlMaterial", "◉");
                case "ACTIVE": return Load("ControlContainer", "◐");
                case "POSITION": return Load("DataPosition", "✥");
                case "SCALING": return Load("ControlScaling", "⤢");
                case "ROTATION": return Load("DataRotation", "↻");
                case "START": return Load("DataDirector", "▶");
                case "SHM": return Load("ApplySharedMemory", "≡");
                case "BEKLE": return Load("DataTimer", "◷");
                case "PLUGIN":
                    if (SafeName(pluginName))
                        return Load(pluginName,"⚙");
                    return Load("ControlParameter","⚙");
                default: return Load("ControlObject", "◆");
            }
        }

        internal static bool SafeName(string name) => System.Text.RegularExpressions.Regex.IsMatch(name ?? "",
            @"\A(?!(?:CON|NUL|AUX|PRN|COM[0-9]|LPT[0-9])\z)[A-Za-z_][A-Za-z0-9_-]{0,79}\z",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        private static string PluginFolder => Path.Combine(
            Environment.GetEnvironmentVariable("ProgramW6432") ?? Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            @"Vizrt\Viz3\plugin");

        internal static string[] Installed()
        {
            try
            {
                if (!Directory.Exists(PluginFolder)) return Array.Empty<string>();
                return Directory.EnumerateFiles(PluginFolder,"*.vip").Select(Path.GetFileNameWithoutExtension).ToArray();
            }
            catch (IOException) { return Array.Empty<string>(); }
            catch (UnauthorizedAccessException) { return Array.Empty<string>(); }
        }

        // Viz 3 stores its local icons as binary PPM files without a file extension.
        internal static Bitmap Load(string name, string symbol)
        {
            try
            {
                using (var file = File.OpenRead(Path.Combine(PluginFolder,"icon",name)))
                using (var reader = new BinaryReader(file))
                {
                    if (Token(reader) == "P6" && int.TryParse(Token(reader),out int w) &&
                        int.TryParse(Token(reader),out int h) && w > 0 && h > 0 && w <= 256 && h <= 256 &&
                        Token(reader) == "255" && file.Length-file.Position == 3*w*h)
                    {
                        using (var source = new Bitmap(w,h))
                        {
                            for (int y=0;y<h;y++)
                                for (int x=0;x<w;x++)
                                    source.SetPixel(x,y,Color.FromArgb(reader.ReadByte(),reader.ReadByte(),reader.ReadByte()));
                            return new Bitmap(source,32,32);
                        }
                    }
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            var icon = new Bitmap(32,32);
            using (var g = Graphics.FromImage(icon))
            using (var font = new Font("Segoe UI Symbol",16))
            using (var format = new StringFormat { Alignment=StringAlignment.Center, LineAlignment=StringAlignment.Center })
            {
                g.Clear(Color.FromArgb(23,63,99));
                g.DrawString(symbol,font,Brushes.White,new RectangleF(0,0,32,32),format);
            }
            return icon;
        }

        private static string Token(BinaryReader reader)
        {
            var value = new StringBuilder();
            while (reader.BaseStream.Position < 1024)
            {
                char c = (char)reader.ReadByte();
                if (c=='#') { while (reader.BaseStream.Position<1024 && reader.ReadByte()!=10) { } continue; }
                if (!char.IsWhiteSpace(c)) value.Append(c);
                else if (value.Length>0) return value.ToString();
            }
            return "";
        }
    }
}
