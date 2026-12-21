using System.Drawing;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    public partial class WidgetStudio
    {
        private bool _returnToSetup, _newWidget;

        private void InitializeEasySetup()
        {
            easySetup.Done += tile => {
                Done?.Invoke(tile);
                Visible = false;
            };
            easySetup.Cancelled += () => Visible = false;
            easySetup.Advanced += tile => {
                // Open copies the draft. Returning from the grid must preserve the simple form.
                Open(tile,_engine);
                _returnToSetup = true;
                save.Text = _newWidget ? "Panele ekle" : "Tamamla";
                cancel.Text = "Geri";
            };
        }

        internal void OpenEasy(PanelTile tile, Broadcaster engine)
        {
            string key = tile == null ? "lokasyon" : WidgetTemplates.Match(tile);
            if (key == null) { Open(tile,engine); return; }
            _engine = engine;
            _newWidget = tile == null;
            _returnToSetup = false;
            StopPreview();
            actions.Visible = false;
            verification.Dismiss();
            ShowSetup(true);
            Visible = true;
            BringToFront();
            easySetup.Open(tile,key,engine);
        }

        private void ShowSetup(bool simple)
        {
            SuspendLayout();
            AutoScrollPosition = Point.Empty;
            AutoScrollMinSize = simple ? easySetup.MinimumSize : surface.MinimumSize;
            easySetup.Visible = simple;
            surface.Visible = !simple;
            cancel.Text = "Vazgeç";
            ResumeLayout(true);
        }

        private void LeaveAdvanced()
        {
            if (!_returnToSetup) { Visible = false; return; }
            _returnToSetup = false;
            ShowSetup(true);
            easySetup.Select();
        }
    }
}
