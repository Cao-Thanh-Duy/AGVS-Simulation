using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Scenarios.Apron
{
    /// <summary>Tuyến có tên (vd. PB-01 đẩy tàu, đường công vụ ra / vào) — đường gấp khúc + bề rộng hành lang cho phép.</summary>
    public sealed class ApronRoute : MonoBehaviour
    {
        [SerializeField] private string _id;
        [SerializeField] private string _description;
        [SerializeField] private List<Vector2> _points = new();
        [SerializeField] private float _corridorWidth = 6f;

        public string Id => _id;
        public string Description => _description;
        public IReadOnlyList<Vector2> Points => _points;
        public float CorridorWidth => _corridorWidth;
        public float Length => ApronGeometry.Length(_points);

        public void Setup(string id, string description, List<Vector2> points, float corridorWidth)
        {
            _id = id;
            _description = description;
            _points = points;
            _corridorWidth = corridorWidth;
        }

        /// <summary>Lệch khỏi tim tuyến (m).</summary>
        public float Deviation(Vector3 world) => ApronGeometry.DistanceToPolyline(_points, ApronGeometry.ToPlan(world));
        public bool InCorridor(Vector3 world) => Deviation(world) <= _corridorWidth * 0.5f;

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (_points == null || _points.Count < 2) return;
            Gizmos.color = new Color(0.2f, 1f, 1f);
            for (var i = 0; i < _points.Count - 1; i++)
                Gizmos.DrawLine(ApronGeometry.ToWorld(_points[i], 0.3f), ApronGeometry.ToWorld(_points[i + 1], 0.3f));
            UnityEditor.Handles.Label(ApronGeometry.ToWorld(_points[0], 2f), _id);
        }
#endif
    }
}
