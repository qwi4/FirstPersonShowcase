using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SingleHistory.Domain.Factories;
using SingleHistory.Domain.Player;
using Zenject;

namespace SingleHistory.Application.Player
{
    public sealed class PlayerBootstrapper : IInitializable, IDisposable
    {
        private readonly IFacadeAbstractFactory _factory;
        private readonly IPlayerService _playerService;

        private CancellationTokenSource _cts;

        public PlayerBootstrapper(IFacadeAbstractFactory factory, IPlayerService playerService)
        {
            _factory = factory;
            _playerService = playerService;
        }

        public void Initialize()
        {
            _cts = new CancellationTokenSource();
            SpawnAsync(_cts.Token).Forget();
        }

        public void Dispose()
        {
            if (_cts == null)
                return;

            _cts.Cancel();
            _cts.Dispose();
            _cts = null;

            _playerService.Clear();
        }

        private async UniTask SpawnAsync(CancellationToken token)
        {
            var creator = _factory.Get<IPlayerFacade>();
            var player = await creator.CreateAsync(token);
            _playerService.SetCurrent(player);
        }
    }
}