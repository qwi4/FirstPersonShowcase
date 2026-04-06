using SingleHistory.Domain.Dialogs;
using SingleHistory.Domain.Interaction;
using UnityEngine;
using Zenject;

namespace SingleHistory.Infrastructure.Interaction
{
    public sealed class DialogInteractableView : MonoBehaviour, IInteractable
    {
        [SerializeField] private string _dialogName;
        [SerializeField] private string _hint = "Поговорить с типом";

        private IDialogueStartRequestPublisher _publisher;

        public string Hint => _hint;

        [Inject]
        private void Construct(IDialogueStartRequestPublisher publisher)
        {
            _publisher = publisher;
        }

        public void OnFocusEnter(IInteractor interactor)
        {
            Debug.Log("Привет");
        }

        public void OnFocusExit(IInteractor interactor)
        {
            Debug.Log("Привет");
        }

        public void Interact(IInteractor interactor)
        {
            _publisher.Publish(new DialogueStartRequest(_dialogName));
        }
    }
}