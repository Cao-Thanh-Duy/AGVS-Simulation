using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Scenarios.Apron
{
    /// <summary>Hình học mặt bằng (x, z) cho sân đỗ — logic thuần, test EditMode được.</summary>
    public static class ApronGeometry
    {
        /// <summary>Điểm nằm trong đa giác (đếm giao tia, đa giác lõm vẫn đúng).</summary>
        public static bool Contains(IReadOnlyList<Vector2> poly, Vector2 p)
        {
            var inside = false;
            for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
            {
                var a = poly[i];
                var b = poly[j];
                if ((a.y > p.y) != (b.y > p.y) && p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x) inside = !inside;
            }
            return inside;
        }

        /// <summary>Khoảng cách nhỏ nhất từ điểm tới đường gấp khúc (m).</summary>
        public static float DistanceToPolyline(IReadOnlyList<Vector2> line, Vector2 p)
        {
            var best = float.MaxValue;
            for (var i = 0; i < line.Count - 1; i++) best = Mathf.Min(best, DistanceToSegment(line[i], line[i + 1], p));
            return best;
        }

        public static float DistanceToSegment(Vector2 a, Vector2 b, Vector2 p)
        {
            var ab = b - a;
            var t = ab.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return Vector2.Distance(a + ab * t, p);
        }

        /// <summary>Hướng (độ, 0 = +Z, theo chiều kim đồng hồ) → véc-tơ đơn vị (x, z).</summary>
        public static Vector2 Forward(float headingDeg)
        {
            var r = headingDeg * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(r), Mathf.Cos(r));
        }

        public static Vector2 Right(float headingDeg) => Forward(headingDeg + 90f);

        /// <summary>Hình chữ nhật xoay quanh tâm (4 đỉnh, theo chiều kim đồng hồ nhìn từ trên).</summary>
        public static List<Vector2> Rect(Vector2 center, float headingDeg, float width, float length)
        {
            var f = Forward(headingDeg) * (length * 0.5f);
            var r = Right(headingDeg) * (width * 0.5f);
            return new List<Vector2> { center + f - r, center + f + r, center - f + r, center - f - r };
        }

        /// <summary>
        /// Vùng hạn chế thiết bị (ERA) quanh tàu bay đỗ ở stand: hình chữ nhật bao thân + cánh + lề. Mũi tàu ở
        /// <c>stand.nose</c>, thân kéo về phía sau theo hướng ngược mũi.
        /// </summary>
        public static List<Vector2> EraOf(StandDef stand, AircraftSpec spec)
        {
            var center = stand.nose - Forward(stand.headingDeg) * (spec.length * 0.5f);
            return Rect(center, stand.headingDeg, spec.wingspan + 2f * spec.eraMargin, spec.length + 2f * spec.eraMargin);
        }

        /// <summary>Điểm chờ thiết bị: trước mũi tàu bay một khoảng (m), cùng trục thân.</summary>
        public static Vector2 WaitPointOf(StandDef stand, float distance) => stand.nose + Forward(stand.headingDeg) * distance;

        /// <summary>Vị trí càng mũi tàu bay khi đỗ đúng vạch (chỗ nối towbar).</summary>
        public static Vector2 NoseGearOf(StandDef stand, AircraftSpec spec) => stand.nose - Forward(stand.headingDeg) * spec.noseGearFromNose;

        /// <summary>Dải đường (ribbon) quanh đường tim: 2 mép trái / phải ở mỗi điểm (góc gấp dùng phân giác).</summary>
        public static void Ribbon(IReadOnlyList<Vector2> line, float width, List<Vector2> left, List<Vector2> right)
        {
            left.Clear();
            right.Clear();
            var h = width * 0.5f;
            for (var i = 0; i < line.Count; i++)
            {
                var dIn = i > 0 ? (line[i] - line[i - 1]).normalized : (line[1] - line[0]).normalized;
                var dOut = i < line.Count - 1 ? (line[i + 1] - line[i]).normalized : dIn;
                var d = (dIn + dOut).normalized;
                if (d.sqrMagnitude < 1e-6f) d = dOut;
                var n = new Vector2(d.y, -d.x); // pháp tuyến bên phải theo chiều đi
                // giữ bề rộng đúng ở góc gấp: kéo dài theo 1/cos(nửa góc), chặn để góc nhọn không phình quá
                var scale = 1f / Mathf.Max(0.35f, Vector2.Dot(n, new Vector2(dOut.y, -dOut.x)));
                right.Add(line[i] + n * (h * scale));
                left.Add(line[i] - n * (h * scale));
            }
        }

        public static float Length(IReadOnlyList<Vector2> line)
        {
            var len = 0f;
            for (var i = 0; i < line.Count - 1; i++) len += Vector2.Distance(line[i], line[i + 1]);
            return len;
        }

        public static Vector3 ToWorld(Vector2 p, float y = 0f) => new(p.x, y, p.y);
        public static Vector2 ToPlan(Vector3 p) => new(p.x, p.z);
    }
}
