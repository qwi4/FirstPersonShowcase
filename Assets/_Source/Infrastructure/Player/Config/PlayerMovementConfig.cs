using UnityEngine;

namespace SingleHistory.Infrastructure.Player.Config
{
    [CreateAssetMenu(menuName = "SingleHistory/Player/Movement Config", fileName = "PlayerMovementConfig")]
    public sealed class PlayerMovementConfig : ScriptableObject
    {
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

        [Header("Look Sensitivity")]
        [SerializeField] private bool _invertLookY = true;
        [SerializeField, Min(0.01f)] private float _lookSensitivityMin = 0.2f;
        [SerializeField, Min(0.01f)] private float _lookSensitivityMax = 8f;
        [SerializeField, Min(0.01f)] private float _lookSensitivityX = 1f;
        [SerializeField, Min(0.01f)] private float _lookSensitivityY = 1f;

        public float MoveSpeed => _moveSpeed;
        public float SprintMultiplier => _sprintMultiplier;
        public float CrouchMultiplier => _crouchMultiplier;
        public float Acceleration => _acceleration;
        public float Deceleration => _deceleration;

        public float JumpHeight => _jumpHeight;
        public float Gravity => _gravity;
        public float CoyoteTime => _coyoteTime;
        public float JumpBufferTime => _jumpBufferTime;
        public float GroundedStickForce => _groundedStickForce;

        public LayerMask GroundMask => _groundMask;
        public float GroundCheckDistance => _groundCheckDistance;
        public float GroundCheckRadiusScale => _groundCheckRadiusScale;

        public float StandingHeight => _standingHeight;
        public float CrouchHeight => _crouchHeight;
        public float CrouchSmooth => _crouchSmooth;

        public float StandingVisualY => _standingVisualY;
        public float CrouchVisualY => _crouchVisualY;
        public float StandingCameraY => _standingCameraY;
        public float CrouchCameraY => _crouchCameraY;

        public bool InvertLookY => _invertLookY;
        public float LookSensitivityMin => _lookSensitivityMin;
        public float LookSensitivityMax => _lookSensitivityMax;
        public float LookSensitivityX => _lookSensitivityX;
        public float LookSensitivityY => _lookSensitivityY;
    }
}