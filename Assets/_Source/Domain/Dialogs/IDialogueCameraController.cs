using UnityEngine;

namespace SingleHistory.Domain.Dialogs
{
    public interface IDialogueCameraController
    {
        void Activate();
        void SetLookAtTarget(Transform target);
        void Deactivate();
    }
}