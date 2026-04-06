using UnityEngine;

namespace SingleHistory.Domain.Dialogs
{
    public interface IDialogueLookAtResolver
    {
        Transform Resolve(Transform speakerRoot);
    }
}