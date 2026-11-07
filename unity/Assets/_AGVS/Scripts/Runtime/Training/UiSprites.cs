using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Sprite UI vẽ bằng code (bo góc 9-slice, tròn, vòng, bóng mềm, dải mờ) — không cần file ảnh, sắc nét ở mọi độ
    /// phân giải vì cạnh được khử răng cưa theo khoảng cách. Tạo một lần, dùng lại theo khoá.
    /// Khi UI được dựng sẵn vào cảnh (Editor), <see cref="Persist"/> lưu sprite thành file PNG để cảnh giữ được tham chiếu.
    /// </summary>
    public static class UiSprites
    {
        private static readonly Dictionary<string, Sprite> Cache = new();

        /// <summary>
        /// Editor gán trong lúc dựng UI vào cảnh: nhận (khoá, sprite tạm) → trả sprite là asset (Art/Textures/UI/Generated).
        /// Sprite tạo bằng Sprite.Create không lưu vào cảnh được — cảnh mở lại sẽ mất ảnh.
        /// </summary>
        public static System.Func<string, Sprite, Sprite> Persist;

        /// <summary>Hình chữ nhật bo góc, 9-slice: dùng Image.Type.Sliced, kéo giãn thoải mái.</summary>
        public static Sprite Rounded(int radius)
        {
            return Get("r" + radius, () =>
            {
                var size = radius * 2 + 4;
                return Make(size, size, (x, y) => RoundedAlpha(x, y, size, size, radius), new Vector4(radius + 1, radius + 1, radius + 1, radius + 1));
            });
        }

        /// <summary>Viền bo góc rỗng (khung), độ dày px.</summary>
        public static Sprite RoundedOutline(int radius, float thickness)
        {
            return Get($"ro{radius}_{thickness}", () =>
            {
                var size = radius * 2 + 4;
                return Make(size, size, (x, y) =>
                {
                    var outer = RoundedAlpha(x, y, size, size, radius);
                    var inner = RoundedAlpha(x, y, size, size, radius, thickness);
                    return Mathf.Clamp01(outer - inner);
                }, new Vector4(radius + 1, radius + 1, radius + 1, radius + 1));
            });
        }

        /// <summary>
        /// Hình "lá" của nút (Design System AGVS): góc trên trái + dưới phải bo lớn, hai góc còn lại bo nhỏ. 9-slice.
        /// </summary>
        public static Sprite Leaf(int big, int small)
        {
            return Get($"leaf{big}_{small}", () =>
            {
                var size = big * 2 + 4;
                return Make(size, size, (x, y) => Mathf.Clamp01(0.5f - LeafDistance(x, y, size, big, small)), new Vector4(big + 1, big + 1, big + 1, big + 1));
            });
        }

        /// <summary>Viền rỗng hình lá, độ dày px.</summary>
        public static Sprite LeafOutline(int big, int small, float thickness)
        {
            return Get($"lo{big}_{small}_{thickness}", () =>
            {
                var size = big * 2 + 4;
                return Make(size, size, (x, y) =>
                {
                    var outer = Mathf.Clamp01(0.5f - LeafDistance(x, y, size, big, small));
                    var inner = Mathf.Clamp01(0.5f - LeafDistance(x, y, size, big, small, thickness));
                    return Mathf.Clamp01(outer - inner);
                }, new Vector4(big + 1, big + 1, big + 1, big + 1));
            });
        }

        // khoảng cách có dấu tới hình lá: bán kính theo góc phần tư (ảnh: y = 0 là đáy → trên trái = x < 0, y > 0)
        private static float LeafDistance(int x, int y, int size, float big, float small, float inset = 0f)
        {
            var p = new Vector2(x + 0.5f - size / 2f, y + 0.5f - size / 2f);
            var radius = (p.x < 0) == (p.y > 0) ? big : small;
            var half = size / 2f - 2f - inset;
            var r = Mathf.Max(radius - inset, 0.01f);
            var q = new Vector2(Mathf.Abs(p.x) - (half - r), Mathf.Abs(p.y) - (half - r));
            var outside = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude;
            return outside + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - r;
        }

        /// <summary>
        /// Bóng mềm toả ra ngoài một hình bo góc (9-slice), RỖNG RUỘT: phần trong hình trong suốt nên đặt bóng làm con
        /// của bảng (vẽ đè) vẫn không làm tối bảng. Kéo giãn rộng hơn bảng đúng blur px mỗi cạnh.
        /// </summary>
        public static Sprite Shadow(int radius, int blur)
        {
            return Get($"s{radius}_{blur}", () =>
            {
                var size = (radius + blur) * 2 + 4;
                var border = radius + blur + 1;
                return Make(size, size, (x, y) =>
                {
                    // hình gốc nằm lùi vào blur px so với mép ảnh; d > 0 là phía ngoài hình gốc
                    var d = RoundedDistance(x, y, size, size, radius + blur, blur);
                    if (d <= 0f) return 0f;
                    var a = 1f - Mathf.Clamp01(d / blur);
                    return a * a * Mathf.Clamp01(d * 1.5f);
                }, new Vector4(border, border, border, border));
            });
        }

        public static Sprite Circle() => Get("c", () => Make(128, 128, (x, y) => Mathf.Clamp01(63.5f - Vector2.Distance(new Vector2(x, y), new Vector2(63.5f, 63.5f)) + 0.5f), Vector4.zero));

        /// <summary>Vòng tròn rỗng; thickness tính theo px của ảnh 128.</summary>
        public static Sprite Ring(float thickness)
        {
            return Get("ring" + thickness, () => Make(128, 128, (x, y) =>
            {
                var d = Vector2.Distance(new Vector2(x, y), new Vector2(63.5f, 63.5f));
                return Mathf.Clamp01(63.5f - d + 0.5f) * Mathf.Clamp01(d - (63.5f - thickness) + 0.5f);
            }, Vector4.zero));
        }

        /// <summary>Tam giác đặc mũi hướng sang phải (+X) — nút "Xem hoạt động", đầu mũi tên chỉ hướng.</summary>
        public static Sprite Triangle() => Get("tri", () => Make(64, 64, (x, y) =>
        {
            // tam giác cân: cạnh đáy ở x = 8, đỉnh ở x = 58; khử răng cưa theo khoảng cách tới ba cạnh
            var p = new Vector2(x + 0.5f, y + 0.5f);
            Vector2 a = new(8f, 6f), b = new(58f, 32f), c = new(8f, 58f);
            float Edge(Vector2 e0, Vector2 e1)
            {
                var n = new Vector2(e1.y - e0.y, e0.x - e1.x).normalized;
                return Vector2.Dot(p - e0, n);
            }
            var d = Mathf.Max(Edge(a, b), Mathf.Max(Edge(b, c), Edge(c, a)));
            return Mathf.Clamp01(0.5f - d);
        }, Vector4.zero));

        /// <summary>Đốm sáng tròn mờ dần ra ngoài (quầng quanh chấm bộ phận).</summary>
        public static Sprite Glow() => Get("glow", () => Make(128, 128, (x, y) =>
        {
            var d = Vector2.Distance(new Vector2(x, y), new Vector2(63.5f, 63.5f)) / 63.5f;
            var a = Mathf.Clamp01(1f - d);
            return a * a * a;
        }, Vector4.zero));

        /// <summary>Dải mờ dọc: đậm ở dưới, trong suốt ở trên (nền thanh dưới / trên màn hình).</summary>
        public static Sprite VerticalFade() => Get("vf", () => Make(4, 128, (x, y) =>
        {
            var t = y / 127f;
            return (1f - t) * (1f - t);
        }, Vector4.zero));

        /// <summary>Dải mờ dọc ngược lại: đậm ở trên, trong suốt ở dưới (nền thanh trên cùng).</summary>
        public static Sprite TopFade() => Get("tf", () => Make(4, 128, (x, y) =>
        {
            var t = 1f - y / 127f;
            return (1f - t) * (1f - t);
        }, Vector4.zero));

        private static Sprite Get(string key, System.Func<Sprite> create)
        {
            if (Cache.TryGetValue(key, out var s) && s != null && Persist == null) return s;
            if (s == null) s = create();
            if (Persist != null) s = Persist(key, s);
            Cache[key] = s;
            return s;
        }

        private static Sprite Make(int w, int h, System.Func<int, int, float> alpha, Vector4 border)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
            var px = new Color32[w * h];
            for (var y = 0; y < h; y++)
            for (var x = 0; x < w; x++)
                px[y * w + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(alpha(x, y)) * 255f));
            tex.SetPixels32(px);
            tex.Apply(false, false); // giữ đọc được: Editor cần EncodeToPNG khi lưu thành asset (ảnh nhỏ, tốn không đáng kể)
            var sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }

        // Khoảng cách có dấu từ tâm pixel tới mép hình bo góc (âm = bên trong).
        private static float RoundedDistance(int x, int y, int w, int h, float radius, float inset = 0f)
        {
            var p = new Vector2(x + 0.5f - w / 2f, y + 0.5f - h / 2f);
            var half = new Vector2(w / 2f - 2f - inset, h / 2f - 2f - inset);
            var r = Mathf.Max(radius - inset, 0.01f);
            var q = new Vector2(Mathf.Abs(p.x) - (half.x - r), Mathf.Abs(p.y) - (half.y - r));
            var outside = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude;
            return outside + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - r;
        }

        private static float RoundedAlpha(int x, int y, int w, int h, float radius, float inset = 0f)
            => Mathf.Clamp01(0.5f - RoundedDistance(x, y, w, h, radius, inset));
    }
}
