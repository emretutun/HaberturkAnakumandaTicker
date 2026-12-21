using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.UI
{
    public partial class DesignedWidget : UserControl
    {
        private PanelTile _tile;
        private Action<PanelTile, bool, Action<string>> _execute;
        private readonly Dictionary<string, DesignedPart> _tracked = new Dictionary<string, DesignedPart>();
        private string _mainButton;
        internal event Action<string, bool> Executing;

        public DesignedWidget() { InitializeComponent(); }

        internal void Bind(PanelTile tile, Action<PanelTile, bool, Action<string>> execute)
        {
            _tile = tile;
            _execute = execute;
            ShowTitle(null);
            var parts = tile.Widget.Parts;
            bool hasApplyButton = parts.Any(p => p.Kind == "BUTTON" && p.ApplyInputs);
            int buttons = parts.Count(p => p.Kind == "BUTTON");
            _mainButton = buttons == 1 ? parts.First(p => p.Kind == "BUTTON").Id : null;
            _tracked.Clear();
            statusBadge.Visible = false;
            // Eski ve yeni lokasyon taslakları aynı iki satıra sığar. Kayıtlı koordinatları değiştirme.
            bool compact = tile.Widget.IsCompact;
            surface.SuspendLayout();
            try
            {
                while (surface.Controls.Count > 0) surface.Controls[0].Dispose();
                viewport.AutoScrollPosition = Point.Empty;
                var minimum = Size.Empty;
                foreach (var part in parts.OrderBy(p => p.Y).ThenBy(p => p.X))
                {
                    var field = new DesignedPart { TabIndex = surface.Controls.Count, Dock = DockStyle.Fill };
                    field.Bind(part, hasApplyButton, Submit);
                    if (part.Kind == "BUTTON" || part.Kind == "TOGGLE") _tracked[part.Id] = field;
                    if (compact) field.UseCompactLayout(tile.Title);
                    if (part.Kind == "BUTTON" && buttons > 1) field.ReserveBadge();
                    int columns = compact ? surface.ColumnCount : part.W;
                    int rows = compact ? surface.RowCount / 2 : part.H;
                    surface.Controls.Add(field, part.X, compact && part.Kind == "BUTTON" ? rows : part.Y);
                    surface.SetColumnSpan(field, columns);
                    surface.SetRowSpan(field, rows);
                    var need = field.MinimumSize + field.Margin.Size;
                    minimum.Width = Math.Max(minimum.Width, (need.Width + columns - 1) / columns * surface.ColumnCount);
                    minimum.Height = Math.Max(minimum.Height, (need.Height + rows - 1) / rows * surface.RowCount);
                }
                viewport.AutoScrollMinSize = surface.MinimumSize = minimum;
            }
            finally { surface.ResumeLayout(true); }
        }

        internal void SetStatus(string partId, WidgetStatus state)
        {
            if (IsDisposed || partId == null || !_tracked.TryGetValue(partId, out var part)) return;
            if (partId != _mainButton) { part.SetStatus(state); return; }
            statusBadge.Visible = state != WidgetStatus.Untracked;
            if (state == WidgetStatus.Untracked) return;
            statusBadge.Text = WidgetStatusStyle.Text(state);
            statusBadge.BackColor = WidgetStatusStyle.Color(state);
            help.SetToolTip(statusBadge, part.Part.Title + "  •  " + statusBadge.Text);
        }

        private void ShowTitle(string error)
        {
            heading.Text = error ?? _tile.Title;
            heading.BackColor = error == null ? Color.FromArgb(17, 106, 88) : Color.Firebrick;
            help.SetToolTip(heading, heading.Text);
        }

        private void Submit(DesignedPart sender, bool takeOut)
        {
            try
            {
                var part = sender.Part;
                Dictionary<string,string> values = null;
                // An incomplete edit in an input must never prevent the operator's AL action.
                if (!takeOut)
                {
                    values = new Dictionary<string,string>();
                    if (part.Kind == "BUTTON" && part.ApplyInputs)
                    {
                        foreach (DesignedPart field in surface.Controls)
                            if (field.Part.IsInput)
                                values[field.Part.Id] = field.Input;
                    }
                    else if (part.Kind != "BUTTON" && part.Kind != "LABEL")
                        values[part.Id] = sender.Input;
                }
                var action = _tile.Widget.BuildAction(part, values);
                action.WidgetTitle = _tile.Title;
                ShowTitle(null);
                Action<string> answer = part.Kind == "LABEL" ? (Action<string>)sender.ShowAnswer : null;
                if (part.Kind == "BUTTON") Executing?.Invoke(part.Id, takeOut);
                else if (part.Kind == "TOGGLE") Executing?.Invoke(part.Id, sender.Input == "0");
                _execute(action, takeOut, answer);
            }
            catch (InvalidOperationException ex) { ShowTitle(ex.Message); }
        }
    }
}
