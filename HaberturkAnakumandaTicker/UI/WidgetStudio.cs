using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.UI
{
    public partial class WidgetStudio : UserControl
    {
        private readonly Dictionary<string,Bitmap> _icons = new Dictionary<string,Bitmap>();
        private readonly Button[] _palette;
        private Broadcaster _engine;
        private WidgetDefinition _draft;
        private WidgetPart Selected => canvas.Selected;
        private bool _loading;
        private Point _press;
        private DesignedWidget _preview;
        private string _iconKey;
        internal event Action<PanelTile> Done;

        public WidgetStudio()
        {
            InitializeComponent();
            _palette = new[] { pickTEXT, pickBUTTON, pickTOGGLE, pickCHOICE, pickNUMBER, pickSLIDER, pickCOLOR, pickIMAGE, pickLABEL };
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            foreach (var tool in _palette)
            {
                tool.Image = PluginImages.ForOperation((string)tool.Tag);
                tool.MouseDown += (s,e) => _press = e.Location;
                tool.MouseMove += DragTool;
            }
            foreach (string op in PanelActions.Operations.Where(o=>PanelActions.Container(o) || o=="SHM"))
                _icons.Add(op,PluginImages.ForOperation(op));
            Disposed += (s,e) => {
                foreach (var tool in _palette) tool.Image?.Dispose();
                foreach (var bitmap in _icons.Values) bitmap.Dispose();
                icon.Image?.Dispose();
            };
            operation.DrawItem += DrawOperation;
            layer.Items.AddRange(PanelActions.Layers);
            canvas.SelectionChanged += ReadSelection;
            canvas.Feedback += Status;
            canvas.Dropped += Insert;
            canvas.EditRequested += () => {
                if (Selected?.Kind == "BUTTON") EditActions();
                else if (Selected != null) target.Focus();
            };
            actions.Done += ApplyActions;
            quickDirector.Items.AddRange(SceneConfig.Graphics
                .Where(g=>g.InDirectors.Length==1 && g.OutDirectors==null)
                .Select(g=>g.InDirectors[0]).OrderBy(n=>n).ToArray());
            quickDirector.KeyDown += (s,e) => {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress=true;
                linkDirector.PerformClick();
            };
            quickDirector.TextChanged += (s,e) => {
                if (_loading || Selected?.Kind!="BUTTON") return;
                verification.Dismiss();
                bool pending=PendingDirector();
                SetLinkButton(pending);
                if (pending) Status("Yeni director için Bağla’ya basın. VER ve AL birlikte hazırlanır.");
            };
            previewCard.Executing += (id,takeOut)=>previewCard.SetStatus(id,takeOut ? WidgetStatus.PreviewOut : WidgetStatus.PreviewIn);
            gallery.VisibleChanged += (s,e)=>UpdateCanvas();
            browser.VisibleChanged += (s,e)=>UpdateCanvas();
            verification.VisibleChanged += (s,e) => {
                canvasTitle.Visible = commandTitle.Visible = output.Visible = !verification.Visible;
                UpdateCanvas();
            };
            gallery.Chosen += (op,name) => {
                // Özellik, plugin ve parametre tek seçimdir.
                bool changed = operation.Text != op || name != null && plugin.Text != name;
                _loading = true;
                try
                {
                    operation.SelectedItem = op;
                    if (name != null)
                    {
                        if (plugin.Text!=name) parameter.Clear();
                        plugin.Text=name;
                    }
                }
                finally { _loading=false; }
                if (changed) { Changed(); Fields(); }
                if (name != null)
                {
                    parameter.Focus();
                    Status("Plugin seçildi. Viz Artist’teki parametre adını ve container yolunu girin.");
                }
                else { target.Focus(); Status("Özellik seçildi. Container yolunu elle girebilirsiniz."); }
            };
            tree.NodeMouseDoubleClick += (s,e) => PickNode(e.Node);
            tree.KeyDown += (s,e) => {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                PickNode(tree.SelectedNode);
            };
            layer.SelectedIndexChanged += (s,e) => {
                if (_loading) return;
                gallery.Visible = browser.Visible = false;
                _loading = true;
                try { scene.Text = layer.SelectedIndex == 0 ? SceneConfig.SceneName : ""; }
                finally { _loading = false; }
                Changed();
            };
            operation.SelectedIndexChanged += (s,e) => {
                if (_loading) return;
                gallery.Visible = browser.Visible = false;
                Changed();
                Fields();
            };
            foreach (Control field in new Control[]{partName,initial,options,target,scene,plugin,parameter})
                field.TextChanged += (s,e) => Changed(field);
            lower.ValueChanged += (s,e)=>Changed(lower);
            upper.ValueChanged += (s,e)=>Changed(upper);
            applyInputs.CheckedChanged += (s,e)=>Changed();
            title.TextChanged += (s,e)=>verification.Dismiss();
            InitializeHistory();
            InitializeEasySetup();
        }

        internal void Open(PanelTile tile, Broadcaster engine)
        {
            _returnToSetup = false;
            ShowSetup(false);
            verification.Dismiss();
            StopPreview();
            actions.Visible = gallery.Visible = browser.Visible = false;
            canvas.Visible = true;
            _engine = engine;
            AutoScrollPosition = Point.Empty;
            var json = new JavaScriptSerializer();
            _draft = tile == null ? new WidgetDefinition { LayoutVersion=1 } :
                json.Deserialize<WidgetDefinition>(json.Serialize(tile.Widget));
            _draftTitle = null;
            title.Text = tile?.Title ?? "Yeni widget";
            ResetHistory();
            save.Text = tile == null ? "Düzene ekle" : "Tamamla";
            canvas.Bind(_draft);
            canvas.Selected = _draft.Parts.FirstOrDefault();
            ReadSelection();
            Status(tile==null ? "Hazır bir lokasyon için + Lokasyon’a basın. Kendi tasarımınız için soldan bileşen seçin." :
                "Bileşeni seçip sağdan düzenleyin. Önizle ile çevrimdışı deneyebilirsiniz.");
            Visible = true;
            BringToFront();
            title.Focus();
            title.SelectAll();
        }

        internal void Back()
        {
            if (easySetup.Visible) easySetup.Back();
            else if (actions.Visible) actions.Back();
            else if (verification.Visible) verification.Dismiss();
            else if (browser.Visible || gallery.Visible) gallery.Visible = browser.Visible = false;
            else if (_preview != null) StopPreview();
            else LeaveAdvanced();
        }

        private void UpdateCanvas()
        {
            if (Visible) canvas.Visible = _preview == null && !browser.Visible && !gallery.Visible && !verification.Visible;
        }

        private void Status(string text) { feedback.Text = "   "+text; }

        private void DrawOperation(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0 || e.Index >= operation.Items.Count) return;
            var name = (string)operation.Items[e.Index];
            var bounds = e.Bounds;
            if (_icons.TryGetValue(name,out Bitmap image))
                e.Graphics.DrawImage(image,bounds.Left+2,bounds.Top+1,24,24);
            bounds.X += 33;
            bounds.Width -= 33;
            TextRenderer.DrawText(e.Graphics,name,e.Font,bounds,e.ForeColor,TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            e.DrawFocusRectangle();
        }

        private void DragTool(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || Math.Abs(e.X-_press.X)+Math.Abs(e.Y-_press.Y)<7) return;
            var button = (Button)sender;
            button.DoDragDrop(new DataObject(DataFormats.UnicodeText,button.Tag),DragDropEffects.Copy);
        }

        private void pick_Click(object sender, EventArgs e) { Insert((string)((Button)sender).Tag); }

        private WidgetPart NewPart(string kind)
        {
            var tool = _palette.First(b => (string)b.Tag == kind);
            int n = 1;
            while (_draft.Parts.Any(part => part.Id == "p"+n)) n++;
            var p = new WidgetPart {
                Id="p"+n, Kind=kind, Title=tool.Text.Trim(), W=kind=="TEXT" || kind=="IMAGE" ? 12 : 6, H=3
            };
            if (kind == "BUTTON") { p.Title="Gönder"; return p; }
            string operationName = kind=="COLOR" ? "MATERIAL" : kind=="TOGGLE" ? "ACTIVE" :
                kind=="IMAGE" ? "IMAGE" : "TEXT";
            p.Binding = new PanelStep { Operation=operationName, Read=kind=="LABEL" };
            if (kind == "CHOICE") p.Options="İSTANBUL\r\nANKARA";
            if (kind != "CHOICE") p.Value = WidgetDefinition.InitialValue(p);
            return p;
        }

        private void Insert(string kind)
        {
            if (_preview != null || !_palette.Any(b => (string)b.Tag==kind)) return;
            gallery.Visible = browser.Visible = false;
            var part = NewPart(kind);
            int start = Math.Min(12-part.H,canvas.Cell.Y)*12 + Math.Min(12-part.W,canvas.Cell.X);
            for (int i=0; i<144; i++)
            {
                part.X = (start+i)%12;
                part.Y = (start+i)%144/12;
                if (!WidgetDefinition.Fits(_draft.Parts,part)) continue;
                RememberDraft();
                _draft.Parts.Add(part);
                canvas.Selected = part;
                Status(kind=="BUTTON" ? "Girişleri göndermek için buton hazır. İsterseniz director adımları ekleyin." :
                    "Sağda alan adını ve Viz yolunu girin. Sağ alt köşeden boyutu değiştirebilirsiniz.");
                return;
            }
            Status("Bu bileşen için yeterli boş yer yok. Önce diğer bileşenleri küçültün.");
        }

        private void example_Click(object sender, EventArgs e)
        {
            if (_draft.Parts.Count > 0) { Status("Bu başlangıç düzeni yalnızca boş widget’a eklenir."); return; }
            RememberDraft();
            var text = NewPart("TEXT");
            bool preset = sender == locationPreset;
            text.Title = preset ? "Lokasyon" : "Metin";
            text.Value = "İSTANBUL";
            text.H = 3;
            _draft.Parts.Add(text);
            var send = NewPart("BUTTON");
            send.Title = "VER";
            send.Y=3;
            send.H=3;
            send.W=12;
            _draft.Parts.Add(send);
            if (preset)
            {
                var location=SceneConfig.Graphics.Single(g=>g.Key=="lokasyon");
                text.Binding.Target="$"+location.TextPath;
                send.Action=DirectorPair(send,location.InDirectors.Single());
            }
            if (title.Text=="Yeni widget" || string.IsNullOrWhiteSpace(title.Text))
                title.Text = _draftTitle = preset ? "Lokasyon" : "Metin";
            canvas.Selected = text;
            if (preset)
            {
                initial.Focus();
                initial.SelectAll();
                Status("Lokasyon hazır. Önizle ile VER ve AL’ı deneyin veya Düzene ekle’ye basın.");
            }
            else
            {
                target.Focus();
                Status("Metnin Viz yolunu yazın. Animasyon için yeşil butonu seçip director bağlayın.");
            }
        }

        private void delete_Click(object sender, EventArgs e)
        {
            RememberDraft();
            _draft.Parts.Remove(Selected);
            canvas.Selected = null;
            Status("Bileşen silindi. Ctrl+Z ile geri alabilirsiniz.");
        }

        private void ReadSelection()
        {
            _editingField = null;
            verification.Dismiss();
            gallery.Visible = browser.Visible = false;
            WidgetPart p = Selected;
            locationPreset.Enabled = example.Enabled = _draft.Parts.Count == 0;
            locationPreset.BackColor = locationPreset.Enabled ? Color.FromArgb(12,112,86) : Color.FromArgb(225,235,245);
            delete.Enabled = inspector.Visible = p != null;
            noSelection.Visible = p == null;
            output.Clear();
            if (p == null) { inspectorTitle.Text="   ÖZELLİKLER"; return; }
            _loading = true;
            try
            {
                inspectorTitle.Text = "   "+_palette.First(b=>(string)b.Tag==p.Kind).Text.Trim().ToUpperInvariant();
                partName.Text = p.Title;
                buttonOptions.Visible = p.Kind=="BUTTON";
                bindingOptions.Visible = p.Kind!="BUTTON";
                if (p.Kind=="BUTTON")
                {
                    applyInputs.Checked = p.ApplyInputs;
                    clearActions.Enabled = p.Action != null;
                    var signal=WidgetMonitor.Source(p);
                    bool simple=SimpleDirector(p);
                    quickDirector.Enabled = p.Action==null || simple;
                    quickDirector.Text = simple ? signal.Target : "";
                    SetLinkButton(false);
                    buttonInfo.Text=simple ? "VER animasyonu başlatır. AL aynı director’ı ters oynatır." :
                        quickDirector.Enabled ? "Bir director adı seçin veya yazın. Bağla ile giriş ve ters çıkış otomatik eklenir." :
                        "Bu buton özel adımlar içeriyor. Düzenlemek için Gelişmiş’i açın.";
                    actionCount.Text = p.Action==null ? "Director yok. İşaretli ise yalnızca alanlar gönderilir." :
                        (simple ? "VER   ›   "+signal.Target+"  START"+Environment.NewLine+
                        "AL      ›   "+signal.Target+"  CONTINUE REVERSE" :
                        "VER   "+p.Action.Steps.Count+" adım       AL   "+p.Action.OutSteps.Count+" adım")+
                        Environment.NewLine+(signal==null ? "Otomatik takip yok" : "Viz durum takibi açık");
                }
                else
                {
                    operation.Items.Clear();
                    operation.Items.AddRange(PanelActions.Operations.Where(o=>WidgetDefinition.Supports(p.Kind,o)).ToArray());
                    var s = p.Binding;
                    operation.SelectedItem = s.Operation;
                    layer.SelectedItem = s.Layer;
                    scene.Text = s.Scene;
                    target.Text = s.Target;
                    initial.Text = p.Value;
                    options.Text = p.Options;
                    lower.Value = Math.Max(lower.Minimum,Math.Min(lower.Maximum,p.Min));
                    upper.Value = Math.Max(upper.Minimum,Math.Min(upper.Maximum,p.Max));
                    plugin.Items.Clear();
                    plugin.Text = s.Plugin;
                    parameter.Text = s.Property;
                    Fields();
                }
            }
            finally { _loading = false; }
            RefreshPreview();
        }

        private void Fields()
        {
            var kind = Selected.Kind;
            string op = Selected.Binding.Operation;
            bool numeric = kind == "SLIDER" || kind=="NUMBER";
            bool memory = op=="SHM";
            lower.Visible = upper.Visible = lowerLabel.Visible = upperLabel.Visible = numeric;
            options.Visible = optionsLabel.Visible = kind=="CHOICE";
            plugin.Visible = parameter.Visible = propertyLabel.Visible = pluginLabel.Visible = readPlugins.Visible = op=="PLUGIN";
            browse.Enabled = layer.Enabled = scene.Enabled = !memory;
            pathLabel.Text = memory ? "Shared Memory anahtarı" : "Container / Viz Path";
            pathHint.Text = memory ? "Örnek   /ht_ticker_demo/baslik" : "Örnek   $Root$Baslik   veya   TREE*$Root$Baslik";
            inspectorTitle.Text = "   "+_palette.First(b=>(string)b.Tag==kind).Text.Trim().ToUpperInvariant()+
                (kind=="LABEL" ? "    /    GET" : "    /    SET");
            initial.Visible = valueLabel.Visible = kind!="LABEL";
            valueLabel.Text = op=="MATERIAL" ? "Başlangıç rengi   /   R G B [A]   •   0–1" :
                op=="IMAGE" ? "Görsel yolu   /   IMAGE*/HT/Logo" :
                op=="ACTIVE" ? "Başlangıç değeri   /   0 veya 1" :
                op=="POSITION" || op=="ROTATION" || op=="SCALING" ? "Başlangıç değeri   /   X Y Z" :
                kind=="CHOICE" ? "Başlangıç değeri   /   Boşsa ilk seçenek" : "Başlangıç değeri";
        }

        private void Changed(Control field = null)
        {
            if (_loading || Selected == null) return;
            verification.Dismiss();
            RememberDraft(field);
            var p = Selected;
            p.Title = partName.Text.Trim();
            if (p.Kind == "BUTTON")
            {
                p.ApplyInputs = applyInputs.Checked;
                if (p.Action != null) p.Action.Title = p.Title;
            }
            else
            {
                var s = p.Binding;
                s.Operation = (string)operation.SelectedItem ?? s.Operation;
                s.Layer = layer.Text;
                s.Scene = scene.Text.Trim();
                s.Target = target.Text.Trim();
                s.Plugin = s.Operation=="PLUGIN" ? plugin.Text.Trim() : "";
                s.Property = s.Operation=="PLUGIN" ? parameter.Text.Trim() : "";
                p.Value = initial.Text;
                p.Options = options.Text;
                p.Min = (int)lower.Value;
                p.Max = (int)upper.Value;
            }
            canvas.Invalidate();
            RefreshPreview();
        }

        private void RefreshPreview()
        {
            var p = Selected;
            if (p == null) return;
            if (p.Binding != null)
            {
                string key = p.Binding.Operation + "/" + p.Binding.Plugin;
                if (_iconKey != key)
                {
                    var old = icon.Image;
                    icon.Image = PluginImages.ForOperation(p.Binding.Operation,p.Binding.Plugin);
                    old?.Dispose();
                    _iconKey = key;
                }
            }
            try
            {
                var action = _draft.BuildAction(p,null);
                output.Text = string.Join(Environment.NewLine, action.Steps.Select(s=>
                    (p.Kind=="BUTTON" ? "VER   " : "")+PanelActions.Command(s))
                    .Concat(action.OutSteps.Select(s=>"AL    "+PanelActions.Command(s))));
            }
            catch (InvalidOperationException ex) { output.Text=ex.Message; }
        }

        private static bool SimpleDirector(WidgetPart part)
        {
            var signal=WidgetMonitor.Source(part);
            return signal?.Operation=="START" && signal.Layer=="MAIN_SCENE" &&
                signal.Scene==SceneConfig.SceneName && part.Action.Steps.Count==1 &&
                part.Action.Steps[0].Operation=="START" && part.Action.OutSteps.Count==1;
        }

        private static PanelTile DirectorPair(WidgetPart part,string name)
        {
            var action = WidgetTemplates.Pair(part,name);
            PanelActions.Validate(action);
            return action;
        }

        private void SetLinkButton(bool pending)
        {
            linkDirector.Enabled=pending;
            linkDirector.Text = pending || Selected?.Action==null ? "Bağla" : "Bağlı";
            linkDirector.BackColor = pending ? Color.FromArgb(12,112,86) : Color.FromArgb(221,237,232);
        }

        private bool PendingDirector()
        {
            if (Selected?.Kind!="BUTTON" || !quickDirector.Enabled) return false;
            var previous=SimpleDirector(Selected) ? Selected.Action.Steps[0].Target : "";
            return previous!=quickDirector.Text.Trim();
        }

        private void linkDirector_Click(object sender, EventArgs e)
        {
            if (!PendingDirector()) return;
            try
            {
                var name=quickDirector.Text.Trim();
                if (name.Length==0) throw new InvalidOperationException("Bir director girin veya Director ve adımları kaldır’ı seçin.");
                ApplyActions(DirectorPair(Selected,name));
                Status(name+" bağlandı. VER başlatır, AL ters oynatır. Önizle ile kontrol edebilirsiniz.");
            }
            catch (InvalidOperationException ex) { Status(ex.Message); }
        }

        private void EditActions()
        {
            verification.Dismiss();
            var p = Selected;
            var action = p.Action ?? new PanelTile { Key="button", Title=p.Title, Tone=1 };
            actions.Open(action,_engine,true);
        }

        private void ApplyActions(PanelTile tile)
        {
            RememberDraft();
            Selected.Action = tile;
            Selected.Title = tile.Title;
            ReadSelection();
            canvas.Invalidate();
            Status("Buton güncellendi. Girişler işaretliyse VER adımlarından önce gönderilir.");
        }

        private void editActions_Click(object sender, EventArgs e) { EditActions(); }
        private void clearActions_Click(object sender, EventArgs e)
        {
            RememberDraft();
            Selected.Action = null;
            ReadSelection();
            canvas.Invalidate();
            Status("Buton adımları kaldırıldı. Ctrl+Z ile geri alabilirsiniz.");
        }

        private void EnsureConnection()
        {
            if (_engine == null || !_engine.Viz.IsConnected)
                throw new InvalidOperationException("Viz bağlantısı yok. Sahne, container ve plugin bilgilerini elle yazabilirsiniz.");
        }

        private void choose_Click(object sender, EventArgs e)
        {
            verification.Dismiss();
            browser.Visible=false;
            gallery.Open(Selected.Kind);
            Status("Üstte Viz özellikleri, altında yerel pluginler listelenir. Çift tıklayarak seçin.");
        }

        private void browse_Click(object sender, EventArgs e)
        {
            verification.Dismiss();
            try
            {
                EnsureConnection();
                var s = Selected.Binding;
                string name = _engine.LayerSceneName(s.Layer);
                if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Seçilen katmanda sahne yok.");
                if (string.IsNullOrWhiteSpace(scene.Text)) scene.Text = name;
                PanelActions.VerifyScene(_engine,s);
                var paths = PanelActions.TreePaths(_engine.Viz.Send(s.Layer+"*TREE GET"));
                if (paths.Length == 0) throw new InvalidOperationException("Okunabilir bir yol bulunamadı. Yolu elle girin.");
                PanelTree.Populate(tree,paths);
                gallery.Visible = false;
                browser.Visible = true;
                browser.BringToFront();
                tree.Focus();
                Status(name+"   •   "+paths.Length+" yol. Viz’de kapalı dallar eksik olabilir.");
            }
            catch (Exception ex) { Status(ex.Message); }
        }

        private void PickNode(TreeNode node)
        {
            if (node == null) return;
            target.Text = (string)node.Tag;
            gallery.Visible = browser.Visible = false;
            target.Focus();
            Status("Container seçildi. Komut önizlemesini kontrol edin.");
        }

        private void closeTree_Click(object sender, EventArgs e) { gallery.Visible = browser.Visible = false; }

        private void readPlugins_Click(object sender, EventArgs e)
        {
            verification.Dismiss();
            try
            {
                EnsureConnection();
                var s = Selected.Binding;
                string path = PanelActions.ContainerName(s.Target,s.Layer);
                PanelActions.VerifyScene(_engine,s);
                string response = _engine.Viz.Send(s.Layer+"*TREE*$"+path+"*FUNCTION GET");
                var names = PanelActions.Functions(response);
                string old = plugin.Text;
                _loading = true;
                try
                {
                    plugin.Items.Clear();
                    plugin.Items.AddRange(names);
                    plugin.Text = old;
                }
                finally { _loading = false; }
                Status(names.Length+" plugin bulundu. Parametre adını Viz Artist’teki gibi yazın.");
                if (names.Length>0) { browser.Visible=false; gallery.Open(Selected.Kind,names); }
            }
            catch (Exception ex) { Status(ex.Message); }
        }

        private PanelTile Build()
        {
            if (PendingDirector()) throw new InvalidOperationException("Önce director adının yanındaki Bağla’ya basın.");
            string caption=title.Text.Trim();
            WidgetDefinition.ValidateTitle(caption);
            _draft.Validate();
            return new PanelTile { Key="widget", Title=caption, Widget=_draft, W=_draft.IsCompact ? 6 : 8, H=_draft.IsCompact ? 3 : 6 };
        }

        private void StopPreview()
        {
            if (_preview == null) return;
            _preview=null;
            previewHost.Visible = false;
            canvas.Visible = true;
            inspector.Enabled = title.Enabled = verifyScene.Enabled = true;
            delete.Enabled = Selected != null;
            foreach (var b in _palette) b.Enabled=true;
            trial.Text="Önizle";
            canvasTitle.Text="   YERLEŞİM     /     12 × 12";
            if (Selected == null) output.Clear();
            else RefreshPreview();
            Status("Tasarım açık. Önizlemede girilen değerler kaydedilmedi.");
        }

        private void previewHost_SizeChanged(object sender, EventArgs e)
        {
            if (_preview==null) return;
            var box=previewHost.ClientSize;
            int width=Math.Min(Math.Max(1,box.Width-28),_draft.IsCompact ? 440 : 680);
            int height=Math.Min(Math.Max(1,box.Height-72),_draft.IsCompact ? 148 : 344);
            int y=Math.Max(0,(box.Height-height-38)/2);
            _preview.SetBounds((box.Width-width)/2,y,width,height);
            previewHelp.SetBounds(0,y+height+6,box.Width,38);
        }

        private async void verifyScene_Click(object sender, EventArgs e)
        {
            gallery.Visible = browser.Visible = false;
            await verification.CheckAsync(_engine, Build);
        }

        private void trial_Click(object sender, EventArgs e)
        {
            verification.Dismiss();
            if (_preview != null) { StopPreview(); return; }
            try
            {
                var tile = Build();
                gallery.Visible = browser.Visible = false;
                _preview = previewCard;
                _preview.Bind(tile, (action,takeOut,answer) => {
                    var steps = takeOut ? action.OutSteps : action.Steps;
                    output.Text = string.Join(Environment.NewLine,steps.Select(PanelActions.Command));
                    answer?.Invoke("Prova • GET gönderilmedi");
                    Status("Prova   •   "+action.Title+(takeOut ? " AL" : "")+"   •   "+steps.Count+" adım. Viz’e komut gönderilmedi.");
                });
                foreach (var part in tile.Widget.Parts.Where(p=>p.Kind=="BUTTON" || p.Kind=="TOGGLE"))
                    _preview.SetStatus(part.Id,WidgetStatus.Preview);
                previewHost_SizeChanged(null,EventArgs.Empty);
                previewHost.Visible=true;
                previewHost.BringToFront();
                canvas.Visible=false;
                inspector.Enabled = title.Enabled = delete.Enabled = verifyScene.Enabled = false;
                foreach (var b in _palette) b.Enabled=false;
                trial.Text="Tasarıma dön";
                canvasTitle.Text="   OPERATÖR ÖNİZLEMESİ     /     ÇEVRİMDIŞI";
                output.Text="Bir işlem seçtiğinizde komutu burada görebilirsiniz.";
                Status("Prova   •   Değerleri değiştirip butonları deneyin. Viz’e komut gönderilmez.");
            }
            catch (Exception ex) { StopPreview(); Status(ex.Message); }
        }

        private void save_Click(object sender, EventArgs e)
        {
            try
            {
                var tile=Build();
                Done?.Invoke(tile);
                StopPreview();
                Visible=false;
            }
            catch (Exception ex) { Status(ex.Message); }
        }

        private void cancel_Click(object sender, EventArgs e) { StopPreview(); LeaveAdvanced(); }
    }
}
