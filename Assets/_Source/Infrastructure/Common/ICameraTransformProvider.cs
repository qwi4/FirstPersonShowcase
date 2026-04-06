using UnityEngine;

namespace SingleHistory.Infrastructure.Common
{
    public interface ICameraTransformProvider
    {
        Transform CameraTransform { get; }
    }
}