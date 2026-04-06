using UnityEngine;

namespace SingleHistory.Domain.Dialogs
{
    public readonly struct DialogueSpeakerChangedEvent
    {
        public Transform SpeakerTransform { get; }
        public bool IsPlayer { get; }

        public DialogueSpeakerChangedEvent(Transform speakerTransform, bool isPlayer)
        {
            SpeakerTransform = speakerTransform;
            IsPlayer = isPlayer;
        }
    }
}