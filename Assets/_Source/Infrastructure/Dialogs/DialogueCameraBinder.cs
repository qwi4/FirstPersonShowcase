using Unity.Cinemachine;
using UnityEngine;
using Zenject;

namespace SingleHistory.Infrastructure.Dialogs
{
    public sealed class DialogueCameraBinder : MonoBehaviour
    {
        [SerializeField] private CinemachinePanTilt _panTilt;
        [SerializeField] private CinemachineInputAxisController _inputController;
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private float _dialogueRotationSpeed = 5f;

        [Inject]
        public void Construct(DialogueCameraController controller)
        {
            controller.Bind(_panTilt, _inputController, _cameraTransform, _dialogueRotationSpeed);
        }
    }
}