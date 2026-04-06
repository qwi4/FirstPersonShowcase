using UnityEngine;

namespace SingleHistory.Domain.AI
{
    public interface IFlashlightProvider
    {
        bool IsOn { get; }
        Transform LightTransform { get; }
        float Range { get; }
        float SpotAngle { get; }
    }
}