using System;
using R3;
using SingleHistory.Domain.Dialogs;
using Zenject;

namespace SingleHistory.Application.Dialogs
{
    public sealed class DialogueCameraUseCase : IInitializable, IDisposable
    {
        private readonly IDialogueStartedStream _startedStream;
        private readonly IDialogueSpeakerChangedStream _speakerStream;
        private readonly IDialogueEndedStream _endedStream;
        private readonly IDialogueCameraController _cameraController;
        private readonly IDialogueLookAtResolver _lookAtResolver;

        private IDisposable _startedSubscription;
        private IDisposable _speakerSubscription;
        private IDisposable _endedSubscription;

        public DialogueCameraUseCase(IDialogueStartedStream startedStream, IDialogueSpeakerChangedStream speakerStream,
            IDialogueEndedStream endedStream, IDialogueCameraController cameraController, 
            IDialogueLookAtResolver lookAtResolver)
        {
            _startedStream = startedStream;
            _speakerStream = speakerStream;
            _endedStream = endedStream;
            _cameraController = cameraController;
            _lookAtResolver = lookAtResolver;
        }

        public void Initialize()
        {
            _startedSubscription = _startedStream.Stream
                .Subscribe(_ => _cameraController.Activate());

            _speakerSubscription = _speakerStream.Stream
                .Where(e => !e.IsPlayer)
                .Subscribe(OnSpeakerChanged);

            _endedSubscription = _endedStream.Stream
                .Subscribe(_ => _cameraController.Deactivate());
        }

        public void Dispose()
        {
            _startedSubscription?.Dispose();
            _speakerSubscription?.Dispose();
            _endedSubscription?.Dispose();
        }

        private void OnSpeakerChanged(DialogueSpeakerChangedEvent evt)
        {
            var target = _lookAtResolver.Resolve(evt.SpeakerTransform);
            _cameraController.SetLookAtTarget(target);
        }
    }
}