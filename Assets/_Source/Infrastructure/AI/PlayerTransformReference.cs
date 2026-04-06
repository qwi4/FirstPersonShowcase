using UnityEngine;

namespace SingleHistory.Infrastructure.AI
{
    using Domain.AI;

    public sealed class PlayerTransformReference : MonoBehaviour, IPlayerTransformProvider
    {
        public Transform Transform => transform;
        public bool IsAvailable => true;
    }
}