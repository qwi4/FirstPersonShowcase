using UnityEngine;

namespace SingleHistory.Infrastructure.Common
{
    public sealed class MainCameraTransformProvider : MonoBehaviour, ICameraTransformProvider
    {
        [SerializeField] private Camera _camera;

        private Transform _cameraTransform;

        public Transform CameraTransform
        {
            get
            {
                if (_cameraTransform != null)
                    return _cameraTransform;

                var cam = _camera != null ? _camera : Camera.main;
                _cameraTransform = cam != null ? cam.transform : null;
                return _cameraTransform;
            }
        }

        private void Awake()
        {
            var cam = _camera != null ? _camera : Camera.main;
            _cameraTransform = cam != null ? cam.transform : null;
        }

        private void OnEnable()
        {
            var cam = _camera != null ? _camera : Camera.main;
            _cameraTransform = cam != null ? cam.transform : null;
        }
    }
}