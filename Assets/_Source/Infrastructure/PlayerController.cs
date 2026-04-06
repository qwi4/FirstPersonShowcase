using UnityEngine;
using UnityEngine.InputSystem;

namespace SingleHistory.Infrastructure
{
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterController _characterController;
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private Transform _visualRoot;
        [SerializeField] private Transform _cameraTarget;

        [Header("Input")]
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField] private InputActionReference _jumpAction;
        [SerializeField] private InputActionReference _sprintAction;
        [SerializeField] private InputActionReference _crouchAction;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float _moveSpeed = 5f;
        [SerializeField, Min(1f)] private float _sprintMultiplier = 1.8f;
        [SerializeField, Range(0.1f, 1f)] private float _crouchMultiplier = 0.5f;
        [SerializeField, Min(0f)] private float _acceleration = 22f;
        [SerializeField, Min(0f)] private float _deceleration = 26f;

        [Header("Jump")]
        [SerializeField, Min(0f)] private float _jumpHeight = 1.1f;
        [SerializeField, Min(0f)] private float _gravity = 25f;
        [SerializeField, Min(0f)] private float _coyoteTime = 0.1f;
        [SerializeField, Min(0f)] private float _jumpBufferTime = 0.1f;
        [SerializeField, Min(0f)] private float _groundedStickForce = 2f;

        [Header("Ground Check")]
        [SerializeField] private LayerMask _groundMask = ~0;
        [SerializeField, Min(0.01f)] private float _groundCheckDistance = 0.15f;
        [SerializeField, Range(0.5f, 1f)] private float _groundCheckRadiusScale = 0.95f;

        [Header("Crouch")]
        [SerializeField, Min(0.5f)] private float _standingHeight = 1.8f;
        [SerializeField, Min(0.3f)] private float _crouchHeight = 1.0f;
        [SerializeField, Min(1f)] private float _crouchSmooth = 12f;

        [Header("Visual Offsets")]
        [SerializeField, Min(0f)] private float _standingVisualY = 0.9f;
        [SerializeField, Min(0f)] private float _crouchVisualY = 0.55f;
        [SerializeField, Min(0f)] private float _standingCameraY = 1.6f;
        [SerializeField, Min(0f)] private float _crouchCameraY = 1.15f;

        private Vector2 _moveInput;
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

        private void Awake()
        {
            if (_characterController == null || _cameraTransform == null)
            {
                enabled = false;
                return;
            }

            _standingHeight = Mathf.Max(0.5f, _standingHeight);
            _crouchHeight = Mathf.Clamp(_crouchHeight, 0.3f, _standingHeight);

            _currentHeight = _standingHeight;
            _targetHeight = _standingHeight;

            ApplyControllerDimensions(_currentHeight);
            CacheLocalPositions();

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnEnable()
        {
            EnableAction(_moveAction);
            EnableAction(_jumpAction);
            EnableAction(_sprintAction);
            EnableAction(_crouchAction);

            if (_jumpAction != null) _jumpAction.action.performed += OnJumpPerformed;

            if (_sprintAction != null)
            {
                _sprintAction.action.performed += OnSprintPerformed;
                _sprintAction.action.canceled += OnSprintCanceled;
            }

            if (_crouchAction != null)
            {
                _crouchAction.action.performed += OnCrouchPerformed;
                _crouchAction.action.canceled += OnCrouchCanceled;
            }
        }

        private void OnDisable()
        {
            if (_jumpAction != null) _jumpAction.action.performed -= OnJumpPerformed;

            if (_sprintAction != null)
            {
                _sprintAction.action.performed -= OnSprintPerformed;
                _sprintAction.action.canceled -= OnSprintCanceled;
            }

            if (_crouchAction != null)
            {
                _crouchAction.action.performed -= OnCrouchPerformed;
                _crouchAction.action.canceled -= OnCrouchCanceled;
            }

            DisableAction(_moveAction);
            DisableAction(_jumpAction);
            DisableAction(_sprintAction);
            DisableAction(_crouchAction);
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            ReadInput();
            UpdateGrounding(dt);
            UpdateCrouch(dt);
            UpdateJumpAndGravity(dt);
            UpdateMovement(dt);
        }

        private void ReadInput()
        {
            if (_moveAction != null)
                _moveInput = _moveAction.action.ReadValue<Vector2>();
            else
                _moveInput = Vector2.zero;
        }

        private void UpdateGrounding(float dt)
        {
            bool grounded = IsGrounded();

            if (grounded)
                _coyoteTimer = _coyoteTime;
            else
                _coyoteTimer = Mathf.Max(0f, _coyoteTimer - dt);

            if (grounded && _verticalVelocity < 0f)
                _verticalVelocity = -_groundedStickForce;
        }

        private void UpdateCrouch(float dt)
        {
            bool wantsStand = !_wantsCrouch;
            if (wantsStand && !CanStandUp())
                _wantsCrouch = true;

            _targetHeight = _wantsCrouch ? _crouchHeight : _standingHeight;
            _currentHeight = ExpDamp(_currentHeight, _targetHeight, _crouchSmooth, dt);

            ApplyControllerDimensions(_currentHeight);
            ApplyVisualOffsets(dt);
        }

        private void UpdateJumpAndGravity(float dt)
        {
            if (Time.time <= _jumpBufferedUntil && _coyoteTimer > 0f && !_wantsCrouch)
            {
                _jumpBufferedUntil = -1f;
                _coyoteTimer = 0f;

                float jumpVelocity = Mathf.Sqrt(2f * _gravity * Mathf.Max(0f, _jumpHeight));
                _verticalVelocity = jumpVelocity;
            }

            _verticalVelocity -= _gravity * dt;
        }

        private void UpdateMovement(float dt)
        {
            Vector3 moveWorld = GetMoveWorldDirection(_moveInput);
            float speed = GetSpeed();

            Vector3 desiredHorizontal = moveWorld * speed;

            float accel = desiredHorizontal.sqrMagnitude > 0.0001f ? _acceleration : _deceleration;
            _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, desiredHorizontal, accel * dt);

            Vector3 velocity = _horizontalVelocity + Vector3.up * _verticalVelocity;
            _characterController.Move(velocity * dt);
        }

        private float GetSpeed()
        {
            float speed = _moveSpeed;

            if (_wantsCrouch)
                speed *= _crouchMultiplier;
            else if (_isSprinting)
                speed *= _sprintMultiplier;

            return speed;
        }

        private Vector3 GetMoveWorldDirection(Vector2 input)
        {
            if (input.sqrMagnitude < 0.0001f)
                return Vector3.zero;

            Vector3 forward = _cameraTransform.forward;
            Vector3 right = _cameraTransform.right;

            forward.y = 0f;
            right.y = 0f;

            forward.Normalize();
            right.Normalize();

            Vector3 dir = right * input.x + forward * input.y;
            if (dir.sqrMagnitude > 1f) dir.Normalize();

            return dir;
        }

        private bool IsGrounded()
        {
            Vector3 centerWorld = transform.position + _characterController.center;
            float radius = _characterController.radius * _groundCheckRadiusScale;

            float halfHeight = Mathf.Max(_characterController.height * 0.5f, radius);
            float castDistance = Mathf.Max(0.01f, halfHeight - radius + _groundCheckDistance);

            return Physics.SphereCast(
                centerWorld,
                radius,
                Vector3.down,
                out _,
                castDistance,
                _groundMask,
                QueryTriggerInteraction.Ignore
            );
        }

        private bool CanStandUp()
        {
            float radius = _characterController.radius * _groundCheckRadiusScale;

            float current = Mathf.Max(_characterController.height, radius * 2f);
            float target = Mathf.Max(_standingHeight, radius * 2f);

            if (target <= current + 0.001f)
                return true;

            float extra = target - current;

            Vector3 centerWorld = transform.position + _characterController.center;
            float halfCurrent = current * 0.5f;

            Vector3 castStart = centerWorld + Vector3.up * (halfCurrent - radius);
            float castDistance = extra + 0.02f;

            return !Physics.SphereCast(
                castStart,
                radius,
                Vector3.up,
                out _,
                castDistance,
                _groundMask,
                QueryTriggerInteraction.Ignore
            );
        }

        private void ApplyControllerDimensions(float height)
        {
            height = Mathf.Max(0.5f, height);

            _characterController.height = height;
            _characterController.center = new Vector3(0f, height * 0.5f, 0f);
        }

        private void CacheLocalPositions()
        {
            if (_visualRoot != null) _visualLocalPosition = _visualRoot.localPosition;
            if (_cameraTarget != null) _cameraTargetLocalPosition = _cameraTarget.localPosition;
        }

        private void ApplyVisualOffsets(float dt)
        {
            float t = Mathf.InverseLerp(_crouchHeight, _standingHeight, _currentHeight);

            float targetVisualY = Mathf.Lerp(_crouchVisualY, _standingVisualY, t);
            float targetCameraY = Mathf.Lerp(_crouchCameraY, _standingCameraY, t);

            if (_visualRoot != null)
            {
                _visualLocalPosition.y = ExpDamp(_visualLocalPosition.y, targetVisualY, _crouchSmooth, dt);
                _visualRoot.localPosition = _visualLocalPosition;
            }

            if (_cameraTarget != null)
            {
                _cameraTargetLocalPosition.y = ExpDamp(_cameraTargetLocalPosition.y, targetCameraY, _crouchSmooth, dt);
                _cameraTarget.localPosition = _cameraTargetLocalPosition;
            }
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;

            _jumpBufferedUntil = Time.time + _jumpBufferTime;
        }

        private void OnSprintPerformed(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;

            _isSprinting = true;
        }

        private void OnSprintCanceled(InputAction.CallbackContext context)
        {
            _isSprinting = false;
        }

        private void OnCrouchPerformed(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;

            _wantsCrouch = true;
        }

        private void OnCrouchCanceled(InputAction.CallbackContext context)
        {
            _wantsCrouch = false;
        }

        private static float ExpDamp(float current, float target, float smooth, float dt)
        {
            if (smooth <= 0f) return target;
            float k = 1f - Mathf.Exp(-smooth * dt);
            return Mathf.Lerp(current, target, k);
        }

        private static void EnableAction(InputActionReference actionReference)
        {
            if (actionReference == null) return;
            if (actionReference.action == null) return;
            actionReference.action.Enable();
        }

        private static void DisableAction(InputActionReference actionReference)
        {
            if (actionReference == null) return;
            if (actionReference.action == null) return;
            actionReference.action.Disable();
        }
    }
}