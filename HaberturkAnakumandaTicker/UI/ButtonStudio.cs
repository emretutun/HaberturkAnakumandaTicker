using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    public partial class ButtonStudio : UserControl
    {
        private Broadcaster _engine;
        private bool _loading;
        private bool _dirty;
        private bool _out;
        private List<PanelStep> _inSteps, _outSteps;
        private PanelStep _deleted;
        private int _deletedIndex;
        private Button[] _picks;
        internal event Action<PanelTile> Done;

        public ButtonStudio()
        {
            InitializeComponent();
            _picks = new[] { pickHAZIR, pickTEXT, pickIMAGE, pickMATERIAL, pickACTIVE, pickPOSITION, pickSCALING, pickROTATION, pickSTART, pickSHM, pickBEKLE, pickPLUGIN };
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                foreach (var button in _picks) button.Image = PluginImages.ForOperation((string)button.Tag);
                Disposed += (s,e) => { foreach (var button in _picks) button.Image?.Dispose(); };
            }
            mode.Items.AddRange(new object[] { "SET", "GET" });
            mode.SelectedIndex = 0;
            mode.SelectedIndexChanged += (s,e) => { Hint(); Changed(); };
            plugin.TextChanged += (s,e) => Changed();
            property.TextChanged += (s,e) => Changed();
            op.Items.AddRange(PanelActions.Operations);
            layer.Items.AddRange(PanelActions.Layers);
            tone.Items.AddRange(new object[] {"Mavi","Yeşil","Kırmızı","Mor","Turuncu"});
            shortcut.Items.Add("Yok");
            for (int i=2; i<=11; i++) shortcut.Items.Add("F"+i);
            caption.TextChanged += Appearance;
            tone.SelectedIndexChanged += Appearance;
            shortcut.SelectedIndexChanged += Appearance;
            op.SelectedIndexChanged += (s,e) => { Configure(); Changed(); };
            layer.SelectedIndexChanged += (s,e) => {
                if (_loading) return;
                CloseTree();
                scene.Text = layer.SelectedIndex == 0 ? SceneConfig.SceneName : "";
                target.Items.Clear();
                plugin.Items.Clear();
                Changed();
            };
            scene.TextChanged += (s,e) => Changed();
            target.TextChanged += (s,e) => Changed();
            value.TextChanged += (s,e) => Changed();
            target.SelectedIndexChanged += (s,e) => Hint();
            steps.SelectedIndexChanged += (s,e) => ReadStep();
            verification.VisibleChanged += (s,e) => {
                bool show = !verification.Visible;
                give.Visible = take.Visible = listTitle.Visible = help.Visible = show;
                cmdLabel.Visible = command.Visible = show;
                RefreshEditor();
            };
        }

        private void Changed()
        {
            if (_loading) return;
            _dirty = true;
            PreviewCommand();
            RefreshEditor();
        }

        internal void Open(PanelTile tile, Broadcaster engine, bool inWidget = false)
        {
            verification.Dismiss();
            CloseTree();
            AutoScrollPosition = Point.Empty;
            _engine = engine;
            _loading = true;
            _deleted = null;
            steps.Items.Clear();
            caption.Text = tile?.Title ?? "";
            shortcut.Enabled = !inWidget;
            shortcut.SelectedIndex = tile == null || tile.Shortcut == 0 ? 0 : tile.Shortcut - 1;
            tone.SelectedIndex = tile?.Tone ?? 0;
            layer.SelectedIndex = 0;
            op.SelectedItem = "START";
            _inSteps = tile?.Steps.ToList() ?? new List<PanelStep>();
            _outSteps = tile?.OutSteps.ToList() ?? new List<PanelStep>();
            _out = false;
            foreach (var step in _inSteps) steps.Items.Add(step);
            _loading = false;
            scene.Text = SceneConfig.SceneName;
            Configure();
            if (steps.Items.Count > 0) steps.SelectedIndex = 0;
            ReadStep();
            _dirty = false;
            save.Text = inWidget ? "Butona uygula" : tile == null ? "Düzene ekle" : "Tamamla";
            feedback.Text = CanMakePair ?
                "   Director seçip VER ve AL oluştur’a basın. Başka bir işlem için üstten simge seçin." :
                "   Düzenlemek için listeden bir adım seçin. Bu ekranda yayına komut gönderilmez.";
            Visible = true;
            BringToFront();
            caption.Focus();
        }

        internal void Back()
        {
            if (verification.Visible) verification.Dismiss();
            else if (tree.Visible) CloseTree();
            else Visible = false;
        }

        private void Appearance(object sender, EventArgs e)
        {
            verification.Dismiss();
            preview.Text = (string.IsNullOrWhiteSpace(caption.Text) ? "Buton önizlemesi" : caption.Text)
                + (shortcut.SelectedIndex > 0 ? "     "+shortcut.Text : "");
            if (tone.SelectedIndex >= 0) preview.BackColor = WidgetGrid.Colors[tone.SelectedIndex];
        }

        private void Configure()
        {
            if (_loading) return;
            CloseTree();
            string cmd = op.Text;
            bool layered = PanelActions.UsesLayer(cmd);
            layer.Enabled = scan.Enabled = layered;
            scene.Enabled = layered;
            bool container = PanelActions.Container(cmd);
            string selected = layered && !container ? "START" : cmd;
            foreach (var button in _picks)
                button.BackColor = (string)button.Tag == selected ? Color.FromArgb(157,221,208) : Color.White;
            mode.Enabled = container && cmd != "IMAGE";
            mode.SelectedIndex = 0;
            mode.Visible = container;
            plugin.Visible = property.Visible = query.Visible = pluginLabel.Visible = cmd == "PLUGIN";
            plugin.Items.Clear();
            plugin.Text = property.Text = "";
            string previous = targetLabel.Text == "Container / Viz Path" && container ? target.Text : "";
            target.Items.Clear();
            target.DropDownStyle = cmd == "HAZIR" ? ComboBoxStyle.DropDownList : ComboBoxStyle.DropDown;
            target.Text = previous;
            value.Text = "";
            target.Enabled = cmd != "BEKLE";
            targetLabel.Text = cmd == "HAZIR" ? "Hazır işlev" : cmd == "BEKLE" ? "Bekleme" :
                cmd == "SHM" ? "Shared Memory anahtarı" : container ? "Container / Viz Path" : "Director   •   Seçin veya adını yazın";
            if (cmd == "HAZIR")
            {
                target.Items.AddRange(PanelActions.Presets);
                target.SelectedIndex = 0;
            }
            else if (layered && !container && layer.SelectedIndex == 0)
            {
                target.Items.AddRange(SceneConfig.Graphics.SelectMany(g => g.InDirectors.Concat(g.OutDirectors ?? new string[0]))
                    .Concat(new[]{ SceneConfig.DirectorLogo,SceneConfig.DirectorReklamLogo }).Distinct().OrderBy(n=>n).ToArray());
            }
            Hint();
        }

        private void Hint()
        {
            var cmd = op.Text;
            var g = PanelActions.Graphic(target.Text);
            bool input = cmd == "HAZIR" && g?.TextPath != null && target.Text.EndsWith(" VER");
            value.Enabled = input || (PanelActions.Container(cmd) && mode.SelectedIndex != 1) || cmd == "SHOW" || cmd == "BEKLE" || cmd == "SHM";
            value.Visible = value.Enabled;
            valueLabel.Visible = value.Enabled || mode.SelectedIndex == 1;
            valueLabel.Text = cmd == "BEKLE" ? "Bekleme süresi (ms)" : cmd == "SHOW" ? "Saniye" :
                mode.SelectedIndex == 1 ? "GET sonucu çalıştırınca alt çubukta görünür" :
                cmd == "IMAGE" ? "Görsel yolu   •   IMAGE*/HT/Logo" :
                cmd == "MATERIAL" ? "R G B [A]   •   0 ile 1 arası" :
                cmd == "POSITION" || cmd == "ROTATION" || cmd == "SCALING" ? "X Y Z   •   boşlukla ayırın" :
                cmd == "ACTIVE" ? "1 açık  /  0 kapalı" : input || cmd == "TEXT" ? "Metin" : "Değer";
            hint.Text = cmd == "HAZIR" ? (input ? "Örnek metin   "+(g.DefaultText ?? "İSTANBUL") : "Mevcut kumanda işlevini kullanır.") :
                cmd == "BEKLE" ? "1000 ms = 1 saniye. F12 kalan adımları iptal eder." :
                cmd == "SHM" ? "Örnek   /ht_ticker_demo/baslik" :
                cmd == "PLUGIN" ? "Örnek   ControlImage  /  input. Parametre adını Viz’den kontrol edin." :
                PanelActions.Container(cmd) ? "Örnek   $Root$Baslik  veya  "+layer.Text+"*TREE*$Root$Baslik" :
                "F12, bu oturumda VER yapılan butonların kayıtlı AL adımlarını çalıştırır.";
        }

        private void scan_Click(object sender, EventArgs e)
        {
            verification.Dismiss();
            try
            {
                if (_engine == null || !_engine.Viz.IsConnected) throw new InvalidOperationException("Viz bağlı değil. Yolu elle girebilirsiniz.");
                bool tree = PanelActions.Container(op.Text);
                string name;
                string[] names;
                if (tree)
                {
                    name = _engine.LayerSceneName(layer.Text);
                    if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Katmanda sahne yok.");
                    names = PanelActions.TreePaths(_engine.Viz.Send(layer.Text+"*TREE GET"));
                }
                else names = PanelActions.Directors(_engine, layer.Text, out name);
                if (scene.Text.Contains("/")) PanelActions.VerifyScene(_engine,Current());
                else scene.Text = name;
                string old = target.Text;
                target.Items.Clear();
                target.Items.AddRange(names);
                target.Text = old;
                feedback.Text = "   "+name+"   •   "+names.Length+(tree ? " yol. Kapalı dallar eksik olabilir." : " director.");
                if (tree && names.Length > 0) ShowTree(names);
                else if (names.Length > 0) target.DroppedDown = true;
            }
            catch (Exception ex) { feedback.Text = "   "+ex.Message; }
        }

        private void ShowTree(string[] paths)
        {
            PanelTree.Populate(tree,paths);
            tree.Visible = closeTree.Visible = true;
            RefreshEditor();
            tree.Focus();
        }

        private void CloseTree()
        {
            tree.Visible = closeTree.Visible = false;
            RefreshEditor();
        }

        // Only offer a pair when there is nothing to replace in either direction.
        private bool CanMakePair => !_out && steps.Items.Count == 0 && _outSteps?.Count == 0 &&
            op.Text == "START" && layer.Text == "MAIN_SCENE";

        private bool CanAddReverse => _out && !_dirty && steps.Items.Count == 0 && _inSteps?.Count == 1 &&
            _inSteps[0].Operation == "START" && _inSteps[0].Layer == "MAIN_SCENE";

        private void RefreshEditor()
        {
            if (_loading || _inSteps == null) return;
            DirectionStyle();
            bool show = !verification.Visible && !tree.Visible;
            int index = steps.SelectedIndex;
            bool selected = index >= 0;
            string side = _out ? "AL" : "VER";
            bool hasSteps = steps.Items.Count != 0;
            steps.Visible = up.Visible = down.Visible = delete.Visible = show && hasSteps;
            steps.Enabled = !_dirty;
            bool quick = CanMakePair || CanAddReverse;
            pairPanel.Visible = show && quick;
            emptyList.Visible = show && !hasSteps && !quick;
            emptyList.Text = _out ? "AL henüz boş. Soldan bir çıkış adımı ekleyin veya tek buton için boş bırakın."
                                  : "VER henüz boş. Soldan bir işlem seçin ve VER adımı ekleyin.";
            if (quick)
            {
                string name = _out ? _inSteps[0].Target : target.Text.Trim();
                pairTitle.Text = _out ? "Aynı director ile çıkış" : "Tek director ile VER ve AL";
                pairHelp.Text = _out ? "VER animasyonunu ters oynatın veya farklı bir çıkış için soldan adım ekleyin." :
                    "Soldan bir director seçin veya adını yazın. İki adım birlikte hazırlanır.";
                makePair.Text = _out ? "Ters oynatma ile AL ekle" : "VER ve AL oluştur";
                pairIn.Text = "   VER     " + (name == "" ? "Animasyonu başlatır" : name + "    •    START");
                pairOut.Text = "   AL        " + (name == "" ? "Aynı animasyonu ters oynatır" : name + "    •    CONTINUE REVERSE");
            }
            stepTitle.Text = "   " + side + (selected ? "   /   "+(index+1)+". adım" : " için yeni adım");
            append.Text = hasSteps ? "+  "+side+" sonuna ekle" : "+  "+side+" adımı ekle";
            update.Text = selected ? (index+1)+". adımı güncelle" : "Seçili adımı güncelle";
            update.Visible = selected;
            update.Enabled = selected && _dirty && !tree.Visible;
            update.BackColor = update.Enabled ? Color.FromArgb(31,89,166) : Color.FromArgb(220,231,244);
            revert.Visible = _dirty || _deleted != null;
            revert.Text = _dirty ? "Değişikliği at" : "Silineni geri al";
            delete.Enabled = selected && !_dirty;
            up.Enabled = index > 0 && !_dirty;
            down.Enabled = selected && index < steps.Items.Count-1 && !_dirty;
            up.BackColor = up.Enabled ? Color.FromArgb(69,91,119) : Color.FromArgb(220,231,244);
            down.BackColor = down.Enabled ? Color.FromArgb(69,91,119) : Color.FromArgb(220,231,244);
            delete.BackColor = delete.Enabled ? Color.FromArgb(168,53,68) : Color.FromArgb(246,221,225);
            help.Text = _dirty && selected ? "Güncelle ile değiştirin. Ekle ile yeni bir adım oluşturun." :
                CanMakePair ? "Tek buton için soldan VER adımı ekleyin." :
                hasSteps ? "Düzenlemek için listeden bir adım seçin." : "";
        }

        private void SelectNode(TreeNode node)
        {
            if (node == null) return;
            target.Text = (string)node.Tag;
            CloseTree();
            target.Focus();
        }

        private void closeTree_Click(object sender, EventArgs e) { CloseTree(); }
        private void tree_DoubleClick(object sender, TreeNodeMouseClickEventArgs e) { SelectNode(e.Node); }
        private void tree_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            SelectNode(tree.SelectedNode);
        }

        private void ReadStep()
        {
            if (_loading) return;
            _dirty = false;
            CloseTree();
            var item = steps.SelectedItem as PanelStep;
            if (item == null) { PreviewCommand(); return; }
            _loading = true;
            op.SelectedItem = item.Operation;
            layer.SelectedItem = item.Layer;
            _loading = false;
            Configure();
            scene.Text = item.Scene;
            if (item.Operation == "HAZIR") target.SelectedItem = item.Target;
            else target.Text = item.Target;
            mode.SelectedIndex = item.Read ? 1 : 0;
            plugin.Text = item.Plugin;
            property.Text = item.Property;
            value.Text = item.Value;
            Hint();
            _dirty = false;
            PreviewCommand();
            RefreshEditor();
        }

        private void SetStep(bool replace)
        {
            verification.Dismiss();
            try
            {
                var item = Current();
                PanelActions.ValidateStep(item);
                if (!replace && steps.Items.Count == 32)
                    throw new InvalidOperationException("Bu sırada en fazla 32 adım olabilir.");
                _deleted = null;
                if (replace) steps.Items[steps.SelectedIndex] = item;
                else steps.SelectedIndex = steps.Items.Add(item);
                _dirty = false;
                RefreshEditor();
                feedback.Text = "   "+(_out ? "AL" : "VER")+"   •   "+(steps.SelectedIndex+1)+". adım "+
                    (replace ? "güncellendi." : "eklendi.")+"     "+item;
            }
            catch (Exception ex) { feedback.Text = "   "+ex.Message; }
        }

        private PanelStep Current()
        {
            var item = new PanelStep { Operation=op.Text, Layer=layer.Enabled ? layer.Text : "MAIN_SCENE",
                Scene=scene.Enabled ? scene.Text.Trim() : SceneConfig.SceneName,
                Target=target.Enabled ? target.Text.Trim() : "", Value=value.Enabled ? value.Text : "",
                Read=mode.Enabled && mode.SelectedIndex == 1,
                Plugin=op.Text=="PLUGIN" ? plugin.Text.Trim() : "", Property=op.Text=="PLUGIN" ? property.Text.Trim() : "" };
            if (op.Text == "SHOW") item.Value = item.Value.Replace(',','.');
            return item;
        }

        private void PreviewCommand()
        {
            verification.Dismiss();
            cmdLabel.Text = _dirty ? "KOMUT ÖNİZLEMESİ   /   Henüz eklenmedi" : "KOMUT ÖNİZLEMESİ   /   Seçili adım";
            if (CanAddReverse)
            {
                cmdLabel.Text = "KOMUT ÖNİZLEMESİ   /   Önerilen AL";
                command.Text = PanelActions.Command(ReverseStep(_inSteps[0]));
                return;
            }
            if (CanMakePair && string.IsNullOrWhiteSpace(target.Text))
            {
                command.Text = "Director seçtiğinizde komut burada görünür.";
                return;
            }
            try { command.Text = PanelActions.Command(Current()); }
            catch (InvalidOperationException ex) { command.Text = ex.Message; }
        }

        private void query_Click(object sender, EventArgs e)
        {
            verification.Dismiss();
            try
            {
                if (_engine == null || !_engine.Viz.IsConnected) throw new InvalidOperationException("Viz bağlı değil. Plugin adını elle girebilirsiniz.");
                string path = PanelActions.ContainerName(target.Text,layer.Text);
                PanelActions.VerifyScene(_engine,Current());
                string reply = _engine.Viz.Send(layer.Text+"*TREE*$"+path+"*FUNCTION GET");
                var names = PanelActions.Functions(reply);
                plugin.Items.Clear();
                plugin.Items.AddRange(names);
                feedback.Text = "   "+names.Length+" işlev eklentisi bulundu. Parametre adını elle girin.";
                if (names.Length > 0) plugin.DroppedDown = true;
            }
            catch (Exception ex) { feedback.Text = "   "+ex.Message; }
        }

        private void choose_Click(object sender, EventArgs e)
        {
            op.SelectedItem = ((Button)sender).Tag;
        }

        private void StoreDirection()
        {
            var list = steps.Items.Cast<PanelStep>().ToList();
            if (_out) _outSteps = list; else _inSteps = list;
        }

        private void DirectionStyle()
        {
            give.BackColor = _out ? Color.White : Color.SeaGreen;
            take.BackColor = _out ? Color.Firebrick : Color.White;
            give.ForeColor = _out ? ForeColor : Color.White;
            take.ForeColor = _out ? Color.White : ForeColor;
            give.Text = "VER   ("+(_out ? _inSteps.Count : steps.Items.Count)+")";
            take.Text = "AL   ("+(_out ? steps.Items.Count : _outSteps.Count)+")";
            listTitle.Text = _out ? "   AL   /   ÇIKIŞ ADIMLARI" : "   VER   /   GİRİŞ ADIMLARI";
        }

        private void direction_Click(object sender, EventArgs e)
        {
            CloseTree();
            if (_out == (sender == take)) return;
            if (_dirty) { feedback.Text = "   Adımı ekleyin, güncelleyin veya Değişikliği at’ı seçin."; return; }
            _deleted = null;
            StoreDirection();
            _out = sender == take;
            _loading = true;
            steps.Items.Clear();
            foreach (var step in (_out ? _outSteps : _inSteps)) steps.Items.Add(step);
            _loading = false;
            if (steps.Items.Count > 0) steps.SelectedIndex = 0;
            else
            {
                Configure();
                if (_out && op.Text=="HAZIR" && _inSteps.Count > 0)
                {
                    var preset = _inSteps.Last();
                    if (preset.Operation=="HAZIR" && preset.Target.EndsWith(" VER"))
                        target.SelectedItem = preset.Target.Substring(0,preset.Target.Length-4)+" AL";
                }
                ReadStep();
            }
            DirectionStyle();
            feedback.Text = _out ? "   Çıkış adımlarını ekleyin. Boş bırakırsanız tek buton görünür." : "   VER sırasını düzenliyorsunuz.";
        }

        private void Shift(int delta)
        {
            int i = steps.SelectedIndex;
            var step = steps.SelectedItem;
            _loading = true;
            steps.Items.RemoveAt(i);
            steps.Items.Insert(i+delta,step);
            _loading = false;
            steps.SelectedIndex = i+delta;
            ReadStep();
        }

        private PanelTile Build()
        {
            if (_dirty) throw new InvalidOperationException(CanMakePair ?
                "Önce VER ve AL oluştur’a basın. Tek buton için VER adımı ekle’yi seçin." :
                "Adım kaydedilmedi. Listeye ekleyin, seçili adımı güncelleyin veya değişikliği atın.");
            StoreDirection();
            var tile = new PanelTile { Key="button", Title=caption.Text.Trim(), Tone=tone.SelectedIndex,
                Shortcut=shortcut.SelectedIndex == 0 ? 0 : shortcut.SelectedIndex+1,
                Steps=_inSteps, OutSteps=_outSteps, W=5, H=2 };
            PanelActions.Validate(tile);
            return tile;
        }

        private void append_Click(object sender, EventArgs e) { SetStep(false); }
        private void update_Click(object sender, EventArgs e) { SetStep(true); }
        private void up_Click(object sender, EventArgs e) { Shift(-1); }
        private void down_Click(object sender, EventArgs e) { Shift(1); }
        private void delete_Click(object sender, EventArgs e)
        {
            int i = steps.SelectedIndex;
            _deleted = (PanelStep)steps.SelectedItem;
            _deletedIndex = i;
            steps.Items.RemoveAt(i);
            steps.SelectedIndex = Math.Min(i,steps.Items.Count-1);
            DirectionStyle();
            ReadStep();
            feedback.Text = "   Adım silindi. Geri getirmek için Silineni geri al’a basın.";
        }
        private void revert_Click(object sender, EventArgs e)
        {
            verification.Dismiss();
            if (_dirty)
            {
                if (steps.SelectedIndex < 0) Configure();
                ReadStep();
                feedback.Text = "   Listeye kaydedilmemiş değişiklikler atıldı.";
                return;
            }
            if (_deleted == null) return;
            steps.Items.Insert(_deletedIndex,_deleted);
            _deleted = null;
            steps.SelectedIndex = _deletedIndex;
            ReadStep();
            feedback.Text = "   Silinen adım geri getirildi.";
        }

        private static PanelStep ReverseStep(PanelStep start)
        {
            var reverse = start.Copy();
            reverse.Operation = "CONTINUE REVERSE";
            return reverse;
        }

        private void makePair_Click(object sender, EventArgs e)
        {
            if (!CanMakePair && !CanAddReverse) return;
            var start = _out ? _inSteps[0] : Current();
            try
            {
                PanelActions.ValidateStep(start);
                var reverse = ReverseStep(start);
                PanelActions.ValidateStep(reverse);
                if (string.IsNullOrWhiteSpace(caption.Text))
                    caption.Text = start.Target.Length <= caption.MaxLength ? start.Target : "VER";
                _deleted = null;
                if (!_out) _outSteps.Add(reverse);
                steps.SelectedIndex = steps.Items.Add(_out ? reverse : start);
                trial_Click(sender,e);
                feedback.Text = "   VER ve AL hazır. "+save.Text+" ile tamamlayın. Viz’e komut gönderilmedi.";
                save.Focus();
            }
            catch (InvalidOperationException ex)
            {
                feedback.Text = "   " + ex.Message;
                target.Focus();
            }
        }
        private void cancel_Click(object sender, EventArgs e) { Visible = false; }
        private async void verifyScene_Click(object sender, EventArgs e)
        {
            CloseTree();
            await verification.CheckAsync(_engine, Build);
        }
        private void trial_Click(object sender, EventArgs e)
        {
            verification.Dismiss();
            try
            {
                var tile = Build();
                cmdLabel.Text = "KOMUT ÖNİZLEMESİ   /   Tüm adımlar";
                command.Text = string.Join(Environment.NewLine, tile.Steps.Select(s=>"VER   "+PanelActions.Command(s))
                    .Concat(tile.OutSteps.Select(s=>"AL    "+PanelActions.Command(s))));
                feedback.Text = "   Biçim geçerli   •   VER "+tile.Steps.Count+"   /   AL "+tile.OutSteps.Count+"   •   Viz hedefleri için Sahneyi doğrula’ya basın.";
            }
            catch (Exception ex) { feedback.Text = "   "+ex.Message; }
        }
        private void save_Click(object sender, EventArgs e)
        {
            try { Done?.Invoke(Build()); Visible = false; }
            catch (Exception ex) { feedback.Text = "   "+ex.Message; }
        }
    }
}
