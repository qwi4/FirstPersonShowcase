using UnityEngine;
using UnityEngine.AI;

namespace SingleHistory.Infrastructure.AI
{
    using Domain.AI;

    public sealed class NavMeshMovement : IAiMovement
    {
        private readonly NavMeshAgent _agent;
        
        public float StoppingDistance => _agent.stoppingDistance;
        public bool IsPathReady =>
            _agent.hasPath && !_agent.pathPending;

        public bool HasReachedDestination =>
            !_agent.pathPending
            && _agent.hasPath
            && _agent.remainingDistance <= _agent.stoppingDistance + 0.1f;

        public NavMeshMovement(NavMeshAgent agent)
        {
            _agent = agent;
        }

        public void SetDestination(Vector3 position)
        {
            if (!_agent.isOnNavMesh)
                return;

            _agent.isStopped = false;
            _agent.SetDestination(position);
        }

        public void SetSpeed(float speed)
        {
            _agent.speed = speed;
        }
        
        public void SetStoppingDistance(float distance)
        {
            _agent.stoppingDistance = distance;
        }
        
        public void Stop()
        {
            if (_agent.isOnNavMesh)
                _agent.isStopped = true;
        }
    }
}