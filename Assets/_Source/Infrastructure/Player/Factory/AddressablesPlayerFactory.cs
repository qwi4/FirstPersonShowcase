using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SingleHistory.Domain.Player;
using SingleHistory.Infrastructure.Player.Config;
using SingleHistory.Infrastructure.Player.Facade;
using UnityEngine;
using Zenject;

namespace SingleHistory.Infrastructure.Player
{
    public sealed class AddressablesPlayerFactory : IPlayerFactory, IDisposable
    {
        private readonly DiContainer _container;
        private readonly PlayerAddressablesConfig _config;
        private readonly Transform _spawnPoint;

        private GameObject _instance;
        private GameObject _prefab;

        public AddressablesPlayerFactory(DiContainer container, PlayerAddressablesConfig config, Transform spawnPoint)
        {
            _container = container;
            _config = config;
            _spawnPoint = spawnPoint;
        }

        public async UniTask<IPlayerFacade> CreateAsync(CancellationToken cancellationToken)
        {
            if (_config == null || _config.Prefab == null)
                throw new InvalidOperationException("Player prefab reference is null in PlayerAddressablesConfig.");

            if (_prefab == null)
                _prefab = await _config.Prefab.LoadAssetAsync().ToUniTask(cancellationToken: cancellationToken);

            var position = _spawnPoint != null ? _spawnPoint.position : Vector3.zero;
            var rotation = _spawnPoint != null ? _spawnPoint.rotation : Quaternion.identity;

            _instance = _container.InstantiatePrefab(_prefab, position, rotation, null);

            var facade = _instance.GetComponentInChildren<PlayerFacadeView>(true);
            if (facade == null)
                throw new InvalidOperationException("PlayerFacadeView not found on spawned player prefab.");

            return facade;
        }

        public void Dispose()
        {
            if (_instance != null)
            {
                UnityEngine.Object.Destroy(_instance);
                _instance = null;
            }

            if (_prefab != null)
            {
                _config.Prefab.ReleaseAsset();
                _prefab = null;
            }
        }
    }
}