using System.Collections.Generic;
using System.Text;
using AGVS.Scenarios.Apron;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// AGVS ▸ Map ▸ Kiểm tra LOD (MAP-07): liệt kê renderer lớn hơn 1 m ở các cảnh sân đỗ đang mở mà không nằm dưới LODGroup.
    /// Mặt đất / vạch sơn / vết bẩn (mesh phẳng sát đất, chia ô theo bố cục) được miễn.
    /// </summary>
    internal static class ApronLodCheck
    {
        private static readonly string[] ExemptNames = { "Ground", "Markings", "Paint", "Stains", "Drains", "Kerbs", "Line_", "Surface", "Placeholder" }; // Placeholder: khối thô chờ model thật (model thật phải có LOD)

        [MenuItem("AGVS/Map/Kiểm tra LOD")]
        public static void Run()
        {
            var missing = Scan();
            if (missing.Count == 0) { Debug.Log("[AGVS/Map] Kiểm tra LOD: mọi renderer > 1 m đều có LODGroup (mặt đất được miễn) ✔"); return; }
            var sb = new StringBuilder($"[AGVS/Map] {missing.Count} renderer > 1 m chưa có LODGroup:\n");
            foreach (var m in missing) sb.AppendLine("- " + m);
            Debug.LogWarning(sb.ToString());
        }

        public static List<string> Scan()
        {
            var list = new List<string>();
            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (!scene.isLoaded || !scene.name.StartsWith("Apron_TSN")) continue;
                foreach (var root in scene.GetRootGameObjects())
                foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                {
                    if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                    if (r.GetComponentInParent<LODGroup>(true) != null) continue;
                    var s = r.bounds.size;
                    var flat = s.y < 0.5f; // mesh sát đất (vạch, vết, ô đỗ)
                    if (Mathf.Max(s.x, s.y, s.z) <= 1f || flat || Exempt(r.transform)) continue;
                    list.Add($"{scene.name}/{Path(r.transform)}  ({s.x:0.#}×{s.y:0.#}×{s.z:0.#} m)");
                }
            }
            return list;
        }

        private static bool Exempt(Transform t)
        {
            for (var p = t; p != null; p = p.parent)
                foreach (var n in ExemptNames)
                    if (p.name.Contains(n)) return true;
            return false;
        }

        private static string Path(Transform t)
        {
            var s = t.name;
            for (var p = t.parent; p != null; p = p.parent) s = p.name + "/" + s;
            return s;
        }
    }
}
