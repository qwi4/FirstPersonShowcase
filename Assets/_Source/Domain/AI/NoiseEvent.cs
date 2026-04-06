using UnityEngine;

namespace SingleHistory.Domain.AI
{
    public readonly struct NoiseEvent
    {
        public Vector3 Position { get; }
        public float Radius { get; }
        public NoiseType Type { get; }

        public NoiseEvent(Vector3 position, float radius, NoiseType type)
        {
            Position = position;
            Radius = radius;
            Type = type;
        }
    }
}