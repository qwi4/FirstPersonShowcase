using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SingleHistory.Domain.Factories;
using SingleHistory.Infrastructure.Addressables;
using SingleHistory.Infrastructure.Player.Spawn;
using UnityEngine;
using Zenject;

namespace SingleHistory.Infrastructure.Factories
{
    public sealed class AddressablesFacadeCreator<TFacade, TFacadeView> : IFacadeCreator<TFacade>, IDisposable
        where TFacadeView : Component, TFacade
    {
        private readonly DiContainer _container;
        private readonly AddressablesPrefabConfig _config;
        private readonly PlayerSpawnContext _spawnContext;

        private GameObject _prefab;
        private GameObject _instance;

        public AddressablesFacadeCreator(DiContainer container, AddressablesPrefabConfig config, PlayerSpawnContext spawnContext)
        {
            _container = container;
            _config = config;
            _spawnContext = spawnContext;
        }

        public async UniTask<TFacade> CreateAsync(CancellationToken cancellationToken)
        {
            if (_config == null)
                throw new InvalidOperationException($"Config is null. Type: {typeof(AddressablesPrefabConfig).Name}");

            if (_config.Prefab == null)
                throw new InvalidOperationException($"Prefab reference is null. Config: {_config.name}");

            if (_prefab == null)
                _prefab = await _config.Prefab.LoadAssetAsync().ToUniTask(cancellationToken: cancellationToken);

            if (_instance != null)
            {
                UnityEngine.Object.Destroy(_instance);
                _instance = null;
            }

            var spawnPoint = _spawnContext != null ? _spawnContext.SpawnPoint : null;
            var parent = _spawnContext != null ? _spawnContext.PlayerParent : null;

            var position = spawnPoint != null ? spawnPoint.position : Vector3.zero;
            var rotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;

            _instance = _container.InstantiatePrefab(_prefab, position, rotation, parent);

            var facadeView = _instance.GetComponentInChildren<TFacadeView>(true);
            if (facadeView == null)
                throw new InvalidOperationException($"{typeof(TFacadeView).Name} not found on spawned prefab.");

            return facadeView;
        }

        public void Dispose()
        {
            if (_instance != null)
            {
                UnityEngine.Object.Destroy(_instance);
                _instance = null;
            }

            if (_prefab != null && _config != null && _config.Prefab != null)
            {
                _config.Prefab.ReleaseAsset();
                _prefab = null;
            }
        }
    }
}