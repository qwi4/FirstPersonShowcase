using SingleHistory.Domain.Player;
using SingleHistory.Infrastructure.Player.Movement;
using UnityEngine;
using Zenject;

namespace SingleHistory.Infrastructure.Player.Facade
{
    public sealed class PlayerFacadeView : MonoBehaviour, IPlayerFacade
    {
        [SerializeField] private PlayerMovementView _movement;

        private ICursorLock _cursorLock;

        [Inject]
        private void Construct(ICursorLock cursorLock)
        {
            _cursorLock = cursorLock;
        }

        private void Awake()
        {
            if (_movement == null)
            {
                enabled = false;
                return;
            }

            _cursorLock?.SetCursorActive(false);
        }

        public void SetSprintAllowed(bool allowed) => _movement.SetSprintAllowed(allowed);
        public void SetJumpAllowed(bool allowed) => _movement.SetJumpAllowed(allowed);
        public void SetCrouchAllowed(bool allowed) => _movement.SetCrouchAllowed(allowed);

        public void ForceStopSprint() => _movement.ForceStopSprint();
        public void ForceStandUp() => _movement.ForceStandUp();

        public void SetMovementAllowed(bool allowed) => _movement.SetMovementAllowed(allowed);

        public void ActivatePlayer()
        {
            _movement.ActivatePlayer();
            _cursorLock?.SetCursorActive(false);
        }

        public void DeactivatePlayer()
        {
            _movement.DeactivatePlayer();
            _cursorLock?.SetCursorActive(true);
        }
    }
}