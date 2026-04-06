using UnityEngine;

namespace SingleHistory.Infrastructure.Dialogs
{
    public sealed class DialogueLookAtTargetMarker : MonoBehaviour
    {
        [SerializeField] private Transform _lookAtTarget;

        public Transform LookAtTarget => _lookAtTarget != null ? _lookAtTarget : transform;
    }
}