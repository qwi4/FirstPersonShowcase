using UnityEngine;
using UnityEngine.AddressableAssets;

namespace SingleHistory.Infrastructure.Addressables
{
    public abstract class AddressablesPrefabConfig : ScriptableObject
    {
        [SerializeField] private AssetReferenceGameObject _prefab;

        public AssetReferenceGameObject Prefab => _prefab;
    }
}