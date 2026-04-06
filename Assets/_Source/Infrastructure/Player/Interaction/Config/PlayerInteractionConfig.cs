using UnityEngine;

namespace SingleHistory.Infrastructure.Player.Interaction
{
    [CreateAssetMenu(menuName = "SingleHistory/Player/Interaction Config", fileName = "PlayerInteractionConfig")]
    public sealed class PlayerInteractionConfig : ScriptableObject
    {
        [field: SerializeField, Min(0.1f)] public float Distance { get; private set; } = 3f;
        [field: SerializeField, Min(0.01f)] public float ScanIntervalSeconds { get; private set; } = 0.05f;
        [field: SerializeField] public LayerMask InteractionMask { get; private set; } = ~0;
        [field: SerializeField] public QueryTriggerInteraction TriggerInteraction { get; private set; } = QueryTriggerInteraction.Ignore;
    }
}