using System;
using R3;
using SingleHistory.Domain.Interaction;

namespace SingleHistory.Application.Interaction
{
    public sealed class InteractionHintService : IInteractionHintService, IDisposable
    {
        private readonly ReactiveProperty<string> _hint;
        private readonly ReactiveProperty<bool> _hasTarget;

        public ReadOnlyReactiveProperty<string> Hint => _hint;
        public ReadOnlyReactiveProperty<bool> HasTarget => _hasTarget;

        public InteractionHintService()
        {
            _hint = new ReactiveProperty<string>(string.Empty);
            _hasTarget = new ReactiveProperty<bool>(false);
        }

        public void SetHint(string hint)
        {
            var value = hint ?? string.Empty;
            _hint.Value = value;
            _hasTarget.Value = !string.IsNullOrWhiteSpace(value);
        }

        public void Clear()
        {
            _hint.Value = string.Empty;
            _hasTarget.Value = false;
        }

        public void Dispose()
        {
            _hint.Dispose();
            _hasTarget.Dispose();
        }
    }
}