using System;
using System.Reflection;
using Unity.Cinemachine;
using UnityEngine;
using SingleHistory.Infrastructure.Common;
using SingleHistory.Infrastructure.Player.Config;
using SingleHistory.Infrastructure.Player.Input;
using TriInspector;
using Zenject;

namespace SingleHistory.Infrastructure.Player.Movement
{
    public sealed class PlayerMovementView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterController _characterController;
        [SerializeField] private Transform _visualRoot;
        [SerializeField] private Transform _cameraTarget;
        [SerializeField] private PlayerInputView _input;

        [Header("Cinemachine")]
        [SerializeField] private CinemachineInputAxisController _cinemachineInputAxisController;
        [SerializeField] private string[] _lookAxisNameFilters = { "Look", "Pan", "Tilt", "Yaw", "Pitch" };

        [Header("Config")]
        [SerializeField] private PlayerMovementConfig _config;

        [Header("Height")]
        [SerializeField] private bool _keepBottomOnHeightChange = true;

        public event Action<float, float> LookSensitivityChanged;

        private Transform _cameraTransform;
        private ICameraTransformProvider _cameraTransformProvider;

        private Vector3 _horizontalVelocity;
        private float _verticalVelocity;

        private bool _isSprinting;
        private bool _wantsCrouch;

        private float _coyoteTimer;
        private float _jumpBufferedUntil;

        private float _currentHeight;
        private float _targetHeight;

        private Vector3 _visualLocalPosition;
        private Vector3 _cameraTargetLocalPosition;

        private bool _sprintAllowed = true;
        private bool _jumpAllowed = true;
        private bool _crouchAllowed = true;
        
        private bool _movementAllowedByRules = true;
        private bool _movementAllowedByActivation = true;

        private bool _initialized;

        private float _lookSensitivityX;
        private float _lookSensitivityY;
        private bool _invertLookY;

        public float LookSensitivityX => _lookSensitivityX;
        public float LookSensitivityY => _lookSensitivityY;
        public bool InvertLookY => _invertLookY;
        public bool IsMovementAllowed => _movementAllowedByRules && _movementAllowedByActivation;

        [Inject]
        private void Construct(ICameraTransformProvider cameraTransformProvider)
        {
            _cameraTransformProvider = cameraTransformProvider;
        }

        private void Awake()
        {
            if (_characterController == null || _input == null || _config == null)
            {
                enabled = false;
                return;
            }

            _cameraTransform = _cameraTransformProvider != null ? _cameraTransformProvider.CameraTransform : null;

            var standingHeight = Mathf.Max(0.5f, _config.StandingHeight);
            var crouchHeight = Mathf.Clamp(_config.CrouchHeight, 0.3f, standingHeight);

            _currentHeight = standingHeight;
            _targetHeight = standingHeight;

            ApplyControllerDimensionsInitial(_currentHeight);
            _initialized = true;

            if (_visualRoot != null) _visualLocalPosition = _visualRoot.localPosition;
            if (_cameraTarget != null) _cameraTargetLocalPosition = _cameraTarget.localPosition;

            ApplyVisualOffsetsInstant(standingHeight, crouchHeight);

            _invertLookY = _config.InvertLookY;

            _lookSensitivityX = ClampSensitivityMagnitude(_config.LookSensitivityX);
            _lookSensitivityY = ClampSensitivityMagnitude(_config.LookSensitivityY);

            ApplyLookSensitivityToCinemachine();
            LookSensitivityChanged?.Invoke(_lookSensitivityX, GetAppliedLookY());
        }

        private void OnEnable()
        {
            _input.JumpPressed += OnJumpPressed;
            _input.SprintChanged += OnSprintChanged;
            _input.CrouchChanged += OnCrouchChanged;
        }

        private void OnDisable()
        {
            _input.JumpPressed -= OnJumpPressed;
            _input.SprintChanged -= OnSprintChanged;
            _input.CrouchChanged -= OnCrouchChanged;
        }

        private void Update()
        {
            if (!IsMovementAllowed)
            {
                _horizontalVelocity = Vector3.zero;
                _verticalVelocity = -_config.GroundedStickForce;
                return;
            }

            if (_cameraTransform == null && _cameraTransformProvider != null)
                _cameraTransform = _cameraTransformProvider.CameraTransform;

            var dt = Time.deltaTime;

            UpdateGrounding(dt);
            UpdateCrouch(dt);
            UpdateJumpAndGravity(dt);
            UpdateMovement(dt);
        }

        public void ActivatePlayer()
        {
            _movementAllowedByActivation = true;

            if (_cinemachineInputAxisController != null)
                _cinemachineInputAxisController.enabled = true;
        }

        public void DeactivatePlayer()
        {
            _movementAllowedByActivation = false;

            _horizontalVelocity = Vector3.zero;
            _verticalVelocity = -_config.GroundedStickForce;

            _isSprinting = false;
            _wantsCrouch = false;
            _jumpBufferedUntil = -1f;

            if (_cinemachineInputAxisController != null)
                _cinemachineInputAxisController.enabled = false;
        }
        
        public void SetSprintAllowed(bool allowed)
        {
            _sprintAllowed = allowed;
            if (!allowed) _isSprinting = false;
        }

        public void SetJumpAllowed(bool allowed)
        {
            _jumpAllowed = allowed;
            if (!allowed) _jumpBufferedUntil = -1f;
        }

        public void SetCrouchAllowed(bool allowed)
        {
            _crouchAllowed = allowed;
            if (!allowed) _wantsCrouch = false;
        }

        public void SetMovementAllowed(bool allowed)
        {
            _movementAllowedByRules = allowed;
        }

        public void ForceStopSprint()
        {
            _isSprinting = false;
        }

        public void ForceStandUp()
        {
            _wantsCrouch = false;
        }

        public void SetInvertLookY(bool invert)
        {
            if (_invertLookY == invert) return;

            _invertLookY = invert;
            ApplyLookSensitivityToCinemachine();
            LookSensitivityChanged?.Invoke(_lookSensitivityX, GetAppliedLookY());
        }

        public void ToggleInvertLookY()
        {
            SetInvertLookY(!_invertLookY);
        }

        [Button]
        public void SetLookSensitivity(float value)
        {
            SetLookSensitivityX(value);
            SetLookSensitivityY(value);
        }

        public void SetLookSensitivityX(float value)
        {
            var clamped = ClampSensitivityMagnitude(value);
            if (Mathf.Abs(_lookSensitivityX - clamped) < 0.0001f) return;

            _lookSensitivityX = clamped;
            ApplyLookSensitivityToCinemachine();
            LookSensitivityChanged?.Invoke(_lookSensitivityX, GetAppliedLookY());
        }

        public void SetLookSensitivityY(float value)
        {
            var clamped = ClampSensitivityMagnitude(value);
            if (Mathf.Abs(_lookSensitivityY - clamped) < 0.0001f) return;

            _lookSensitivityY = clamped;
            ApplyLookSensitivityToCinemachine();
            LookSensitivityChanged?.Invoke(_lookSensitivityX, GetAppliedLookY());
        }

        public void SetLookSensitivityNormalized(float normalized01)
        {
            SetLookSensitivityXNormalized(normalized01);
            SetLookSensitivityYNormalized(normalized01);
        }

        public void SetLookSensitivityXNormalized(float normalized01)
        {
            var value = Mathf.Lerp(_config.LookSensitivityMin, _config.LookSensitivityMax, Mathf.Clamp01(normalized01));
            SetLookSensitivityX(value);
        }

        public void SetLookSensitivityYNormalized(float normalized01)
        {
            var value = Mathf.Lerp(_config.LookSensitivityMin, _config.LookSensitivityMax, Mathf.Clamp01(normalized01));
            SetLookSensitivityY(value);
        }

        private float GetAppliedLookY()
        {
            return _invertLookY ? -_lookSensitivityY : _lookSensitivityY;
        }

        private float ClampSensitivityMagnitude(float value)
        {
            var min = Mathf.Max(0.0001f, _config.LookSensitivityMin);
            var max = Mathf.Max(min, _config.LookSensitivityMax);
            return Mathf.Clamp(Mathf.Abs(value), min, max);
        }

        private void ApplyLookSensitivityToCinemachine()
        {
            if (_cinemachineInputAxisController == null)
                return;

            _cinemachineInputAxisController.SynchronizeControllers();

            var controllers = _cinemachineInputAxisController.Controllers;
            if (controllers == null)
                return;

            for (var i = 0; i < controllers.Count; i++)
            {
                var axis = controllers[i];
                if (!IsLookAxis(axis.Name))
                    continue;

                var gain = GetGainForAxisName(axis.Name);

                if (axis.Input != null)
                {
                    axis.Input.LegacyGain = gain;
                    TrySetFloatMember(axis.Input, "Gain", gain);
                }

                TrySetFloatMember(axis, "Gain", gain);
            }
        }

        private bool IsLookAxis(string axisName)
        {
            if (string.IsNullOrWhiteSpace(axisName))
                return true;

            if (_lookAxisNameFilters == null || _lookAxisNameFilters.Length == 0)
                return true;

            for (var i = 0; i < _lookAxisNameFilters.Length; i++)
            {
                var key = _lookAxisNameFilters[i];
                if (string.IsNullOrWhiteSpace(key))
                    continue;

                if (axisName.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            return false;
        }

        private float GetGainForAxisName(string axisName)
        {
            if (string.IsNullOrWhiteSpace(axisName))
                return _lookSensitivityX;

            var isVertical =
                axisName.IndexOf("Y", StringComparison.OrdinalIgnoreCase) >= 0 ||
                axisName.IndexOf("Tilt", StringComparison.OrdinalIgnoreCase) >= 0 ||
                axisName.IndexOf("Pitch", StringComparison.OrdinalIgnoreCase) >= 0 ||
                axisName.IndexOf("Vertical", StringComparison.OrdinalIgnoreCase) >= 0;

            if (isVertical)
                return _invertLookY ? -_lookSensitivityY : _lookSensitivityY;

            return _lookSensitivityX;
        }

        private static void TrySetFloatMember(object target, string memberName, float value)
        {
            if (target == null) return;

            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            var field = target.GetType().GetField(memberName, flags);
            if (field != null && field.FieldType == typeof(float))
            {
                field.SetValue(target, value);
                return;
            }

            var property = target.GetType().GetProperty(memberName, flags);
            if (property != null && property.PropertyType == typeof(float) && property.CanWrite)
            {
                property.SetValue(target, value);
            }
        }

        private void OnJumpPressed()
        {
            if (!_movementAllowedByActivation) return;
            if (!_jumpAllowed) return;
            _jumpBufferedUntil = Time.time + _config.JumpBufferTime;
        }

        private void OnSprintChanged(bool value)
        {
            if (!_movementAllowedByActivation)
            {
                _isSprinting = false;
                return;
            }

            if (!_sprintAllowed)
            {
                _isSprinting = false;
                return;
            }

            _isSprinting = value;
        }

        private void OnCrouchChanged(bool value)
        {
            if (!_movementAllowedByActivation)
            {
                _wantsCrouch = false;
                return;
            }

            if (!_crouchAllowed)
            {
                _wantsCrouch = false;
                return;
            }

            _wantsCrouch = value;
        }

        private void UpdateGrounding(float dt)
        {
            var grounded = IsGrounded();
            _coyoteTimer = grounded ? _config.CoyoteTime : Mathf.Max(0f, _coyoteTimer - dt);

            if (grounded && _verticalVelocity < 0f)
                _verticalVelocity = -_config.GroundedStickForce;
        }

        private void UpdateCrouch(float dt)
        {
            var standingHeight = Mathf.Max(0.5f, _config.StandingHeight);
            var crouchHeight = Mathf.Clamp(_config.CrouchHeight, 0.3f, standingHeight);

            var wantsStand = !_wantsCrouch;
            if (wantsStand && !CanStandUp(standingHeight))
                _wantsCrouch = true;

            _targetHeight = _wantsCrouch ? crouchHeight : standingHeight;
            _currentHeight = ExpDamp(_currentHeight, _targetHeight, _config.CrouchSmooth, dt);

            ApplyControllerDimensionsRuntime(_currentHeight);
            ApplyVisualOffsets(dt, standingHeight, crouchHeight);
        }

        private void UpdateJumpAndGravity(float dt)
        {
            if (_jumpAllowed && Time.time <= _jumpBufferedUntil && _coyoteTimer > 0f && !_wantsCrouch)
            {
                _jumpBufferedUntil = -1f;
                _coyoteTimer = 0f;

                var jumpVelocity = Mathf.Sqrt(2f * _config.Gravity * Mathf.Max(0f, _config.JumpHeight));
                _verticalVelocity = jumpVelocity;
            }

            _verticalVelocity -= _config.Gravity * dt;
        }

        private void UpdateMovement(float dt)
        {
            var moveWorld = GetMoveWorldDirection(_input.Move);
            var speed = GetSpeed();

            var desiredHorizontal = moveWorld * speed;
            var accel = desiredHorizontal.sqrMagnitude > 0.0001f ? _config.Acceleration : _config.Deceleration;

            _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, desiredHorizontal, accel * dt);

            var velocity = _horizontalVelocity + Vector3.up * _verticalVelocity;
            _characterController.Move(velocity * dt);
        }

        private float GetSpeed()
        {
            var speed = _config.MoveSpeed;

            if (_wantsCrouch)
                speed *= _config.CrouchMultiplier;
            else if (_isSprinting)
                speed *= _config.SprintMultiplier;

            return speed;
        }

        private Vector3 GetMoveWorldDirection(Vector2 input)
        {
            if (input.sqrMagnitude < 0.0001f)
                return Vector3.zero;

            var basis = _cameraTransform != null ? _cameraTransform : transform;

            var forward = basis.forward;
            var right = basis.right;

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();

            var dir = right * input.x + forward * input.y;
            if (dir.sqrMagnitude > 1f) dir.Normalize();

            return dir;
        }

        private bool IsGrounded()
        {
            var centerWorld = transform.position + _characterController.center;
            var radius = _characterController.radius * _config.GroundCheckRadiusScale;

            var halfHeight = Mathf.Max(_characterController.height * 0.5f, radius);
            var castDistance = Mathf.Max(0.01f, halfHeight - radius + _config.GroundCheckDistance);

            return Physics.SphereCast(
                centerWorld,
                radius,
                Vector3.down,
                out _,
                castDistance,
                _config.GroundMask,
                QueryTriggerInteraction.Ignore
            );
        }

        private bool CanStandUp(float standingHeight)
        {
            var radius = _characterController.radius * _config.GroundCheckRadiusScale;

            var current = Mathf.Max(_characterController.height, radius * 2f);
            var target = Mathf.Max(standingHeight, radius * 2f);

            if (target <= current + 0.001f)
                return true;

            var extra = target - current;

            var centerWorld = transform.position + _characterController.center;
            var halfCurrent = current * 0.5f;

            var castStart = centerWorld + Vector3.up * (halfCurrent - radius);
            var castDistance = extra + 0.02f;

            return !Physics.SphereCast(
                castStart,
                radius,
                Vector3.up,
                out _,
                castDistance,
                _config.GroundMask,
                QueryTriggerInteraction.Ignore
            );
        }

        private void ApplyControllerDimensionsInitial(float height)
        {
            height = Mathf.Max(0.5f, height);
            _characterController.height = height;
            _characterController.center = new Vector3(0f, height * 0.5f, 0f);
        }

        private void ApplyControllerDimensionsRuntime(float height)
        {
            height = Mathf.Max(0.5f, height);

            if (Mathf.Abs(_characterController.height - height) < 0.001f)
                return;

            if (!_keepBottomOnHeightChange || !_initialized)
            {
                _characterController.height = height;
                _characterController.center = new Vector3(0f, height * 0.5f, 0f);
                return;
            }

            var oldCenterY = _characterController.center.y;
            var oldHeight = _characterController.height;
            var bottomY = transform.position.y + oldCenterY - oldHeight * 0.5f;

            _characterController.height = height;
            _characterController.center = new Vector3(0f, height * 0.5f, 0f);

            var newCenterY = _characterController.center.y;
            var newHeight = _characterController.height;
            var newPositionY = bottomY - newCenterY + newHeight * 0.5f;

            transform.position = new Vector3(transform.position.x, newPositionY, transform.position.z);
        }

        private void ApplyVisualOffsetsInstant(float standingHeight, float crouchHeight)
        {
            var t = Mathf.InverseLerp(crouchHeight, standingHeight, _currentHeight);

            var targetVisualY = Mathf.Lerp(_config.CrouchVisualY, _config.StandingVisualY, t);
            var targetCameraY = Mathf.Lerp(_config.CrouchCameraY, _config.StandingCameraY, t);

            if (_visualRoot != null)
            {
                _visualLocalPosition = _visualRoot.localPosition;
                _visualLocalPosition.y = targetVisualY;
                _visualRoot.localPosition = _visualLocalPosition;
            }

            if (_cameraTarget != null)
            {
                _cameraTargetLocalPosition = _cameraTarget.localPosition;
                _cameraTargetLocalPosition.y = targetCameraY;
                _cameraTarget.localPosition = _cameraTargetLocalPosition;
            }
        }

        private void ApplyVisualOffsets(float dt, float standingHeight, float crouchHeight)
        {
            var t = Mathf.InverseLerp(crouchHeight, standingHeight, _currentHeight);

            var targetVisualY = Mathf.Lerp(_config.CrouchVisualY, _config.StandingVisualY, t);
            var targetCameraY = Mathf.Lerp(_config.CrouchCameraY, _config.StandingCameraY, t);

            if (_visualRoot != null)
            {
                _visualLocalPosition.y = ExpDamp(_visualLocalPosition.y, targetVisualY, _config.CrouchSmooth, dt);
                _visualRoot.localPosition = _visualLocalPosition;
            }

            if (_cameraTarget != null)
            {
                _cameraTargetLocalPosition.y = ExpDamp(_cameraTargetLocalPosition.y, targetCameraY, _config.CrouchSmooth, dt);
                _cameraTarget.localPosition = _cameraTargetLocalPosition;
            }
        }

        private static float ExpDamp(float current, float target, float smooth, float dt)
        {
            if (smooth <= 0f) return target;
            var k = 1f - Mathf.Exp(-smooth * dt);
            return Mathf.Lerp(current, target, k);
        }
    }
}