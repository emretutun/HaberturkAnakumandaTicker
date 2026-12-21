using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.UI
{
    // Yalnızca taslağı çizer. Tasarım sırasında yayın bileşenleri oluşturulmaz.
    public partial class WidgetCanvas : UserControl
    {
        private const int Grid = 12;
        private static readonly Color Green = Color.FromArgb(18,110,89);
        private static readonly Color Red = Color.FromArgb(181,47,69);
        private static readonly Color Accent = Color.FromArgb(18,111,166);
        private static readonly Color Muted = Color.FromArgb(80,103,124);
        private static readonly Color Edge = Color.FromArgb(183,201,217);
        private readonly Dictionary<string, Bitmap> _icons = new Dictionary<string, Bitmap>();
        private WidgetDefinition _draft;
        private WidgetPart _selected;
        private Point _anchor;
        private Rectangle _ghost;
        private bool _dragging, _resize, _valid;
        private Point? _hover;

        internal event Action SelectionChanged, EditRequested, GeometryChanging, GeometryChanged;
        internal event Action<string> Dropped, Feedback;
        internal Point Cell { get; private set; }

        public WidgetCanvas()
        {
            InitializeComponent();
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Disposed += (s,e) => ClearIcons();
        }

        private void ClearIcons()
        {
            foreach (var icon in _icons.Values) icon.Dispose();
            _icons.Clear();
        }

        internal WidgetPart Selected
        {
            get => _selected;
            set
            {
                bool changed = _selected != value;
                if (changed) StopDrag();
                _selected = value;
                Invalidate();
                if (changed) SelectionChanged?.Invoke();
            }
        }

        internal void Bind(WidgetDefinition draft)
        {
            StopDrag();
            ClearIcons();
            _draft = draft;
            _hover = null;
            Cell = Point.Empty;
            Selected = null;
        }

        private static Rectangle Area(WidgetPart p) => new Rectangle(p.X,p.Y,p.W,p.H);

        private Rectangle Pixels(Rectangle r) => Rectangle.FromLTRB(r.Left*Width/Grid, r.Top*Height/Grid,
            r.Right*Width/Grid, r.Bottom*Height/Grid);

        // Pixel boundaries are rounded down when drawing. Invert that rounding for hit tests.
        private static int Index(int pixel, int extent) =>
            Math.Max(0, Math.Min(Grid-1, ((pixel+1)*Grid-1)/Math.Max(1,extent)));

        private Point At(Point p) => new Point(Index(p.X,Width), Index(p.Y,Height));
        private WidgetPart Hit(Point p) => _draft?.Parts.FirstOrDefault(t => Area(t).Contains(At(p)));
        private bool Grip(WidgetPart part,Point p)
        {
            if (part == null) return false;
            var r = Pixels(Area(part));
            return r.Right-p.X <= Math.Min(18,r.Width/2) && r.Bottom-p.Y <= Math.Min(18,r.Height/2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 1 || Height < 1) return;
            var g = e.Graphics;
            using (var fine = new Pen(Color.FromArgb(220,229,237)))
            using (var major = new Pen(Color.FromArgb(206,219,230)))
            {
                fine.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot;
                for (int i=0; i<Grid; i++)
                {
                    var pen = i%3 == 0 ? major : fine;
                    g.DrawLine(pen,i*Width/Grid,0,i*Width/Grid,Height);
                    g.DrawLine(pen,0,i*Height/Grid,Width,i*Height/Grid);
                }
            }
            if (_draft == null) return;
            if (!_hover.HasValue && Selected == null)
                Shade(g,new Rectangle(Cell,new Size(1,1)),Color.SteelBlue);
            using (var bold = new Font(Font,FontStyle.Bold))
            {
                if (_draft.Parts.Count == 0)
                    DrawLine(g,"Bir bileşeni buraya sürükleyin",bold,ClientRectangle,Muted,true);
                bool hasApply = _draft.Parts.Any(p => p.Kind == "BUTTON" && p.ApplyInputs);
                foreach (var part in _draft.Parts) DrawPart(g,part,bold,hasApply);
            }
            if (_hover.HasValue)
                Shade(g,new Rectangle(_hover.Value,new Size(1,1)),Color.SteelBlue);
            if (_dragging && _ghost != Area(Selected))
                Shade(g,_ghost,_valid ? Green : Red);
        }

        private void Shade(Graphics g,Rectangle cells,Color color)
        {
            var r = Rectangle.Inflate(Pixels(cells),-1,-1);
            if (r.Width <= 0 || r.Height <= 0) return;
            using (var brush = new SolidBrush(Color.FromArgb(64,color))) g.FillRectangle(brush,r);
            using (var pen = new Pen(color,2)) g.DrawRectangle(pen,r);
        }

        private static void DrawLine(Graphics g,string text,Font font,Rectangle area,Color color,bool centered=false)
        {
            if (area.Width <= 0 || area.Height <= 0) return;
            TextRenderer.DrawText(g,text,font,area,color,TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
                TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                (centered ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left));
        }

        private void DrawPart(Graphics g,WidgetPart part,Font bold,bool hasApply)
        {
            var r = Rectangle.Inflate(Pixels(Area(part)),-3,-3);
            if (r.Width < 8 || r.Height < 8) return;
            bool selected = part == Selected;
            using (var bg = new SolidBrush(selected ? Color.FromArgb(240,249,255) : Color.White))
                g.FillRectangle(bg,r);
            using (var pen = new Pen(selected ? Accent : Edge,selected ? 2 : 1)) g.DrawRectangle(pen,r);
            int pad = Math.Min(12,Math.Max(4,r.Width/20));
            var body = Rectangle.Inflate(r,-pad,-Math.Min(6,r.Height/9));
            if (body.Width <= 0 || body.Height <= 0) return;
            string title = string.IsNullOrWhiteSpace(part.Title) ? part.Kind : part.Title;
            if (part.Kind == "BUTTON") DrawButtons(g,part,bold,body,title);
            else if (body.Height >= 2*Font.Height+14 && body.Width >= 76)
            {
                int line = Math.Max(Font.Height,Math.Min(28,body.Height/3));
                int gap = Math.Min(8,body.Height/12);
                int height = Math.Min(38,body.Height-line-gap);
                int y = body.Y+(body.Height-line-gap-height)/2;
                DrawCaption(g,part,bold,new Rectangle(body.X,y,body.Width,line),title);
                var field = new Rectangle(body.X,y+line+gap,body.Width,height);
                if (body.Width >= 152 && (part.Kind == "LABEL" || part.IsInput && !hasApply))
                {
                    int w = Math.Min(80,body.Width/3);
                    DrawButton(g,new Rectangle(field.Right-w,field.Top,w,height),part.Kind=="LABEL" ? "Oku" : "Uygula",bold,Green);
                    field.Width -= w+6;
                }
                DrawValue(g,part,field,bold);
            }
            else DrawCaption(g,part,bold,body,title);
            using (var grip = new Pen(selected ? Accent : Color.FromArgb(132,154,175)))
                for (int n=5;n<=Math.Min(11,Math.Min(r.Width,r.Height));n+=3)
                    g.DrawLine(grip,r.Right-n,r.Bottom-3,r.Right-3,r.Bottom-n);
        }

        private void DrawCaption(Graphics g,WidgetPart part,Font bold,Rectangle box,string title)
        {
            int iconSize = Math.Min(28,box.Height);
            if (iconSize >= 16 && box.Width >= iconSize+35)
            {
                var step = part.Binding;
                string op = step?.Operation ?? part.Kind;
                string key = op == "PLUGIN" ? op+"."+step?.Plugin : op;
                if (!_icons.TryGetValue(key,out var icon)) _icons[key] = icon = PluginImages.ForOperation(op,step?.Plugin);
                g.DrawImage(icon,box.X,box.Y+(box.Height-iconSize)/2,iconSize,iconSize);
                box.X += iconSize+8;
                box.Width -= iconSize+8;
            }
            var path = part.Binding?.Target;
            if (box.Width >= 275 && !string.IsNullOrWhiteSpace(path))
            {
                int label = Math.Min(box.Width/2,TextRenderer.MeasureText(title,bold).Width+14);
                TextRenderer.DrawText(g,path,Font,Rectangle.FromLTRB(box.Left+label,box.Top,box.Right,box.Bottom),
                    Muted,TextFormatFlags.VerticalCenter | TextFormatFlags.Right | TextFormatFlags.NoPadding |
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                box.Width = label-8;
            }
            DrawLine(g,title,bold,box,ForeColor);
        }

        private static void DrawButton(Graphics g,Rectangle box,string text,Font bold,Color color)
        {
            using (var brush = new SolidBrush(color)) g.FillRectangle(brush,box);
            DrawLine(g,text,bold,Rectangle.Inflate(box,-3,0),Color.White,true);
        }

        private static void DrawButtons(Graphics g,WidgetPart part,Font bold,Rectangle box,string title)
        {
            int height = Math.Min(40,box.Height);
            var give = new Rectangle(box.X,box.Y+(box.Height-height)/2,box.Width,height);
            if (part.Action?.OutSteps.Count > 0 && box.Width >= 70)
            {
                int gap = box.Width >= 160 ? 8 : 4;
                give.Width = (box.Width-gap)/2;
                var take = Rectangle.FromLTRB(give.Right+gap,give.Y,box.Right,give.Bottom);
                DrawButton(g,take,"AL",bold,Red);
                if (give.Width < 85) title = "VER";
                else if (!title.EndsWith("VER",StringComparison.OrdinalIgnoreCase)) title += "   VER";
            }
            int tone = part.Action?.Tone ?? 1;
            DrawButton(g,give,title,bold,tone==1 ? Green : tone==2 ? Red : WidgetGrid.Colors[tone]);
        }

        private void DrawValue(Graphics g,WidgetPart part,Rectangle box,Font bold)
        {
            string text = WidgetDefinition.InitialValue(part);
            g.FillRectangle(Brushes.White,box);
            using (var edge = new Pen(Edge)) g.DrawRectangle(edge,box);
            box.Inflate(-7,0);
            if (part.Kind == "SLIDER" && part.Max > part.Min && int.TryParse(text,out int value))
            {
                int y = box.Y+box.Height/2;
                var ratio = Math.Max(0,Math.Min(1,((double)value-part.Min)/(part.Max-(double)part.Min)));
                int width = box.Width-38;
                int pos = (int)(ratio*(width-6));
                g.FillRectangle(Brushes.LightSteelBlue,box.X,y-2,width,4);
                using (var active = new SolidBrush(Green))
                {
                    g.FillRectangle(active,box.X,y-2,pos,4);
                    g.FillRectangle(active,box.X+pos,y-8,6,16);
                }
                box.X += width+5;
                box.Width -= width+5;
            }
            if (part.Kind == "COLOR")
            {
                var rgb = text.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);
                if (rgb.Length >= 3)
                {
                    Color color = Color.FromArgb(Channel(rgb[0]),Channel(rgb[1]),Channel(rgb[2]));
                    using (var swatch = new SolidBrush(color)) g.FillRectangle(swatch,box.X,box.Y+4,21,box.Height-8);
                    using (var edge = new Pen(Edge)) g.DrawRectangle(edge,box.X,box.Y+4,21,box.Height-8);
                    text = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
                    box.X += 28;
                    box.Width -= 28;
                }
            }
            if (part.Kind == "TOGGLE") text = text == "1" ? "☑   Açık" : "☐   Kapalı";
            if (part.Kind == "CHOICE" || part.Kind == "NUMBER")
            {
                DrawLine(g,part.Kind == "CHOICE" ? "▾" : "↕",bold,
                    new Rectangle(box.Right-16,box.Top,16,box.Height),Muted,true);
                box.Width -= 18;
            }
            if (part.Kind == "LABEL") text = "—";
            bool blank = string.IsNullOrWhiteSpace(text);
            DrawLine(g,blank ? "Metin girin" : text,blank ? Font : bold,box,blank ? Muted : ForeColor);
        }

        private static int Channel(string channel)
        {
            decimal.TryParse(channel,NumberStyles.Number,CultureInfo.InvariantCulture,out decimal value);
            return (int)Math.Round(255*Math.Max(0,Math.Min(1,value)));
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (_draft == null || e.Button != MouseButtons.Left) return;
            Focus();
            Cell = At(e.Location);
            Selected = Hit(e.Location);
            if (Selected == null) return;
            if (e.Clicks > 1) { EditRequested?.Invoke(); return; }
            _resize = Grip(Selected,e.Location);
            _anchor = Cell;
            _ghost = Area(Selected);
            _valid = _dragging = true;
            Capture = true;
        }

        private Rectangle Candidate(int dx,int dy,bool resize)
        {
            var area = Area(Selected);
            if (resize)
            {
                area.Width = Math.Max(1,area.Width+dx);
                area.Height = Math.Max(1,area.Height+dy);
            }
            else area.Offset(dx,dy);
            return area;
        }

        private bool Fits(Rectangle r) => WidgetDefinition.Fits(_draft.Parts,
            new WidgetPart { Id=Selected.Id, X=r.X, Y=r.Y, W=r.Width, H=r.Height });

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!_dragging)
            {
                var hit = Hit(e.Location);
                Cursor = Grip(hit,e.Location) ? Cursors.SizeNWSE : hit == null ? Cursors.Cross : Cursors.SizeAll;
                return;
            }
            var point = At(e.Location);
            _ghost = Candidate(point.X-_anchor.X,point.Y-_anchor.Y,_resize);
            _valid = ClientRectangle.Contains(e.Location) && Fits(_ghost);
            Invalidate();
        }

        private void Place(Rectangle candidate)
        {
            if (candidate == Area(Selected)) return;
            if (!Fits(candidate))
            {
                Feedback?.Invoke("Bu alan dolu veya tuvalin dışında. Boş hücreleri seçin.");
                return;
            }
            GeometryChanging?.Invoke();
            Selected.X = candidate.X;
            Selected.Y = candidate.Y;
            Selected.W = candidate.Width;
            Selected.H = candidate.Height;
            Cell = candidate.Location;
            Invalidate();
            GeometryChanged?.Invoke();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (_dragging && e.Button == MouseButtons.Left)
            {
                var point = At(e.Location);
                var candidate = Candidate(point.X-_anchor.X,point.Y-_anchor.Y,_resize);
                StopDrag();
                if (ClientRectangle.Contains(e.Location)) Place(candidate);
            }
            base.OnMouseUp(e);
        }

        private void StopDrag()
        {
            if (!_dragging) return;
            _dragging = false;
            Capture = false;
            Invalidate();
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            if (!Capture) StopDrag();
            base.OnMouseCaptureChanged(e);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            var key = keyData & Keys.KeyCode;
            return Selected != null && (key == Keys.Enter || key == Keys.Left || key == Keys.Right ||
                key == Keys.Up || key == Keys.Down) || base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (Selected == null || _dragging || e.Control || e.Alt) return;
            int dx = e.KeyCode == Keys.Left ? -1 : e.KeyCode == Keys.Right ? 1 : 0;
            int dy = e.KeyCode == Keys.Up ? -1 : e.KeyCode == Keys.Down ? 1 : 0;
            if (dx != 0 || dy != 0) Place(Candidate(dx,dy,e.Shift));
            else if (e.KeyCode == Keys.Enter) EditRequested?.Invoke();
            else return;
            e.SuppressKeyPress = true;
        }

        private void Hover(DragEventArgs e)
        {
            e.Effect = DragDropEffects.None;
            if (_draft == null || !e.Data.GetDataPresent(DataFormats.UnicodeText)) return;
            e.Effect = (e.AllowedEffect & DragDropEffects.Copy) != 0 ? DragDropEffects.Copy : e.AllowedEffect & DragDropEffects.Move;
            var cell = At(PointToClient(new Point(e.X,e.Y)));
            if (_hover == cell) return;
            _hover = cell;
            Invalidate();
        }

        protected override void OnDragEnter(DragEventArgs e) { base.OnDragEnter(e); Hover(e); }
        protected override void OnDragOver(DragEventArgs e) { base.OnDragOver(e); Hover(e); }
        protected override void OnDragLeave(EventArgs e)
        {
            base.OnDragLeave(e);
            _hover = null;
            Invalidate();
        }

        protected override void OnDragDrop(DragEventArgs e)
        {
            base.OnDragDrop(e);
            _hover = null;
            Invalidate();
            if (_draft == null || !e.Data.GetDataPresent(DataFormats.UnicodeText)) return;
            string kind = e.Data.GetData(DataFormats.UnicodeText) as string;
            if (string.IsNullOrEmpty(kind)) return;
            Cell = At(PointToClient(new Point(e.X,e.Y)));
            Dropped?.Invoke(kind);
        }
    }
}
