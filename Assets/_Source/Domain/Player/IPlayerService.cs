using System;

namespace SingleHistory.Domain.Player
{
    public interface IPlayerService
    {
        IPlayerFacade Current { get; }
        event Action<IPlayerFacade> Changed;
        void SetCurrent(IPlayerFacade player);
        void Clear();
    }
}