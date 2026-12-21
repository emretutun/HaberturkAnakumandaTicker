using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.Viz
{
    // Only successful local VER operations arm an exit. Keep a snapshot, not a reference to
    // a live widget: the operator can switch layouts, edit the widget or use a copy for AL.
    internal sealed class PanelExits
    {
        private sealed class Exit
        {
            internal string Title;
            internal List<PanelStep> Steps;
            internal int Next;
        }

        private readonly Dictionary<string, Exit> _active = new Dictionary<string, Exit>();

        private static string Key(IEnumerable<PanelStep> steps) =>
            string.Join("\n", steps.Select(s => (PanelActions.UsesLayer(s.Operation) ? s.Scene : "") +
                "\t" + PanelActions.Command(s)));

        private static bool IsCue(PanelStep step) => step.Operation == "HAZIR" ||
            (PanelActions.UsesLayer(step.Operation) && !PanelActions.Container(step.Operation));

        // Captured by the execution loop. In particular, a TEXT SET followed by an unsuccessful
        // START must not arm a director. A successful START followed by a long wait must arm it.
        internal Action<int> Track(PanelTile tile, bool takeOut)
        {
            if (!tile.OutSteps.Any(s => !s.Read && s.Operation != "BEKLE" && !Excluded(s))) return null;
            var key = Key(tile.OutSteps);
            if (takeOut)
            {
                if (!_active.TryGetValue(key, out var pending)) return null;
                return next => Advance(key, pending, next);
            }
            int index = tile.Steps.FindIndex(IsCue);
            if (index < 0) index = tile.Steps.FindIndex(s => !s.Read && s.Operation != "BEKLE");
            if (index < 0) return null;
            return next =>
            {
                if (next != index + 1) return;
                _active[key] = new Exit {
                    Title = tile.ActionLabel,
                    Steps = tile.OutSteps.Select(s => s.Copy()).ToList()
                };
            };
        }

        private void Advance(string key, Exit exit, int next)
        {
            exit.Next = next;
            if (next == exit.Steps.Count && _active.TryGetValue(key, out var current) && current == exit)
                _active.Remove(key);
        }

        // Manual AL from the built-in graphics panel can close the same target as a widget.
        internal void GraphicRemoved(SceneConfig.GraphicDef graphic, string command)
        {
            foreach (var pair in _active.ToArray())
            {
                if (pair.Value.Steps.Count != 1) continue;
                var step = pair.Value.Steps[0];
                if (step.Operation == "HAZIR" ? step.Target == graphic.Label + " AL" :
                    PanelActions.Command(step) == command)
                    _active.Remove(pair.Key);
            }
        }

        // Never turn on a built-in preset or take down the independent corner logo / modes on F12.
        internal static bool Excluded(PanelStep s)
        {
            if (s.Operation == "HAZIR")
                return !s.Target.EndsWith(" AL", StringComparison.Ordinal) || PanelActions.Graphic(s.Target)?.IsMode != false;
            if (s.Layer != "MAIN_SCENE" || !IsCue(s)) return false;
            return s.Target == SceneConfig.DirectorLogo || s.Target == SceneConfig.DirectorReklamLogo ||
                SceneConfig.Graphics.Any(g => g.IsMode && (g.InDirectors.Contains(s.Target) ||
                    g.OutDirectors != null && g.OutDirectors.Contains(s.Target)));
        }

        internal async Task RemoveAllAsync(Broadcaster b, HashSet<string> sent, List<string> errors, CancellationToken cancel)
        {
            if (!b.Viz.IsLocal || _active.Count == 0) return;
            // All commands run on the UI thread. Only explicit BEKLE steps yield, so they do
            // not delay the start of another widget's AL. Failed steps stay pending for retry.
            var tasks = _active.ToArray().Select(async pair =>
            {
                var exit = pair.Value;
                try
                {
                    await PanelActions.RunSequenceAsync(exit.Steps, b, cancel, exit.Next,
                        next => Advance(pair.Key, exit, next), sent);
                    return null;
                }
                catch (OperationCanceledException) when (cancel.IsCancellationRequested) { throw; }
                catch (Exception ex) { return exit.Title + " AL, " + (exit.Next + 1) + ". adım — " + ex.Message; }
            });
            errors.AddRange((await Task.WhenAll(tasks)).Where(message => message != null));
        }
    }
}
