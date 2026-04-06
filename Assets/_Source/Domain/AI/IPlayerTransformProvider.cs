using UnityEngine;

namespace SingleHistory.Domain.AI
{
    public interface IPlayerTransformProvider
    {
        Transform Transform { get; }
        bool IsAvailable { get; }
    }
}