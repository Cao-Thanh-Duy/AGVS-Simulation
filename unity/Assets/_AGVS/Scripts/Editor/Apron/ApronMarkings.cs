using System.Collections.Generic;
using System.IO;
using AGVS.Scenarios.Apron;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Sinh vạch sơn mặt đất sân đỗ (MAP-03) theo ICAO Annex 14 Vol I §5.2 và giáo trình M-095 / M-096, từ
    /// <see cref="ApronLayout"/>: vạch tự sinh (đường, stand, chỗ cắt, tuyến đẩy, ô đỗ) + vạch / chữ thêm tay của bài tập.
    /// Mọi vạch cùng màu gộp vào MỘT mesh (mỗi màu 1 draw call); mỗi chữ khác nhau 1 mesh + 1 material dùng chung.
    /// Kích thước số đo: vạch dẫn 0,15 m, vạch dừng 0,3 m, vạch giới hạn an toàn 0,2 m (Annex 14 §5.2.13–5.2.14);
    /// số nào giáo trình không ghi là prototype.
    /// </summary>
    internal sealed class ApronMarkings
    {
        private const string MeshDir = "Assets/_AGVS/Art/Models/Apron/Generated/Paint";
        private const string MatDir = "Assets/_AGVS/Art/Materials/Apron/Paint";
        private const float Lift = 0.036f; // sát mặt đường công vụ (0,032 m): nhìn thấp từ ghế lái không thấy hở; shader còn Offset để chắc chắn
        private const float LineBoost = 1.7f; // nét thật 0,15 m quá mảnh ở độ phân giải màn hình, vỡ nét khi nhìn xiên
        private const float LeadInRadius = 25f;
        private const float TextStretch = 2.5f; // chữ sơn kéo dài theo hướng lái như chữ thật trên sân đỗ

        private static readonly Dictionary<PaintColor, Color> Colors = new()
        {
            [PaintColor.White] = new Color(0.9f, 0.9f, 0.88f),
            [PaintColor.Yellow] = new Color(0.93f, 0.7f, 0.08f),
            [PaintColor.Red] = new Color(0.72f, 0.1f, 0.08f),
            [PaintColor.Black] = new Color(0.05f, 0.05f, 0.05f),
        };

        private sealed class Batch
        {
            public readonly List<Vector3> V = new();
            public readonly List<Vector2> UV = new();
            public readonly List<int> T = new();

            public void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float y, Vector2 uvMin, Vector2 uvMax)
            {
                var i = V.Count;
                V.Add(ApronGeometry.ToWorld(a, y));
                V.Add(ApronGeometry.ToWorld(b, y));
                V.Add(ApronGeometry.ToWorld(c, y));
                V.Add(ApronGeometry.ToWorld(d, y));
                UV.Add(new Vector2(uvMin.x, uvMin.y));
                UV.Add(new Vector2(uvMin.x, uvMax.y));
                UV.Add(new Vector2(uvMax.x, uvMax.y));
                UV.Add(new Vector2(uvMax.x, uvMin.y));
                // a-b-c-d theo chiều kim đồng hồ nhìn từ trên → mặt hướng lên trong Unity
                T.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
            }
        }

        private readonly Dictionary<PaintColor, Batch> _lines = new();
        private readonly Dictionary<(string text, PaintColor color), Batch> _texts = new();
        private readonly ApronLayout _l;

        public int LineCount { get; private set; }
        public int TextCount { get; private set; }

        private ApronMarkings(ApronLayout layout) => _l = layout;

        /// <summary>Sinh toàn bộ vạch vào <paramref name="root"/> (gốc [Generated]/Markings).</summary>
        public static ApronMarkings Build(ApronLayout layout, Transform root)
        {
            var m = new ApronMarkings(layout);
            if (layout.autoMarkings)
            {
                m.Roads();
                m.Crossings();
                m.Stands();
                m.Routes();
            }
            m.Parking();
            foreach (var mk in layout.markings) m.Polyline(mk.points, mk.width, mk.color, mk.style, mk.dash, mk.closed);
            foreach (var t in layout.paintTexts) m.Text(t.text, t.color, t.position, t.headingDeg, t.height, t.backing);
            m.Emit(root);
            return m;
        }

        // ------------------------------------------------------------------ vạch tự sinh
        private void Roads()
        {
            var left = new List<Vector2>();
            var right = new List<Vector2>();
            foreach (var r in _l.roads)
            {
                switch (r.kind)
                {
                    case RoadKind.ServiceRoad:
                    case RoadKind.Connector:
                        // vạch mép trắng liền 0,15 m cách mép 0,25 m; vạch giữa nét đứt 3 / 3 m khi ≥ 2 làn
                        ApronGeometry.Ribbon(r.points, r.width - 0.5f, left, right);
                        Polyline(left, 0.15f, PaintColor.White, LineStyle.Solid, default, false);
                        Polyline(right, 0.15f, PaintColor.White, LineStyle.Solid, default, false);
                        if (r.lanes >= 2) Polyline(r.points, 0.15f, PaintColor.White, LineStyle.Dashed, new Vector2(3f, 3f), false);
                        SpeedTexts(r);
                        break;
                    case RoadKind.Taxilane:
                    case RoadKind.Taxiway:
                        // tim đường lăn vàng liền 0,15 m; mép đường lăn chính: vạch đôi vàng
                        Polyline(r.points, 0.15f, PaintColor.Yellow, LineStyle.Solid, default, false);
                        if (r.kind == RoadKind.Taxiway)
                        {
                            ApronGeometry.Ribbon(r.points, r.width - 1f, left, right);
                            Polyline(left, 0.15f, PaintColor.Yellow, LineStyle.Double, default, false);
                            Polyline(right, 0.15f, PaintColor.Yellow, LineStyle.Double, default, false);
                        }
                        break;
                    case RoadKind.Runway:
                        // tim đường CHC trắng nét đứt 30 / 20 m rộng 0,9 m; mép trắng liền 0,9 m
                        Polyline(r.points, 0.9f, PaintColor.White, LineStyle.Dashed, new Vector2(30f, 20f), false);
                        ApronGeometry.Ribbon(r.points, r.width - 2f, left, right);
                        Polyline(left, 0.9f, PaintColor.White, LineStyle.Solid, default, false);
                        Polyline(right, 0.9f, PaintColor.White, LineStyle.Solid, default, false);
                        break;
                }
            }
        }

        /// <summary>Chữ tốc độ trên đường công vụ, mỗi chiều một chữ ở làn bên phải, đọc theo chiều xe chạy.</summary>
        private void SpeedTexts(RoadDef r)
        {
            if (_l.speedTextSpacing <= 0f || r.speedLimitKmh <= 0f) return;
            var len = ApronGeometry.Length(r.points);
            var label = Mathf.RoundToInt(r.speedLimitKmh).ToString();
            for (var d = Mathf.Min(30f, len * 0.5f); d < len - 10f; d += _l.speedTextSpacing)
            {
                var (p, dir) = PointAt(r.points, d);
                var heading = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
                var side = new Vector2(dir.y, -dir.x) * (r.width * 0.25f);
                Text(label, PaintColor.White, p + side, heading, 3f, false);
                if (r.lanes >= 2) Text(label, PaintColor.White, p - side - dir * 12f, heading + 180f, 3f, false);
            }
        }

        private void Crossings()
        {
            foreach (var c in _l.crossings)
            {
                var f = ApronGeometry.Forward(c.headingDeg);
                for (var side = -1; side <= 1; side += 2)
                {
                    // vạch dừng đôi trắng 0,3 m (khoảng hở 0,3 m) ngang đường; chữ STOP trước vạch theo chiều tới
                    var stop = c.center + f * (c.stopOffset * side);
                    var toward = -f * side; // hướng xe đang đi tới vạch (về phía tâm chỗ cắt)
                    var across = new Vector2(toward.y, -toward.x) * (c.width * 0.5f - 0.3f);
                    for (var k = 0; k < 2; k++)
                    {
                        var o = stop - toward * (k * 0.6f);
                        Polyline(new List<Vector2> { o - across, o + across }, 0.3f, PaintColor.White, LineStyle.Solid, default, false);
                    }
                    var heading = Mathf.Atan2(toward.x, toward.y) * Mathf.Rad2Deg;
                    Text("STOP", PaintColor.White, stop - toward * 4.5f, heading, 3f, false);
                }
            }
        }

        private void Stands()
        {
            foreach (var s in _l.stands)
            {
                var spec = _l.Spec(s.aircraft);
                var fwd = ApronGeometry.Forward(s.headingDeg);
                var right = ApronGeometry.Right(s.headingDeg);

                // vạch dẫn vào stand: từ tim đường lăn gần nhất, cung tròn R = 25 m rẽ vào trục stand, rồi thẳng tới mũi
                var leadIn = LeadIn(s, fwd, right);
                Polyline(leadIn, 0.15f, PaintColor.Yellow, LineStyle.Solid, default, false);

                // vạch dừng mũi theo loại tàu bay + chữ loại tàu đọc từ buồng lái (đi về phía nhà ga)
                Polyline(new List<Vector2> { s.nose - right * 2f, s.nose + right * 2f }, 0.3f, PaintColor.Yellow, LineStyle.Solid, default, false);
                Text(spec.code, PaintColor.Yellow, s.nose + fwd * 2.2f, s.headingDeg, 1.6f, false);

                // số stand: chữ vàng trên nền đen ở đầu vạch dẫn, đọc khi tàu bay / xe vào stand
                var numberPos = s.nose - fwd * (spec.length + 4f);
                Text(s.id, PaintColor.Yellow, numberPos, s.headingDeg, 3.5f, true);

                // giới hạn vùng hạn chế thiết bị: vạch đỏ – trắng xen kẽ 0,2 m
                Polyline(ApronGeometry.EraOf(s, spec), 0.2f, PaintColor.Red, LineStyle.Alternating, new Vector2(1f, 1f), true);

                // điểm chờ thiết bị 7,5 m trước mũi: ô vàng 3 × 2 m
                var wp = ApronGeometry.WaitPointOf(s, _l.waitPointDistance);
                Polyline(ApronGeometry.Rect(wp, s.headingDeg, 3f, 2f), 0.15f, PaintColor.Yellow, LineStyle.Solid, default, true);

                // mốc vị trí càng mũi (chỗ nối towbar): vạch ngang ngắn vàng
                var ng = ApronGeometry.NoseGearOf(s, spec);
                Polyline(new List<Vector2> { ng - right * 1f, ng + right * 1f }, 0.15f, PaintColor.Yellow, LineStyle.Solid, default, false);
            }
        }

        /// <summary>Vạch dẫn trong hệ toạ độ của stand (tới = trục mũi tàu), rẽ từ đường lăn nằm phía sau đuôi.</summary>
        private List<Vector2> LeadIn(StandDef s, Vector2 fwd, Vector2 right)
        {
            var spec = _l.Spec(s.aircraft);
            // đường lăn gần nhất phía sau stand → khoảng cách dọc trục từ mũi tới tim đường lăn
            var back = spec.length + 30f;
            foreach (var r in _l.roads)
            {
                if (r.kind != RoadKind.Taxilane) continue;
                for (var t = spec.length; t < 200f; t += 1f)
                    if (ApronGeometry.DistanceToPolyline(r.points, s.nose - fwd * t) < 0.6f) { back = t; break; }
            }
            var pts = new List<Vector2>();
            var r0 = Mathf.Min(LeadInRadius, back * 0.5f);
            // cung: bắt đầu trên tim đường lăn lệch trái r0 (đi theo +right), kết thúc trên trục stand quay mũi theo fwd
            // tâm cung (hệ stand: u dọc trục mũi, v sang phải): u = −back + r0, v = −r0;
            // θ = 0 → điểm trên tim đường lăn (u = −back, v = −r0) hướng +v; θ = 90° → trên trục stand (v = 0) hướng +u
            var center = s.nose - fwd * (back - r0) - right * r0;
            pts.Add(center - fwd * r0 - right * 15f); // đoạn thẳng ngắn dọc tim đường lăn trước khi rẽ
            for (var a = 0; a <= 12; a++)
            {
                var th = a / 12f * Mathf.PI * 0.5f;
                pts.Add(center - fwd * (r0 * Mathf.Cos(th)) + right * (r0 * Mathf.Sin(th)));
            }
            pts.Add(s.nose);
            return pts;
        }

        private void Routes()
        {
            foreach (var r in _l.routes)
            {
                if (!r.id.StartsWith("PB-")) continue;
                // tuyến đẩy tàu: vàng nét đứt 1,5 / 1,5 m + vạch giới hạn đẩy vuông góc ở điểm cuối
                Polyline(r.points, 0.15f, PaintColor.Yellow, LineStyle.Dashed, new Vector2(1.5f, 1.5f), false);
                var end = r.points[^1];
                var dir = (end - r.points[^2]).normalized;
                var across = new Vector2(dir.y, -dir.x) * 3f;
                Polyline(new List<Vector2> { end - across, end + across }, 0.3f, PaintColor.Yellow, LineStyle.Solid, default, false);
            }
        }

        private void Parking()
        {
            foreach (var row in _l.parkingRows)
            {
                var fwd = ApronGeometry.Forward(row.headingDeg);
                var right = ApronGeometry.Right(row.headingDeg);
                for (var i = 0; i <= row.count; i++)
                {
                    // vạch ngăn ô (trắng 0,1 m) dọc chiều sâu ô
                    var a = row.origin + right * (i * row.bay.x);
                    Polyline(new List<Vector2> { a, a + fwd * row.bay.y }, 0.1f, PaintColor.White, LineStyle.Solid, default, false);
                }
                // vạch đáy ô ở phía trong cùng; phía lối đi (theo hướng đầu xe) để mở cho xe vào
                var b0 = row.origin;
                Polyline(new List<Vector2> { b0, b0 + right * (row.count * row.bay.x) }, 0.1f, PaintColor.White, LineStyle.Solid, default, false);
                for (var i = 0; i < row.count; i++)
                {
                    var c = row.origin + right * ((i + 0.5f) * row.bay.x) + fwd * (row.bay.y - 1.6f);
                    Text((row.firstNumber + i).ToString(), PaintColor.White, c, row.headingDeg + 180f, 1.4f, false);
                }
            }
        }

        // ------------------------------------------------------------------ hình học vạch
        private Batch Lines(PaintColor c) => _lines.TryGetValue(c, out var b) ? b : _lines[c] = new Batch();

        private void Polyline(IReadOnlyList<Vector2> points, float width, PaintColor color, LineStyle style, Vector2 dash, bool closed)
        {
            if (points == null || points.Count < 2) return;
            width *= LineBoost;
            var pts = new List<Vector2>(points);
            if (closed) pts.Add(points[0]);
            if (style == LineStyle.Double)
            {
                var l = new List<Vector2>();
                var r = new List<Vector2>();
                ApronGeometry.Ribbon(pts, width * 3f, l, r); // 2 vạch, khoảng hở bằng bề rộng vạch
                Polyline(l, width, color, LineStyle.Solid, dash, false);
                Polyline(r, width, color, LineStyle.Solid, dash, false);
                return;
            }
            var on = style == LineStyle.Solid ? float.MaxValue : Mathf.Max(0.2f, dash.x);
            var off = style == LineStyle.Solid ? 0f : Mathf.Max(0.2f, dash.y);
            var h = width * 0.5f;
            var traveled = 0f;
            for (var i = 0; i < pts.Count - 1; i++)
            {
                var a = pts[i];
                var b = pts[i + 1];
                var seg = Vector2.Distance(a, b);
                if (seg < 1e-4f) continue;
                var dir = (b - a) / seg;
                var n = new Vector2(dir.y, -dir.x) * h;
                // kéo dài nửa bề rộng ở hai đầu để góc gấp không hở
                var s0 = 0f;
                while (s0 < seg)
                {
                    var period = on + off;
                    var phase = style == LineStyle.Solid ? 0f : (traveled + s0) % period;
                    var drawing = style == LineStyle.Solid || phase < on;
                    var remain = style == LineStyle.Solid ? seg - s0 : drawing ? on - phase : period - phase;
                    var s1 = Mathf.Min(seg, s0 + remain);
                    if (drawing)
                    {
                        var piece = style == LineStyle.Alternating ? (int)((traveled + s0) / period) % 2 == 0 ? color : PaintColor.White : color;
                        var p0 = a + dir * (s0 - (s0 == 0f ? h : 0f));
                        var p1 = a + dir * (s1 + (s1 >= seg ? h : 0f));
                        Lines(piece).Quad(p0 + n, p0 - n, p1 - n, p1 + n, Lift, Vector2.zero, Vector2.one);
                        LineCount++;
                    }
                    // Alternating: không có khoảng hở, nửa sau chu kỳ vẽ màu trắng
                    if (style == LineStyle.Alternating && !drawing)
                    {
                        var p0 = a + dir * s0;
                        var p1 = a + dir * s1;
                        Lines(PaintColor.White).Quad(p0 + n, p0 - n, p1 - n, p1 + n, Lift, Vector2.zero, Vector2.one);
                    }
                    s0 = s1;
                }
                traveled += seg;
            }
        }

        private void Text(string text, PaintColor color, Vector2 center, float headingDeg, float height, bool backing)
        {
            var (_, aspect) = PaintTextBaker.Bake(text);
            var fwd = ApronGeometry.Forward(headingDeg);
            var right = ApronGeometry.Right(headingDeg);
            var w = height * aspect / TextStretch * 1.0f;
            var hf = fwd * (height * 0.5f);
            var hr = right * (w * 0.5f);
            if (backing)
            {
                var pad = fwd * (height * 0.65f) + right * (w * 0.5f + height * 0.25f);
                var pad2 = fwd * (height * 0.65f) - right * (w * 0.5f + height * 0.25f);
                Lines(PaintColor.Black).Quad(center - pad, center + pad2, center + pad, center - pad2, Lift - 0.002f, Vector2.zero, Vector2.one);
            }
            var key = (text, color);
            if (!_texts.TryGetValue(key, out var b)) _texts[key] = b = new Batch();
            // a = dưới trái, b = trên trái, c = trên phải, d = dưới phải (theo hướng đọc) → uv (0,0)…(1,1)
            b.Quad(center - hf - hr, center + hf - hr, center + hf + hr, center - hf + hr, Lift + 0.001f, Vector2.zero, Vector2.one);
            TextCount++;
        }

        private static (Vector2 p, Vector2 dir) PointAt(IReadOnlyList<Vector2> line, float distance)
        {
            for (var i = 0; i < line.Count - 1; i++)
            {
                var seg = Vector2.Distance(line[i], line[i + 1]);
                if (distance <= seg) return (Vector2.Lerp(line[i], line[i + 1], distance / seg), (line[i + 1] - line[i]).normalized);
                distance -= seg;
            }
            return (line[^1], (line[^1] - line[^2]).normalized);
        }

        // ------------------------------------------------------------------ xuất mesh + material
        private void Emit(Transform root)
        {
            Directory.CreateDirectory(MeshDir);
            foreach (var kv in _lines)
                Write(root, $"Paint_{kv.Key}", kv.Value, LineMaterial(kv.Key));
            foreach (var kv in _texts)
                Write(root, $"Paint_Text_{Safe(kv.Key.text)}_{kv.Key.color}", kv.Value, TextMaterial(kv.Key.text, kv.Key.color));
        }

        private static void Write(Transform root, string name, Batch b, Material mat)
        {
            var mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(b.V);
            mesh.SetUVs(0, b.UV);
            mesh.SetTriangles(b.T, 0);
            var normals = new Vector3[b.V.Count];
            for (var i = 0; i < normals.Length; i++) normals[i] = Vector3.up;
            mesh.normals = normals;
            mesh.RecalculateBounds();
            var path = $"{MeshDir}/{name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                existing.Clear();
                EditorUtility.CopySerialized(mesh, existing);
                mesh = existing;
            }
            else AssetDatabase.CreateAsset(mesh, path);
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(root, false);
            go.layer = Mathf.Max(0, LayerMask.NameToLayer("Ground"));
            go.isStatic = true;
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        private static Material LineMaterial(PaintColor c) => Paint($"M_Paint_{c}", c, null);

        private static Material TextMaterial(string text, PaintColor c) =>
            Paint($"M_Paint_Text_{Safe(text)}_{c}", c, PaintTextBaker.Bake(text).tex);

        private static Material Paint(string name, PaintColor c, Texture2D mask)
        {
            Directory.CreateDirectory(MatDir);
            var path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("AGVS/ApronPaint")) { name = name, enableInstancing = true };
                m.SetColor("_Color", Colors[c]);
                m.SetFloat("_Wear", c == PaintColor.Black ? 0.1f : 0.25f);
                m.SetFloat("_Retro", c == PaintColor.Black ? 0f : 0.6f);
                AssetDatabase.CreateAsset(m, path);
            }
            if (mask != null && m.GetTexture("_MaskTex") != mask)
            {
                m.SetTexture("_MaskTex", mask);
                EditorUtility.SetDirty(m);
            }
            return m;
        }

        public static string Safe(string s)
        {
            var chars = s.ToCharArray();
            for (var i = 0; i < chars.Length; i++)
                if (!char.IsLetterOrDigit(chars[i])) chars[i] = '_';
            return new string(chars);
        }
    }
}
