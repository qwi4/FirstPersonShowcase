using SingleHistory.Domain.Interaction;
using UnityEngine;

namespace SingleHistory.Infrastructure.Player.Interaction
{
    public sealed class InteractionRaycaster
    {
        private readonly float _distance;
        private readonly LayerMask _mask;
        private readonly QueryTriggerInteraction _triggerInteraction;

        public InteractionRaycaster(float distance, LayerMask mask, QueryTriggerInteraction triggerInteraction)
        {
            _distance = Mathf.Max(0.1f, distance);
            _mask = mask;
            _triggerInteraction = triggerInteraction;
        }

        public bool TryGetTarget(Transform origin, out IInteractable interactable)
        {
            interactable = null;

            if (origin == null)
                return false;

            var ray = new Ray(origin.position, origin.forward);

            if (!Physics.Raycast(ray, out var hit, _distance, _mask, _triggerInteraction))
                return false;

            var component = hit.collider != null ? hit.collider.GetComponentInParent<MonoBehaviour>() : null;
            if (component == null)
                return false;

            interactable = component as IInteractable;
            return interactable != null;
        }
    }
}