using System.Collections.Generic;
using System.IO;
using AGVS.Scenarios.Apron;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Cảnh nền xa của sân đỗ (MAP-05 phần không phụ thuộc model): khu dân cư phía bắc nhà ga, nhà chứa máy bay
    /// thứ hai (khối), đường chân trời có đồi và dải thành phố. Nhà dân là khối hộp + mái, chia ô 200 m, mỗi (ô, vật liệu) gộp
    /// thành 1 mesh tĩnh nên chỉ vài chục draw call cho ~1.500 nhà (~30k tam giác). Nhà ga, ống lồng, tàu bay: chờ model từ Duy
    /// (hiện là khối thô trong <c>Apron_TSN_Buildings</c>).
    /// </summary>
    internal static class ApronScenery
    {
        private const string MeshDir = "Assets/_AGVS/Art/Models/Apron/Generated/Scenery";
        private const string MatDir = "Assets/_AGVS/Art/Materials/Apron/Scenery";
        private const float CellSize = 200f;
        private const float HorizonRadius = 1950f;

        private static readonly Color[] Roofs =
        {
            new(0.62f, 0.25f, 0.16f), new(0.55f, 0.55f, 0.52f), new(0.3f, 0.36f, 0.45f), new(0.7f, 0.46f, 0.25f),
        };

        private static readonly Color[] Walls =
        {
            new(0.86f, 0.82f, 0.7f), new(0.78f, 0.84f, 0.8f), new(0.88f, 0.78f, 0.72f), new(0.8f, 0.8f, 0.84f),
        };

        public static int Build(Transform root, ApronLayout l)
        {
            Directory.CreateDirectory(MeshDir);
            Directory.CreateDirectory(MatDir);
            var rng = new System.Random(l.detailSeed * 31 + 5);
            var cells = new Dictionary<(int, int, int), Chunk>();
            var houses = 0;

            // khu dân cư: các dãy phố phía bắc nhà ga, cách mép nhà ga ≥ 190 m
            var z0 = l.terminalFrontZ + 190f;
            for (var gx = -500f; gx < 1050f; gx += 15f)
            for (var gz = z0; gz < z0 + 420f; gz += 17f)
            {
                var col = Mathf.FloorToInt((gx + 500f) / 15f);
                var row = Mathf.FloorToInt((gz - z0) / 17f);
                if (col % 7 == 6 || row % 5 == 4) continue;          // đường phố giữa các khối nhà
                if (rng.NextDouble() < 0.22) continue;               // ô trống / vườn
                var w = Lerp(rng, 6f, 9.5f);
                var d = Lerp(rng, 8f, 12f);
                var h = Lerp(rng, 5f, 11.5f);
                var p = new Vector3(gx + Lerp(rng, -1.5f, 1.5f), 0f, gz + Lerp(rng, -2f, 2f));
                var wallIdx = rng.Next(Walls.Length);
                var roofIdx = rng.Next(Roofs.Length);
                var yaw = rng.NextDouble() < 0.5 ? 0f : 90f;
                var chunkWall = Get(cells, p, wallIdx);          // thân nhà: 4 vật liệu tường
                chunkWall.Box(p + Vector3.up * (h * 0.5f), new Vector3(w, h, d), yaw);
                var chunkRoof = Get(cells, p, 4 + roofIdx);      // mái: 4 vật liệu mái
                chunkRoof.Roof(p + Vector3.up * h, new Vector3(w + 0.6f, 1.6f + (float)rng.NextDouble() * 1.4f, d + 0.6f), yaw);
                houses++;
            }


            var group = new GameObject("Scenery").transform;
            group.SetParent(root, false);
            var mats = Materials();
            var n = 0;
            foreach (var kv in cells)
            {
                var (cx, cz, mi) = kv.Key;
                var mesh = kv.Value.ToMesh($"Scenery_{cx}_{cz}_{mi}");
                var path = $"{MeshDir}/{mesh.name}.asset";
                var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (existing != null) { existing.Clear(); EditorUtility.CopySerialized(mesh, existing); mesh = existing; }
                else AssetDatabase.CreateAsset(mesh, path);
                var go = new GameObject($"Cell_{cx}_{cz}_{mi}", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(group, false);
                go.GetComponent<MeshFilter>().sharedMesh = mesh;
                var mr = go.GetComponent<MeshRenderer>();
                mr.sharedMaterial = mats[mi];
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                go.isStatic = true;
                var lod = go.AddComponent<LODGroup>();
                lod.SetLODs(new[] { new LOD(0.02f, new Renderer[] { mr }) });
                lod.RecalculateBounds();
                n++;
            }
            Horizon(group, l);
            AGVS.Core.AgvsLog.Info("Map", $"Cảnh nền xa: {houses} nhà dân, {n} mesh ô, đường chân trời");
            return houses;
        }

        private static float Lerp(System.Random r, float a, float b) => a + (float)r.NextDouble() * (b - a);

        private static Chunk Get(Dictionary<(int, int, int), Chunk> cells, Vector3 p, int mat)
        {
            var key = (Mathf.FloorToInt(p.x / CellSize), Mathf.FloorToInt(p.z / CellSize), mat);
            if (!cells.TryGetValue(key, out var c)) cells[key] = c = new Chunk();
            return c;
        }

        // ------------------------------------------------------------------ đường chân trời
        private static void Horizon(Transform parent, ApronLayout l)
        {
            const int segments = 720;
            var center = new Vector3(250f, 0f, 150f);
            var rng = new System.Random(l.detailSeed * 17 + 3);
            var heights = new float[segments];
            // đồi lượn phía nam + dải toà nhà thành phố phía bắc
            for (var i = 0; i < segments; i++)
            {
                var a = i / (float)segments * Mathf.PI * 2f;
                var hill = 18f + 22f * Mathf.PerlinNoise(a * 3.1f, 0.5f) + 12f * Mathf.PerlinNoise(a * 9.3f, 3.1f);
                heights[i] = hill;
            }
            for (var i = 0; i < segments;)
            {
                var a = i / (float)segments * Mathf.PI * 2f;
                var north = Mathf.Clamp01(Mathf.Sin(a) * 1.4f);           // sin > 0 ⇒ phía +Z (bắc, hướng nhà ga)
                var span = 2 + rng.Next(5);
                var tower = north > 0.2f && rng.NextDouble() < 0.55 * north ? Lerp(rng, 30f, 110f) * north : 0f;
                for (var k = 0; k < span && i < segments; k++, i++) heights[i] = Mathf.Max(heights[i], tower);
            }

            var verts = new List<Vector3>();
            var tris = new List<int>();
            var uvs = new List<Vector2>();
            for (var i = 0; i < segments; i++)
            {
                var a0 = i / (float)segments * Mathf.PI * 2f;
                var a1 = (i + 1) / (float)segments * Mathf.PI * 2f;
                var p0 = center + new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)) * HorizonRadius;
                var p1 = center + new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)) * HorizonRadius;
                var h = heights[i];
                var b = verts.Count;
                verts.Add(p0 + Vector3.down * 8f); verts.Add(p0 + Vector3.up * h);
                verts.Add(p1 + Vector3.up * h); verts.Add(p1 + Vector3.down * 8f);
                uvs.Add(Vector2.zero); uvs.Add(Vector2.up); uvs.Add(Vector2.one); uvs.Add(Vector2.right);
                // nhìn từ trong vòng ra: mặt quay vào tâm
                tris.AddRange(new[] { b, b + 2, b + 1, b, b + 3, b + 2 });
            }
            var mesh = new Mesh { name = "Scenery_Horizon", indexFormat = UnityEngine.Rendering.IndexFormat.UInt16 };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var path = $"{MeshDir}/Scenery_Horizon.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) { existing.Clear(); EditorUtility.CopySerialized(mesh, existing); mesh = existing; }
            else AssetDatabase.CreateAsset(mesh, path);
            var go = new GameObject("Horizon", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = HorizonMat();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            go.isStatic = true;
            var lod = go.AddComponent<LODGroup>();
            lod.SetLODs(new[] { new LOD(0.001f, new Renderer[] { mr }) });
        }

        // ------------------------------------------------------------------ vật liệu
        private static Material[] Materials()
        {
            var list = new List<Material>();
            for (var i = 0; i < 4; i++) list.Add(Lit($"M_Scenery_Wall{i}", Walls[i], 0.15f));
            for (var i = 0; i < 4; i++) list.Add(Lit($"M_Scenery_Roof{i}", Roofs[i], 0.2f));
            // chỉ số 4+ trong khoá = mái; ghép lại: 0–3 tường, 4–7 mái
            return list.ToArray();
        }

        private static Material HorizonMat()
        {
            var m = Lit("M_Scenery_Horizon", new Color(0.33f, 0.4f, 0.48f), 0f);
            return m;
        }

        private static Material Lit(string name, Color c, float smooth)
        {
            var path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name, enableInstancing = true };
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", smooth);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        /// <summary>Mesh gộp các khối nhà của một ô, một vật liệu.</summary>
        private sealed class Chunk
        {
            private readonly List<Vector3> _v = new();
            private readonly List<int> _t = new();

            private void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                var k = _v.Count;
                _v.AddRange(new[] { a, b, c, d });
                _t.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
            }

            private static Vector3 Rot(Vector3 local, Vector3 origin, float yaw) => origin + Quaternion.Euler(0f, yaw, 0f) * local;

            public void Box(Vector3 center, Vector3 size, float yaw)
            {
                var h = size * 0.5f;
                Vector3 P(float x, float y, float z) => Rot(new Vector3(x * h.x, y * h.y, z * h.z), center, yaw);
                // 4 vách + nóc (đáy bỏ). Mặt hướng ra ngoài, khung hình chiều kim đồng hồ nhìn từ ngoài.
                Quad(P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), P(1, -1, -1));
                Quad(P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1), P(-1, -1, 1));
                Quad(P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1), P(-1, -1, -1));
                Quad(P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), P(1, -1, 1));
                Quad(P(-1, 1, -1), P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1));
            }

            /// <summary>Mái hai dốc: đáy size.x × size.z đặt tại <paramref name="baseCenter"/>, cao size.y.</summary>
            public void Roof(Vector3 baseCenter, Vector3 size, float yaw)
            {
                var hx = size.x * 0.5f;
                var hz = size.z * 0.5f;
                Vector3 P(float x, float y, float z) => Rot(new Vector3(x, y, z), baseCenter, yaw);
                // sống mái dọc theo trục z
                Quad(P(-hx, 0, -hz), P(0, size.y, -hz), P(0, size.y, hz), P(-hx, 0, hz));
                Quad(P(hx, 0, hz), P(0, size.y, hz), P(0, size.y, -hz), P(hx, 0, -hz));
                var k = _v.Count;
                _v.AddRange(new[] { P(-hx, 0, -hz), P(hx, 0, -hz), P(0, size.y, -hz), P(hx, 0, hz), P(-hx, 0, hz), P(0, size.y, hz) });
                _t.AddRange(new[] { k, k + 2, k + 1, k + 3, k + 5, k + 4 });
            }

            public Mesh ToMesh(string name)
            {
                var m = new Mesh { name = name };
                if (_v.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(_v);
                m.SetTriangles(_t, 0);
                m.RecalculateNormals();
                m.RecalculateBounds();
                return m;
            }
        }
    }
}
