using UnityEngine;

namespace SingleHistory.Infrastructure.AI
{
    using Domain.AI;

    public sealed class FlashlightProviderComponent : MonoBehaviour, IFlashlightProvider
    {
        [SerializeField] private Light _spotlight;

        public bool IsOn => _spotlight.enabled;
        public Transform LightTransform => _spotlight.transform;
        public float Range => _spotlight.range;
        public float SpotAngle => _spotlight.spotAngle;
    }
}