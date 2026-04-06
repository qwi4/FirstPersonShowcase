using System;
using UnityEngine;
using UnityEngine.InputSystem;
using SingleHistory.Infrastructure.Player.Config;
using Zenject;

namespace SingleHistory.Infrastructure.Player.Input
{
    public sealed class PlayerInputView : MonoBehaviour
    {
        public event Action JumpPressed;
        public event Action<bool> SprintChanged;
        public event Action<bool> CrouchChanged;

        public Vector2 Move { get; private set; }

        private PlayerInputConfig _config;

        private InputAction _move;
        private InputAction _jump;
        private InputAction _sprint;
        private InputAction _crouch;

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

            var map = _config.Asset.FindActionMap(_config.ActionMapName, false);
            if (map == null)
            {
                enabled = false;
                return;
            }

            _move = map.FindAction(_config.MoveActionName, false);
            _jump = map.FindAction(_config.JumpActionName, false);
            _sprint = map.FindAction(_config.SprintActionName, false);
            _crouch = map.FindAction(_config.CrouchActionName, false);
        }

        private void OnEnable()
        {
            _move?.Enable();

            if (_jump != null)
            {
                _jump.Enable();
                _jump.performed += OnJumpPerformed;
            }

            if (_sprint != null)
            {
                _sprint.Enable();
                _sprint.started += OnSprintStarted;
                _sprint.canceled += OnSprintCanceled;
            }

            if (_crouch != null)
            {
                _crouch.Enable();
                _crouch.started += OnCrouchStarted;
                _crouch.canceled += OnCrouchCanceled;
            }
        }

        private void OnDisable()
        {
            if (_jump != null) _jump.performed -= OnJumpPerformed;

            if (_sprint != null)
            {
                _sprint.started -= OnSprintStarted;
                _sprint.canceled -= OnSprintCanceled;
            }

            if (_crouch != null)
            {
                _crouch.started -= OnCrouchStarted;
                _crouch.canceled -= OnCrouchCanceled;
            }

            _move?.Disable();
            _jump?.Disable();
            _sprint?.Disable();
            _crouch?.Disable();

            Move = Vector2.zero;
        }

        private void Update()
        {
            Move = _move != null ? _move.ReadValue<Vector2>() : Vector2.zero;
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            JumpPressed?.Invoke();
        }

        private void OnSprintStarted(InputAction.CallbackContext context)
        {
            SprintChanged?.Invoke(true);
        }

        private void OnSprintCanceled(InputAction.CallbackContext context)
        {
            SprintChanged?.Invoke(false);
        }

        private void OnCrouchStarted(InputAction.CallbackContext context)
        {
            CrouchChanged?.Invoke(true);
        }

        private void OnCrouchCanceled(InputAction.CallbackContext context)
        {
            CrouchChanged?.Invoke(false);
        }
    }
}