using Unity.Cinemachine;
using SingleHistory.Domain.Dialogs;
using UnityEngine;
using Zenject;

namespace SingleHistory.Infrastructure.Dialogs
{
    public sealed class DialogueCameraController : IDialogueCameraController, ITickable
    {
        private CinemachinePanTilt _panTilt;
        private CinemachineInputAxisController _inputController;
        private Transform _cameraTransform;

        private Transform _currentTarget;
        private bool _isActive;
        private float _rotationSpeed;

        public void Bind(
            CinemachinePanTilt panTilt,
            CinemachineInputAxisController inputController,
            Transform cameraTransform,
            float rotationSpeed)
        {
            _panTilt = panTilt;
            _inputController = inputController;
            _cameraTransform = cameraTransform;
            _rotationSpeed = rotationSpeed;
        }

        public void Activate()
        {
            if (_inputController == null)
                return;

            _inputController.enabled = false;
            _isActive = true;
        }

        public void SetLookAtTarget(Transform target)
        {
            _currentTarget = target;
        }

        public void Deactivate()
        {
            _isActive = false;
            _currentTarget = null;

            if (_inputController != null)
                _inputController.enabled = true;
        }

        public void Tick()
        {
            if (!_isActive || _currentTarget == null || _panTilt == null || _cameraTransform == null)
                return;

            var direction = (_currentTarget.position - _cameraTransform.position).normalized;
            var targetRotation = Quaternion.LookRotation(direction);
            var euler = targetRotation.eulerAngles;

            var targetPan = euler.y > 180f ? euler.y - 360f : euler.y;
            var targetTilt = euler.x > 180f ? euler.x - 360f : euler.x;

            var t = _rotationSpeed * Time.deltaTime;
            _panTilt.PanAxis.Value = Mathf.LerpAngle(_panTilt.PanAxis.Value, targetPan, t);
            _panTilt.TiltAxis.Value = Mathf.LerpAngle(_panTilt.TiltAxis.Value, targetTilt, t);
        }
    }
}