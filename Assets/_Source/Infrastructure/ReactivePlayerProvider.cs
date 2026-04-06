using UnityEngine;

namespace SingleHistory.Infrastructure.AI
{
    using Domain.AI;

    public sealed class ReactivePlayerProvider : IPlayerTransformProvider, IFlashlightProvider
    {
        private Transform _transform;
        private IFlashlightProvider _flashlight;

        public Transform Transform => _transform;
        public bool IsAvailable => _transform != null;

        public bool IsOn => _flashlight != null && _flashlight.IsOn;
        public Transform LightTransform => _flashlight?.LightTransform;
        public float Range => _flashlight?.Range ?? 0f;
        public float SpotAngle => _flashlight?.SpotAngle ?? 0f;

        public void Register(Transform playerTransform)
        {
            _transform = playerTransform;
            _flashlight = playerTransform.GetComponentInChildren<FlashlightProviderComponent>();
        }

        public void Unregister()
        {
            _transform = null;
            _flashlight = null;
        }
    }
}