using System;

namespace SingleHistory.Domain.AI
{
    public interface ISensor : IDisposable
    {
        float Awareness { get; }
        UnityEngine.Vector3 LastKnownPosition { get; }
        void Tick(float deltaTime);
    }
}