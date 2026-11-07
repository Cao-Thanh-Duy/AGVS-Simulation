using System.Collections.Generic;
using System.IO;
using AGVS.Scenarios.Apron;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Chi tiết mặt đất sân đỗ (MAP-02 phần 2), sinh từ bố cục: vết dầu + vết lốp ở stand / bãi GSE / chỗ cắt (decal mesh
    /// nhân màu, <c>AGVS/ApronStain</c>), gờ viền bãi GSE / khu hành lý, nắp cống dọc đường công vụ và quanh stand.
    /// Mỗi loại gộp thành 1 mesh → vài draw call cho cả sân; ngẫu nhiên theo <see cref="ApronLayout.detailSeed"/> nên dựng lại ra y hệt.
    /// </summary>
    internal static class ApronDetails
    {
        private const string MeshDir = "Assets/_AGVS/Art/Models/Apron/Generated/Details";
        private const string MatDir = "Assets/_AGVS/Art/Materials/Apron";
        private const string DrainTex = "Assets/_AGVS/Art/Textures/Apron/T_Apron_Drain_BaseColor.png";
        private const float StainY = 0.012f;

        public static (int stains, int kerbs, int drains) Build(Transform root, ApronLayout l)
        {
            Directory.CreateDirectory(MeshDir);
            var group = new GameObject("Details").transform;
            group.SetParent(root, false);
            if (!l.autoDetails) return (0, 0, 0);
            var rng = new System.Random(l.detailSeed);

            var oil = new MeshBuilder();
            var tyre = new MeshBuilder();
            oil.Scale = 0.5f; // vết dầu thật chỉ rộng vài chục cm tới ~1 m
            BuildStains(l, rng, oil, tyre);
            Emit(group, "Stains_Oil", oil, StainMat("M_Apron_StainOil", false, new Color(0.10f, 0.08f, 0.06f), 0.8f), false);
            Emit(group, "Stains_Tyre", tyre, StainMat("M_Apron_StainTyre", true, new Color(0.06f, 0.06f, 0.06f), 0.7f), false);

            var kerb = new MeshBuilder();
            var kerbs = BuildKerbs(l, kerb);
            Emit(group, "Kerbs", kerb, KerbMaterial(), true);

            var drain = new MeshBuilder();
            var drains = BuildDrains(l, rng, drain);
            Emit(group, "Drains", drain, DrainMat(), true);
            return (oil.Count + tyre.Count, kerbs, drains);
        }

        // ------------------------------------------------------------------ vết bẩn
        private static void BuildStains(ApronLayout l, System.Random rng, MeshBuilder oil, MeshBuilder tyre)
        {
            float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);
            var spec = l.Spec("A320");
            foreach (var s in l.stands)
            {
                var f = ApronGeometry.Forward(s.headingDeg);
                var r = ApronGeometry.Right(s.headingDeg);
                var tail = s.nose - f * spec.length;
                // dưới càng mũi, dưới 2 càng chính, dưới 2 động cơ (dầu thấm xuống bê tông)
                oil.Quad(s.nose - f * spec.noseGearFromNose + r * R(-0.3f, 0.3f), s.headingDeg + R(0, 360), R(1.2f, 2.2f), R(1.2f, 2.2f), R(0.5f, 0.9f), R(0, 99), StainY);
                foreach (var side in new[] { -1f, 1f })
                {
                    oil.Quad(s.nose - f * (spec.length * 0.46f) + r * side * 3.8f, R(0, 360), R(1.6f, 3f), R(1.6f, 3f), R(0.5f, 0.9f), R(0, 99), StainY);
                    oil.Quad(s.nose - f * (spec.length * 0.36f) + r * side * 5.7f, R(0, 360), R(2f, 3.6f), R(2f, 3.6f), R(0.6f, 1f), R(0, 99), StainY);
                    // vệt lốp phanh trước vạch dừng: hai vệt song song theo hướng tàu bay
                    tyre.Quad(s.nose - f * (spec.noseGearFromNose + 3f) + r * side * 0.45f, s.headingDeg, 0.5f, R(5f, 9f), R(0.5f, 0.8f), R(0, 99), StainY);
                }
                // dầu rơi vãi của xe phục vụ ở điểm chờ thiết bị
                if (rng.NextDouble() < 0.7)
                    oil.Quad(s.nose + f * l.waitPointDistance + r * R(-3f, 3f), R(0, 360), R(0.8f, 1.6f), R(0.8f, 1.6f), R(0.4f, 0.8f), R(0, 99), StainY);
                // vệt kéo cao su ở khu đẩy lùi phía sau đuôi
                tyre.Quad(tail - f * 12f + r * R(-2f, 2f), s.headingDeg, 0.8f, R(10f, 18f), R(0.35f, 0.6f), R(0, 99), StainY);
            }

            // bãi GSE: vài ô có vết dầu
            foreach (var row in l.parkingRows)
            {
                var f = ApronGeometry.Forward(row.headingDeg);
                var r = ApronGeometry.Right(row.headingDeg);
                for (var i = 0; i < row.count; i++)
                {
                    if (rng.NextDouble() > 0.45) continue;
                    var c = row.origin + r * (row.bay.x * (i + 0.5f)) + f * (row.bay.y * R(0.35f, 0.7f));
                    oil.Quad(c, R(0, 360), R(0.9f, 1.8f), R(0.9f, 1.8f), R(0.5f, 0.9f), R(0, 99), StainY);
                }
            }

            // chỗ cắt: xe phanh trước vạch dừng
            foreach (var c in l.crossings)
            {
                var f = ApronGeometry.Forward(c.headingDeg);
                var r = ApronGeometry.Right(c.headingDeg);
                foreach (var side in new[] { -1f, 1f })
                {
                    var line = c.center - f * (c.stopOffset * side);
                    foreach (var lane in new[] { -1f, 1f })
                        tyre.Quad(line - f * side * 3f + r * lane * c.width * 0.22f, c.headingDeg, 0.45f, R(4f, 7f), R(0.5f, 0.8f), R(0, 99), StainY);
                }
            }
        }

        // ------------------------------------------------------------------ gờ viền
        // shader mặt đất chiếu UV theo mặt phẳng XZ nên mặt đứng của bó vỉa ra đen: dùng Lit thường
        private static Material KerbMaterial()
        {
            const string path = "Assets/_AGVS/Art/Materials/Apron/M_Apron_Kerb.mat";
            var m = UnityEditor.AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "M_Apron_Kerb", enableInstancing = true };
            m.SetColor("_BaseColor", new Color(0.56f, 0.57f, 0.57f));
            m.SetFloat("_Smoothness", 0.15f);
            UnityEditor.AssetDatabase.CreateAsset(m, path);
            return m;
        }

        private static int BuildKerbs(ApronLayout l, MeshBuilder mb)
        {
            var count = 0;
            foreach (var a in l.areas)
            {
                if (a.kind != AreaKind.GsePark && a.kind != AreaKind.Baggage) continue;
                for (var i = 0; i < a.polygon.Count; i++)
                {
                    var p0 = a.polygon[i];
                    var p1 = a.polygon[(i + 1) % a.polygon.Count];
                    var len = Vector2.Distance(p0, p1);
                    var steps = Mathf.Max(1, Mathf.CeilToInt(len / 0.5f));
                    var dir = (p1 - p0) / len;
                    var runStart = -1f;
                    for (var k = 0; k <= steps; k++)
                    {
                        var d = Mathf.Min(len, k * 0.5f);
                        var inGap = k < steps ? NearRoad(l, p0 + dir * d, 0.8f) : true;
                        if (!inGap && runStart < 0f) runStart = d;
                        if (inGap && runStart >= 0f)
                        {
                            if (d - runStart > 0.6f) { mb.Kerb(p0 + dir * runStart, p0 + dir * d, 0.28f, 0.14f); count++; }
                            runStart = -1f;
                        }
                    }
                }
            }
            return count;
        }

        private static bool NearRoad(ApronLayout l, Vector2 p, float margin)
        {
            foreach (var r in l.roads)
            {
                if (r.kind != RoadKind.ServiceRoad && r.kind != RoadKind.Connector) continue;
                if (ApronGeometry.DistanceToPolyline(r.points, p) < r.width * 0.5f + margin) return true;
            }
            return false;
        }

        // ------------------------------------------------------------------ nắp cống
        private static int BuildDrains(ApronLayout l, System.Random rng, MeshBuilder mb)
        {
            var n = 0;
            foreach (var road in l.roads)
            {
                if (road.kind != RoadKind.ServiceRoad) continue;
                for (var k = 0; k + 1 < road.points.Count; k++)
                {
                    var a = road.points[k];
                    var b = road.points[k + 1];
                    var len = Vector2.Distance(a, b);
                    var dir = (b - a) / len;
                    var right = new Vector2(dir.y, -dir.x);
                    for (var d = 20f; d < len; d += 40f)
                    {
                        var c = a + dir * d + right * (road.width * 0.5f + 1.0f);
                        mb.Quad(c, Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg, 0.9f, 0.5f, 1f, (float)rng.NextDouble(), 0.016f); n++;
                    }
                }
            }
            foreach (var s in l.stands)
            {
                // hai nắp cống ở hai bên đường dẫn vào stand, phía trước mũi tàu bay
                foreach (var side in new[] { -1f, 1f })
                {
                    var c = s.nose + ApronGeometry.Right(s.headingDeg) * side * 9f - ApronGeometry.Forward(s.headingDeg) * 20f;
                    mb.Quad(c, s.headingDeg, 0.7f, 0.7f, 1f, (float)rng.NextDouble(), 0.016f); n++;
                }
            }
            return n;
        }

        // ------------------------------------------------------------------ vật liệu + mesh
        private static void Emit(Transform parent, string name, MeshBuilder mb, Material mat, bool collidable)
        {
            if (mb.Count == 0) return;
            var mesh = mb.ToMesh(name);
            var path = $"{MeshDir}/{name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) { existing.Clear(); EditorUtility.CopySerialized(mesh, existing); mesh = existing; }
            else AssetDatabase.CreateAsset(mesh, path);
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            go.isStatic = true;
            if (collidable) go.layer = Mathf.Max(0, LayerMask.NameToLayer("Ground"));
        }

        private static Material StainMat(string name, bool streak, Color tint, float strength)
        {
            var path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("AGVS/ApronStain")) { name = name, enableInstancing = true };
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetColor("_Tint", tint);
            m.SetFloat("_Strength", strength);
            m.SetFloat("_Kind", streak ? 1f : 0f);
            m.DisableKeyword("_KIND_BLOB");
            m.DisableKeyword("_KIND_STREAK");
            m.EnableKeyword(streak ? "_KIND_STREAK" : "_KIND_BLOB");
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material DrainMat()
        {
            var path = $"{MatDir}/M_Apron_Drain.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            Directory.CreateDirectory(Path.GetDirectoryName(DrainTex));
            if (!File.Exists(DrainTex))
            {
                // lưới thoát nước: nền đen, khe đứng sáng — vẽ bằng code, không cần texture ngoài
                const int s = 128;
                var t = new Texture2D(s, s, TextureFormat.RGB24, false);
                for (var y = 0; y < s; y++)
                for (var x = 0; x < s; x++)
                {
                    var border = x < 6 || y < 6 || x > s - 7 || y > s - 7;
                    var slot = !border && (x % 16) > 4 && (x % 16) < 12 && y > 14 && y < s - 15;
                    t.SetPixel(x, y, border ? new Color(0.35f, 0.36f, 0.37f) : slot ? new Color(0.02f, 0.02f, 0.02f) : new Color(0.24f, 0.25f, 0.26f));
                }
                File.WriteAllBytes(DrainTex, t.EncodeToPNG());
                Object.DestroyImmediate(t);
                AssetDatabase.ImportAsset(DrainTex, ImportAssetOptions.ForceSynchronousImport);
                var imp = (TextureImporter)AssetImporter.GetAtPath(DrainTex);
                imp.mipmapEnabled = true;
                imp.anisoLevel = 8;
                imp.SaveAndReimport();
            }
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "M_Apron_Drain", enableInstancing = true };
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(DrainTex));
            m.SetFloat("_Metallic", 0.7f);
            m.SetFloat("_Smoothness", 0.35f);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        /// <summary>Gộp nhiều hình (quad, gờ) thành một mesh.</summary>
        private sealed class MeshBuilder
        {
            private readonly List<Vector3> _v = new();
            private readonly List<Vector2> _uv = new();
            private readonly List<Vector2> _uv1 = new();
            private readonly List<int> _t = new();
            public int Count { get; private set; }
            public float Scale = 1f; // hệ số cỡ chung của mọi quad

            /// <summary>Quad phẳng (y), xoay quanh trục đứng. UV 0..1; UV1 = (hạt giống, độ đậm) cho shader vết bẩn.</summary>
            public void Quad(Vector2 center, float headingDeg, float width, float length, float strength, float seed, float y)
            {
                var f = ApronGeometry.Forward(headingDeg);
                var r = ApronGeometry.Right(headingDeg);
                var h = new[] { (-1f, -1f, 0f, 0f), (-1f, 1f, 0f, 1f), (1f, 1f, 1f, 1f), (1f, -1f, 1f, 0f) };
                var b = _v.Count;
                foreach (var (sx, sf, u, v) in h)
                {
                    var p = center + r * (sx * width * 0.5f * Scale) + f * (sf * length * 0.5f * Scale);
                    _v.Add(new Vector3(p.x, y, p.y));
                    _uv.Add(new Vector2(u, v));
                    _uv1.Add(new Vector2(seed * 40f, strength));
                }
                _t.AddRange(new[] { b, b + 1, b + 2, b, b + 2, b + 3 });
                Count++;
            }

            /// <summary>Gờ hộp dọc đoạn a→b: mặt trên + hai mặt bên; UV theo mét.</summary>
            public void Kerb(Vector2 a, Vector2 b, float width, float height)
            {
                var dir = (b - a).normalized;
                var n = new Vector2(dir.y, -dir.x) * (width * 0.5f);
                var len = Vector2.Distance(a, b);
                void Face(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float uLen, float vLen)
                {
                    var k = _v.Count;
                    _v.AddRange(new[] { p0, p1, p2, p3 });
                    _uv.AddRange(new[] { new Vector2(0, 0), new Vector2(0, vLen), new Vector2(uLen, vLen), new Vector2(uLen, 0) });
                    _uv1.AddRange(new[] { Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero });
                    _t.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
                }
                Vector3 P(Vector2 p, float y) => new(p.x, y, p.y);
                var tl0 = P(a - n, height); var tr0 = P(a + n, height); var tl1 = P(b - n, height); var tr1 = P(b + n, height);
                Face(tl0, tl1, tr1, tr0, len, width); // mặt trên (chiều kim đồng hồ nhìn từ trên)
                Face(P(a - n, 0f), P(b - n, 0f), tl1, tl0, len, height);
                Face(tr0, tr1, P(b + n, 0f), P(a + n, 0f), len, height);
                Count++;
            }

            public Mesh ToMesh(string name)
            {
                var m = new Mesh { name = name };
                if (_v.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.SetVertices(_v);
                m.SetUVs(0, _uv);
                m.SetUVs(1, _uv1);
                m.SetTriangles(_t, 0);
                m.RecalculateNormals();
                m.RecalculateBounds();
                // gờ + nắp cống phải hướng lên: nếu pháp tuyến hướng xuống thì lật chiều tam giác
                var nrm = m.normals;
                var flip = 0;
                for (var i = 0; i < nrm.Length; i += 1) if (nrm[i].y < -0.9f) flip++;
                if (flip > nrm.Length / 2)
                {
                    var t = m.triangles;
                    for (var i = 0; i < t.Length; i += 3) (t[i + 1], t[i + 2]) = (t[i + 2], t[i + 1]);
                    m.triangles = t;
                    m.RecalculateNormals();
                }
                return m;
            }
        }
    }
}
