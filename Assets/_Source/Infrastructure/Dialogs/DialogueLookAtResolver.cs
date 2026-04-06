using SingleHistory.Domain.Dialogs;
using UnityEngine;

namespace SingleHistory.Infrastructure.Dialogs
{
    public sealed class DialogueLookAtResolver : IDialogueLookAtResolver
    {
        public Transform Resolve(Transform speakerRoot)
        {
            var marker = speakerRoot.GetComponentInChildren<DialogueLookAtTargetMarker>();
            return marker != null ? marker.LookAtTarget : speakerRoot;
        }
    }
}