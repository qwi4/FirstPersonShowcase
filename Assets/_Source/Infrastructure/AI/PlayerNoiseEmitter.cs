using UnityEngine;
using Zenject;

namespace SingleHistory.Infrastructure.AI
{
    using Domain.AI;

    public sealed class PlayerNoiseEmitter : MonoBehaviour
    {
        [SerializeField] private float _footstepRadius = 8f;
        [SerializeField] private float _footstepInterval = 0.5f;

        private NoiseService _noiseService;
        private float _timer;
        private Vector3 _lastPosition;

        [Inject]
        public void Construct(NoiseService noiseService)
        {
            _noiseService = noiseService;
        }

        private void Update()
        {
            var moved = Vector3.Distance(transform.position, _lastPosition) > 0.01f;
            _lastPosition = transform.position;

            if (!moved)
                return;

            _timer -= Time.deltaTime;
            if (_timer > 0f)
                return;

            _timer = _footstepInterval;
            _noiseService.EmitNoise(new NoiseEvent(transform.position, _footstepRadius, NoiseType.Footstep));
        }
    }
}