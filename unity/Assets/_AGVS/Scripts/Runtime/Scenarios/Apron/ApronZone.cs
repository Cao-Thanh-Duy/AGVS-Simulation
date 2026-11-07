using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Scenarios.Apron
{
    /// <summary>
    /// Vùng logic trên sân đỗ (đa giác mặt bằng, không dùng collider): kịch bản / luật chấm hỏi
    /// <see cref="ApronMap.ZonesAt"/> để biết xe đang ở vùng nào, tốc độ tối đa bao nhiêu, xe đó có được vào không.
    /// Builder sinh từ <see cref="ApronLayout"/>; sửa tay trong cảnh sẽ bị ghi đè khi dựng lại — sửa ở asset bố cục.
    /// </summary>
    public sealed class ApronZone : MonoBehaviour
    {
        [SerializeField] private string _id;
        [SerializeField] private ZoneKind _kind;
        [Tooltip("Đa giác mặt bằng (x, z — toạ độ thế giới, mét)")]
        [SerializeField] private List<Vector2> _polygon = new();
        [Tooltip("Tốc độ tối đa (km/h); 0 = cấm xe mặt đất")]
        [SerializeField] private float _speedLimitKmh;
        [SerializeField] private VehicleMask _vehicles = VehicleMask.All;
        [Tooltip("Gắn với stand / đường / chỗ cắt nào (id trong bố cục)")]
        [SerializeField] private string _ownerId;

        public string Id => _id;
        public ZoneKind Kind => _kind;
        public IReadOnlyList<Vector2> Polygon => _polygon;
        public float SpeedLimitKmh => _speedLimitKmh;
        public VehicleMask Vehicles => _vehicles;
        public string OwnerId => _ownerId;

        public void Setup(string id, ZoneKind kind, List<Vector2> polygon, float speedLimitKmh, VehicleMask vehicles, string ownerId)
        {
            _id = id;
            _kind = kind;
            _polygon = polygon;
            _speedLimitKmh = speedLimitKmh;
            _vehicles = vehicles;
            _ownerId = ownerId;
        }

        /// <summary>Độ ưu tiên khi các vùng chồng nhau: nền chung thấp nhất, điểm dừng / chờ cao nhất.</summary>
        public int Priority => PriorityOf(_kind);

        public static int PriorityOf(ZoneKind kind) => kind switch
        {
            ZoneKind.Apron => 0,
            ZoneKind.GsePark or ZoneKind.Baggage or ZoneKind.Taxilane or ZoneKind.Forbidden => 1,
            ZoneKind.ServiceRoad => 2,
            ZoneKind.Era => 3,
            _ => 4, // WaitPoint, CrossingStop
        };

        public bool Contains(Vector3 world) => ApronGeometry.Contains(_polygon, ApronGeometry.ToPlan(world));
        public bool Allows(VehicleMask vehicle) => _speedLimitKmh > 0f && (_vehicles & vehicle) != 0;

        public static Color ColorOf(ZoneKind kind) => kind switch
        {
            ZoneKind.ServiceRoad => new Color(0.6f, 0.6f, 0.65f, 0.35f),
            ZoneKind.Era => new Color(1f, 0.25f, 0.2f, 0.25f),
            ZoneKind.WaitPoint => new Color(1f, 0.85f, 0.1f, 0.45f),
            ZoneKind.Taxilane => new Color(0.25f, 0.45f, 1f, 0.25f),
            ZoneKind.CrossingStop => new Color(1f, 1f, 1f, 0.55f),
            ZoneKind.GsePark => new Color(0.2f, 0.85f, 0.35f, 0.3f),
            ZoneKind.Baggage => new Color(1f, 0.55f, 0.1f, 0.3f),
            ZoneKind.Apron => new Color(0.75f, 0.75f, 0.7f, 0.12f),
            _ => new Color(0.5f, 0f, 0f, 0.35f),
        };

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (_polygon == null || _polygon.Count < 3) return;
            var c = ColorOf(_kind);
            var pts = new Vector3[_polygon.Count];
            for (var i = 0; i < pts.Length; i++) pts[i] = ApronGeometry.ToWorld(_polygon[i], 0.15f);
            UnityEditor.Handles.color = new Color(c.r, c.g, c.b, 1f);
            UnityEditor.Handles.DrawAAPolyLine(3f, pts);
            UnityEditor.Handles.DrawAAPolyLine(3f, pts[^1], pts[0]);
            // tô kín bằng quạt tam giác — đa giác lõm có thể tô lố một chút, chỉ để nhìn
            UnityEditor.Handles.color = c;
            for (var i = 1; i < pts.Length - 1; i++) UnityEditor.Handles.DrawAAConvexPolygon(pts[0], pts[i], pts[i + 1]);
        }
#endif
    }
}
