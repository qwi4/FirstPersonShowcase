using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SingleHistory.Domain.Interaction;
using SingleHistory.Infrastructure.Common;
using UnityEngine;
using Zenject;

namespace SingleHistory.Infrastructure.Player.Interaction
{
    public sealed class PlayerInteractorView : MonoBehaviour, IInteractor
    {
        [Header("References")]
        [SerializeField] private PlayerInteractionInputView _input;

        [Header("Config")]
        [SerializeField] private PlayerInteractionConfig _config;

        public event Action<string> HintChanged;

        public Transform Origin => _cameraTransform != null ? _cameraTransform : transform;

        private ICameraTransformProvider _cameraTransformProvider;
        private IInteractionFocusUseCase _focusUseCase;

        private Transform _cameraTransform;

        private InteractionRaycaster _raycaster;
        private IInteractable _current;
        private IHoldableInteractable _held;

        private CancellationTokenSource _cts;
        private bool _enabledInteraction = true;

        [Inject]
        private void Construct(ICameraTransformProvider cameraTransformProvider, IInteractionFocusUseCase focusUseCase)
        {
            _cameraTransformProvider = cameraTransformProvider;
            _focusUseCase = focusUseCase;
        }

        private void Awake()
        {
            if (_input == null || _config == null)
            {
                enabled = false;
                return;
            }

            _cameraTransform = _cameraTransformProvider != null ? _cameraTransformProvider.CameraTransform : null;

            _raycaster = new InteractionRaycaster(
                _config.Distance,
                _config.InteractionMask,
                _config.TriggerInteraction
            );
        }

        private void OnEnable()
        {
            _input.InteractPressed += OnInteractPressed;
            _input.DropPressed += OnDropPressed;

            _cts = new CancellationTokenSource();
            ScanLoopAsync(_cts.Token).Forget();
        }

        private void OnDisable()
        {
            _input.InteractPressed -= OnInteractPressed;
            _input.DropPressed -= OnDropPressed;

            if (_cts != null)
            {
                _cts.Cancel();
                _cts.Dispose();
                _cts = null;
            }

            _held = null;
            SetCurrent(null);
        }

        public void SetInteractionAllowed(bool allowed)
        {
            _enabledInteraction = allowed;
            if (!allowed)
            {
                _held = null;
                SetCurrent(null);
            }
        }

        private async UniTaskVoid ScanLoopAsync(CancellationToken token)
        {
            var interval = Mathf.Max(0.01f, _config.ScanIntervalSeconds);

            while (!token.IsCancellationRequested)
            {
                if (_cameraTransform == null && _cameraTransformProvider != null)
                    _cameraTransform = _cameraTransformProvider.CameraTransform;

                if (_enabledInteraction)
                    ScanAndUpdate();

                var delayMs = Mathf.Max(1, Mathf.RoundToInt(interval * 1000f));
                await UniTask.Delay(delayMs, DelayType.DeltaTime, PlayerLoopTiming.Update, token);
            }
        }

        private void ScanAndUpdate()
        {
            var found = _raycaster.TryGetTarget(Origin, out var target);
            SetCurrent(found ? target : null);
        }

        private void OnInteractPressed()
        {
            if (!_enabledInteraction)
                return;

            ScanAndUpdate();

            if (_current == null)
                return;

            if (_held != null)
                return;

            if (_current is IHoldableInteractable holdable)
            {
                if (holdable.TryPickup(this))
                    _held = holdable;

                return;
            }

            _current.Interact(this);
        }

        private void OnDropPressed()
        {
            if (!_enabledInteraction)
                return;

            if (_held == null)
                return;

            if (_held.TryDrop(this))
                _held = null;
        }

        private void SetCurrent(IInteractable next)
        {
            if (ReferenceEquals(_current, next))
                return;

            if (_current != null)
                _current.OnFocusExit(this);

            _current = next;

            if (_current != null)
                _current.OnFocusEnter(this);

            var hint = _current != null ? _current.Hint : string.Empty;

            HintChanged?.Invoke(hint);

            if (_current != null)
                _focusUseCase.SetFocused(_current);
            else
                _focusUseCase.ClearFocused();
        }
    }
}