using System;
using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Lưu tiến độ khám phá theo máy (PlayerPrefs <c>agvs.explore.&lt;xe&gt;</c>, id bộ phận cách nhau dấu phẩy) để Main Menu
    /// S-02 hiện chip "Đã khám phá x/35" và vào lại cảnh vẫn giữ các bộ phận đã xem. Chưa có máy chủ: chỉ lưu cục bộ.
    /// </summary>
    public static class ExploreProgressStore
    {
        /// <summary>Số bộ phận mặc định khi xe chưa từng mở cảnh (danh mục F4D / F16D đều 35).</summary>
        public const int DefaultTotal = 35;

        private static string Key(string vehicle) => "agvs.explore." + (vehicle ?? string.Empty).Trim().ToUpperInvariant().Replace(' ', '_');

        /// <summary>Chuỗi lưu: id không trùng, xếp theo thứ tự chữ để lưu lại cùng tập thì cùng chuỗi.</summary>
        public static string Serialize(IEnumerable<string> ids)
        {
            var set = new SortedSet<string>(StringComparer.Ordinal);
            if (ids != null)
                foreach (var id in ids)
                    if (!string.IsNullOrWhiteSpace(id)) set.Add(id.Trim());
            return string.Join(",", set);
        }

        public static IReadOnlyCollection<string> Parse(string value)
        {
            var set = new HashSet<string>(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(value)) return set;
            foreach (var id in value.Split(','))
                if (!string.IsNullOrWhiteSpace(id)) set.Add(id.Trim());
            return set;
        }

        public static void Save(string vehicle, ExploreProgress progress)
        {
            if (string.IsNullOrEmpty(vehicle) || progress == null) return;
            PlayerPrefs.SetString(Key(vehicle), Serialize(progress.DiscoveredIds));
            PlayerPrefs.SetInt(Key(vehicle) + ".total", progress.Total);
            PlayerPrefs.Save();
        }

        /// <summary>Đánh dấu lại các bộ phận đã lưu (id không còn trong cảnh thì bỏ qua).</summary>
        public static void Restore(string vehicle, ExploreProgress progress)
        {
            if (string.IsNullOrEmpty(vehicle) || progress == null) return;
            foreach (var id in Parse(PlayerPrefs.GetString(Key(vehicle), string.Empty))) progress.MarkDiscovered(id);
        }

        /// <summary>Đã khám phá / tổng của một xe — tổng lấy từ lần lưu gần nhất, chưa có thì <see cref="DefaultTotal"/>.</summary>
        public static (int discovered, int total) Read(string vehicle)
        {
            var total = PlayerPrefs.GetInt(Key(vehicle) + ".total", DefaultTotal);
            var n = Parse(PlayerPrefs.GetString(Key(vehicle), string.Empty)).Count;
            return (Mathf.Min(n, total), total);
        }
    }
}
