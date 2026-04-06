using System;
using SingleHistory.Domain.Player;

namespace SingleHistory.Application.Player
{
    public sealed class PlayerService : IPlayerService
    {
        public event Action<IPlayerFacade> Changed;

        public IPlayerFacade Current { get; private set; }

        public void SetCurrent(IPlayerFacade player)
        {
            Current = player;
            Changed?.Invoke(Current);
        }

        public void Clear()
        {
            Current = null;
            Changed?.Invoke(null);
        }
    }
}