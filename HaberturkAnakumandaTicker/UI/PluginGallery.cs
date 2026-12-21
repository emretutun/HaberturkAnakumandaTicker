using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    public partial class PluginGallery : UserControl
    {
        private sealed class Entry
        {
            internal string Op, Plugin, Description;
            public override string ToString() => Plugin ?? Op;
        }
        private readonly List<Entry> _entries = new List<Entry>();
        private readonly Dictionary<string,Bitmap> _images = new Dictionary<string,Bitmap>();
        internal event Action<string,string> Chosen;

        public PluginGallery()
        {
            InitializeComponent();
            list.KeyDown += Key;
            filter.KeyDown += Key;
            Disposed += (s,e) => { foreach (var image in _images.Values) image.Dispose(); };
        }

        internal void Open(string kind, string[] functions = null)
        {
            _entries.Clear();
            if (functions == null)
            {
                foreach (string op in PanelActions.Operations.Where(o=>WidgetDefinition.Supports(kind,o) && o!="PLUGIN"))
                {
                    var path = op == "TEXT" ? "GEOM*TEXT" : op == "MATERIAL" ? "MATERIAL*COLOR" :
                        op == "SCALING" || op == "POSITION" || op == "ROTATION" ? "TRANSFORMATION*"+op :
                        op == "SHM" ? "Shared Memory" : op;
                    _entries.Add(new Entry { Op=op, Description="Viz özelliği   •   "+path });
                }
            }
            if (WidgetDefinition.Supports(kind,"PLUGIN"))
            {
                var names = functions ?? PluginImages.Installed();
                foreach (var name in names.Where(PluginImages.SafeName).Distinct().OrderBy(n=>n))
                    _entries.Add(new Entry { Op="PLUGIN", Plugin=name, Description=functions==null ?
                        "Yerel Viz eklentisi   •   FUNCTION uyumluluğunu kontrol edin" : "Seçili container   •   FUNCTION" });
            }
            filter.Clear();
            Populate();
            Visible = true;
            BringToFront();
            filter.Focus();
        }

        private void Populate()
        {
            list.BeginUpdate();
            try
            {
                list.Items.Clear();
                string search = filter.Text.Trim();
                foreach (var entry in _entries)
                    if (entry.ToString().IndexOf(search,StringComparison.OrdinalIgnoreCase)>=0) list.Items.Add(entry);
                use.Enabled = list.Items.Count > 0;
                if (use.Enabled) list.SelectedIndex=0;
            }
            finally { list.EndUpdate(); }
        }

        private void filter_TextChanged(object sender, EventArgs e) { Populate(); }
        private void close_Click(object sender, EventArgs e) { Visible=false; }
        private void Key(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            use_Click(sender,e);
        }

        private void use_Click(object sender, EventArgs e)
        {
            if (!(list.SelectedItem is Entry item)) return;
            Visible = false;
            Chosen?.Invoke(item.Op,item.Plugin);
        }

        private void list_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index<0 || e.Index>=list.Items.Count) return;
            var entry=(Entry)list.Items[e.Index];
            string key=entry.Op+"/"+entry.Plugin;
            if (!_images.TryGetValue(key,out var bitmap)) _images.Add(key,bitmap=PluginImages.ForOperation(entry.Op,entry.Plugin));
            bool selected = (e.State & DrawItemState.Selected)!=0;
            var box=e.Bounds;
            e.Graphics.FillRectangle(selected ? Brushes.AliceBlue : Brushes.White,box);
            e.Graphics.DrawImage(bitmap,box.Left+7,box.Top+8,32,32);
            var text=new Rectangle(box.Left+50,box.Top+3,Math.Max(1,box.Width-58),21);
            const TextFormatFlags flags=TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            using (var bold=new Font(Font,FontStyle.Bold))
                TextRenderer.DrawText(e.Graphics,entry.ToString(),bold,text,Color.FromArgb(23,48,75),flags);
            text.Y+=20;
            TextRenderer.DrawText(e.Graphics,entry.Description,Font,text,Color.SlateGray,flags);
            e.Graphics.DrawLine(Pens.Gainsboro,box.Left,box.Bottom-1,box.Right,box.Bottom-1);
        }
    }
}
