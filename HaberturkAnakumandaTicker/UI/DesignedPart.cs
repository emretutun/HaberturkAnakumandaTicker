using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.UI
{
    public partial class DesignedPart : UserControl
    {
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        private Action<DesignedPart, bool> _submit;
        private string _rgba;
        private bool _compact;
        private string _badgeText;
        internal WidgetPart Part { get; private set; }

        public DesignedPart() { InitializeComponent(); }

        internal void Bind(WidgetPart part, bool hasApplyButton, Action<DesignedPart, bool> submit)
        {
            Part = part;
            _submit = submit;
            editors.Visible = part.Kind != "BUTTON";
            field.Visible = false;
            if (part.Kind == "BUTTON")
            {
                bool pair = part.Action?.OutSteps.Count > 0;
                give.Text = part.Title + (pair && !part.Title.EndsWith("VER",StringComparison.OrdinalIgnoreCase) ? "   VER" : "");
                give.BackColor = WidgetGrid.Colors[part.Action?.Tone ?? 1];
                take.Visible = pair;
                if (!pair)
                {
                    give.Margin = Padding.Empty;
                    buttonBar.SetColumnSpan(give, 2);
                }
                commands.Visible = true;
                hint.SetToolTip(give, part.Title + (part.ApplyInputs ? " • Giriş alanlarını da uygular." : ""));
                hint.SetToolTip(take, part.Title + " • AL");
                MinimumSize = new Size(pair ? 140 : 82, 30);
                return;
            }

            var source = part.Binding;
            string description = part.Title + "   •   " + source.Layer + "   /   " + source.Target;
            if (source.Operation == "PLUGIN") description += "   /   " + source.Plugin + "." + source.Property;
            icon.Image = PluginImages.ForOperation(source.Operation, source.Plugin);
            hint.SetToolTip(icon, description);
            hint.SetToolTip(caption, description);
            caption.Text = part.Title;
            string initial = WidgetDefinition.InitialValue(part);
            bool single = part.Kind == "LABEL" || part.IsInput && !hasApplyButton;
            apply.Visible = single;
            int width = 90;
            switch (part.Kind)
            {
                case "TEXT":
                case "IMAGE":
                    field.Text = initial;
                    field.Visible = true;
                    hint.SetToolTip(field, part.Kind == "IMAGE" ? "Viz görsel yolu   •   IMAGE*/HT/Logo" : description);
                    break;
                case "NUMBER":
                    number.Minimum = part.Min;
                    number.Maximum = part.Max;
                    number.Value = int.Parse(initial, Invariant);
                    number.Visible = true;
                    break;
                case "CHOICE":
                    choice.Items.AddRange(WidgetDefinition.Choices(part));
                    choice.SelectedItem = initial;
                    choice.Visible = true;
                    break;
                case "SLIDER":
                    slider.Minimum = part.Min;
                    slider.Maximum = part.Max;
                    slider.Value = int.Parse(initial, Invariant);
                    amount.Text = slider.Value.ToString(Invariant);
                    slider.Visible = amount.Visible = true;
                    width = 132;
                    break;
                case "COLOR":
                    _rgba = initial;
                    int[] rgb = Components().Take(3).Select(v => (int)Math.Round(decimal.Parse(v, Invariant) * 255)).ToArray();
                    Swatch(Color.FromArgb(rgb[0], rgb[1], rgb[2]));
                    color.Visible = true;
                    break;
                case "TOGGLE":
                    toggle.Checked = initial == "1";
                    toggle.Visible = true;
                    hint.SetToolTip(toggle, "İşaret seçiminizi, durum etiketi Viz’den okunan ACTIVE değerini gösterir.");
                    break;
                case "LABEL":
                    field.ReadOnly = true;
                    field.Visible = true;
                    field.Text = "—";
                    apply.Text = "Oku";
                    hint.SetToolTip(apply, "Viz’den güncel değeri oku");
                    break;
            }
            MinimumSize = new Size(width + (single ? apply.Width : 0), editors.Height);
        }

        internal void UseCompactLayout(string title)
        {
            _compact = true;
            Margin = new Padding(8, 2, 8, 2);
            if (Part.Kind == "TEXT")
            {
                bool repeat = string.Equals(title.Trim(), Part.Title.Trim(), StringComparison.CurrentCultureIgnoreCase);
                editors.Height = 28;
                header.Dock = DockStyle.Left;
                icon.Width = 28;
                caption.Visible = !repeat;
                header.Width = repeat ? 36 : 108;
                MinimumSize = new Size(MinimumSize.Width + header.Width, editors.Height);
            }
            FitContents();
        }

        internal void ReserveBadge()
        {
            MinimumSize = new Size(MinimumSize.Width, MinimumSize.Height + commandBadge.Height);
        }

        internal void SetStatus(WidgetStatus state)
        {
            var badge = Part.Kind == "TOGGLE" ? toggleBadge : commandBadge;
            _badgeText = state == WidgetStatus.Untracked ? null : WidgetStatusStyle.Text(state);
            badge.Visible = _badgeText != null;
            if (_badgeText != null)
            {
                badge.BackColor = WidgetStatusStyle.Color(state);
                badge.Text = _badgeText;
                hint.SetToolTip(badge, Part.Title + "  •  " + _badgeText);
            }
            FitContents();
        }

        private void DesignedPart_SizeChanged(object sender, EventArgs e) { FitContents(); }

        private void FitContents()
        {
            if (Part == null) return;
            if (Part.Kind == "BUTTON")
            {
                int h = Math.Min(Height, 40 + (_badgeText == null ? 0 : commandBadge.Height));
                int y = (Height - h) / 2;
                commands.SetBounds(0, _compact ? Math.Min(5, y) : y, Width, h);
                return;
            }
            int top = (Height - editors.Height) / 2;
            if (_compact) top = Math.Max(top, Height - editors.Height - 6);
            editors.SetBounds(0, top, Width, editors.Height);
            if (Part.Kind == "TOGGLE" && _badgeText != null)
            {
                int badgeWidth = TextRenderer.MeasureText(_badgeText, toggleBadge.Font).Width + 10;
                bool narrow = Width < badgeWidth + 74;
                toggleBadge.Width = narrow ? 12 : badgeWidth;
                toggleBadge.Text = narrow ? "" : _badgeText;
            }
        }

        internal string Input
        {
            get
            {
                switch (Part.Kind)
                {
                    case "NUMBER": return number.Value.ToString(Invariant);
                    case "SLIDER": return slider.Value.ToString(Invariant);
                    case "TOGGLE": return toggle.Checked ? "1" : "0";
                    case "CHOICE": return choice.Text;
                    case "COLOR": return _rgba;
                    default: return this.field.Text;
                }
            }
        }

        internal void ShowAnswer(string value)
        {
            if (IsDisposed || Disposing) return;
            field.Text = value;
            hint.SetToolTip(field, value);
        }

        private string[] Components() => _rgba.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        private void Swatch(Color picked)
        {
            color.BackColor = picked;
            color.ForeColor = picked.R * 299 + picked.G * 587 + picked.B * 114 > 140000 ? Color.Black : Color.White;
            color.Text = $"#{picked.R:X2}{picked.G:X2}{picked.B:X2}";
            hint.SetToolTip(color, _rgba);
        }

        private void color_Click(object sender, EventArgs e)
        {
            picker.Color = color.BackColor;
            if (picker.ShowDialog(this) != DialogResult.OK) return;
            var picked = picker.Color;
            var rgb = new[] { picked.R, picked.G, picked.B }.Select(c => (c / 255m).ToString("0.######", Invariant));
            _rgba = string.Join(" ", rgb.Concat(Components().Skip(3)));
            Swatch(picked);
        }

        private void slider_ValueChanged(object sender, EventArgs e) { amount.Text = slider.Value.ToString(Invariant); }
        private void send_Click(object sender, EventArgs e) { _submit?.Invoke(this, sender == take); }
    }
}
