using System;
using System.Drawing;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.UI
{
    public partial class WidgetHost : UserControl
    {
        private Control _content;
        private Size _minimum;
        private Action<bool> _execute;

        public WidgetHost() { InitializeComponent(); }

        internal void Bind(Control content, string key)
        {
            _content = content;
            _minimum = key == "news" ? new Size(490,436) : key == "market" ? new Size(490,221) :
                key == "next" ? new Size(410,189) : key == "graphics" ? new Size(410,444) :
                key == "sponsor" ? new Size(410,239) : new Size(410,274);
            viewport.Visible = true;
            viewport.SuspendLayout();
            viewport.Controls.Add(content);
            content.Dock = DockStyle.None;
            content.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            content.Location = Point.Empty;
            viewport.SizeChanged += ResizeContent;
            ResizeContent(null, EventArgs.Empty);
            viewport.ResumeLayout(true);
        }

        private void ResizeContent(object sender, EventArgs e)
        {
            if (_content == null || _content.Parent != viewport) return;
            var extent = viewport.Size;
            int width = extent.Width, height = extent.Height;
            if (height < _minimum.Height) width -= SystemInformation.VerticalScrollBarWidth;
            if (width < _minimum.Width) height -= SystemInformation.HorizontalScrollBarHeight;
            if (height < _minimum.Height) width = extent.Width-SystemInformation.VerticalScrollBarWidth;
            _content.Size = new Size(Math.Max(width,_minimum.Width),Math.Max(height,_minimum.Height));
            _content.Location = viewport.AutoScrollPosition;
        }

        internal void Bind(PanelTile tile, Action<bool> execute)
        {
            _execute = execute;
            remove.Visible = tile.OutSteps.Count > 0;
            action.Text = tile.Title + (tile.OutSteps.Count > 0 ? "   VER" : "") + (tile.Shortcut == 0 ? "" : "    F"+tile.Shortcut);
            action.BackColor = WidgetGrid.Colors[tile.Tone];
            action.Visible = true;
        }

        internal void SetStatus(WidgetStatus status)
        {
            state.Visible = status != WidgetStatus.Untracked;
            state.Text = WidgetStatusStyle.Text(status);
            state.BackColor = WidgetStatusStyle.Color(status);
        }

        private void action_Click(object sender, EventArgs e) { _execute?.Invoke(false); }
        private void remove_Click(object sender, EventArgs e) { _execute?.Invoke(true); }
    }
}
