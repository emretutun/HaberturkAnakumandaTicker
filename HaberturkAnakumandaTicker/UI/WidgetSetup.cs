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
    public partial class WidgetSetup : UserControl
    {
        private readonly Dictionary<string,PanelTile> _choices = new Dictionary<string,PanelTile>();
        private readonly Button[] _templates;
        private Broadcaster _engine;
        private PanelTile _draft;
        private WidgetPart _input, _button;
        private bool _loading, _editing, _optionalDirector;
        private string _key;
        internal event Action<PanelTile> Done, Advanced;
        internal event Action Cancelled;

        public WidgetSetup()
        {
            InitializeComponent();
            _templates = new[] { pick_lokasyon, pick_canli, pick_twitter, pick_saat, pick_text };
            verification.VisibleChanged += (s,e) => fields.Visible = demo.Visible = !verification.Visible;
            card.Executing += (id, takeOut) =>
                card.SetStatus(id, takeOut ? WidgetStatus.PreviewOut : WidgetStatus.PreviewIn);
        }

        internal void Open(PanelTile tile, string key, Broadcaster engine)
        {
            // Clearing a previous ComboBox selection can fire TextChanged before Choose runs.
            _draft = null;
            _engine = engine;
            _editing = tile != null;
            _choices.Clear();
            if (_editing)
            {
                var json = new JavaScriptSerializer();
                _choices.Add(key, json.Deserialize<PanelTile>(json.Serialize(tile)));
            }
            heading.Text = _editing ? "Widget düzenle" : "Widget ekle";
            intro.Text = _editing ? "Değişiklikleri sağdaki kutuda dene. Vazgeç ile önceki ayarları koruyabilirsin." :
                "Hazır bir kutu seç veya kendi metin alanını oluştur.";
            save.Text = _editing ? "Değişiklikleri uygula" : "Panele ekle";
            verifyInfo.Text = engine?.Viz.IsConnected == true && engine.Viz.IsLocal ?
                "Yerel Viz’deki hedefleri okur. Yayını değiştirmez." :
                "Yerel Viz bağlı değil. Yalnızca alanların biçimi kontrol edilir.";
            path.Items.Clear();
            director.Items.Clear();
            Choose(_templates.Single(b => (string)b.Tag == key));
        }

        private void template_Click(object sender, EventArgs e) => Choose((Button)sender);

        private void Choose(Button selected)
        {
            verification.Dismiss();
            _loading = true;
            try
            {
                _key = (string)selected.Tag;
                if (!_choices.TryGetValue(_key, out _draft))
                    _choices[_key] = _draft = WidgetTemplates.Create(_key, selected.Text);
                foreach (var item in _templates)
                {
                    item.BackColor = item == selected ? Color.FromArgb(11,109,83) : Color.FromArgb(245,248,251);
                    item.ForeColor = item == selected ? Color.White : ForeColor;
                }
                _input = _draft.Widget.Parts.FirstOrDefault(p => p.Kind == "TEXT");
                _button = _draft.Widget.Parts.Single(p => p.Kind == "BUTTON");
                caption.Text = _draft.Title;
                initialLabel.Visible = initial.Visible = _input != null;
                noInput.Visible = _input == null;
                initial.Text = _input?.Value ?? "";
                path.Text = _input?.Binding.Target ?? "";
                director.Text = _button.Action?.Steps.Last().Target ?? "";
                _optionalDirector = _key == WidgetTemplates.Custom && !_editing;
                if (_button.Action == null) _optionalDirector = true;
                directorLabel.Text = _optionalDirector ? "Director (isteğe bağlı)" : "Director";
                directorHint.Text = _optionalDirector ? "Boş bırakırsan yalnızca metin gönderilir. Director girersen VER ve AL birlikte eklenir." :
                    "VER başlatır. AL aynı animasyonu ters oynatır.";
                pathLabel.Text = _input == null ? "Bu kutu metin yolu kullanmıyor." : "Metin yolu";
                path.Enabled = readPath.Enabled = _input != null;
                presetNote.Text = _key == "twitter" ? "Metin yolu ve animasyon hazır. Bu kutu ayrıca sosyal medya alanını açar." :
                    _input == null ? "Saat animasyonu hazır. İstersen director adını değiştirebilirsin." :
                    "Metin yolu ve animasyon hazır. Farklı bir grafik için Viz ayarlarını değiştirebilirsin.";
                SetVizFields(_key == WidgetTemplates.Custom);
            }
            finally { _loading = false; }
            RefreshCard();
            var focus = _key == WidgetTemplates.Custom && path.Text.Length == 0 ? (Control)path :
                _input != null ? initial : caption;
            focus.Select();
            if (focus is TextBox box) box.SelectAll();
        }

        private void SetVizFields(bool show)
        {
            vizFields.Visible = show;
            presetNote.Visible = !show;
            toggleViz.Text = _key == "twitter" ? "Gelişmiş Viz ayarlarını aç" :
                show ? "−   Viz ayarlarını gizle" : "+   Viz ayarlarını göster";
        }

        private void toggleViz_Click(object sender, EventArgs e)
        {
            // This preset includes a separate ACTIVE command which must stay editable as a full sequence.
            if (_key == "twitter") advanced_Click(sender,e);
            else SetVizFields(!vizFields.Visible);
        }

        private void field_Changed(object sender, EventArgs e)
        {
            if (_loading || _draft == null) return;
            verification.Dismiss();
            if (_input != null)
            {
                if (_input.Title == _draft.Title) _input.Title = caption.Text.Trim();
                _input.Value = initial.Text;
                _input.Binding.Target = path.Text.Trim();
            }
            _draft.Title = caption.Text.Trim();
            if (sender == director)
            {
                string name = director.Text.Trim();
                if (name.Length == 0 && _optionalDirector)
                {
                    _button.Action = null;
                    if (_button.Title == "VER") _button.Title = "Gönder";
                }
                else if (_button.Action == null)
                {
                    _button.Action = WidgetTemplates.Pair(_button,name);
                    _button.Title = _button.Action.Title;
                }
                else
                {
                    _button.Action.Steps.Last().Target = name;
                    _button.Action.OutSteps.Single().Target = name;
                }
            }
            RefreshCard();
        }

        private PanelTile Build()
        {
            if (_draft.Title.Length == 0) throw new InvalidOperationException("Panelde görünecek adı yaz.");
            if (_input != null && _input.Binding.Target.Length == 0)
                throw new InvalidOperationException("Metin yolunu yaz veya Viz’den seç. Örneğin $Root$Baslik");
            if (!_optionalDirector && string.IsNullOrWhiteSpace(director.Text))
                throw new InvalidOperationException("Animasyon için director adını yaz veya Viz’den seç.");
            WidgetDefinition.ValidateTitle(_draft.Title);
            _draft.Widget.Validate();
            return _draft;
        }

        private void Feedback(string message, bool error = false)
        {
            feedback.Text = message;
            feedback.ForeColor = error ? Color.Firebrick : Color.FromArgb(28,77,103);
        }

        private void RefreshCard()
        {
            try
            {
                var tile = Build();
                // The card has no live execution delegate, even while the operator is connected.
                card.Bind(tile, (action, takeOut, result) =>
                {
                    var text = action.Steps.FirstOrDefault(s => s.Operation == "TEXT")?.Value;
                    demoStatus.Text = takeOut ? "Prova tamamlandı. AL kutuyu yayından kaldırır." :
                        string.IsNullOrWhiteSpace(text) ? "Prova tamamlandı. VER animasyonu başlatır." :
                        "Prova metni   •   " + text;
                });
                card.SetStatus(_button.Id, WidgetStatus.Preview);
                card.Visible = save.Enabled = true;
                save.BackColor = Color.FromArgb(11,109,83);
                placeholder.Visible = false;
                demoStatus.Text = _button.Action == null ? "Gönder yalnızca metni değiştirir. VER ve AL için bir director adı gir." :
                    _input == null ? "VER ve AL düğmelerini burada deneyebilirsin." :
                    "Metni değiştirip VER ve AL’ı dene. Prova metni kaydedilmez.";
                Feedback(_editing ? "Değişiklikleri uyguladıktan sonra panelde Kaydet ve uygula’yı seç." :
                    "Hazır. Kutuyu ekledikten sonra panelde Kaydet ve uygula’yı seç.");
            }
            catch (InvalidOperationException ex)
            {
                card.Visible = save.Enabled = false;
                save.BackColor = Color.FromArgb(220,230,240);
                placeholder.Text = ex.Message;
                placeholder.Visible = true;
                demoStatus.Text = "Alanları tamamladığında kutuyu burada deneyebilirsin.";
                if (_input != null && _input.Binding.Target.Length == 0)
                    Feedback("Metin yolu için Viz Artist’teki metin container’ını seç. Kendi yazdığın yolları da kullanabilirsin.");
                else Feedback("Sağdaki uyarıyı kontrol et. Alanı düzelttiğinde devam edebilirsin.", true);
            }
        }

        private void ShowChoices(ComboBox box, Func<string[]> read)
        {
            try
            {
                if (_engine == null || !_engine.Viz.IsConnected || !_engine.Viz.IsLocal)
                    throw new InvalidOperationException("Yerel Viz bağlı değil. Adı elle yazabilir veya ana ekrandan bağlantı kurabilirsin.");
                var names = read();
                if (names.Length == 0) throw new InvalidOperationException("Liste boş. Viz’de kapalı dallar görünmeyebilir. Hedefi elle yazabilirsin.");
                _loading = true;
                try
                {
                    string value = box.Text;
                    box.Items.Clear();
                    box.Items.AddRange(names);
                    box.Text = value;
                }
                finally { _loading = false; }
                box.Focus();
                box.DroppedDown = true;
            }
            catch (Exception ex) { Feedback(ex.Message,true); }
        }

        private void readPath_Click(object sender, EventArgs e)
        {
            ShowChoices(path, () => {
                PanelActions.VerifyScene(_engine, _input.Binding);
                return PanelActions.TreePaths(_engine.Viz.Send("MAIN_SCENE*TREE GET"));
            });
        }

        private void readDirector_Click(object sender, EventArgs e) =>
            ShowChoices(director, () => PanelActions.Directors(_engine, "MAIN_SCENE", out _));

        private async void verify_Click(object sender, EventArgs e) => await verification.CheckAsync(_engine, Build);

        private void save_Click(object sender, EventArgs e)
        {
            try
            {
                Done?.Invoke(Build());
                _draft = null;
            }
            catch (Exception ex) { Feedback(ex.Message, true); }
        }

        private void advanced_Click(object sender, EventArgs e) => Advanced?.Invoke(_draft);
        private void blank_Click(object sender, EventArgs e) => Advanced?.Invoke(null);
        private void cancel_Click(object sender, EventArgs e) => Back();
        internal void Back()
        {
            if (verification.Visible) verification.Dismiss();
            else Cancelled?.Invoke();
        }
    }
}
