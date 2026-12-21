using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HaberturkAnakumandaTicker.Models;

namespace HaberturkAnakumandaTicker.Viz
{
    // Aynı aktif kayıt yeniden VER tetiklemez. AL yalnızca dinleyicinin verdiği içerik içindir.
    internal sealed class NewscastListener
    {
        private readonly Dictionary<MessageType, List<TickerMessage>> _seen =
            new Dictionary<MessageType, List<TickerMessage>>();
        private readonly HashSet<MessageType> _owned = new HashSet<MessageType>();

        internal void ForgetOwner(string source)
        {
            _owned.RemoveWhere(t => SceneConfig.For(t).ElementSource == source);
        }

        internal void Recheck()
        {
            foreach (var type in _seen.Keys.ToList()) _seen[type] = new List<TickerMessage>();
        }

        internal void CheckSources(Func<MessageType, bool> hasData)
        {
            foreach (var type in _owned)
                if (!hasData(type)) _seen[type] = new List<TickerMessage>();
        }

        internal async Task ApplyAsync(Dictionary<MessageType, List<TickerMessage>> active,
            Func<MessageType, List<TickerMessage>, Task> publish, Func<MessageType, Task> remove,
            Func<bool> canContinue)
        {
            foreach (var type in _seen.Keys.Where(t => !active.ContainsKey(t)).ToList())
            {
                if (!canContinue()) return;
                if (active.Keys.Any(t => SceneConfig.For(t).Layer == SceneConfig.For(type).Layer)) continue;
                if (_owned.Contains(type)) await remove(type);
                _owned.Remove(type);
                _seen.Remove(type);
            }
            foreach (var pair in active)
            {
                if (!canContinue()) return;
                List<TickerMessage> old;
                if (_seen.TryGetValue(pair.Key, out old) && old.Count == pair.Value.Count &&
                    old.Zip(pair.Value, (a,b) => a.MatchesContent(b)).All(equal => equal)) continue;
                await publish(pair.Key, pair.Value);
                if (!canContinue()) return;
                foreach (var previous in _seen.Keys.Where(t => t != pair.Key &&
                    SceneConfig.For(t).Layer == SceneConfig.For(pair.Key).Layer).ToList())
                {
                    _seen.Remove(previous);
                    _owned.Remove(previous);
                }
                _seen[pair.Key] = pair.Value;
                _owned.Add(pair.Key);
            }
        }
    }
}
