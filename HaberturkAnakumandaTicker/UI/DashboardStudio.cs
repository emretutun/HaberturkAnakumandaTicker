using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Data;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    public partial class DashboardStudio : UserControl
    {
        private readonly PanelRepository _store = new PanelRepository();
        private Dictionary<string,string> _saved;
        private Broadcaster _engine;
        private PanelTile _editing;
        private Point _press;
        private readonly List<LayoutChange> _history = new List<LayoutChange>();

        // Editors return a new tile. Only positions change in place on the grid, so an undo
        // point needs the old tile list and its rectangles, not a new copy of every Viz action.
        private sealed class LayoutChange
        {
            internal PanelTile[] Tiles;
            internal Rectangle[] Bounds;
            internal PanelTile Selection;
            internal Point Cell;
            internal string Name;
        }

        internal event Action<PanelLayout,string> Applied;
        internal event Action Cancelled;
        internal int SelectedIndex => grid.Draft?.Tiles.IndexOf(grid.Selected) ?? -1;

        public DashboardStudio()
        {
            InitializeComponent();
            verification.VisibleChanged += (s,e) => grid.Visible = !verification.Visible;
            grid.Changed += Selection;
            grid.BeforeMove += () => Remember(CaptureLayout());
            grid.Hint += text => note.Text = text;
            grid.AddButton += () => BeginEdit(null);
            grid.AddWidget += () => addWidget.PerformClick();
            grid.EditButton += () => BeginEdit(grid.Selected);
            grid.InsertWidget += Drop;
            library.DoubleClick += (s,e) => Insert(library.SelectedItem as string);
            library.MouseDown += (s,e) => _press = e.Location;
            library.MouseMove += DragLibrary;
            library.SelectedIndexChanged += (s,e) => UpdateInsertButton();
            editor.Done += SaveTile;
            widgetStudio.Done += SaveTile;
        }

        internal void Open(PanelLayout current, string name, Broadcaster engine)
        {
            _history.Clear();
            undo.Enabled = false;
            _engine = engine;
            _saved = new Dictionary<string,string>();
            string info = "Lokasyon gibi bir kontrol için + Widget ekle’yi seçin. Panel doluysa yeni kutuya altta yer açılır.";
            try { _saved = _store.Read(out _); }
            catch (Exception ex) { info = "Geçici mod   •   "+Ui.FriendlyError(ex); }
            profiles.Items.Clear();
            profiles.Items.Add("Standart");
            profiles.Items.AddRange(_saved.Keys.ToArray());
            profiles.SelectedIndex = _saved.ContainsKey(name) ? profiles.Items.IndexOf(name) : 0;
            profileName.Text = name == "" ? "Benim düzenim" : name;
            editor.Visible = widgetStudio.Visible = false;
            Change(current == null ? PanelLayout.Standard() : PanelLayout.Decode(current.Encode()));
            feedback.Text = "   "+info;
        }

        private LayoutChange CaptureLayout(bool changingProfile = false)
        {
            if (grid.Draft == null) return null;
            return new LayoutChange {
                Tiles = grid.Draft.Tiles.ToArray(),
                Bounds = grid.Draft.Tiles.Select(t => t.Cells).ToArray(),
                Selection = grid.Selected,
                Cell = grid.Cell,
                Name = changingProfile ? profileName.Text : null
            };
        }

        private void Remember(LayoutChange change)
        {
            if (change == null) return;
            if (_history.Count == 30) _history.RemoveAt(0);
            _history.Add(change);
            undo.Enabled = true;
        }

        private void undo_Click(object sender, EventArgs e)
        {
            if (_history.Count == 0 || editor.Visible || widgetStudio.Visible || grid.Capture) return;
            var previous = _history[_history.Count-1];
            _history.RemoveAt(_history.Count-1);
            undo.Enabled = _history.Count > 0;
            for (int i = 0; i < previous.Tiles.Length; i++)
                previous.Tiles[i].Cells = previous.Bounds[i];
            grid.Draft = new PanelLayout { Tiles = previous.Tiles.ToList() };
            grid.Selected = previous.Selection;
            grid.Cell = previous.Cell;
            if (previous.Name != null)
            {
                profileName.Text = previous.Name;
                profiles.SelectedIndex = Math.Max(0, profiles.Items.IndexOf(previous.Name));
            }
            UpdateLibrary();
            feedback.Text = "   Son panel değişikliği geri alındı." + (undo.Enabled ? " Bir önceki değişiklik için tekrar Ctrl+Z kullanın." : "");
        }

        private void Change(PanelLayout layout)
        {
            grid.Draft = layout;
            grid.Selected = null;
            grid.Cell = Point.Empty;
            UpdateLibrary();
        }

        private void UpdateLibrary()
        {
            int selected = Math.Max(0,library.SelectedIndex);
            library.Items.Clear();
            foreach (var entry in PanelLayout.Names)
                library.Items.Add((grid.Draft.Tiles.Any(t => t.Key == entry.Key) ? "✓   " : "+   ")+entry.Value);
            library.SelectedIndex = selected;
            Selection();
        }

        private void UpdateInsertButton()
        {
            string item = library.SelectedItem as string;
            insert.Text = item != null && item.StartsWith("✓") ? "Panelde bul" : "+  Seçileni ekle";
        }

        private void Selection()
        {
            verification.Dismiss();
            checkPanel.Enabled = grid.Draft.Tiles.Any(tile => tile.Custom || tile.Designed);
            var t = grid.Selected;
            selection.Text = "   "+(t == null ? "Düzenlemek için kutu seçin" : t.Caption+"   ·   "+t.W+" × "+t.H);
            modify.Enabled = duplicate.Enabled = t != null && (t.Custom || t.Designed);
            remove.Enabled = t != null;
            remove.Text = t != null && (t.Custom || t.Designed) ? "Sil" : "Gizle";
            note.Text = t == null ? "Boş alana çift tıklayarak widget ekleyin. Kutuları sürükleyin veya yer değiştirmek için üst üste bırakın." :
                (modify.Enabled ? "Düzenlemek için çift tıklayın. " : "Hazır kutuyu gizlerseniz soldan tekrar ekleyebilirsiniz. ") +
                "Taşımak için sürükleyin. Boyutunu sağ alt köşeden değiştirin.";
            grid.Invalidate();
        }

        private void DragLibrary(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && library.SelectedItem != null &&
                (Math.Abs(e.X-_press.X) > 6 || Math.Abs(e.Y-_press.Y) > 6))
                library.DoDragDrop(new DataObject(DataFormats.UnicodeText,library.SelectedItem),DragDropEffects.Copy);
        }

        private void Drop(string item)
        {
            if (string.IsNullOrEmpty(item) || item.Length < 5) return;
            var tile = grid.Draft.Tiles.FirstOrDefault(t => !t.Custom && !t.Designed && t.Caption == item.Substring(4));
            if (tile == null) { Insert(item); return; }
            var other = grid.Draft.Tiles.FirstOrDefault(t => t.Cells.Contains(grid.Cell));
            var destination = other == null ? new Rectangle(grid.Cell,tile.Cells.Size) : other.Cells;
            if (other != tile && grid.Draft.CanPlace(tile,destination,true,out var swap))
            {
                Remember(CaptureLayout());
                if (swap != null) swap.Cells = tile.Cells;
                tile.Cells = destination;
            }
            else if (other != tile)
                feedback.Text = "   Bu konuma sığmıyor. Daha geniş bir boş alan veya başka bir kutu seçin.";
            grid.Selected = tile;
            Selection();
        }

        private void Insert(string title)
        {
            if (title == null || title.Length < 5) return;
            title = title.Substring(4);
            var existing = grid.Draft.Tiles.FirstOrDefault(t => !t.Custom && !t.Designed && t.Caption == title);
            if (existing != null)
            {
                grid.Selected = existing;
                Selection();
                return;
            }
            var tile = PanelLayout.Standard().Tiles.FirstOrDefault(t => t.Caption == title);
            if (tile == null) return;
            var previous = CaptureLayout();
            if (!grid.Draft.Insert(tile,grid.Cell)) { feedback.Text = "   Yeterli boş alan yok."; return; }
            Remember(previous);
            grid.Selected = tile;
            UpdateLibrary();
            feedback.Text = "   " + tile.Caption + " eklendi. Kutuyu sürükleyerek yerini değiştirebilirsiniz.";
        }

        private void BeginEdit(PanelTile tile)
        {
            verification.Dismiss();
            _editing = tile;
            if (tile?.Designed == true) widgetStudio.OpenEasy(tile,_engine);
            else editor.Open(tile,_engine);
        }

        private void addWidget_Click(object sender, EventArgs e)
        {
            verification.Dismiss();
            _editing = null;
            widgetStudio.OpenEasy(null,_engine);
        }

        private void SaveTile(PanelTile tile)
        {
            if (tile.Shortcut != 0 && grid.Draft.Tiles.Any(t => t != _editing && t.Shortcut == tile.Shortcut))
                throw new InvalidOperationException("F"+tile.Shortcut+" başka bir butonda kullanılıyor.");
            var previous = CaptureLayout();
            if (_editing != null)
            {
                tile.Cells = _editing.Cells;
                grid.Draft.Tiles[grid.Draft.Tiles.IndexOf(_editing)] = tile;
            }
            else if (!grid.Draft.Insert(tile,grid.Cell))
                throw new InvalidOperationException("Yeterli boş alan yok. Bir kutuyu küçültün veya gizleyin.");
            Remember(previous);
            grid.Selected = tile;
            UpdateLibrary();
            feedback.Text = "   "+tile.Title+" taslakta. "+(tile.Y >= 16 ? "Alt satırlarda. " : "")+"Kumandada denemek için Geçici uygula, kalıcı olması için Kaydet ve uygula’yı seçin.";
        }

        internal void Back()
        {
            if (verification.Visible) verification.Dismiss();
            else if (editor.Visible) editor.Back();
            else if (widgetStudio.Visible) widgetStudio.Back();
            else Cancelled?.Invoke();
        }

        private void insert_Click(object sender, EventArgs e) { Insert(library.SelectedItem as string); }
        private void addButton_Click(object sender, EventArgs e) { BeginEdit(null); }
        private void modify_Click(object sender, EventArgs e) { BeginEdit(grid.Selected); }
        private async void checkPanel_Click(object sender, EventArgs e)
        {
            await verification.CheckPanelAsync(_engine, () => PanelLayout.Decode(grid.Draft.Encode())
                .Tiles.Where(t => t.Custom || t.Designed).ToArray());
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (editor.Visible || widgetStudio.Visible || verification.Visible || grid.Capture)
                return base.ProcessCmdKey(ref msg,keyData);
            if (keyData == (Keys.Control | Keys.Z) && !profileName.Focused && undo.Enabled)
            {
                undo.PerformClick();
                return true;
            }
            if (keyData == (Keys.Control | Keys.Shift | Keys.D))
            {
                if (duplicate.Enabled) duplicate.PerformClick();
                else feedback.Text = "   Kopyalamak için bir widget veya özel buton seçin.";
                return true;
            }
            return base.ProcessCmdKey(ref msg,keyData);
        }

        private void duplicate_Click(object sender, EventArgs e)
        {
            if (editor.Visible || widgetStudio.Visible || grid.Capture) return;
            try
            {
                var original = grid.Selected;
                var previous = CaptureLayout();
                var copy = grid.Draft.Duplicate(original);
                Remember(previous);
                grid.Selected = copy;
                grid.Cell = copy.Cells.Location;
                Selection();
                feedback.Text = "   " + copy.Title + " taslağa eklendi. " +
                    (original.Shortcut == 0 ? "" : "Kısayol aktarılmadı. ") +
                    "Viz hedefleri aynı. Değiştirmek için Düzenle’yi seçin.";
            }
            catch (Exception ex) { feedback.Text = "   " + Ui.FriendlyError(ex); }
        }

        private void remove_Click(object sender, EventArgs e)
        {
            var tile = grid.Selected;
            if (tile == null) return;
            Remember(CaptureLayout());
            grid.Draft.Tiles.Remove(tile);
            grid.Selected = null;
            grid.Cell = tile.Cells.Location;
            UpdateLibrary();
            feedback.Text = "   " + tile.Caption + (tile.Custom || tile.Designed ? " silindi." : " gizlendi.") + " Geri almak için Ctrl+Z kullanın.";
        }
        private void clear_Click(object sender, EventArgs e)
        {
            if (grid.Draft?.Tiles.Count > 0) Remember(CaptureLayout());
            Change(new PanelLayout());
            feedback.Text = "   Boş taslak. Yeni bir widget ekleyin veya soldan hazır kutu seçin." +
                (undo.Enabled ? " Önceki taslağa dönmek için Ctrl+Z kullanın." : "");
        }
        private void loadProfile_Click(object sender, EventArgs e)
        {
            try
            {
                var loaded = profiles.SelectedIndex == 0 ? PanelLayout.Standard() : PanelLayout.Decode(_saved[profiles.Text]);
                Remember(CaptureLayout(true));
                Change(loaded);
                profileName.Text = profiles.SelectedIndex == 0 ? "Benim düzenim" : profiles.Text;
                feedback.Text = "   "+profiles.Text+" taslağa yüklendi.";
            }
            catch (Exception ex) { feedback.Text = "   "+ex.Message; }
        }
        private void cancel_Click(object sender, EventArgs e) { Back(); }
        private void reset_Click(object sender, EventArgs e)
        {
            try
            {
                if (_saved.Count != 0) _store.Save(null,null);
                Applied?.Invoke(null,"");
            }
            catch (Exception ex) { feedback.Text = "   "+Ui.FriendlyError(ex); }
        }
        private void apply_Click(object sender, EventArgs e) { Apply(false); }
        private void saveProfile_Click(object sender, EventArgs e) { Apply(true); }
        private void Apply(bool persist)
        {
            try
            {
                var draft = PanelLayout.Decode(grid.Draft.Encode());
                if (draft.Tiles.Count == 0) throw new InvalidOperationException("Önce bir kutu ekleyin.");
                var name = profileName.Text.Trim();
                if (persist)
                {
                    if (name.Equals("Standart",StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Farklı bir düzen adı girin.");
                    _store.Save(name,draft);
                }
                Applied?.Invoke(draft,name);
            }
            catch (Exception ex) { feedback.Text = "   "+Ui.FriendlyError(ex); }
        }
    }
}
