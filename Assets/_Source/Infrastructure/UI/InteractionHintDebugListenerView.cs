using System;
using R3;
using SingleHistory.Domain.Interaction;
using TMPro;
using UnityEngine;
using Zenject;

namespace SingleHistory.Infrastructure.UI
{
    public sealed class InteractionHintDebugListenerView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _hintText;
        
        private IInteractionHintReader _reader;
        private IDisposable _subscription;

        [Inject]
        private void Construct(IInteractionHintReader reader)
        {
            _reader = reader;
        }

        private void OnEnable()
        {
            _subscription = _reader.Hint.Subscribe(OnHintChanged);
        }

        private void OnDisable()
        {
            _subscription?.Dispose();
            _subscription = null;
        }

        private void OnHintChanged(string hint)
        {
            if (string.IsNullOrWhiteSpace(hint))
                _hintText.text = string.Empty;
            else
                _hintText.text = hint;
        }
    }
}