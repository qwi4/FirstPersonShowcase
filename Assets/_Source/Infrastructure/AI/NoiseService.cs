using R3;

namespace SingleHistory.Infrastructure.AI
{
    using Domain.AI;

    public sealed class NoiseService : INoiseEventStream
    {
        private readonly Subject<NoiseEvent> _subject = new();

        public Observable<NoiseEvent> OnNoise => _subject;

        public void EmitNoise(NoiseEvent noiseEvent)
        {
            _subject.OnNext(noiseEvent);
        }
    }
}