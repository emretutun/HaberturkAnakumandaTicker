using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.Models
{
    internal sealed class WidgetPart
    {
        public string Id = "";
        public string Title = "";
        public string Kind = "TEXT";
        public string Value = "";
        public string Options = "";
        public int X, Y, W, H;
        public int Min = 0, Max = 100;
        public PanelStep Binding;
        public PanelTile Action;
        public bool ApplyInputs = true;

        internal bool IsInput => Kind != "BUTTON" && Kind != "LABEL" && Kind != "TOGGLE";
    }

    internal sealed class WidgetDefinition
    {
        public List<WidgetPart> Parts = new List<WidgetPart>();

        // Zero means a profile created before compact cards. This is persisted only on explicit save.
        public int LayoutVersion;

        internal void UpgradeLayout(PanelTile tile)
        {
            if (LayoutVersion!=0) return;
            LayoutVersion = 1;
            if (tile.W!=8 || tile.H!=6 || !IsCompact) return;
            var input = Parts.Single(p=>p.Kind=="TEXT").Binding;
            var location = SceneConfig.Graphics.Single(g=>g.Key=="lokasyon");
            if (input.Operation!="TEXT" || input.Layer!="MAIN_SCENE" ||
                PanelActions.ContainerName(input.Target,input.Layer)!=location.TextPath) return;
            tile.W=6;
            tile.H=3;
        }

        internal bool IsCompact => Parts.Count == 2 &&
            Parts.Any(p => p.Kind == "TEXT" && p.X == 0 && p.Y == 0 && p.W == 12 && p.H == 3) &&
            Parts.Any(p => p.Kind == "BUTTON" && p.X == 0 && p.Y == 3 && (p.W == 6 || p.W == 12) && p.H == 3);

        internal static bool Fits(List<WidgetPart> parts, WidgetPart part)
        {
            if (part == null || part.W < 1 || part.W > 12 || part.H < 1 || part.H > 12 ||
                part.X < 0 || part.Y < 0 || part.X > 12 - part.W || part.Y > 12 - part.H) return false;
            var rect = new Rectangle(part.X, part.Y, part.W, part.H);
            return parts.All(p => p != null && (p.Id == part.Id ||
                !rect.IntersectsWith(new Rectangle(p.X, p.Y, p.W, p.H))));
        }

        internal static string[] Choices(WidgetPart part)
        {
            return (part.Options ?? "").Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim()).Where(s => s.Length > 0).Distinct().ToArray();
        }

        internal static string InitialValue(WidgetPart part)
        {
            if (!string.IsNullOrEmpty(part.Value)) return part.Value;
            switch (part.Kind)
            {
                case "CHOICE": return Choices(part).FirstOrDefault() ?? "";
                case "NUMBER":
                case "SLIDER": return Math.Min(part.Max, Math.Max(0, part.Min)).ToString(CultureInfo.InvariantCulture);
                case "TOGGLE": return "0";
                case "COLOR": return "1 1 1";
                case "IMAGE": return "IMAGE*/HT/Logo";
                default: return "";
            }
        }

        internal static void ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title) || title.Length > 44 || title.Any(char.IsControl))
                throw new InvalidOperationException("Widget ve bileşen adları 1–44 karakter olmalı.");
        }

        public void Validate()
        {
            if (Parts == null || Parts.Count < 1 || Parts.Count > 144)
                throw new InvalidOperationException("Widget ızgarasına en az bir bileşen ekleyin.");
            var ids = new HashSet<string>();
            foreach (var part in Parts)
            {
                if (part == null || string.IsNullOrWhiteSpace(part.Id) || !ids.Add(part.Id) || !Fits(Parts, part))
                    throw new InvalidOperationException("Widget bileşenlerinin konumlarını ve kimliklerini kontrol edin.");
                ValidateTitle(part.Title);
                if (part.Kind == "BUTTON")
                {
                    var action = part.Action;
                    if (part.Binding != null || action != null && (!action.Custom || action.Widget != null ||
                        action.Steps == null || action.OutSteps == null || action.Tone < 0 || action.Tone > 4))
                        throw new InvalidOperationException(part.Title + " için geçerli bir buton işlemi seçin.");
                    continue;
                }
                if (part.Action != null || part.Binding == null || !Supports(part.Kind, part.Binding.Operation))
                    throw new InvalidOperationException(part.Title + " için uyumlu bir Viz özelliği seçin.");
                var step = Bind(part, null);
                if (part.Kind == "CHOICE")
                {
                    foreach (string choice in Choices(part))
                    {
                        step.Value = choice;
                        CheckValue(part, step);
                    }
                }
            }
            // Alanların SET adımları da VER sırasının 32 adım sınırına dahildir.
            foreach (var part in Parts.Where(p => p.Kind == "BUTTON")) BuildAction(part, null);
        }

        internal static bool Supports(string kind, string operation)
        {
            switch (kind)
            {
                case "LABEL": return PanelActions.Container(operation) && operation != "IMAGE";
                case "TOGGLE": return operation == "ACTIVE";
                case "COLOR": return operation == "MATERIAL";
                case "IMAGE": return operation == "IMAGE";
                case "NUMBER":
                case "SLIDER": return operation == "TEXT" || operation == "PLUGIN" || operation == "SHM";
                case "TEXT":
                case "CHOICE": return PanelActions.Container(operation) || operation == "SHM";
                default: return false;
            }
        }

        private static PanelStep Bind(WidgetPart part, Dictionary<string, string> values)
        {
            var step = part.Binding.Copy();
            step.Read = part.Kind == "LABEL";
            step.Value = step.Read ? "" :
                values != null && values.TryGetValue(part.Id, out string current) ? current : InitialValue(part);
            if (part.Kind == "NUMBER" || part.Kind == "SLIDER")
            {
                long range = (long)part.Max - part.Min;
                if (range < 0 || part.Kind == "SLIDER" && (range == 0 || range > int.MaxValue))
                    throw new InvalidOperationException(part.Title + " için geçerli bir alt ve üst sınır belirleyin.");
                if (!int.TryParse(step.Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int number)
                    || number < part.Min || number > part.Max)
                    throw new InvalidOperationException(part.Title + " için " + part.Min + " ile " + part.Max + " arasında bir tamsayı girin.");
                step.Value = number.ToString(CultureInfo.InvariantCulture);
            }
            if (part.Kind == "CHOICE" && !Choices(part).Contains(step.Value))
                throw new InvalidOperationException(part.Title + " için listeden bir değer seçin.");
            CheckValue(part, step);
            return step;
        }

        private static void CheckValue(WidgetPart part, PanelStep step)
        {
            try
            {
                PanelActions.ValidateStep(step);
                if (step.Operation == "SHM" && step.Value.Contains("\""))
                    throw new InvalidOperationException("Shared Memory değerinde çift tırnak kullanmayın.");
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(part.Title + " — " + ex.Message, ex);
            }
        }

        // Değerler yalnızca bu çalıştırmanın kopyasına yazılır. AL, formdaki alanlardan bağımsızdır.
        internal PanelTile BuildAction(WidgetPart part, Dictionary<string, string> values)
        {
            var result = new PanelTile { Key = "button", Title = part.Title };
            if (part.Kind != "BUTTON") result.Steps.Add(Bind(part, values));
            else
            {
                if (part.ApplyInputs)
                    foreach (var input in Parts.Where(p => p.IsInput))
                        result.Steps.Add(Bind(input, values));
                if (part.Action != null)
                {
                    result.Steps.AddRange(part.Action.Steps.Select(s => s?.Copy()));
                    result.OutSteps.AddRange(part.Action.OutSteps.Select(s => s?.Copy()));
                }
                if (result.Steps.Count == 0)
                    throw new InvalidOperationException(part.Title + " için bir işlem ekleyin veya giriş alanlarını bağlayın.");
            }
            PanelActions.Validate(result);
            return result;
        }
    }
}
