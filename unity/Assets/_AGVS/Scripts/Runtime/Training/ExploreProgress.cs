using System;
using System.Collections.Generic;

namespace AGVS.Training
{
    /// <summary>
    /// Tiến độ khám phá (logic thuần, test EditMode): bộ phận nào đã mở thẻ thông tin, đếm theo khu vực.
    /// Một bộ phận chỉ tính một lần dù mở nhiều lần.
    /// </summary>
    public sealed class ExploreProgress
    {
        private readonly Dictionary<string, PartZone> _parts = new();
        private readonly HashSet<string> _discovered = new();

        /// <summary>Phát khi một bộ phận được khám phá lần đầu (id).</summary>
        public event Action<string> Discovered;

        public int Total => _parts.Count;
        public int DiscoveredCount => _discovered.Count;
        public bool IsComplete => _parts.Count > 0 && _discovered.Count == _parts.Count;

        /// <summary>Khai báo bộ phận cần khám phá. Khai báo trùng id thì giữ khu vực khai báo sau.</summary>
        public void Register(string id, PartZone zone)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("Bộ phận phải có id", nameof(id));
            _parts[id] = zone;
        }

        public bool IsDiscovered(string id) => id != null && _discovered.Contains(id);

        /// <summary>Id các bộ phận đã khám phá (để lưu lại giữa các lần vào cảnh — <see cref="ExploreProgressStore"/>).</summary>
        public IEnumerable<string> DiscoveredIds => _discovered;

        /// <summary>Đánh dấu đã khám phá. Trả về true nếu là lần đầu; id chưa khai báo thì bỏ qua.</summary>
        public bool MarkDiscovered(string id)
        {
            if (id == null || !_parts.ContainsKey(id) || !_discovered.Add(id)) return false;
            Discovered?.Invoke(id);
            return true;
        }

        public int TotalIn(PartZone zone)
        {
            var n = 0;
            foreach (var z in _parts.Values) if (z == zone) n++;
            return n;
        }

        public int DiscoveredIn(PartZone zone)
        {
            var n = 0;
            foreach (var id in _discovered) if (_parts[id] == zone) n++;
            return n;
        }

        /// <summary>Tỉ lệ 0..1 (0 khi chưa có bộ phận nào).</summary>
        public float Fraction => _parts.Count == 0 ? 0f : (float)_discovered.Count / _parts.Count;
    }
}
