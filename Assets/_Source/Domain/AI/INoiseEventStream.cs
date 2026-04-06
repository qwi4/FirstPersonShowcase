using R3;

namespace SingleHistory.Domain.AI
{
    public interface INoiseEventStream
    {
        Observable<NoiseEvent> OnNoise { get; }
    }
}