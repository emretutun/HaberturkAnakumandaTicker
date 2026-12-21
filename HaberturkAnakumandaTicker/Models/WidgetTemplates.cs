using System.Linq;
using HaberturkAnakumandaTicker.Viz;

namespace HaberturkAnakumandaTicker.Models
{
    // Templates produce ordinary editable widgets. There is no second runtime or save format.
    internal static class WidgetTemplates
    {
        internal const string Custom = "text";
        private static SceneConfig.GraphicDef Graphic(string key) => SceneConfig.Graphics.Single(g => g.Key == key);

        internal static PanelTile Pair(WidgetPart button, string director)
        {
            var action = new PanelTile {
                Key = "button", Title = button.Title == "Gönder" ? "VER" : button.Title, Tone = button.Action?.Tone ?? 1
            };
            action.Steps.Add(new PanelStep { Operation = "START", Target = director });
            action.OutSteps.Add(new PanelStep { Operation = "CONTINUE REVERSE", Target = director });
            return action;
        }

        internal static PanelTile Create(string key, string title)
        {
            var graphic = key == Custom ? null : Graphic(key);
            bool hasText = graphic == null || graphic.TextPath != null;
            var definition = new WidgetDefinition { LayoutVersion = 1 };
            if (hasText)
                definition.Parts.Add(new WidgetPart {
                    Id = "p1", Kind = "TEXT", Title = title, W = 12, H = 3,
                    Value = key == "lokasyon" ? "İSTANBUL" : graphic?.DefaultText ?? "",
                    Binding = new PanelStep { Operation = "TEXT", Target = graphic == null ? "" : "$" + graphic.TextPath }
                });
            var button = new WidgetPart {
                Id = "p2", Kind = "BUTTON", Title = graphic == null ? "Gönder" : "VER",
                Y = hasText ? 3 : 0, W = 12, H = hasText ? 3 : 12
            };
            if (graphic != null)
            {
                button.Action = Pair(button, graphic.InDirectors.Single());
                if (graphic.ContentPath != null)
                    button.Action.Steps.Insert(0, new PanelStep { Operation = "ACTIVE", Target = "$" + graphic.ContentPath, Value = "1" });
            }
            definition.Parts.Add(button);
            return new PanelTile { Key = "widget", Title = title, W = hasText ? 6 : 4, H = 3, Widget = definition };
        }

        // Never flatten a custom macro, alternate scene, plugin binding or custom layout.
        internal static string Match(PanelTile tile)
        {
            var widget = tile?.Widget;
            if (widget == null) return null;
            bool single = widget.Parts.Count == 1;
            if (!single && !widget.IsCompact) return null;
            var button = widget.Parts.FirstOrDefault(p => p.Kind == "BUTTON");
            if (button == null || !button.ApplyInputs) return null;
            var input = widget.Parts.FirstOrDefault(p => p.Kind == "TEXT")?.Binding;
            if (!single && (input == null || input.Operation != "TEXT" || !IsMainScene(input))) return null;
            var action = button.Action;
            if (action == null) return single ? null : Custom;
            if (action.Steps.Count < 1 || action.Steps.Count > 2 || action.OutSteps.Count != 1) return null;
            var enter = action.Steps.Last();
            var leave = action.OutSteps[0];
            if (!IsMainScene(enter) || !IsMainScene(leave) || enter.Operation != "START" ||
                leave.Operation != "CONTINUE REVERSE" || enter.Target != leave.Target) return null;
            if (single) return action.Steps.Count == 1 && enter.Target == Graphic("saat").InDirectors[0] ? "saat" : null;
            var path = PanelActions.ContainerName(input.Target, input.Layer);
            if (action.Steps.Count == 2)
            {
                var active = action.Steps[0];
                var social = Graphic("twitter");
                return IsMainScene(active) && !active.Read && active.Operation == "ACTIVE" && active.Value == "1" &&
                    PanelActions.ContainerName(active.Target, active.Layer) == social.ContentPath &&
                    path == social.TextPath && enter.Target == social.InDirectors[0] ? "twitter" : null;
            }
            foreach (var key in new[] { "lokasyon", "canli" })
            {
                var g = Graphic(key);
                if (path == g.TextPath && enter.Target == g.InDirectors[0]) return key;
            }
            return Custom;
        }

        private static bool IsMainScene(PanelStep step) => step.Layer == "MAIN_SCENE" && step.Scene == SceneConfig.SceneName;
    }
}
