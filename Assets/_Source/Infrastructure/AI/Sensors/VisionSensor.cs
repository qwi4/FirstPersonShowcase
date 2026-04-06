using UnityEngine;

namespace SingleHistory.Infrastructure.AI.Sensors
{
    using Domain.AI;

    public sealed class VisionSensor : SensorBase
    {
        private readonly Transform _owner;
        private readonly IPlayerTransformProvider _player;
        private readonly float _viewDistance;
        private readonly float _viewHalfAngle;
        private readonly float _gainRate;
        private readonly float _eyeHeight;
        private readonly LayerMask _obstacleMask;

        public VisionSensor(
            Transform owner,
            IPlayerTransformProvider player,
            float viewDistance,
            float viewAngle,
            float gainRate,
            float decayRate,
            LayerMask obstacleMask,
            float eyeHeight = 1.6f) : base(decayRate)
        {
            _owner = owner;
            _player = player;
            _viewDistance = viewDistance;
            _viewHalfAngle = viewAngle * 0.5f;
            _gainRate = gainRate;
            _eyeHeight = eyeHeight;
            _obstacleMask = obstacleMask;
        }

        protected override SensorResult Evaluate(float deltaTime)
        {
            if (!_player.IsAvailable)
                return SensorResult.None;

            var targetPos = _player.Transform.position;
            var origin = _owner.position + Vector3.up * _eyeHeight;
            var direction = targetPos - origin;
            var distance = direction.magnitude;

            if (distance > _viewDistance)
                return SensorResult.None;

            var angle = Vector3.Angle(_owner.forward, direction);
            if (angle > _viewHalfAngle)
                return SensorResult.None;

            if (Physics.Raycast(origin, direction.normalized, distance, _obstacleMask))
                return SensorResult.None;

            var proximityFactor = 1f - distance / _viewDistance;
            var gain = _gainRate * proximityFactor * deltaTime;

            return new SensorResult(true, gain, targetPos);
        }
    }
}