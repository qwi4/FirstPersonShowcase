using UnityEngine;

namespace SingleHistory.Domain.AI
{
    public interface IAiMovement
    {
        bool IsPathReady { get; }
        float StoppingDistance { get; }
        bool HasReachedDestination { get; }
        void SetDestination(Vector3 position);
        void SetSpeed(float speed);
        void SetStoppingDistance(float distance);
        void Stop();
    }
}