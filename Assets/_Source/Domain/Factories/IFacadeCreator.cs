using System.Threading;
using Cysharp.Threading.Tasks;

namespace SingleHistory.Domain.Factories
{
    public interface IFacadeCreator<TFacade>
    {
        UniTask<TFacade> CreateAsync(CancellationToken cancellationToken);
    }
}