namespace Template.Traps.Core
{
    public sealed partial class Trap
    {
        public bool Connect(ILink link)
        {
            if (link == null || link.Source == null
                             || !ReferenceEquals(link.Receiver, this) || _links.Contains(link))
            {
                return false;
            }

            var rule = _config.LinkRule;
            if (rule == null || _links.Count >= rule.MaxLinks)
            {
                return false;
            }

            var source = link.Source;
            if (!_sources.ContainsKey(source))
            {
                _sources[source] = new SourceState { IsOn = source.IsOn };
                source.SignalChanged += OnSignal;
            }

            _links.Add(link);
            EvaluateLinks();
            return true;
        }

        public void Disconnect(ILink link)
        {
            if (link == null || !_links.Remove(link))
            {
                return;
            }

            var source = link.Source;
            foreach (var remaining in _links)
            {
                if (ReferenceEquals(remaining.Source, source))
                {
                    return;
                }
            }

            source.SignalChanged -= OnSignal;
            _sources.Remove(source);
            EvaluateLinks();
        }

        public void OnSignal(SignalChangedEvent signal)
        {
            if (signal.Source == null || !_sources.TryGetValue(signal.Source, out var state))
            {
                return;
            }

            state.IsOn = signal.IsOn;

            if (state.LastTick == _tick)
            {
                _linksDirty = true;
                return;
            }

            state.LastTick = _tick;
            EvaluateLinks();
        }

        private bool AreLinksSatisfied()
        {
            var rule = _config.LinkRule;
            if (rule == null || _sources.Count == 0)
            {
                return false;
            }

            var active = 0;
            foreach (var pair in _sources)
            {
                if (pair.Value.IsOn)
                {
                    active++;
                }
            }

            return rule.ShouldFire(active, _sources.Count);
        }

        private void EvaluateLinks()
        {
            var satisfied = AreLinksSatisfied();
            if (satisfied == _linksSatisfied)
            {
                return;
            }

            _linksSatisfied = satisfied;
            if (satisfied)
            {
                TryTrigger();
            }
        }
    }
}
