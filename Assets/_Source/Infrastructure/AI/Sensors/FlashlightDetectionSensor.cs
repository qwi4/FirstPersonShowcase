using UnityEngine;

namespace SingleHistory.Infrastructure.AI.Sensors
{
    using Domain.AI;

    public sealed class FlashlightDetectionSensor : SensorBase
    {
        private readonly Transform _owner;
        private readonly IFlashlightProvider _flashlight;
        private readonly float _detectionRange;
        private readonly float _gainRate;

        public FlashlightDetectionSensor(
            Transform owner,
            IFlashlightProvider flashlight,
            float detectionRange,
            float gainRate,
            float decayRate) : base(decayRate)
        {
            _owner = owner;
            _flashlight = flashlight;
            _detectionRange = detectionRange;
            _gainRate = gainRate;
        }

        protected override SensorResult Evaluate(float deltaTime)
        {
            if (!_flashlight.IsOn)
                return SensorResult.None;

            var lightOrigin = _flashlight.LightTransform.position;
            var toOwner = _owner.position - lightOrigin;
            var distance = toOwner.magnitude;

            if (distance > Mathf.Min(_flashlight.Range, _detectionRange))
                return SensorResult.None;

            var angle = Vector3.Angle(_flashlight.LightTransform.forward, toOwner);
            if (angle > _flashlight.SpotAngle * 0.5f)
                return SensorResult.None;

            var gain = _gainRate * deltaTime;
            return new SensorResult(true, gain, _flashlight.LightTransform.position);
        }
    }
}