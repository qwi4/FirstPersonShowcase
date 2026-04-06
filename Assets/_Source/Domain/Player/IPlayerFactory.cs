using System.Threading;
using Cysharp.Threading.Tasks;

namespace SingleHistory.Domain.Player
{
    public interface IPlayerFactory
    {
        UniTask<IPlayerFacade> CreateAsync(CancellationToken cancellationToken);
    }
}