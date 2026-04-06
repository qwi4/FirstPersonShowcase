using UnityEngine;

namespace SingleHistory.Infrastructure.AI
{
    public sealed class WaypointRoute : MonoBehaviour
    {
        [SerializeField] private Transform[] _points;

        private int _currentIndex;

        public Vector3 CurrentPoint => _points.Length > 0
            ? _points[_currentIndex].position
            : transform.position;

        public Vector3 AdvanceToNext()
        {
            if (_points.Length == 0)
                return transform.position;

            _currentIndex = (_currentIndex + 1) % _points.Length;
            return _points[_currentIndex].position;
        }

        public void ResetToNearest(Vector3 position)
        {
            if (_points.Length == 0)
                return;

            var minDist = float.MaxValue;
            for (var i = 0; i < _points.Length; i++)
            {
                var dist = Vector3.SqrMagnitude(_points[i].position - position);
                if (dist < minDist)
                {
                    minDist = dist;
                    _currentIndex = i;
                }
            }
        }
    }
}