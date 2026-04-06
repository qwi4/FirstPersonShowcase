using UnityEngine;
using UnityEngine.InputSystem;

namespace SingleHistory.Infrastructure.Player.Config
{
    [CreateAssetMenu(menuName = "SingleHistory/Player/Input Config", fileName = "PlayerInputConfig")]
    public sealed class PlayerInputConfig : ScriptableObject
    {
        [SerializeField] private InputActionAsset _asset;
        [SerializeField] private string _actionMapName = "Player";
        [SerializeField] private string _moveActionName = "Move";
        [SerializeField] private string _jumpActionName = "Jump";
        [SerializeField] private string _sprintActionName = "Sprint";
        [SerializeField] private string _crouchActionName = "Crouch";
        [SerializeField] private string _interactActionName = "Interact";
        [SerializeField] private string _dropActionName = "Drop";

        public InputActionAsset Asset => _asset;
        public string ActionMapName => _actionMapName;
        public string MoveActionName => _moveActionName;
        public string JumpActionName => _jumpActionName;
        public string SprintActionName => _sprintActionName;
        public string CrouchActionName => _crouchActionName;
        public string InteractActionName => _interactActionName;
        public string DropActionName => _dropActionName;
    }
}