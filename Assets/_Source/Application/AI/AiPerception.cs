using System;
using System.Collections.Generic;
using UnityEngine;

namespace SingleHistory.Application.AI
{
    using Domain.AI;

    public sealed class AiPerception : IDisposable
    {
        private readonly List<ISensor> _sensors;

        public float Awareness { get; private set; }
        public Vector3 LastKnownPosition { get; private set; }
        public bool HasDetectedTarget { get; private set; }

        public AiPerception(List<ISensor> sensors)
        {
            _sensors = sensors;
        }

        public void Tick(float deltaTime)
        {
            var maxAwareness = 0f;
            var bestPosition = Vector3.zero;
            var hasDetection = false;

            foreach (var sensor in _sensors)
            {
                sensor.Tick(deltaTime);

                if (sensor.Awareness > maxAwareness)
                {
                    maxAwareness = sensor.Awareness;
                    bestPosition = sensor.LastKnownPosition;
                    hasDetection = true;
                }
            }

            Awareness = maxAwareness;

            if (hasDetection && maxAwareness > 0f)
            {
                LastKnownPosition = bestPosition;
                HasDetectedTarget = true;
            }
        }

        public void Dispose()
        {
            foreach (var sensor in _sensors)
                sensor.Dispose();
        }
    }
}