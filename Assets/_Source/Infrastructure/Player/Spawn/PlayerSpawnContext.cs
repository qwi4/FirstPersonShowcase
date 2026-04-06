using UnityEngine;

namespace SingleHistory.Infrastructure.Player.Spawn
{
    public sealed class PlayerSpawnContext
    {
        public Transform SpawnPoint { get; }
        public Transform PlayerParent { get; }

        public PlayerSpawnContext(Transform spawnPoint, Transform playerParent)
        {
            SpawnPoint = spawnPoint;
            PlayerParent = playerParent;
        }
    }
}