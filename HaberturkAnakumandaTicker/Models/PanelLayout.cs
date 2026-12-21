using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace HaberturkAnakumandaTicker.Models
{
    internal sealed class PanelStep
    {
        public string Operation = "START";
        public string Layer = "MAIN_SCENE";
        public string Scene = Viz.SceneConfig.SceneName;
        public string Target = "";
        public string Value = "";
        public bool Read;
        public string Plugin = "";
        public string Property = "";
        internal PanelStep Copy() => (PanelStep)MemberwiseClone();

        public override string ToString()
        {
            if (Operation == "BEKLE") return Value + " ms bekle";
            if (Operation == "HAZIR") return Target + "  " + Value;
            if (Viz.PanelActions.Container(Operation)) return (Read ? "GET   " : "SET   ") + Operation +
                (Operation == "PLUGIN" ? "   "+Plugin+"."+Property : "") + "   " + Target + (Read ? "" : "   →   "+Value);
            return (Operation == "SHM" ? "" : Layer + "  /  ") + Target + "   →   " + Operation + " " + Value;
        }
    }

    internal sealed class PanelTile
    {
        public string Key;
        public string Title = "";
        public int X, Y, W, H, Tone, Shortcut;
        public List<PanelStep> Steps = new List<PanelStep>();
        public List<PanelStep> OutSteps = new List<PanelStep>();
        public WidgetDefinition Widget;
        // Runtime label only. Generated actions often have the same short caption ("VER").
        internal string WidgetTitle { get; set; }
        internal string ActionLabel => string.IsNullOrEmpty(WidgetTitle) ? Title :
            Title == "VER" ? WidgetTitle : WidgetTitle + " / " + Title;
        internal bool Custom => Key == "button";
        internal bool Designed => Key == "widget";
        internal string Caption => Custom || Designed ? Title : PanelLayout.Names[Key];
        internal Rectangle Cells
        {
            get { return new Rectangle(X,Y,W,H); }
            set { X = value.X; Y = value.Y; W = value.Width; H = value.Height; }
        }
    }

    internal sealed class PanelLayout
    {
        public const int Columns = 24, MinRows = 16, MaxRows = 40;
        internal static readonly Dictionary<string,string> Names = new Dictionary<string,string> {
            {"news","Ana bant"}, {"market","Tobleron"}, {"breaking","Son dakika"},
            {"soon","Birazdan"}, {"next","Az sonra"}, {"graphics","Grafikler"}, {"sponsor","Sponsor"}
        };
        public List<PanelTile> Tiles = new List<PanelTile>();
        internal int Rows => Math.Max(MinRows, Tiles.Select(t => t.Y + t.H).DefaultIfEmpty(0).Max());

        internal static PanelLayout Standard()
        {
            var layout = new PanelLayout();
            layout.Tiles.AddRange(new[] {
                Tile("news",0,0,9,10), Tile("market",0,10,9,6), Tile("breaking",9,0,8,6),
                Tile("soon",9,6,8,6), Tile("next",9,12,8,4),
                Tile("graphics",17,0,7,10), Tile("sponsor",17,10,7,6)
            });
            return layout;
        }

        private static PanelTile Tile(string key, int x,int y,int w,int h)
        {
            return new PanelTile { Key=key, X=x, Y=y, W=w, H=h };
        }

        internal string Encode() => new JavaScriptSerializer().Serialize(this);
        internal static PanelLayout Decode(string json)
        {
            var layout = new JavaScriptSerializer().Deserialize<PanelLayout>(json);
            if (layout == null || layout.Tiles == null || layout.Tiles.Count > 100)
                throw new InvalidOperationException("Geçersiz panel düzeni.");
            var keys = new HashSet<string>();
            var shortcuts = new HashSet<int>();
            foreach (var t in layout.Tiles)
            {
                if (t == null || t.Key == null || t.Steps == null || t.OutSteps == null ||
                    t.Designed != (t.Widget != null) ||
                    (!t.Custom && !t.Designed && (!Names.ContainsKey(t.Key) || !keys.Add(t.Key))) ||
                    (!t.Custom && (t.Shortcut != 0 || t.Steps.Count > 0 || t.OutSteps.Count > 0)) ||
                    t.Tone < 0 || t.Tone > 4 || t.Shortcut != 0 &&
                    (t.Shortcut < 2 || t.Shortcut > 11 || !shortcuts.Add(t.Shortcut)) ||
                    !layout.CanPlace(t, t.Cells, false, out _))
                    throw new InvalidOperationException("Çakışan kutu veya kısayol var.");
                if (t.Custom) Viz.PanelActions.Validate(t);
                if (t.Designed)
                {
                    WidgetDefinition.ValidateTitle(t.Title);
                    t.Widget.Validate();
                    t.Widget.UpgradeLayout(t);
                }
            }
            return layout;
        }

        private static bool Fits(PanelTile tile, Rectangle r)
        {
            return r.X >= 0 && r.Y >= 0 && r.Width >= (tile.Custom ? 2 : 4) && r.Height >= (tile.Custom ? 1 : 3) &&
                r.Width <= Columns && r.Height <= MaxRows && r.X <= Columns - r.Width && r.Y <= MaxRows - r.Height;
        }

        internal bool CanPlace(PanelTile tile, Rectangle rect, bool swap, out PanelTile other)
        {
            other = null;
            if (!Fits(tile, rect)) return false;
            foreach (var item in Tiles)
            {
                if (item == tile || !item.Cells.IntersectsWith(rect)) continue;
                if (!swap || other != null || !Fits(item, tile.Cells) || !Fits(tile, item.Cells)) return false;
                other = item;
            }
            return true;
        }

        internal bool Insert(PanelTile tile, Point start)
        {
            if (Tiles.Count >= 100 || Tiles.Contains(tile) ||
                !tile.Custom && !tile.Designed && Tiles.Any(t => t.Key == tile.Key)) return false;
            int at = Math.Max(0, start.Y * Columns + start.X);
            for (int n=0; n<MaxRows*Columns; n++)
            {
                int pos = (at+n) % (MaxRows*Columns);
                var r = new Rectangle(pos%Columns,pos/Columns,tile.W,tile.H);
                if (!CanPlace(tile,r,false,out _)) continue;
                tile.Cells = r;
                Tiles.Add(tile);
                return true;
            }
            return false;
        }

        internal PanelTile Duplicate(PanelTile source)
        {
            if (source == null || !Tiles.Contains(source) || !(source.Custom || source.Designed))
                throw new InvalidOperationException("Kopyalamak için bir widget veya özel buton seçin.");
            if (Tiles.Count >= 100)
                throw new InvalidOperationException("Panelde en fazla 100 kutu olabilir. Önce bir kutuyu kaldırın.");

            // Profil biçimi, iç içe butonların VER/AL adımları ve bağları dahil ayrı bir nesne ağacı üretir.
            var json = new JavaScriptSerializer();
            var copy = json.Deserialize<PanelTile>(json.Serialize(source));
            copy.Shortcut = 0;
            if (copy.Widget != null)
                foreach (var part in copy.Widget.Parts)
                {
                    part.Id = Guid.NewGuid().ToString("N");
                    if (part.Action != null) part.Action.Shortcut = 0;
                }

            string title = Regex.Replace(source.Title.Trim(), @" \(Kopya(?: \d+)?\)$", "");
            int n = 1;
            do
            {
                string suffix = n == 1 ? " (Kopya)" : " (Kopya " + n + ")";
                int length = Math.Min(title.Length, 44 - suffix.Length);
                if (length > 0 && char.IsHighSurrogate(title[length - 1])) length--;
                copy.Title = title.Substring(0, length).TrimEnd() + suffix;
                n++;
            } while (Tiles.Any(t => string.Equals(t.Caption, copy.Title, StringComparison.OrdinalIgnoreCase)));

            if (!Insert(copy, Point.Empty))
                throw new InvalidOperationException("Kopya için " + copy.W + " × " + copy.H +
                    " hücrelik boş alan yok. Bir kutuyu küçültün veya gizleyin.");
            return copy;
        }
    }
}
