using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.UI
{
    // Bu tuval yalnızca kopyalanmış yerleşimi çizer. İçinde yayın kontrolü bulunmaz.
    public sealed class WidgetGrid : Control
    {
        internal PanelLayout Draft;
        internal PanelTile Selected;
        internal Point Cell;
        internal event Action Changed, BeforeMove, EditButton, AddButton, AddWidget;
        internal event Action<string> InsertWidget, Hint;
        private PanelTile _drag, _swap;
        private Point _start;
        private bool _resize, _valid;
        private Rectangle _ghost;
        private int _rows;
        internal static readonly Color[] Colors = { Color.FromArgb(30,83,152), Color.FromArgb(14,112,84),
            Color.FromArgb(177,48,66), Color.FromArgb(105,72,166), Color.FromArgb(160,83,14) };

        public WidgetGrid()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.StandardDoubleClick, true);
        }

        private int Rows => _drag == null ? Math.Min(PanelLayout.MaxRows, (Draft?.Rows ?? 16) + 2) : _rows;
        private Rectangle Pixels(Rectangle r)
        {
            return Rectangle.FromLTRB(r.X * Width / 24, r.Y * Height / Rows, r.Right * Width / 24, r.Bottom * Height / Rows);
        }

        private Point At(Point p)
        {
            return new Point(Math.Max(0,Math.Min(23,p.X*24/Math.Max(1,Width))),
                Math.Max(0,Math.Min(Rows-1,p.Y*Rows/Math.Max(1,Height))));
        }

        private PanelTile Hit(Point p) => Draft?.Tiles.FirstOrDefault(t => Pixels(t.Cells).Contains(p));

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Draft == null || Width < 1 || Height < 1) return;
            var g = e.Graphics;
            using (var grid = new Pen(Color.FromArgb(209,220,231)))
            {
                for(int i=0;i<=24;i++) g.DrawLine(grid,i*Width/24,0,i*Width/24,Height);
                for(int j=0;j<=Rows;j++) g.DrawLine(grid,0,j*Height/Rows,Width,j*Height/Rows);
            }
            if (Selected == null) g.FillRectangle(Brushes.LightSteelBlue, Pixels(new Rectangle(Cell, new Size(1,1))));
            using (var bold = new Font(Font, FontStyle.Bold))
            foreach (var t in Draft.Tiles)
            {
                Rectangle r = Pixels(t.Cells);
                r.Inflate(-2,-2);
                if (r.Width <= 1 || r.Height <= 1) continue;
                Color color = t.Designed ? Color.FromArgb(12,111,88) : t.Custom ? Colors[t.Tone] : Color.FromArgb(31,64,99);
                using (var fill = new SolidBrush(t.Custom ? color : t.Designed ? Color.FromArgb(224,248,240) : Color.White))
                    g.FillRectangle(fill,r);
                using (var pen = new Pen(t == Selected ? Color.DodgerBlue : Color.FromArgb(170,189,209), t == Selected ? 3 : 1))
                    g.DrawRectangle(pen,r);
                var text = Rectangle.Inflate(r,-7,0);
                var flags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
                bool detail = r.Height >= 61;
                if (detail) text.Offset(0,-11);
                TextRenderer.DrawText(g,t.Caption,bold,text,t.Custom ? Color.White : color,flags);
                if (detail)
                {
                    text.Offset(0,24);
                    TextRenderer.DrawText(g,t.W+" × "+t.H+(t.Designed ? "   •   "+t.Widget.Parts.Count+" bileşen" : t.Custom ? "   •   "+t.Steps.Count+" adım" : ""),
                        Font,text,t.Custom ? Color.White : Color.SlateGray,flags);
                }
                using (var handle = new Pen(t.Custom ? Color.White : Color.SteelBlue,2))
                    for(int n=5;n<15;n+=4) g.DrawLine(handle,r.Right-n,r.Bottom-3,r.Right-3,r.Bottom-n);
            }
            if (_drag != null)
            {
                Color c = _valid ? Color.SeaGreen : Color.Crimson;
                using (var brush = new SolidBrush(Color.FromArgb(85,c)))
                using (var pen = new Pen(c,2))
                {
                    var target = Pixels(_valid && _swap != null ? _swap.Cells : _ghost);
                    g.FillRectangle(brush,target);
                    g.DrawRectangle(pen,target);
                }
            }
        }

        private bool HandleAt(PanelTile t, Point p)
        {
            if (t == null) return false;
            var r = Pixels(t.Cells);
            return p.X >= r.Right-18 && p.Y >= r.Bottom-18;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (Draft == null) return;
            Focus();
            Selected = Hit(e.Location);
            Cell = At(e.Location);
            Changed?.Invoke();
            Invalidate();
            if (e.Button == MouseButtons.Right)
            {
                if (Selected == null) AddButton?.Invoke();
                else if (Selected.Custom || Selected.Designed) EditButton?.Invoke();
                return;
            }
            if (e.Button != MouseButtons.Left) return;
            if (Selected == null)
            {
                if (e.Clicks > 1) AddWidget?.Invoke();
                return;
            }
            if (e.Clicks > 1 && (Selected.Custom || Selected.Designed)) { EditButton?.Invoke(); return; }
            _rows = Rows;
            _drag = Selected;
            _start = Cell;
            _resize = HandleAt(Selected,e.Location);
            _ghost = Selected.Cells;
            _swap = null;
            _valid = true;
            Capture = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_drag == null)
            {
                var hit = Hit(e.Location);
                Cursor = HandleAt(hit,e.Location) ? Cursors.SizeNWSE : hit == null ? Cursors.Cross : Cursors.SizeAll;
                return;
            }
            var p = At(e.Location);
            _ghost = _drag.Cells;
            int dx = p.X-_start.X, dy = p.Y-_start.Y;
            if (_resize)
            {
                _ghost.Width = Math.Max(1,_drag.W+dx);
                _ghost.Height = Math.Max(1,_drag.H+dy);
            }
            else _ghost.Offset(dx,dy);
            _valid = ClientRectangle.Contains(e.Location) && Draft.CanPlace(_drag,_ghost,false,out _);
            _swap = null;
            if (!_valid && !_resize && ClientRectangle.Contains(e.Location))
            {
                var over = Hit(e.Location);
                if (over != null && over != _drag) _valid = Draft.CanPlace(_drag,over.Cells,true,out _swap);
            }
            Hint?.Invoke(!_valid ? "Kırmızı alana bırakılamaz. Boş bir yer seçin veya kutuyu küçültün." :
                _swap != null ? "Bıraktığınızda " + _drag.Caption + " ve " + _swap.Caption + " yer değiştirecek." :
                _resize ? "Yeni boyut   " + _ghost.Width + " × " + _ghost.Height + "    •    Uygulamak için bırakın." :
                "Taşımak için yeşil alana bırakın. Başka bir kutunun üzerine getirirseniz yer değiştirirler.");
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (_drag != null && _valid && ClientRectangle.Contains(e.Location) &&
                (_swap != null || _drag.Cells != _ghost))
            {
                BeforeMove?.Invoke();
                if (_swap == null) _drag.Cells = _ghost;
                else
                {
                    var old = _swap.Cells;
                    _swap.Cells = _drag.Cells;
                    _drag.Cells = old;
                }
            }
            _drag = null;
            Capture = false;
            Invalidate();
            Changed?.Invoke();
            base.OnMouseUp(e);
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            if (!Capture) { _drag = null; Invalidate(); }
            base.OnMouseCaptureChanged(e);
        }

        protected override void OnDragEnter(DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.UnicodeText)) e.Effect = DragDropEffects.Copy;
        }

        protected override void OnDragDrop(DragEventArgs e)
        {
            Cell = At(PointToClient(new Point(e.X,e.Y)));
            InsertWidget?.Invoke(e.Data.GetData(DataFormats.UnicodeText) as string);
        }
    }
}
