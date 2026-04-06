using System;
using SingleHistory.Domain.Player;
using SingleHistory.Infrastructure.AI;
using UnityEngine;
using Zenject;

namespace SingleHistory.Application.AI
{
    public sealed class PlayerAiRegistrar : IInitializable, IDisposable
    {
        private readonly IPlayerService _playerService;
        private readonly ReactivePlayerProvider _playerProvider;

        public PlayerAiRegistrar(IPlayerService playerService, ReactivePlayerProvider playerProvider)
        {
            _playerService = playerService;
            _playerProvider = playerProvider;
        }

        public void Initialize()
        {
            _playerService.Changed += OnPlayerChanged;

            if (_playerService.Current != null)
                OnPlayerChanged(_playerService.Current);
        }

        public void Dispose()
        {
            _playerService.Changed -= OnPlayerChanged;
            _playerProvider.Unregister();
        }

        private void OnPlayerChanged(IPlayerFacade facade)
        {
            if (facade == null)
            {
                _playerProvider.Unregister();
                return;
            }

            if (facade is Component component)
                _playerProvider.Register(component.transform);
        }
    }
}