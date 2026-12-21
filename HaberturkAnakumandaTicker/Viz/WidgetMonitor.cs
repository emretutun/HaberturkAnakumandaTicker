using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.Viz
{
    // Active is a property of a container. Only reversible director pairs indicate an on-air state.
    internal sealed class WidgetMonitor
    {
        private sealed class Signal
        {
            internal PanelStep Step;
            internal string Path;
            internal Action<WidgetStatus> Paint;
            private readonly Stopwatch Pending = new Stopwatch();
            internal bool Entering;
            private readonly Stopwatch _motion = new Stopwatch();
            // Poll a new transition quickly for at most three seconds, even if a director loops.
            internal bool Fast => Pending.IsRunning && Pending.ElapsedMilliseconds<3000 ||
                _motion.IsRunning && _motion.ElapsedMilliseconds<3000;
            internal bool TimeOnly;
            internal WidgetStatus? Last;

            internal void Set(WidgetStatus state)
            {
                if (Last == state) return;
                Last = state;
                Paint(state);
            }

            internal void Reset(WidgetStatus state)
            {
                Pending.Reset();
                _motion.Reset();
                TimeOnly = false;
                Set(state);
            }

            internal void Sent(bool entering)
            {
                Entering = entering;
                Pending.Restart();
                Set(entering ? WidgetStatus.Entering : WidgetStatus.Leaving);
            }

            internal void Sample(VizEngineClient viz)
            {
                if (Step.Operation == "ACTIVE")
                {
                    var active = viz.Send(Path+" GET").Trim();
                    Set(active=="1" ? WidgetStatus.Active : active=="0" ? WidgetStatus.Inactive : WidgetStatus.Error);
                    return;
                }

                // Viz 3 STATUS returns RUNNING|STOP, next keyframe time, current time.
                // Some engines only expose TIME. Remember this until the next session.
                string[] status = null;
                if (!TimeOnly)
                {
                    try { status = viz.Send(Path+"*STATUS GET").Split((char[])null,StringSplitOptions.RemoveEmptyEntries); }
                    catch (VizCommandException) { TimeOnly = true; }
                    if (status == null || status.Length < 3 || (status[0]!="RUNNING" && status[0]!="STOP"))
                        TimeOnly = true;
                }
                var raw = TimeOnly ? viz.Send(Path+"*TIME GET") : status[status.Length-1];
                if (!double.TryParse(raw.Trim(),NumberStyles.Float,CultureInfo.InvariantCulture,out var time) ||
                    time < 0 || double.IsNaN(time) || double.IsInfinity(time))
                {
                    Reset(WidgetStatus.Error);
                    return;
                }
                if (!TimeOnly && status[0]=="RUNNING")
                {
                    if (!_motion.IsRunning) _motion.Start();
                    if (Pending.IsRunning && Pending.ElapsedMilliseconds < 3000)
                        Set(Entering ? WidgetStatus.Entering : WidgetStatus.Leaving);
                    else Set(WidgetStatus.Moving);
                    return;
                }
                _motion.Reset();
                bool on = time > 0.01;
                // The first frame may still have the old time after a successful START/REVERSE.
                if (Pending.IsRunning && on != Entering && Pending.ElapsedMilliseconds < 3000)
                {
                    Set(Entering ? WidgetStatus.Entering : WidgetStatus.Leaving);
                    return;
                }
                Pending.Reset();
                Set(on ? WidgetStatus.OnAir : WidgetStatus.Closed);
            }
        }

        private readonly Dictionary<string,Signal> _signals = new Dictionary<string,Signal>();
        internal bool HasTransitions => _signals.Values.Any(s=>s.Fast);
        internal void Clear() => _signals.Clear();

        internal static PanelStep Source(PanelTile button)
        {
            if (button == null) return null;
            var enter = button.Steps.Where(IsControl).ToList();
            var leave = button.OutSteps.Where(IsControl).ToList();
            if (enter.Count == 1 && leave.Count == 1)
            {
                var a = enter[0];
                var b = leave[0];
                if (a.Operation == "HAZIR" && b.Operation == "HAZIR")
                {
                    if (a.Target == "LOGO VER" && b.Target == "LOGO AL")
                        return new PanelStep { Target=SceneConfig.DirectorLogo };
                    var g = PanelActions.Graphic(a.Target);
                    if (g != null && g.OutDirectors == null && g.InDirectors.Length == 1 &&
                        a.Target == g.Label+" VER" && b.Target == g.Label+" AL")
                        return new PanelStep { Target=g.InDirectors[0] };
                }
                if (a.Operation=="START" && b.Operation=="CONTINUE REVERSE" &&
                    a.Layer==b.Layer && a.Scene==b.Scene && a.Target==b.Target) return a;
            }
            if (enter.Count!=0 || leave.Count!=0) return null;
            var set = button.Steps.Where(s=>s.Operation=="ACTIVE" && !s.Read).ToList();
            var unset = button.OutSteps.Where(s=>s.Operation=="ACTIVE" && !s.Read).ToList();
            if (set.Count != 1 || unset.Count != 1 || set[0].Value!="1" || unset[0].Value!="0") return null;
            return set[0].Layer==unset[0].Layer && set[0].Scene==unset[0].Scene &&
                set[0].Target==unset[0].Target ? set[0] : null;
        }

        private static bool IsControl(PanelStep step) => step.Operation=="HAZIR" ||
            PanelActions.UsesLayer(step.Operation) && !PanelActions.Container(step.Operation);

        internal static PanelStep Source(WidgetPart part) =>
            part.Kind=="TOGGLE" ? part.Binding : Source(part.Action);

        // Sources come only from validated panel profiles. Duplicate widgets share one read.
        internal void Add(PanelStep source, Action<WidgetStatus> paint, bool preview)
        {
            if (source == null) { paint(WidgetStatus.Untracked); return; }
            if (preview) { paint(WidgetStatus.Preview); return; }
            string path = source.Layer + (source.Operation=="ACTIVE"
                ? "*TREE*$"+PanelActions.ContainerName(source.Target,source.Layer)+"*ACTIVE"
                : "*STAGE*DIRECTOR*"+source.Target);
            string key = source.Scene+"|"+path;
            if (!_signals.TryGetValue(key,out var signal))
                _signals.Add(key,signal=new Signal { Step=source, Path=path });
            signal.Paint += paint;
            paint(WidgetStatus.Unknown);
        }

        internal bool Sent(string command)
        {
            bool matched=false;
            foreach (var s in _signals.Values)
            {
                if (s.Step.Operation=="ACTIVE") continue;
                bool enter = command == s.Path+" START";
                if (!enter && command != s.Path+" CONTINUE REVERSE") continue;
                s.Sent(enter);
                matched=true;
            }
            return matched;
        }

        internal void Refresh(Broadcaster b, bool transitionsOnly=false, bool? mainReady=null)
        {
            if (_signals.Count==0) return;
            var checkedScenes = new Dictionary<string,bool>();
            foreach (var s in _signals.Values)
            {
                if (b==null || !b.Viz.IsConnected) { s.Reset(WidgetStatus.Offline); continue; }
                if (!b.Viz.IsLocal || mainReady==false) { s.Reset(WidgetStatus.Unknown); continue; }
                if (transitionsOnly && !s.Fast) continue;
                try
                {
                    string key=s.Step.Layer+"|"+s.Step.Scene;
                    if (!checkedScenes.TryGetValue(key,out bool valid))
                    {
                        valid=false;
                        if (!mainReady.HasValue) mainReady=b.LayerSceneName("MAIN_SCENE")==SceneConfig.SceneName;
                        if (mainReady==true)
                        {
                            try
                            {
                                if (s.Step.Layer!="MAIN_SCENE" || s.Step.Scene!=SceneConfig.SceneName)
                                    PanelActions.VerifyScene(b,s.Step);
                                valid=true;
                            }
                            catch (InvalidOperationException) { }
                        }
                        checkedScenes.Add(key,valid);
                    }
                    if (!valid) s.Reset(WidgetStatus.Unknown);
                    else s.Sample(b.Viz);
                }
                catch (VizException) { s.Reset(b.Viz.IsConnected ? WidgetStatus.Error : WidgetStatus.Offline); }
            }
        }
    }
}
