using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Scenarios.Apron
{
    /// <summary>
    /// Bản đồ logic của sân đỗ trong cảnh (nằm ở cảnh con <c>Apron_TSN_Logic</c>): tra vùng / điểm / tuyến theo id và
    /// theo vị trí. Kịch bản chỉ làm việc qua lớp này, không tìm GameObject theo tên.
    /// </summary>
    public sealed class ApronMap : MonoBehaviour
    {
        public static ApronMap Current { get; private set; }

        [SerializeField] private ApronLayout _layout;
        [SerializeField] private List<ApronZone> _zones = new();
        [SerializeField] private List<ApronMarker> _markers = new();
        [SerializeField] private List<ApronRoute> _routes = new();

        public ApronLayout Layout => _layout;
        public IReadOnlyList<ApronZone> Zones => _zones;
        public IReadOnlyList<ApronMarker> Markers => _markers;
        public IReadOnlyList<ApronRoute> Routes => _routes;

        public void Setup(ApronLayout layout, List<ApronZone> zones, List<ApronMarker> markers, List<ApronRoute> routes)
        {
            _layout = layout;
            _zones = zones;
            _markers = markers;
            _routes = routes;
        }

        private void OnEnable() => Current = this;

        private void OnDisable()
        {
            if (Current == this) Current = null;
        }

        public ApronZone Zone(string id) => _zones.Find(z => z != null && z.Id == id);
        public ApronMarker Marker(string id) => _markers.Find(m => m != null && m.Id == id);
        public ApronRoute Route(string id) => _routes.Find(r => r != null && r.Id == id);

        /// <summary>Mọi vùng chứa vị trí (có thể chồng nhau, vd. ERA nằm trong sân bê tông).</summary>
        public List<ApronZone> ZonesAt(Vector3 world, List<ApronZone> result = null)
        {
            result ??= new List<ApronZone>();
            result.Clear();
            foreach (var z in _zones)
                if (z != null && z.Contains(world)) result.Add(z);
            return result;
        }

        /// <summary>
        /// Tốc độ tối đa tại vị trí: chỉ xét các vùng có <see cref="ApronZone.Priority"/> cao nhất đang chứa điểm (vùng cụ
        /// thể thắng vùng chung — đường công vụ thắng nền bê tông, đường nối thắng đường lăn ở chỗ cắt), lấy nhỏ nhất trong
        /// số đó. Ngoài mọi vùng = 0 (không được vào).
        /// </summary>
        public float SpeedLimitAt(Vector3 world, VehicleMask vehicle)
        {
            var limit = 0f;
            var best = int.MinValue;
            foreach (var z in _zones)
            {
                if (z == null || !z.Contains(world)) continue;
                var v = z.Allows(vehicle) ? z.SpeedLimitKmh : 0f;
                if (z.Priority > best)
                {
                    best = z.Priority;
                    limit = v;
                }
                else if (z.Priority == best) limit = Mathf.Min(limit, v);
            }
            return limit;
        }

        /// <summary>Vùng quyết định luật tại vị trí (ưu tiên cao nhất), null nếu ngoài mọi vùng.</summary>
        public ApronZone GoverningZoneAt(Vector3 world)
        {
            ApronZone pick = null;
            foreach (var z in _zones)
                if (z != null && z.Contains(world) && (pick == null || z.Priority > pick.Priority)) pick = z;
            return pick;
        }
    }
}
