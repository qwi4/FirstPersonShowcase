using System;
using R3;
using UnityEngine;

namespace SingleHistory.Infrastructure.AI.Sensors
{
    using Domain.AI;

    public sealed class HearingSensor : SensorBase
    {
        private readonly Transform _owner;
        private readonly float _hearingMultiplier;
        private IDisposable _subscription;

        private bool _heardThisFrame;
        private float _frameGain;
        private Vector3 _framePosition;

        public HearingSensor(
            Transform owner,
            INoiseEventStream noiseStream,
            float hearingMultiplier,
            float decayRate) : base(decayRate)
        {
            _owner = owner;
            _hearingMultiplier = hearingMultiplier;

            _subscription = noiseStream.OnNoise.Subscribe(OnNoiseReceived);
        }

        private void OnNoiseReceived(NoiseEvent noise)
        {
            var distance = Vector3.Distance(_owner.position, noise.Position);
            if (distance > noise.Radius)
                return;

            var intensity = (1f - distance / noise.Radius) * _hearingMultiplier;
            if (intensity > _frameGain)
            {
                _frameGain = intensity;
                _framePosition = noise.Position;
                _heardThisFrame = true;
            }
        }

        protected override SensorResult Evaluate(float deltaTime)
        {
            if (!_heardThisFrame)
                return SensorResult.None;

            var result = new SensorResult(true, _frameGain, _framePosition);

            _heardThisFrame = false;
            _frameGain = 0f;

            return result;
        }

        public override void Dispose()
        {
            _subscription?.Dispose();
            _subscription = null;
        }
    }
}