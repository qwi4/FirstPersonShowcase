using UnityEngine;
using SingleHistory.Infrastructure.AI.Config;

namespace SingleHistory.Application.AI
{
    public sealed class AiDebugVisualizer : MonoBehaviour
    {
        [SerializeField] private AiAgentConfig _config;
        [SerializeField] private bool _drawVisionCone = true;
        [SerializeField] private bool _drawHearingRadius = true;

        private void OnDrawGizmosSelected()
        {
            if (_config == null)
                return;

            if (_drawVisionCone)
                DrawVisionCone();

            if (_drawHearingRadius)
                DrawHearingRadius();
        }

        private void DrawVisionCone()
        {
            var origin = transform.position;
            var forward = transform.forward;
            var halfAngle = _config.ViewAngle * 0.5f;

            Gizmos.color = new Color(1f, 1f, 0f, 0.3f);

            var leftDir = Quaternion.Euler(0f, -halfAngle, 0f) * forward;
            var rightDir = Quaternion.Euler(0f, halfAngle, 0f) * forward;

            Gizmos.DrawRay(origin, leftDir * _config.ViewDistance);
            Gizmos.DrawRay(origin, rightDir * _config.ViewDistance);
            Gizmos.DrawRay(origin, forward * _config.ViewDistance);

            Gizmos.color = new Color(1f, 1f, 0f, 0.1f);
            Gizmos.DrawWireSphere(origin, _config.ViewDistance);
        }

        private void DrawHearingRadius()
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.15f);
            Gizmos.DrawWireSphere(transform.position, 8f);
        }
    }
}