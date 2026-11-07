using AGVS.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>
    /// Bộ dựng uGUI bằng code cho cảnh tìm hiểu xe: bảng kính tối bo góc, chữ (TextMeshPro), nút, chip, phím tắt.
    /// Font: Be Vietnam Pro (SIL OFL, kèm trong Art/Fonts) dạng TMP SDF — sắc nét mọi cỡ, đủ dấu tiếng Việt.
    /// </summary>
    public static class UiFactory
    {
        // Bảng màu theo Design System AGVS (tokens.json, mockup v5): kính XÁM TRUNG TÍNH (không ngả xanh), chữ trắng ngà,
        // nhấn cam AGVS lấy từ UiTheme. Mockup dùng backdrop-filter blur; uGUI không làm mờ được nền và dự án dùng Linear
        // color space (nền bán trong suốt trông nhạt hơn con số) → alpha cao hơn token để chữ vẫn đọc được trên xưởng sáng.
        /// <summary>Kính trung tính (token glass): panel thông tin, nút, thẻ trên cảnh 3D.</summary>
        public static readonly Color Glass = new(0.086f, 0.086f, 0.094f, 0.80f);
        /// <summary>Kính đậm (glass-strong): bảng chi tiết, nhãn bộ phận trên xe.</summary>
        public static readonly Color GlassStrong = new(0.078f, 0.078f, 0.086f, 0.96f);
        /// <summary>Kính đen (glass-deep): panel "Khám phá cấu tạo", cột Main Menu, thư viện kịch bản — nhiều chữ.</summary>
        public static readonly Color GlassDeep = new(0.031f, 0.031f, 0.035f, 0.86f);
        /// <summary>Kính hộp thoại (glass-dialog) trên nền đã phủ scrim.</summary>
        public static readonly Color GlassDialog = new(0.055f, 0.055f, 0.063f, 0.94f);
        /// <summary>Kính xanh đá (glass-slate): CHỈ màn chọn chế độ (1/9).</summary>
        public static readonly Color GlassSlate = new(0.133f, 0.188f, 0.243f, 0.62f);
        public static readonly Color GlassLight = new(0.15f, 0.15f, 0.16f, 0.90f);
        public static readonly Color Hairline = new(1f, 1f, 1f, 0.08f);
        /// <summary>Viền 1 px của panel, chip, ô icon (stroke).</summary>
        public static readonly Color Stroke = new(1f, 1f, 1f, 0.13f);
        /// <summary>Viền nút, phím, ô nhập, tab đang chọn (stroke-strong).</summary>
        public static readonly Color StrokeStrong = new(1f, 1f, 1f, 0.22f);
        /// <summary>Nền ô bên trong panel (fill-1) / nút mặc định (fill-2) / nút đang chọn (fill-3).</summary>
        public static readonly Color Fill1 = new(1f, 1f, 1f, 0.04f), Fill2 = new(1f, 1f, 1f, 0.08f), Fill3 = new(1f, 1f, 1f, 0.12f);
        public static readonly Color Track = new(1f, 1f, 1f, 0.14f);
        public static readonly Color TextPrimary = UiTheme.Foreground;
        public static readonly Color TextSecondary = new Color32(0xA3, 0xAD, 0xBA, 0xFF);
        public static readonly Color TextMuted = new Color32(0x73, 0x7D, 0x8A, 0xFF);
        public static readonly Color Accent = UiTheme.Accent;
        public static readonly Color AccentSoft = new(UiTheme.Accent.r, UiTheme.Accent.g, UiTheme.Accent.b, 0.20f);
        /// <summary>Nền mục đang chọn (accent-tint) và viền mục/thẻ đang chọn (accent-line).</summary>
        public static readonly Color AccentTint = new(UiTheme.Accent.r, UiTheme.Accent.g, UiTheme.Accent.b, 0.16f);
        public static readonly Color AccentLine = new(UiTheme.Accent.r, UiTheme.Accent.g, UiTheme.Accent.b, 0.6f);
        /// <summary>Chữ / icon trên nền accent (on-accent).</summary>
        public static readonly Color OnAccent = new Color32(0x1B, 0x14, 0x10, 0xFF);
        public static readonly Color Ok = UiTheme.Ok;
        public static readonly Color Warn = UiTheme.Warn;
        public static readonly Color WarnText = new Color32(0xFF, 0xD8, 0x66, 0xFF);
        public static readonly Color WarnTint = new(1f, 0.78f, 0.17f, 0.10f), WarnLine = new(1f, 0.78f, 0.17f, 0.35f);
        public static readonly Color Danger = UiTheme.Danger;
        public static readonly Color DangerText = new Color32(0xFF, 0x8A, 0x8E, 0xFF);
        public static readonly Color DangerTint = new(1f, 0.353f, 0.373f, 0.18f), DangerLine = new(1f, 0.353f, 0.373f, 0.6f);
        /// <summary>Bộ phận chạy theo trong demo (follow).</summary>
        public static readonly Color Follow = new Color32(0x59, 0xB6, 0xFF, 0xFF);

        // Hình dạng (Design System): panel thông tin bo đủ 4 góc 18 px; nút dạng LÁ — góc trên trái + dưới phải 16 px, hai
        // góc còn lại 3 px; khối nội dung 16, ô ảnh 14, ô icon 13, ô nhập / ô thông số 12, chip 8, phím 7.
        public const int PanelRadius = 18;
        public const int LeafRadius = 16, LeafSmallRadius = 3;
        public const int BlockRadius = 16, ThumbRadius = 14, IconRadius = 13, InputRadius = 12, ChipRadius = 8, KeyRadius = 7;
        // tên cũ — code chưa chuyển vẫn biên dịch được
        public const int ControlRadius = InputRadius;
        public const int SmallRadius = ChipRadius;

        private static TMP_FontAsset _regular, _semibold, _bold;
        private static TMP_SpriteAsset _icons;

        /// <summary>
        /// Sprite asset icon chuột (TMP_MouseIcons) để chèn icon giữa dòng chữ bằng thẻ &lt;sprite name="…"&gt; — gán cho
        /// mọi chữ tạo bằng <see cref="Label"/>. TMP Settings nằm trong TMP Essentials (không check-in) nên không đặt mặc định ở đó.
        /// </summary>
        public static void UseIcons(TMP_SpriteAsset icons) => _icons = icons;

        /// <summary>
        /// Font TMP (Be Vietnam Pro, Art/Fonts/BeVietnamPro) — ExploreUI giữ tham chiếu asset và gọi hàm này trước khi
        /// dựng / lúc chạy. Là asset nên lưu vào cảnh được và không bị huỷ khi thoát Play (khác font hệ thống trước đây).
        /// </summary>
        public static void UseFonts(TMP_FontAsset regular, TMP_FontAsset semibold, TMP_FontAsset bold)
        {
            _regular = regular;
            _semibold = semibold;
            _bold = bold;
        }

        // KHÔNG dùng ?? với UnityEngine.Object (null giả) — so sánh == null của Unity
        public static TMP_FontAsset Regular => _regular != null ? _regular : TMP_Settings.defaultFontAsset;
        public static TMP_FontAsset Semibold => _semibold != null ? _semibold : Regular;
        public static TMP_FontAsset Bold => _bold != null ? _bold : Regular;

        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent != null ? parent.gameObject.layer : 5;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        /// <summary>Đặt neo + vị trí + kích thước một lần.</summary>
        public static RectTransform Place(this RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        /// <summary>Kéo giãn phủ kín cha, chừa lề.</summary>
        public static RectTransform Stretch(this RectTransform rt, float left = 0, float right = 0, float top = 0, float bottom = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static Image Image(Transform parent, string name, Sprite sprite, Color color, bool sliced = true)
        {
            var rt = Rect(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = sliced && sprite != null && sprite.border != Vector4.zero ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>
        /// Panel kính (chỉ hiển thị thông tin) bo đủ 4 góc 18 px + viền 1 px (stroke) + bóng mềm phía sau.
        /// radius ≤ 0: nền chữ nhật (thanh trạng thái sát mép màn hình).
        /// </summary>
        public static Image Panel(Transform parent, string name, int radius = PanelRadius, Color? color = null, bool shadow = true, bool outline = true)
        {
            radius = radius <= 0 ? 0 : PanelRadius;
            var bg = Image(parent, name, radius > 0 ? UiSprites.Rounded(radius) : null, color ?? Glass);
            if (shadow && radius > 0)
            {
                // bóng là con của nền nên vẽ đè lên nền → sprite bóng rỗng ruột, chỉ toả ra ngoài mép bảng (lệch xuống)
                const int blur = 28;
                var sh = Image(bg.transform, "Shadow", UiSprites.Shadow(radius, blur), new Color(0, 0, 0, 0.32f));
                sh.rectTransform.Stretch(-blur, -blur, -blur + 10, -blur - 10);
                sh.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            }
            if (outline && radius > 0)
            {
                var ol = Image(bg.transform, "Outline", UiSprites.RoundedOutline(radius, 1.2f), Stroke);
                ol.rectTransform.Stretch();
                ol.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            }
            return bg;
        }

        /// <summary>Khối nội dung bên trong panel (fill-1, bo 16, viền rất mảnh) — vd. "Tác dụng", thẻ bài demo.</summary>
        public static Image Block(Transform parent, string name, Color? fill = null, Color? line = null, int radius = BlockRadius)
        {
            var bg = Image(parent, name, UiSprites.Rounded(radius), fill ?? Fill1);
            var ol = Image(bg.transform, "Outline", UiSprites.RoundedOutline(radius, 1.2f), line ?? new Color(1, 1, 1, 0.08f));
            ol.rectTransform.Stretch();
            ol.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            return bg;
        }

        /// <summary>Icon nét trắng của Design System (tô bằng color); chưa có bộ icon (UiIcons) thì ẩn.</summary>
        public static Image Icon(Transform parent, string icon, float size, Color color)
        {
            var sprite = UiIcons.Get(icon);
            var img = Image(parent, "Icon_" + icon, sprite, color, false);
            img.preserveAspect = true;
            img.rectTransform.sizeDelta = new Vector2(size, size);
            Fixed(img, size, size);
            if (sprite == null) img.enabled = false;
            return img;
        }

        public static TextMeshProUGUI Label(Transform parent, string name, string text, int size, Color color, TMP_FontAsset font = null,
            TextAnchor align = TextAnchor.UpperLeft, bool wrap = true)
        {
            var rt = Rect(parent, name);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = font != null ? font : Regular;
            t.fontSize = size;
            t.color = color;
            t.text = text;
            t.alignment = Align(align);
            t.richText = true;
            if (_icons != null) t.spriteAsset = _icons;
            t.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            return t;
        }

        /// <summary>Chữ in hoa nhỏ, giãn chữ — tiêu đề nhóm ("THÔNG SỐ CHÍNH").</summary>
        public static TextMeshProUGUI Caption(Transform parent, string text, Color? color = null)
        {
            var t = Label(parent, "Caption", text.ToUpperInvariant(), 12, color ?? TextMuted, Semibold);
            t.characterSpacing = 14f; // TMP giãn chữ thật (uGUI Text phải chèn dấu cách giữa các chữ)
            return t;
        }

        /// <summary>Đổi neo chữ kiểu uGUI (TextAnchor) sang TextMeshPro.</summary>
        public static TextAlignmentOptions Align(TextAnchor a) => a switch
        {
            TextAnchor.UpperLeft => TextAlignmentOptions.TopLeft,
            TextAnchor.UpperCenter => TextAlignmentOptions.Top,
            TextAnchor.UpperRight => TextAlignmentOptions.TopRight,
            TextAnchor.MiddleLeft => TextAlignmentOptions.Left,
            TextAnchor.MiddleCenter => TextAlignmentOptions.Center,
            TextAnchor.MiddleRight => TextAlignmentOptions.Right,
            TextAnchor.LowerLeft => TextAlignmentOptions.BottomLeft,
            TextAnchor.LowerCenter => TextAlignmentOptions.Bottom,
            _ => TextAlignmentOptions.BottomRight,
        };


        /// <summary>
        /// Nút dạng lá có chữ (icon tuỳ chọn đứng TRƯỚC chữ), đổi màu mượt khi rê chuột. Nền bán trong suốt thì có viền
        /// stroke-strong như mockup; nền đặc (accent) hay trong suốt hẳn thì không viền.
        /// </summary>
        public static UiHoverFx Button(Transform parent, string name, string text, Color bg, Color hover, Color fg, int fontSize = 15,
            int radius = LeafRadius, TMP_FontAsset font = null, string icon = null, bool playHoverSound = true, bool playClickSound = true)
        {
            var img = Image(parent, name, UiSprites.Leaf(LeafRadius, LeafSmallRadius), bg);
            img.raycastTarget = true;
            if (bg.a > 0.001f && bg.a < 0.5f)
            {
                var ol = Image(img.transform, "Outline", UiSprites.LeafOutline(LeafRadius, LeafSmallRadius, 1.2f), StrokeStrong);
                ol.rectTransform.Stretch();
                ol.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            }
            var label = Label(img.transform, "Text", text, fontSize, fg, font != null ? font : Semibold, TextAnchor.MiddleCenter, false);
            label.rectTransform.Stretch(14, 14, 0, 0);
            if (!string.IsNullOrEmpty(icon) && UiIcons.Get(icon) != null)
            {
                // icon + chữ canh giữa thành một cụm, icon sát bên trái chữ (đo bề rộng chữ lúc dựng)
                var ic = Icon(img.transform, icon, fontSize + 5, fg);
                ic.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                var w = string.IsNullOrEmpty(text) ? 0f : label.GetPreferredValues(text).x;
                var gap = string.IsNullOrEmpty(text) ? 0f : 10f;
                var size = ic.rectTransform.sizeDelta.x;
                var total = size + gap + w;
                ic.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, 0.5f), new Vector2(-total / 2f, 0), new Vector2(size, size));
                label.rectTransform.Stretch(0, 0, 0, 0);
                label.rectTransform.anchoredPosition = new Vector2((size + gap) / 2f, 0);
            }
            var fx = img.gameObject.AddComponent<UiHoverFx>();
            fx.Setup(img, bg, hover, hover);
            fx.PlayHoverSound = playHoverSound;
            fx.PlayClickSound = playClickSound;
            return fx;
        }

        /// <summary>Nút mặc định (fill-2 + viền) theo Design System.</summary>
        public static UiHoverFx DefaultButton(Transform parent, string name, string text, int fontSize = 15, string icon = null)
            => Button(parent, name, text, Fill2, Fill3, TextPrimary, fontSize, LeafRadius, Semibold, icon);

        /// <summary>Nút chính (nền accent, chữ on-accent) — một nút mỗi vùng.</summary>
        public static UiHoverFx PrimaryButton(Transform parent, string name, string text, int fontSize = 15, string icon = null)
            => Button(parent, name, text, Accent, Color.Lerp(Accent, Color.white, 0.15f), OnAccent, fontSize, LeafRadius, Semibold, icon);

        /// <summary>Ô icon vuông bo 13 px (ô icon trong thẻ / menu / hàng cài đặt).</summary>
        public static Image IconTile(Transform parent, string name, string icon, float size, Color? fill = null, Color? iconColor = null, bool leaf = false)
        {
            var tile = Image(parent, name, leaf ? UiSprites.Leaf(IconRadius, LeafSmallRadius) : UiSprites.Rounded(IconRadius), fill ?? Fill2);
            var ol = Image(tile.transform, "Outline", leaf ? UiSprites.LeafOutline(IconRadius, LeafSmallRadius, 1.2f) : UiSprites.RoundedOutline(IconRadius, 1.2f), Stroke);
            ol.rectTransform.Stretch();
            ol.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            // Design System v8: icon cao 64 % vật chứa (ô 46 → 29 px)
            var ic = Icon(tile.transform, icon, Mathf.Round(size * 0.64f), iconColor ?? TextPrimary);
            ic.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            ic.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, ic.rectTransform.sizeDelta);
            Fixed(tile, size, size);
            tile.rectTransform.sizeDelta = new Vector2(size, size);
            return tile;
        }

        /// <summary>Vòng tròn chứa số / icon (số bước, mục menu): viền 1,5 px, chữ giữa.</summary>
        public static Image NumberCircle(Transform parent, string name, string text, float size, Color line, Color fg, Color? fill = null)
        {
            var c = Image(parent, name, UiSprites.Circle(), fill ?? new Color(0, 0, 0, 0));
            var ring = Image(c.transform, "Ring", UiSprites.Ring(Mathf.Max(5f, 128f * 1.5f / size)), line);
            ring.rectTransform.Stretch();
            ring.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var t = Label(c.transform, "Text", text, Mathf.RoundToInt(size * 0.42f), fg, Semibold, TextAnchor.MiddleCenter, false);
            t.rectTransform.Stretch();
            t.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            Fixed(c, size, size);
            c.rectTransform.sizeDelta = new Vector2(size, size);
            return c;
        }

        /// <summary>Chip bo tròn (nhãn nhóm, trạng thái).</summary>
        public static TextMeshProUGUI Chip(Transform parent, string name, string text, Color bg, Color fg, out Image background, int fontSize = 12)
        {
            background = Image(parent, name, UiSprites.Rounded(ChipRadius), bg);
            var label = Label(background.transform, "Text", text, fontSize, fg, Semibold, TextAnchor.MiddleCenter, false);
            label.rectTransform.Stretch(10, 10, 0, 0);
            var fitter = background.gameObject.AddComponent<HorizontalLayoutGroup>();
            fitter.padding = new RectOffset(10, 10, 3, 4);
            fitter.childControlWidth = fitter.childControlHeight = true;
            fitter.childForceExpandWidth = fitter.childForceExpandHeight = false; // không xin thêm chỗ trống từ layout cha
            // nằm trong layout group thì để cha xếp; tự co theo chữ chỉ khi đứng riêng (ContentSizeFitter + layout cha đè nhau)
            if (parent.GetComponent<LayoutGroup>() == null)
            {
                var csf = background.gameObject.AddComponent<ContentSizeFitter>();
                csf.horizontalFit = csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }
            return label;
        }

        /// <summary>
        /// Phím bàn phím ("E", "Tab", "Giữ chuột"): nền fill-2 + viền stroke-strong, bo 7 px; chiều rộng tự co theo chữ nhờ layout.
        /// </summary>
        public static RectTransform KeyCap(Transform parent, string key, int fontSize = 13)
        {
            var img = Image(parent, "Key_" + key, UiSprites.Rounded(KeyRadius), Fill2);
            var keyLine = Image(img.transform, "Outline", UiSprites.RoundedOutline(KeyRadius, 1.2f), StrokeStrong);
            keyLine.rectTransform.Stretch();
            keyLine.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var row = img.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.padding = new RectOffset(8, 8, 3, 4);
            row.childAlignment = TextAnchor.MiddleCenter;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            Label(img.transform, "Text", key, fontSize, TextPrimary, Semibold, TextAnchor.MiddleCenter, false);
            var le = img.gameObject.AddComponent<LayoutElement>();
            le.minWidth = 28;
            le.minHeight = le.preferredHeight = 28;
            return img.rectTransform;
        }

        /// <summary>Dải ngang tự xếp con (HorizontalLayoutGroup), không giãn con.</summary>
        public static HorizontalLayoutGroup Row(Transform parent, string name, float spacing, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var rt = Rect(parent, name);
            var h = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing;
            h.childAlignment = align;
            h.childControlWidth = h.childControlHeight = true;
            h.childForceExpandWidth = h.childForceExpandHeight = false;
            return h;
        }

        /// <summary>Cột tự xếp con theo chiều dọc, giãn ngang.</summary>
        public static VerticalLayoutGroup Column(Transform parent, string name, float spacing, RectOffset padding = null)
        {
            var rt = Rect(parent, name);
            var v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.padding = padding ?? new RectOffset();
            v.childControlWidth = v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return v;
        }

        public static LayoutElement Fixed(Component c, float width = -1, float height = -1)
        {
            // không dùng ?? với UnityEngine.Object: component "null giả" của Unity không bị ?? coi là null
            var le = c.GetComponent<LayoutElement>();
            if (le == null) le = c.gameObject.AddComponent<LayoutElement>();
            if (width >= 0) le.preferredWidth = le.minWidth = width;
            if (height >= 0) le.preferredHeight = le.minHeight = height;
            return le;
        }

        public static Image Divider(Transform parent)
        {
            var d = Image(parent, "Divider", null, Hairline);
            Fixed(d, -1, 1);
            return d;
        }

        public static CanvasGroup Group(Component c)
        {
            var g = c.GetComponent<CanvasGroup>();
            if (g == null) g = c.gameObject.AddComponent<CanvasGroup>();
            return g;
        }
    }
}
