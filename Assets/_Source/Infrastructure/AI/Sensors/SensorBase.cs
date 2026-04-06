using UnityEngine;

namespace SingleHistory.Infrastructure.AI.Sensors
{
    using Domain.AI;

    public abstract class SensorBase : ISensor
    {
        private float _awareness;
        private Vector3 _lastKnownPosition;
        private readonly float _decayRate;

        public float Awareness => _awareness;
        public Vector3 LastKnownPosition => _lastKnownPosition;

        protected SensorBase(float decayRate)
        {
            _decayRate = decayRate;
        }

        public void Tick(float deltaTime)
        {
            var result = Evaluate(deltaTime);

            if (result.Detected)
            {
                _awareness = Mathf.Clamp01(_awareness + result.AwarenessGain);
                _lastKnownPosition = result.Position;
            }
            else
            {
                _awareness = Mathf.Clamp01(_awareness - _decayRate * deltaTime);
            }
        }

        protected abstract SensorResult Evaluate(float deltaTime);

        public virtual void Dispose() { }

        protected readonly struct SensorResult
        {
            public bool Detected { get; }
            public float AwarenessGain { get; }
            public Vector3 Position { get; }

            public static SensorResult None => new SensorResult(false, 0f, Vector3.zero);

            public SensorResult(bool detected, float awarenessGain, Vector3 position)
            {
                Detected = detected;
                AwarenessGain = awarenessGain;
                Position = position;
            }
        }
    }
}