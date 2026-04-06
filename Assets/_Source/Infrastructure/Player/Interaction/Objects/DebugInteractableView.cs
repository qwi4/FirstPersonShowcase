using SingleHistory.Domain.Interaction;
using UnityEngine;

namespace SingleHistory.Infrastructure.Interaction
{
    public sealed class DebugInteractableView : MonoBehaviour, IInteractable, IHoldableInteractable
    {
        [SerializeField] private string _hint = "Нажми Interact";

        private bool _isHeld;

        public string Hint => _hint;
        public bool IsHeld => _isHeld;

        public void OnFocusEnter(IInteractor interactor)
        {
            Debug.Log("Посмотрел на предмет");
        }

        public void OnFocusExit(IInteractor interactor)
        {
            Debug.Log("Перестал смотреть на предмет");
        }

        public void Interact(IInteractor interactor)
        {
            TryPickup(interactor);
        }

        public bool TryPickup(IInteractor interactor)
        {
            if (_isHeld)
                return false;

            _isHeld = true;
            Debug.Log("Интеракция с предметом");
            return true;
        }

        public bool TryDrop(IInteractor interactor)
        {
            if (!_isHeld)
                return false;

            _isHeld = false;
            Debug.Log("Выбросил предмет");
            return true;
        }
    }
}