using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Data;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.UI;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker
{
    public partial class MainForm
    {
        private PanelLayout _profile;
        private string _profileName = "";
        private Dictionary<string, Control> _widgets;
        private readonly Dictionary<Control, TableLayoutPanel> _parents = new Dictionary<Control, TableLayoutPanel>();
        private readonly Dictionary<Control, TableLayoutPanelCellPosition> _cells = new Dictionary<Control, TableLayoutPanelCellPosition>();
        private CancellationTokenSource _sequence;
        private bool _previewOnly;
        private bool _arranging;
        private readonly WidgetMonitor _monitor = new WidgetMonitor();

        private void RefreshWidgetStatus(bool transitionsOnly = false, bool? mainReady = null)
        {
            if (_previewOnly || IsDisposed || Disposing || _profile == null) return;
            _monitor.Refresh(_broadcaster,transitionsOnly,mainReady);
            tmrWidgetTransition.Enabled = _monitor.HasTransitions;
        }

        private void tmrWidgetTransition_Tick(object sender, EventArgs e)
        {
            RefreshWidgetStatus(true);
        }

        private void InitializeDashboard()
        {
            _widgets = new Dictionary<string, Control> {
                {"news",playlistControl},{"market",tobleronControl},{"breaking",quickSonDakika},{"soon",quickBirazdan},
                {"next",_azSonra},{"graphics",_graphics},{"sponsor",_sponsor}
            };
            foreach (var widget in _widgets.Values)
            {
                var parent = (TableLayoutPanel)widget.Parent;
                _parents[widget] = parent;
                _cells[widget] = parent.GetCellPosition(widget);
            }
            panelStudio.Applied += ApplyPanel;
            panelStudio.Cancelled += CloseStudio;
        }

        private void RestorePanel()
        {
            try
            {
                var saved = new PanelRepository().Read(out string name);
                if (name != null) ApplyPanel(PanelLayout.Decode(saved[name]),name);
            }
            catch (Exception ex) { lblVizStatus.Text = "Standart düzen kullanılıyor. "+Ui.FriendlyError(ex); }
        }

        private void btnLayout_Click(object sender, EventArgs e)
        {
            if (panelStudio.Visible) { panelStudio.Back(); return; }
            if (_sequence != null || _takingAllOut || _widgets == null) return;
            if (tabYonetim.Visible) ToggleManagement();
            panelStudio.Open(_profile,_profileName,_broadcaster);
            pnlDesk.Visible = customDesk.Visible = false;
            btnManage.Enabled = btnLogoIn.Enabled = btnLogoOut.Enabled = btnLogoReklam.Enabled = false;
            btnLayout.Text = "Geri   Esc";
            panelStudio.Visible = true;
            panelStudio.Select();
        }

        private void CloseStudio()
        {
            panelStudio.Visible = false;
            btnManage.Enabled = btnLogoIn.Enabled = btnLogoOut.Enabled = btnLogoReklam.Enabled = !_previewOnly;
            btnLayout.Text = "Paneli düzenle   Ctrl+D";
            ShowDashboard(true);
        }

        private void ShowDashboard(bool show)
        {
            pnlDesk.Visible = show && _profile == null;
            customDesk.Visible = show && _profile != null;
            if (show && _profile != null) ArrangeWidgets();
        }

        private void ApplyPanel(PanelLayout layout, string name)
        {
            int focusIndex = panelStudio.Visible ? panelStudio.SelectedIndex : -1;
            SuspendLayout();
            deskLayout.SuspendLayout();
            widgetPlane.SuspendLayout();
            try
            {
                foreach (var widget in _widgets.Values)
                {
                    var parent = _parents[widget];
                    var cell = _cells[widget];
                    if (widget.Parent != parent)
                    {
                        parent.Controls.Add(widget,cell.Column,cell.Row);
                        widget.Dock = DockStyle.Fill;
                    }
                }
                tmrWidgetTransition.Stop();
                _monitor.Clear();
                while (widgetPlane.Controls.Count > 0) widgetPlane.Controls[0].Dispose();
                customDesk.AutoScrollPosition = Point.Empty;
                _profile = layout;
                _profileName = name;
                if (layout != null)
                {
                    foreach (var tile in layout.Tiles)
                    {
                        if (tile.Designed)
                        {
                            var widget = new DesignedWidget { Tag=tile };
                            widget.Bind(tile,ExecuteButton);
                            if (_previewOnly)
                                widget.Executing += (id,takeOut)=>widget.SetStatus(id,takeOut ? WidgetStatus.PreviewOut : WidgetStatus.PreviewIn);
                            foreach (var part in tile.Widget.Parts.Where(p=>p.Kind=="BUTTON" || p.Kind=="TOGGLE"))
                                _monitor.Add(WidgetMonitor.Source(part), state=>widget.SetStatus(part.Id,state),_previewOnly);
                            widgetPlane.Controls.Add(widget);
                            continue;
                        }
                        var host = new WidgetHost { Tag=tile };
                        if (tile.Custom)
                        {
                            host.Bind(tile,takeOut => ExecuteButton(tile,takeOut));
                            _monitor.Add(WidgetMonitor.Source(tile),host.SetStatus,_previewOnly);
                        }
                        else
                        {
                            host.Bind(_widgets[tile.Key],tile.Key);
                            host.Enabled = !_previewOnly;
                        }
                        widgetPlane.Controls.Add(host);
                    }
                }
                CloseStudio();
                lblVizStatus.Text = "Panel   •   "+(layout == null ? "Standart" : name);
            }
            finally
            {
                widgetPlane.ResumeLayout(true);
                deskLayout.ResumeLayout(true);
                ResumeLayout(true);
            }
            RefreshWidgetStatus();
            if (focusIndex >= 0 && focusIndex < widgetPlane.Controls.Count)
            {
                var tile = widgetPlane.Controls[focusIndex];
                var bounds = tile.Bounds;
                // A new widget can land below the fold when the standard desk fills the screen.
                if (tile.Tag is PanelTile selected && (selected.Designed || selected.Custom))
                    customDesk.AutoScrollPosition = new Point(
                        Math.Max(0,Math.Min(bounds.Left,bounds.Right-customDesk.ClientSize.Width+6)),
                        Math.Max(0,Math.Min(bounds.Top,bounds.Bottom-customDesk.ClientSize.Height+6)));
            }
        }

        private void customDesk_SizeChanged(object sender, EventArgs e) { ArrangeWidgets(); }

        private void ArrangeWidgets()
        {
            if (_profile == null || _arranging) return;
            _arranging = true;
            try
            {
                int rows = _profile.Rows;
                int w = Math.Max(customDesk.ClientSize.Width, 1430);
                int h = Math.Max(customDesk.ClientSize.Height, 49*rows);
                widgetPlane.Size = new Size(w,h);
                foreach (Control host in widgetPlane.Controls)
                {
                    var t = (PanelTile)host.Tag;
                    var rect = Rectangle.FromLTRB(t.X*w/24,t.Y*h/rows,(t.X+t.W)*w/24,(t.Y+t.H)*h/rows);
                    host.Bounds = Rectangle.Inflate(rect,-3,-3);
                }
            }
            finally { _arranging = false; }
        }

        private async void ExecuteButton(PanelTile tile, bool takeOut = false, Action<string> receive = null)
        {
            if (panelStudio.Visible || !customDesk.Visible || _sequence != null || _takingAllOut) return;
            var sequence = takeOut ? tile.OutSteps : tile.Steps;
            string label = tile.ActionLabel + (takeOut ? " AL" : "");
            if (_previewOnly)
            {
                lblVizStatus.Text = "PROVA   •   "+string.Join("   →   ",sequence);
                receive?.Invoke("PROVA • Viz kapalı");
                return;
            }
            using (var cancel = new CancellationTokenSource())
            {
                _sequence = cancel;
                int currentStep = 0;
                var answers = new List<string>();
                try
                {
                    await PanelActions.RunAsync(tile,_broadcaster,cancel.Token,
                        i => {
                            currentStep = i;
                            lblVizStatus.Text = label+"   •   "+i+" / "+sequence.Count;
                        }, takeOut,answers.Add,receive);
                    lblVizStatus.Text = label+"   •   "+(answers.Count == 0 ? "İşlem tamamlandı" : string.Join("   /   ",answers));
                    _graphics.RefreshStates(false);
                }
                catch (OperationCanceledException) { }
                catch (Exception ex) { lblVizStatus.Text = label+" durdu   •   "+(currentStep > 0 ? currentStep+". adım   " : "")+ex.Message; }
                finally
                {
                    _sequence = null;
                    if (!_takingAllOut) RefreshWidgetStatus();
                }
            }
        }

        private bool PanelShortcut(Keys key)
        {
            if (key == (Keys.Control | Keys.D)) { btnLayout_Click(this,EventArgs.Empty); return true; }
            if (panelStudio.Visible)
            {
                if (key == Keys.Escape) { panelStudio.Back(); return true; }
                return (key & Keys.Alt) == Keys.Alt;
            }
            if (_profile == null || !customDesk.Visible || (int)key < (int)Keys.F2 || (int)key > (int)Keys.F11) return false;
            int number = (int)key-(int)Keys.F1+1;
            var tile = _profile.Tiles.FirstOrDefault(t => t.Custom && t.Shortcut == number);
            if (tile == null) return false;
            ExecuteButton(tile);
            return true;
        }
    }
}
