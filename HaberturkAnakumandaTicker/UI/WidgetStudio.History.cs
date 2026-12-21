using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.UI
{
    public partial class WidgetStudio
    {
        private sealed class DraftState
        {
            internal string Title, Contents, SelectedId;
        }

        private const int HistoryLimit = 30;
        private readonly List<DraftState> _undo = new List<DraftState>();
        private readonly List<DraftState> _redo = new List<DraftState>();
        private string _draftTitle;
        private Control _editingField;

        private bool EditingWidget => surface.Visible && _preview == null && !actions.Visible &&
            !verification.Visible && !gallery.Visible && !browser.Visible;

        private void InitializeHistory()
        {
            canvas.GeometryChanging += () => RememberDraft();
            foreach (var overlay in new Control[] { surface, actions, verification, gallery, browser, previewHost })
                overlay.VisibleChanged += (s,e) => UpdateHistory();
            foreach (var field in new Control[] { title, partName, initial, options, target, scene, plugin, parameter, lower, upper })
                field.Leave += (s,e) => _editingField = null;
            title.TextChanged += (s,e) => {
                if (_draftTitle != null && title.Text != _draftTitle) RememberDraft(title);
                _draftTitle = title.Text;
            };
        }

        private void ResetHistory()
        {
            _undo.Clear();
            _redo.Clear();
            _editingField = null;
            _draftTitle = title.Text;
            UpdateHistory();
        }

        private void UpdateHistory()
        {
            undoWidget.Visible = redoWidget.Visible = !verification.Visible;
            undoWidget.Enabled = EditingWidget && _undo.Count > 0;
            redoWidget.Enabled = EditingWidget && _redo.Count > 0;
        }

        // Tamamlanmamış bağlantılar da geri alınabilir. Yalnızca taslağı ve seçimi
        // kopyala, geçerli bir yayın düzeni veya Viz bağlantısı gerektirme.
        private DraftState CaptureDraft() => new DraftState {
            Title = _draftTitle,
            Contents = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(_draft),
            SelectedId = Selected?.Id
        };

        private void RememberDraft(Control field = null)
        {
            // Aynı alanda yazılan sözcüğü tek işlem olarak sakla.
            if (_loading || _draft == null || (field != null && field == _editingField)) return;
            _editingField = field;
            _redo.Clear();
            if (_undo.Count == HistoryLimit) _undo.RemoveAt(0);
            _undo.Add(CaptureDraft());
            UpdateHistory();
        }

        private void RestoreDraft(bool redo)
        {
            var source = redo ? _redo : _undo;
            var destination = redo ? _undo : _redo;
            if (!EditingWidget || canvas.Capture || source.Count == 0) return;
            var state = source[source.Count - 1];
            var restored = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }
                .Deserialize<WidgetDefinition>(state.Contents);
            destination.Add(CaptureDraft());
            source.RemoveAt(source.Count - 1);
            _draft = restored;
            _draftTitle = state.Title;
            title.Text = _draftTitle;
            canvas.Bind(_draft);
            canvas.Selected = _draft.Parts.FirstOrDefault(p => p.Id == state.SelectedId);
            ReadSelection();
            UpdateHistory();
            canvas.Focus();
            Status(redo ? "Değişiklik yinelendi." : "Değişiklik geri alındı. Ctrl+Y ile yineleyebilirsiniz.");
        }

        private void undoWidget_Click(object sender, EventArgs e) => RestoreDraft(false);
        private void redoWidget_Click(object sender, EventArgs e) => RestoreDraft(true);

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool redo = keyData == (Keys.Control | Keys.Y);
            if ((redo || keyData == (Keys.Control | Keys.Z)) && EditingWidget &&
                !(ActiveControl is TextBoxBase) && !(ActiveControl is ComboBox) && !(ActiveControl is NumericUpDown))
            {
                RestoreDraft(redo);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
