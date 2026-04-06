using System;
using SingleHistory.Infrastructure.Player.Config;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace SingleHistory.Infrastructure.Player.Interaction
{
    public sealed class PlayerInteractionInputView : MonoBehaviour
    {
        public event Action InteractPressed;
        public event Action DropPressed;

        private PlayerInputConfig _config;

        private InputActionAsset _assetInstance;
        private InputActionMap _map;
        private InputAction _interact;
        private InputAction _drop;

        private bool _initialized;
        private bool _subscribed;

        [Inject]
        private void Construct(PlayerInputConfig config)
        {
            _config = config;
        }

        private void Awake()
        {
            if (_config == null || _config.Asset == null)
            {
                enabled = false;
                return;
            }

            _assetInstance = Instantiate(_config.Asset);

            _map = _assetInstance.FindActionMap(_config.ActionMapName, true);
            if (_map == null)
            {
                enabled = false;
                return;
            }

            _interact = _map.FindAction(_config.InteractActionName, true);
            _drop = _map.FindAction(_config.DropActionName, true);

            if (_interact == null || _drop == null)
            {
                enabled = false;
                return;
            }

            _initialized = true;
        }

        private void OnEnable()
        {
            if (!_initialized)
                return;

            if (!_map.enabled)
                _map.Enable();

            if (!_subscribed)
            {
                _interact.performed += OnInteractPerformed;
                _drop.performed += OnDropPerformed;
                _subscribed = true;
            }
        }

        private void OnDisable()
        {
            if (!_initialized)
                return;

            if (_subscribed)
            {
                _interact.performed -= OnInteractPerformed;
                _drop.performed -= OnDropPerformed;
                _subscribed = false;
            }

            if (_map != null && _map.enabled)
                _map.Disable();
        }

        private void OnDestroy()
        {
            if (_assetInstance != null)
                Destroy(_assetInstance);
        }

        private void OnInteractPerformed(InputAction.CallbackContext _)
        {
            InteractPressed?.Invoke();
        }

        private void OnDropPerformed(InputAction.CallbackContext _)
        {
            DropPressed?.Invoke();
        }
    }
}