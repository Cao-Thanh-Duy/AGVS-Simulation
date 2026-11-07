using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>
    /// Phần "Xem hoạt động" của giao diện tìm hiểu xe: tab "Xem hoạt động" trong bảng chi tiết, bảng chú thích từng bước
    /// (dưới màn hình), mũi tên chỉ hướng chuyển động và nhãn 3D ngắn bám theo mô hình. Khi demo chạy, HUD thường mờ đi.
    /// </summary>
    public sealed partial class ExploreUI
    {
        /// <summary>Người học bấm "Xem hoạt động" trong bảng chi tiết: chỉ số demo của bộ phận (0 = phím V, 1 = phím B).</summary>
        public event Action<int> DemoRequested;
        /// <summary>Người học bấm "Dừng" trên bảng chú thích.</summary>
        public event Action DemoStopRequested;
        /// <summary>Người học bấm nút tạm dừng / chạy tiếp (‖ / ▶) cạnh bảng chú thích.</summary>
        public event Action DemoPauseToggled;
        /// <summary>Người học chọn tốc độ demo trên thanh dọc (×0,5 / ×1 / ×1,5 / ×2).</summary>
        public event Action<float> DemoSpeedChanged;

        /// <summary>Các nấc tốc độ, từ dưới lên trên thanh dọc.</summary>
        public static readonly float[] DemoSpeeds = { 0.5f, 1f, 1.5f, 2f };

        // ================================================================== TAB "XEM HOẠT ĐỘNG" TRONG "XEM CHI TIẾT"
        // Mockup 5/9: lưới thẻ 2 cột (cột phải bảng chi tiết). Mỗi thẻ: nút ▶ tròn + tên, dòng phụ; số bước + thời lượng
        // chữ lớn; thanh đoạn theo số bước; danh sách bước "01 …" có kẻ; nguồn. Tối đa 6 demo (của chính bộ phận + demo có bộ
        // phận tham gia). Danh sách bộ phận bên trái có icon ▶ cho bộ phận có demo. Phím V / B chạy 2 demo đầu khi thẻ hoặc
        // bảng chi tiết đang mở.
        [SerializeField, HideInInspector] private RectTransform _detailDemoGridRt;
        [SerializeField, HideInInspector] private GridLayoutGroup _detailDemoGrid;
        [SerializeField, HideInInspector] private UiHoverFx[] _detailDemoButtons;
        [SerializeField, HideInInspector] private TMP_Text[] _detailDemoTitles, _detailDemoSubs, _detailDemoSteps, _detailDemoSources, _detailDemoNums;
        [SerializeField, HideInInspector] private RectTransform[] _detailDemoSegs;
        [SerializeField, HideInInspector] private GameObject[] _detailDemoKeys;
        private int _cardDemoCount, _detailDemoCount, _detailDemoShown;
        private static readonly string[] DemoKeys = { "V", "B" };
        private const int MaxDetailDemos = 6, MaxListedSteps = 7, MaxSegments = 12;
        private const float DemoCardMinWidth = 300f, DemoCardHeight = 420f, DemoCardGap = 18f;

        private static bool HasDemo(VehiclePart part)
        {
            if (part == null || part.Demos == null) return false;
            foreach (var d in part.Demos)
                if (d != null && !d.IsEmpty) return true;
            return false;
        }

        private static int CountDemos(IReadOnlyList<PartDemo> demos)
        {
            var count = 0;
            if (demos != null)
                foreach (var d in demos)
                    if (d != null && !d.IsEmpty) count++;
            return count;
        }

        private void BuildDetailDemoPage(RectTransform page)
        {
            var view = UiFactory.Rect(page, "View").Stretch();
            view.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 40);
            view.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0);
            var grid = UiFactory.Rect(view, "Grid").gameObject.AddComponent<GridLayoutGroup>();
            grid.padding = new RectOffset(0, 0, 0, 30);
            grid.cellSize = new Vector2(DemoCardMinWidth, DemoCardHeight);
            grid.spacing = new Vector2(DemoCardGap, DemoCardGap);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            _detailDemoGrid = grid;
            _detailDemoGridRt = grid.GetComponent<RectTransform>();
            _detailDemoGridRt.anchorMin = new Vector2(0, 1);
            _detailDemoGridRt.anchorMax = new Vector2(1, 1);
            _detailDemoGridRt.pivot = new Vector2(0.5f, 1);
            _detailDemoGridRt.sizeDelta = Vector2.zero;
            grid.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = _detailDemoGridRt;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 28f;

            _detailDemoButtons = new UiHoverFx[MaxDetailDemos];
            _detailDemoTitles = new TMP_Text[MaxDetailDemos];
            _detailDemoSubs = new TMP_Text[MaxDetailDemos];
            _detailDemoSteps = new TMP_Text[MaxDetailDemos];
            _detailDemoSources = new TMP_Text[MaxDetailDemos];
            _detailDemoNums = new TMP_Text[MaxDetailDemos];
            _detailDemoSegs = new RectTransform[MaxDetailDemos];
            _detailDemoKeys = new GameObject[MaxDetailDemos];
            for (var i = 0; i < MaxDetailDemos; i++)
            {
                var bg = UiFactory.Block(grid.transform, "Demo" + i, new Color(1, 1, 1, 0.045f), new Color(1, 1, 1, 0.09f), UiFactory.PanelRadius);
                bg.raycastTarget = true;
                var fx = bg.gameObject.AddComponent<UiHoverFx>();
                fx.Setup(bg, new Color(1, 1, 1, 0.045f), new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.08f), UiFactory.AccentTint, 1.01f);
                var line = bg.transform.Find("Outline").GetComponent<Image>();
                fx.HoverChanged += on => UiTween.Color(line, on ? UiFactory.AccentLine : new Color(1, 1, 1, 0.09f), 0.15f);
                _detailDemoButtons[i] = fx;

                // đầu thẻ: nút ▶ tròn accent + tên (2 dòng) + dòng phụ; phím V / B ở góc phải (Khám phá tự do)
                var icon = UiFactory.Image(bg.transform, "Icon", UiSprites.Circle(), UiFactory.Accent);
                icon.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -20), new Vector2(44, 44));
                var play = UiFactory.Image(icon.transform, "Play", UiSprites.Triangle(), UiFactory.OnAccent);
                play.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(2, 0), new Vector2(16, 16));

                var title = UiFactory.Label(bg.transform, "Title", "", 19, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.UpperLeft);
                title.overflowMode = TextOverflowModes.Ellipsis;
                title.lineSpacing = -6f;
                Anchor(title.rectTransform, new Vector2(78, -66), new Vector2(-50, -16));
                _detailDemoTitles[i] = title;
                var sub = UiFactory.Label(bg.transform, "Sub", "", 13, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.MiddleLeft, false);
                Anchor(sub.rectTransform, new Vector2(78, -86), new Vector2(-18, -66));
                _detailDemoSubs[i] = sub;

                // số bước + thời lượng chữ lớn, tốc độ bên phải
                var nums = UiFactory.Label(bg.transform, "Nums", "", 34, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.LowerLeft, false);
                Anchor(nums.rectTransform, new Vector2(20, -142), new Vector2(-20, -96));
                _detailDemoNums[i] = nums;
                var speed = UiFactory.Label(bg.transform, "Speed", "Tốc độ ×1", 13, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.LowerRight, false);
                Anchor(speed.rectTransform, new Vector2(20, -140), new Vector2(-20, -110));

                // thanh đoạn: một đoạn mỗi bước (đoạn đầu accent)
                var segs = UiFactory.Row(bg.transform, "Segments", 6);
                segs.childForceExpandWidth = true;
                segs.childForceExpandHeight = true;
                Anchor(segs.GetComponent<RectTransform>(), new Vector2(20, -159), new Vector2(-20, -154));
                for (var s = 0; s < MaxSegments; s++)
                    UiFactory.Image(segs.transform, "Seg" + s, UiSprites.Rounded(2), s == 0 ? UiFactory.Accent : UiFactory.Track);
                _detailDemoSegs[i] = segs.GetComponent<RectTransform>();

                // các bước: "01  …" giãn dòng rộng, nguồn ở đáy
                var steps = UiFactory.Label(bg.transform, "Steps", "", 14, UiFactory.TextPrimary);
                steps.overflowMode = TextOverflowModes.Ellipsis;
                steps.lineSpacing = 22f;
                steps.paragraphSpacing = 6f;
                steps.rectTransform.Stretch(20, 20, 176, 40);
                _detailDemoSteps[i] = steps;
                var source = UiFactory.Label(bg.transform, "Source", "", 11, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.LowerLeft, false);
                source.overflowMode = TextOverflowModes.Ellipsis;
                source.rectTransform.anchorMin = Vector2.zero;
                source.rectTransform.anchorMax = new Vector2(1, 0);
                source.rectTransform.pivot = new Vector2(0.5f, 0);
                source.rectTransform.offsetMin = new Vector2(20, 14);
                source.rectTransform.offsetMax = new Vector2(-20, 32);
                _detailDemoSources[i] = source;

                if (i >= DemoKeys.Length) continue;
                var key = UiFactory.Rect(bg.transform, "Key").Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-16, -24), new Vector2(28, 28));
                var keyRow = key.gameObject.AddComponent<HorizontalLayoutGroup>();
                keyRow.childAlignment = TextAnchor.MiddleRight;
                keyRow.childControlWidth = keyRow.childControlHeight = true;
                keyRow.childForceExpandWidth = keyRow.childForceExpandHeight = false;
                UiFactory.KeyCap(key, DemoKeys[i]);
                _detailDemoKeys[i] = key.gameObject;
            }
        }

        // neo một dải ngang theo mép trên thẻ: (trái, đáy) và (phải, đỉnh) tính từ góc trên – trái / trên – phải
        private static void Anchor(RectTransform rt, Vector2 leftBottom, Vector2 rightTop)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.offsetMin = leftBottom;
            rt.offsetMax = rightTop;
        }

        /// <summary>Lưới thẻ demo 2 cột (cột phải quá hẹp mới còn 1 cột).</summary>
        private void LayoutDetailDemos()
        {
            if (_detailDemoGrid == null) return;
            var w = ((RectTransform)_detailDemoPage.transform).rect.width;
            var cols = w + DemoCardGap >= 2 * (DemoCardMinWidth + DemoCardGap) ? 2 : 1;
            _detailDemoGrid.constraintCount = cols;
            var cell = Mathf.Floor((w - DemoCardGap * (cols - 1)) / cols);
            _detailDemoGrid.cellSize = new Vector2(cell, DemoCardHeight);
        }

        private void WireDetailDemos()
        {
            if (_detailDemoButtons == null) return;
            for (var i = 0; i < _detailDemoButtons.Length; i++)
            {
                var index = i;
                if (_detailDemoButtons[i] != null) _detailDemoButtons[i].Clicked += () => DemoRequested?.Invoke(index);
            }
        }

        /// <summary>Thẻ đang mở có demo thứ index không (phím V / B — thẻ không hiện nút).</summary>
        public bool IsCardDemoAvailable(int index) => IsCardOpen && index >= 0 && index < _cardDemoCount;

        /// <summary>Bảng chi tiết đang mở có demo thứ index không (phím V / B).</summary>
        public bool IsDetailDemoAvailable(int index) => IsDetailOpen && index >= 0 && index < _detailDemoCount;

        /// <summary>
        /// Ghi nhận số demo của bộ phận đang chọn trên thẻ (phím V / B) và bật nút "Xem hoạt động" ở chân thẻ khi có demo.
        /// </summary>
        public void SetCardDemos(IReadOnlyList<PartDemo> demos, bool freeMode)
        {
            _cardDemoCount = CountDemos(demos);
            LayoutCardFoot(_cardDemoCount > 0);
        }

        /// <summary>
        /// Thẻ demo trong tab "Xem hoạt động" của bảng chi tiết (gọi trước ShowDetail). freeMode: hiện phím V / B.
        /// </summary>
        public void SetDetailDemos(IReadOnlyList<PartDemo> demos, bool freeMode)
        {
            _detailDemoCount = CountDemos(demos);
            if (_detailDemoButtons == null) return;
            var shown = 0;
            var unit = $"<size=16><color=#{Hex(UiFactory.TextSecondary)}>";
            if (demos != null)
                foreach (var d in demos)
                {
                    if (d == null || d.IsEmpty || shown >= _detailDemoButtons.Length) continue;
                    _detailDemoTitles[shown].text = d.Title;
                    _detailDemoSubs[shown].text = freeMode && shown < DemoKeys.Length ? $"Minh hoạ · bấm {DemoKeys[shown]} hoặc nút phát" : "Minh hoạ · bấm nút phát";
                    _detailDemoNums[shown].text = $"{d.Steps.Count}{unit} bước</color></size>     {Mathf.CeilToInt(d.TotalDuration)}{unit} giây</color></size>";
                    var segs = _detailDemoSegs[shown];
                    for (var s = 0; s < segs.childCount; s++) segs.GetChild(s).gameObject.SetActive(s < Mathf.Min(d.Steps.Count, MaxSegments));
                    _detailDemoSteps[shown].text = StepList(d);
                    _detailDemoSources[shown].text = string.IsNullOrEmpty(d.Source) ? string.Empty : "Nguồn: " + d.Source;
                    if (_detailDemoKeys[shown] != null) _detailDemoKeys[shown].SetActive(freeMode);
                    shown++;
                }
            _detailDemoShown = shown;
            for (var i = 0; i < _detailDemoButtons.Length; i++) _detailDemoButtons[i].gameObject.SetActive(i < shown);
        }

        // "01  Đạp phanh chân…" — số bước 2 chữ số màu nhấn, tối đa MaxListedSteps dòng
        private static string StepList(PartDemo demo)
        {
            var sb = new System.Text.StringBuilder();
            var accent = Hex(UiFactory.Accent);
            for (var i = 0; i < demo.Steps.Count && i < MaxListedSteps; i++)
            {
                var caption = demo.Steps[i]?.Caption;
                if (string.IsNullOrWhiteSpace(caption)) continue;
                if (sb.Length > 0) sb.Append('\n');
                sb.Append($"<color=#{accent}><size=12>{i + 1:00}</size></color>   {caption.Trim()}");
            }
            if (demo.Steps.Count > MaxListedSteps) sb.Append($"\n<color=#{Hex(UiFactory.TextMuted)}>… +{demo.Steps.Count - MaxListedSteps} bước</color>");
            return sb.ToString();
        }

        // ================================================================== BẢNG CHÚ THÍCH
        [SerializeField, HideInInspector] private RectTransform _demoLayer, _demoOverlay, _demoSegments;
        [SerializeField, HideInInspector] private CanvasGroup _demoPanel;
        [SerializeField, HideInInspector] private TMP_Text _demoTitle, _demoStepCount, _demoCaption, _demoSource, _demoNote, _demoLegend;
        [SerializeField, HideInInspector] private GameObject _demoNoteBlock;
        [SerializeField, HideInInspector] private Image _demoDotPrimary, _demoDotSecondary;
        [SerializeField, HideInInspector] private UiHoverFx _demoStop;
        private readonly Vector2 _demoHome = new(0, 28);
        private readonly List<Image> _segmentFills = new();
        private int _shownStep = -1;

        private void BuildDemoOverlay()
        {
            _demoOverlay = UiFactory.Rect(_demoLayer, "Overlay").Stretch();

            var panel = UiFactory.Panel(_demoLayer, "DemoPanel", UiFactory.PanelRadius, UiFactory.Glass, false);
            panel.raycastTarget = true;
            panel.rectTransform.Place(new Vector2(0.5f, 0), new Vector2(0.5f, 0), _demoHome, new Vector2(814, 0));
            _demoPanel = UiFactory.Group(panel);
            var col = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            col.padding = new RectOffset(24, 24, 20, 18);
            col.spacing = 12;
            col.childControlWidth = col.childControlHeight = true;
            col.childForceExpandWidth = true;
            col.childForceExpandHeight = false;
            panel.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // dòng đầu: chip + tên demo · bước x/n
            var head = UiFactory.Rect(panel.transform, "Head");
            UiFactory.Fixed(head, -1, 26);
            var chips = UiFactory.Row(head, "Chips", 14);
            chips.GetComponent<RectTransform>().Stretch(0, 120, 0, 0);
            UiFactory.Chip(chips.transform, "Chip", "XEM HOẠT ĐỘNG", UiFactory.AccentTint, UiFactory.Accent, out var chipBg, 12);
            var chipLine = UiFactory.Image(chipBg.transform, "Outline", UiSprites.RoundedOutline(UiFactory.ChipRadius, 1.2f), new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.4f));
            chipLine.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            chipLine.rectTransform.Stretch();
            _demoTitle = UiFactory.Label(chips.transform, "Title", "", 16, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            _demoStepCount = UiFactory.Label(head, "Step", "", 14, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.MiddleRight, false);
            _demoStepCount.rectTransform.Stretch(0, 0, 0, 0);

            // thanh tiến độ: mỗi bước một đoạn (tạo lúc chạy theo số bước) — đã xong trắng, đang xem accent
            var seg = UiFactory.Row(panel.transform, "Segments", 6);
            seg.childControlWidth = seg.childControlHeight = true;
            seg.childForceExpandWidth = true;
            seg.childForceExpandHeight = true;
            UiFactory.Fixed(seg, -1, 5);
            _demoSegments = seg.GetComponent<RectTransform>();

            _demoCaption = UiFactory.Label(panel.transform, "Caption", "", 26, UiFactory.TextPrimary, UiFactory.Semibold);

            var note = UiFactory.Block(panel.transform, "Note", new Color(UiFactory.Warn.r, UiFactory.Warn.g, UiFactory.Warn.b, 0.14f), new Color(UiFactory.Warn.r, UiFactory.Warn.g, UiFactory.Warn.b, 0.4f), 10);
            var noteRow = note.gameObject.AddComponent<HorizontalLayoutGroup>();
            noteRow.padding = new RectOffset(14, 14, 8, 9);
            noteRow.childControlWidth = noteRow.childControlHeight = true;
            noteRow.childForceExpandWidth = true;
            noteRow.childForceExpandHeight = false;
            _demoNote = UiFactory.Label(note.transform, "Text", "", 15, UiFactory.WarnText, UiFactory.Semibold);
            _demoNoteBlock = note.gameObject;

            // dòng cuối: nguồn · chú giải màu · nút dừng (kèm phím Esc)
            var foot = UiFactory.Rect(panel.transform, "Foot");
            UiFactory.Fixed(foot, -1, 36);
            _demoSource = UiFactory.Label(foot, "Source", "", 14, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            _demoSource.rectTransform.Stretch(0, 430, 0, 0);
            var legend = UiFactory.Row(foot, "Legend", 7, TextAnchor.MiddleRight);
            legend.GetComponent<RectTransform>().Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-128, 0), new Vector2(300, 30));
            _demoDotPrimary = UiFactory.Image(legend.transform, "DotPrimary", UiSprites.Circle(), UiFactory.Accent);
            UiFactory.Fixed(_demoDotPrimary, 9, 9);
            UiFactory.Label(legend.transform, "Primary", "Bộ phận chính", 14, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            var gap = UiFactory.Rect(legend.transform, "Gap");
            UiFactory.Fixed(gap, 10, 2);
            _demoDotSecondary = UiFactory.Image(legend.transform, "DotSecondary", UiSprites.Circle(), UiFactory.Follow);
            UiFactory.Fixed(_demoDotSecondary, 9, 9);
            _demoLegend = UiFactory.Label(legend.transform, "Secondary", "Chạy theo", 14, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            _demoStop = UiFactory.DefaultButton(foot, "Stop", "Dừng", 14);
            _demoStop.GetComponent<RectTransform>().Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), Vector2.zero, new Vector2(116, 36));
            var stopText = _demoStop.GetComponentInChildren<TMP_Text>();
            stopText.alignment = TextAlignmentOptions.MidlineLeft;
            stopText.rectTransform.Stretch(16, 0, 0, 0);
            var esc = UiFactory.KeyCap(_demoStop.transform, "Esc", 11);
            esc.GetComponent<LayoutElement>().ignoreLayout = true;
            esc.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-10, 0), new Vector2(38, 22));

            panel.gameObject.SetActive(false);
            BuildDemoSteps();
            BuildDemoControls();
        }

        // ================================================================== DANH SÁCH BƯỚC (TRÁI) — mockup 6/9
        // Cùng kiểu panel "Khám phá cấu tạo" (kính đen, chỗ của bảng tiến độ — HUD mờ đi khi demo chạy): tên demo, vòng
        // bước x/n + "còn khoảng N giây", thời gian đã xem / tổng, danh sách bước: số trong vòng tròn (xong = ✓ xanh, đang
        // xem = viền accent + dòng nền accent-tint).
        [SerializeField, HideInInspector] private CanvasGroup _demoStepsPanel;
        [SerializeField, HideInInspector] private TMP_Text _demoStepsTitle, _demoStepsRingText, _demoStepsCaption, _demoStepsTime;
        [SerializeField, HideInInspector] private Image _demoStepsRing, _demoStepsBar;
        [SerializeField, HideInInspector] private RectTransform _demoStepsList;
        private readonly Vector2 _demoStepsHome = new(36, -100);
        private const int MaxDemoStepRows = 12;
        private float[] _demoStepDurations = Array.Empty<float>();
        private float _demoTotal;

        private void BuildDemoSteps()
        {
            var panel = UiFactory.Panel(_demoLayer, "DemoSteps", UiFactory.PanelRadius, UiFactory.GlassDeep, false);
            panel.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), _demoStepsHome, new Vector2(390, 0));
            _demoStepsPanel = UiFactory.Group(panel);
            _demoStepsPanel.blocksRaycasts = false;
            var col = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            col.padding = new RectOffset(20, 20, 22, 20);
            col.spacing = 0;
            col.childControlWidth = col.childControlHeight = true;
            col.childForceExpandWidth = true;
            col.childForceExpandHeight = false;
            panel.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var cap = UiFactory.Caption(panel.transform, "Xem hoạt động", UiFactory.TextSecondary);
            UiFactory.Fixed(cap, -1, 20);
            _demoStepsTitle = UiFactory.Label(panel.transform, "Title", "", 20, UiFactory.TextPrimary, UiFactory.Bold);
            _demoStepsTitle.margin = new Vector4(0, 6, 0, 14);

            // vòng bước + chữ + thanh
            var top = UiFactory.Rect(panel.transform, "Ring");
            UiFactory.Fixed(top, -1, 86);
            var ringBg = UiFactory.Image(top, "RingBg", UiSprites.Ring(9f), UiFactory.Track);
            ringBg.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(2, -2), new Vector2(66, 66));
            _demoStepsRing = UiFactory.Image(ringBg.transform, "Fill", UiSprites.Ring(9f), UiFactory.Accent, false);
            _demoStepsRing.rectTransform.Stretch();
            _demoStepsRing.type = Image.Type.Filled;
            _demoStepsRing.fillMethod = Image.FillMethod.Radial360;
            _demoStepsRing.fillOrigin = (int)Image.Origin360.Top;
            _demoStepsRing.fillAmount = 0f;
            _demoStepsRingText = UiFactory.Label(ringBg.transform, "Count", "1/1", 17, UiFactory.TextPrimary, UiFactory.Bold, TextAnchor.MiddleCenter, false);
            _demoStepsRingText.rectTransform.Stretch();
            _demoStepsCaption = UiFactory.Label(top, "Caption", "", 14, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.UpperLeft);
            _demoStepsCaption.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(88, 6), new Vector2(262, 40));
            var barBg = UiFactory.Image(top, "BarBg", UiSprites.Rounded(2), UiFactory.Track);
            barBg.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(88, -24), new Vector2(262, 3));
            _demoStepsBar = UiFactory.Image(barBg.transform, "Bar", UiSprites.Rounded(2), UiFactory.Accent);
            _demoStepsBar.rectTransform.anchorMin = Vector2.zero;
            _demoStepsBar.rectTransform.anchorMax = new Vector2(0, 1);
            _demoStepsBar.rectTransform.sizeDelta = Vector2.zero;

            var div = UiFactory.Divider(panel.transform);
            div.GetComponent<LayoutElement>().minHeight = 1;
            var head = UiFactory.Rect(panel.transform, "Head");
            UiFactory.Fixed(head, -1, 36);
            var hcap = UiFactory.Caption(head, "Các bước");
            hcap.rectTransform.Stretch(0, 0, 14, 0);
            hcap.alignment = TextAlignmentOptions.MidlineLeft;
            _demoStepsTime = UiFactory.Label(head, "Time", "", 12, UiFactory.TextMuted, UiFactory.Semibold, TextAnchor.MiddleRight, false);
            _demoStepsTime.characterSpacing = 6f;
            _demoStepsTime.rectTransform.Stretch(0, 0, 14, 0);

            var list = UiFactory.Column(panel.transform, "Steps", 2);
            _demoStepsList = list.GetComponent<RectTransform>();
            for (var i = 0; i < MaxDemoStepRows; i++)
            {
                var row = UiFactory.Image(list.transform, "Step" + i, UiSprites.Leaf(UiFactory.LeafRadius, UiFactory.LeafSmallRadius), new Color(1, 1, 1, 0));
                UiFactory.Fixed(row, -1, 40);
                // Design System v8 (StepList): vòng 26 chứa icon trạng thái (xong = check, đang chạy = play, sắp tới = chấm),
                // số bước nằm BÊN PHẢI vòng; chữ "Text" trong vòng chỉ dùng khi thiếu bộ icon
                var num = UiFactory.NumberCircle(row.transform, "No", (i + 1).ToString("00"), 26, new Color(1, 1, 1, 0.35f), UiFactory.TextPrimary);
                num.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(8, 0), new Vector2(26, 26));
                foreach (var (icon, color) in new[] { ("check", UiFactory.Ok), ("play", UiFactory.Accent) })
                {
                    var ic = UiFactory.Icon(num.transform, icon, 17, color);
                    ic.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                    ic.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), icon == "play" ? new Vector2(1, 0) : Vector2.zero, new Vector2(17, 17));
                    ic.gameObject.SetActive(false);
                }
                var dot = UiFactory.Image(num.transform, "Dot", UiSprites.Circle(), UiFactory.TextSecondary, false);
                dot.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(5, 5));
                var hasIcons = UiIcons.Get("check") != null;
                num.transform.Find("Text").gameObject.SetActive(!hasIcons);
                dot.gameObject.SetActive(hasIcons);
                var no = UiFactory.Label(row.transform, "Number", hasIcons ? (i + 1).ToString("00") : "", 12, UiFactory.TextSecondary, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
                no.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(42, 0), new Vector2(22, 20));
                var t = UiFactory.Label(row.transform, "Text", "", 15, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
                t.overflowMode = TextOverflowModes.Ellipsis;
                t.rectTransform.Stretch(hasIcons ? 70 : 46, 10, 0, 0);
                row.gameObject.SetActive(false);
            }
            panel.gameObject.SetActive(false);
        }

        // ================================================================== TẠM DỪNG + TỐC ĐỘ — mockup 6/9
        // Cột nút vuông 58 px bên phải màn hình (kính cùng độ tối panel demo): tạm dừng (‖ / ▶), vạch ngăn, 4 nấc tốc độ
        // ×2 – ×1,5 – ×1 – ×0,5; nấc đang chọn viền + chữ accent.
        [SerializeField, HideInInspector] private CanvasGroup _demoControls;
        [SerializeField, HideInInspector] private UiHoverFx _demoPause;
        [SerializeField, HideInInspector] private GameObject _demoPauseIcon, _demoPlayIcon;
        [SerializeField, HideInInspector] private TMP_Text[] _demoSpeedLabels;
        [SerializeField, HideInInspector] private UiHoverFx[] _demoSpeedNotches;
        [SerializeField, HideInInspector] private Image[] _demoSpeedOutlines;
        private readonly Vector2 _demoControlsHome = new(-40, 60);

        private void BuildDemoControls()
        {
            var col = UiFactory.Rect(_demoLayer, "DemoControls").Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), _demoControlsHome, new Vector2(58, 58 * 5 + 10 * 5 + 9));
            _demoControls = UiFactory.Group(col);
            var v = col.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 10;
            v.childAlignment = TextAnchor.UpperCenter;
            v.childControlWidth = v.childControlHeight = true;
            v.childForceExpandWidth = v.childForceExpandHeight = false;

            _demoPause = SquareButton(col, "Pause", "", out _);
            _demoPauseIcon = UiFactory.Icon(_demoPause.transform, "pause", 22, UiFactory.TextPrimary).gameObject;
            if (!_demoPauseIcon.GetComponent<Image>().enabled)
            {
                // không có bộ icon: vẽ hai vạch
                DestroyImmediate(_demoPauseIcon);
                var bars = UiFactory.Rect(_demoPause.transform, "PauseIcon").Stretch();
                for (var i = 0; i < 2; i++)
                    UiFactory.Image(bars, "Bar" + i, UiSprites.Rounded(2), UiFactory.TextPrimary).rectTransform
                        .Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(i == 0 ? -5 : 5, 0), new Vector2(5, 18));
                _demoPauseIcon = bars.gameObject;
            }
            CenterChild(_demoPauseIcon.transform);
            var play = UiFactory.Image(_demoPause.transform, "PlayIcon", UiSprites.Triangle(), UiFactory.Accent);
            play.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(2, 0), new Vector2(20, 20));
            _demoPlayIcon = play.gameObject;
            _demoPlayIcon.SetActive(false);

            var sep = UiFactory.Image(col, "Sep", null, UiFactory.StrokeStrong);
            UiFactory.Fixed(sep, 28, 1);

            // nấc tốc độ từ trên xuống: ×2, ×1,5, ×1, ×0,5 (DemoSpeeds xếp tăng dần)
            _demoSpeedLabels = new TMP_Text[DemoSpeeds.Length];
            _demoSpeedNotches = new UiHoverFx[DemoSpeeds.Length];
            _demoSpeedOutlines = new Image[DemoSpeeds.Length];
            for (var i = DemoSpeeds.Length - 1; i >= 0; i--)
            {
                var b = SquareButton(col, "Speed" + i, SpeedText(DemoSpeeds[i]), out var outline);
                _demoSpeedNotches[i] = b;
                _demoSpeedLabels[i] = b.GetComponentInChildren<TMP_Text>();
                _demoSpeedOutlines[i] = outline;
            }
            col.gameObject.SetActive(false);
        }

        private static void CenterChild(Transform t)
        {
            var rt = (RectTransform)t;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            var le = rt.GetComponent<LayoutElement>();
            if (le != null) le.ignoreLayout = true;
        }

        private static UiHoverFx SquareButton(Transform parent, string name, string text, out Image outline)
        {
            var fx = UiFactory.Button(parent, name, text, UiFactory.Glass, UiFactory.GlassLight, UiFactory.TextSecondary, 15);
            fx.Setup(fx.GetComponent<Image>(), UiFactory.Glass, UiFactory.GlassLight, UiFactory.Glass, 1.04f);
            UiFactory.Fixed(fx, 58, 58);
            var ol = fx.transform.Find("Outline");
            if (ol == null)
            {
                var img = UiFactory.Image(fx.transform, "Outline", UiSprites.LeafOutline(UiFactory.LeafRadius, UiFactory.LeafSmallRadius, 1.2f), UiFactory.Stroke);
                img.rectTransform.Stretch();
                img.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                ol = img.transform;
            }
            outline = ol.GetComponent<Image>();
            outline.color = UiFactory.Stroke;
            var label = fx.GetComponentInChildren<TMP_Text>();
            label.rectTransform.Stretch(2, 2, 0, 0);
            return fx;
        }

        private int _demoSpeedSoundIndex;

        private void WireDemoControls()
        {
            if (_demoPause == null || _demoSpeedNotches == null) return;
            _demoSpeedSoundIndex = NearestSpeed(1f);
            _demoPause.Clicked += () => DemoPauseToggled?.Invoke();
            for (var i = 0; i < _demoSpeedNotches.Length; i++)
            {
                var index = i;
                _demoSpeedNotches[i].PlayClickSound = false;
                _demoSpeedNotches[i].Clicked += () => OnSpeedIndex(index);
            }
        }

        private void OnSpeedIndex(int index)
        {
            index = Mathf.Clamp(index, 0, DemoSpeeds.Length - 1);
            if (index == _demoSpeedSoundIndex) return;
            _demoSpeedSoundIndex = index;
            AGVS.UI.UiAudio.Play(AGVS.UI.UiSound.Click);
            ShowSpeed(index);
            DemoSpeedChanged?.Invoke(DemoSpeeds[index]);
        }

        /// <summary>Hiện trạng thái tạm dừng (biểu tượng ‖ / ▶) và tốc độ hiện tại trên cột nút.</summary>
        public void SetDemoPlayback(bool paused, float speed)
        {
            if (_demoPause == null) return;
            _demoPauseIcon.SetActive(!paused);
            _demoPlayIcon.SetActive(paused);
            var index = NearestSpeed(speed);
            _demoSpeedSoundIndex = index;
            ShowSpeed(index);
        }

        private void ShowSpeed(int index)
        {
            for (var i = 0; i < _demoSpeedLabels.Length; i++)
            {
                var on = i == index;
                _demoSpeedLabels[i].color = on ? UiFactory.Accent : UiFactory.TextSecondary;
                _demoSpeedLabels[i].font = on ? UiFactory.Bold : UiFactory.Semibold;
                if (_demoSpeedOutlines != null && _demoSpeedOutlines[i] != null)
                    _demoSpeedOutlines[i].color = on ? new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.65f) : UiFactory.Stroke;
            }
        }

        private static int NearestSpeed(float speed)
        {
            var best = 0;
            for (var i = 1; i < DemoSpeeds.Length; i++)
                if (Mathf.Abs(DemoSpeeds[i] - speed) < Mathf.Abs(DemoSpeeds[best] - speed)) best = i;
            return best;
        }

        // dấu phẩy thập phân kiểu Việt: ×1,5
        private static string SpeedText(float speed) => "×" + speed.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

        public bool IsDemoShown => _demoPanel != null && _demoPanel.gameObject.activeSelf;

        /// <summary>Vào chế độ demo: HUD thường mờ đi, hiện bảng chú thích, danh sách bước bên trái, cột tốc độ bên phải.</summary>
        public void ShowDemo(PartDemo demo, Color primary, Color secondary)
        {
            _demoTitle.text = demo.Title;
            _demoDotPrimary.color = primary;
            _demoDotSecondary.color = secondary;
            for (var i = _demoSegments.childCount - 1; i >= 0; i--) Destroy(_demoSegments.GetChild(i).gameObject);
            _segmentFills.Clear();
            for (var i = 0; i < demo.Steps.Count; i++)
            {
                var bg = UiFactory.Image(_demoSegments, "Seg" + i, UiSprites.Rounded(2), UiFactory.Track);
                var fill = UiFactory.Image(bg.transform, "Fill", UiSprites.Rounded(2), UiFactory.Accent);
                fill.rectTransform.anchorMin = Vector2.zero;
                fill.rectTransform.anchorMax = new Vector2(0, 1);
                fill.rectTransform.pivot = new Vector2(0, 0.5f);
                fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
                _segmentFills.Add(fill);
            }

            // danh sách bước bên trái + thời lượng từng bước (đồng hồ "đã xem / tổng")
            _demoStepDurations = new float[demo.Steps.Count];
            _demoTotal = 0f;
            for (var i = 0; i < demo.Steps.Count; i++)
            {
                _demoStepDurations[i] = demo.Steps[i] != null ? MotionMath.StepDuration(demo.Steps[i]) : 0f;
                _demoTotal += _demoStepDurations[i];
            }
            if (_demoStepsPanel != null)
            {
                _demoStepsTitle.text = demo.Title;
                for (var i = 0; i < _demoStepsList.childCount; i++)
                {
                    var row = _demoStepsList.GetChild(i);
                    var on = i < demo.Steps.Count;
                    row.gameObject.SetActive(on);
                    if (on) row.Find("Text").GetComponent<TMP_Text>().text = demo.Steps[i]?.Caption ?? string.Empty;
                }
                UiTween.Show(_demoStepsPanel, _demoStepsHome, new Vector2(-40, 0), 0.45f);
                _demoStepsPanel.blocksRaycasts = false;
            }

            _shownStep = -1;
            SetDemoStep(0, demo.Steps.Count, demo.Steps.Count > 0 ? demo.Steps[0] : null, demo.Source);
            UiTween.Fade(_hud, 0f, 0.35f);
            _hud.blocksRaycasts = false;
            HideCard();
            UiTween.Show(_demoPanel, _demoHome, new Vector2(0, -40), 0.45f);
            if (_demoControls != null) UiTween.Show(_demoControls, _demoControlsHome, new Vector2(40, 0), 0.45f);
        }

        /// <summary>Đổi chú thích sang bước index (chữ nháy nhẹ khi đổi bước); tô lại danh sách bước bên trái.</summary>
        public void SetDemoStep(int index, int count, DemoStep step, string fallbackSource)
        {
            if (step == null || index == _shownStep) return;
            _shownStep = index;
            _demoStepCount.text = $"Bước {index + 1}/{count}";
            _demoCaption.text = step.Caption;
            var source = string.IsNullOrEmpty(step.Source) ? fallbackSource : step.Source;
            _demoSource.text = string.IsNullOrEmpty(source) ? string.Empty : "Nguồn: " + source;
            _demoNoteBlock.SetActive(!string.IsNullOrEmpty(step.Note));
            _demoNote.text = step.Countdown > 0f ? FormatCountdown(step.Note, Mathf.CeilToInt(step.Countdown)) : step.Note ?? string.Empty;
            _demoCaption.alpha = 0f;
            UiTween.Value(_demoCaption, "alpha", 0.35f, UiTween.Ease.OutCubic, t => _demoCaption.alpha = t);

            if (_demoStepsPanel == null) return;
            _demoStepsRingText.text = $"{index + 1}/{count}";
            for (var i = 0; i < _demoStepsList.childCount && i < count; i++)
            {
                var row = _demoStepsList.GetChild(i);
                var done = i < index;
                var current = i == index;
                row.GetComponent<Image>().color = current ? new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.18f) : new Color(1, 1, 1, 0);
                var no = row.Find("No");
                no.Find("Ring").GetComponent<Image>().color = done ? UiFactory.Ok : current ? UiFactory.Accent : new Color(1, 1, 1, 0.35f);
                no.GetComponent<Image>().color = current ? new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.16f) : new Color(0, 0, 0, 0);
                var stateColor = done ? UiFactory.Ok : current ? UiFactory.Accent : UiFactory.TextSecondary;
                var check = no.Find("Icon_check");
                var play = no.Find("Icon_play");
                var dot = no.Find("Dot");
                var number = row.Find("Number");
                if (dot != null && check != null && play != null && check.GetComponent<Image>().enabled)
                {
                    check.gameObject.SetActive(done);
                    play.gameObject.SetActive(current);
                    dot.gameObject.SetActive(!done && !current);
                    if (number != null) number.GetComponent<TMP_Text>().color = stateColor;
                }
                else
                {
                    // cảnh dựng bằng bản cũ / thiếu bộ icon: số trong vòng như trước
                    var num = no.Find("Text").GetComponent<TMP_Text>();
                    var showCheck = done && check != null && check.GetComponent<Image>().enabled;
                    if (check != null) check.gameObject.SetActive(showCheck);
                    num.gameObject.SetActive(!showCheck);
                    num.color = done ? UiFactory.Ok : current ? UiFactory.Accent : UiFactory.TextPrimary;
                }
                var text = row.Find("Text").GetComponent<TMP_Text>();
                text.color = current ? UiFactory.TextPrimary : UiFactory.TextSecondary;
                text.font = current ? UiFactory.Semibold : UiFactory.Regular;
            }
        }

        /// <summary>Cập nhật số giây còn lại của đếm ngược trên lưu ý của bước.</summary>
        public void SetDemoCountdown(DemoStep step, int secondsLeft)
        {
            if (step == null || step.Countdown <= 0f) return;
            var text = FormatCountdown(step.Note, secondsLeft);
            if (_demoNote.text != text) _demoNote.text = text;
        }

        private static string FormatCountdown(string note, int seconds)
        {
            if (string.IsNullOrEmpty(note)) return seconds.ToString();
            try { return string.Format(note, seconds); }
            catch (FormatException) { return note; }
        }

        /// <summary>Tiến độ: các bước trước đầy (trắng), bước hiện tại accent theo stepFraction (0..1); vòng + đồng hồ bên trái.</summary>
        public void SetDemoProgress(int index, float stepFraction)
        {
            for (var i = 0; i < _segmentFills.Count; i++)
            {
                var f = i < index ? 1f : i == index ? Mathf.Clamp01(stepFraction) : 0f;
                _segmentFills[i].rectTransform.anchorMax = new Vector2(f, 1);
                _segmentFills[i].color = i < index ? UiFactory.TextPrimary : UiFactory.Accent;
            }
            if (_demoStepsPanel == null || _demoStepDurations.Length == 0) return;
            var elapsed = 0f;
            for (var i = 0; i < _demoStepDurations.Length && i < index; i++) elapsed += _demoStepDurations[i];
            if (index < _demoStepDurations.Length) elapsed += _demoStepDurations[index] * Mathf.Clamp01(stepFraction);
            elapsed = Mathf.Min(elapsed, _demoTotal);
            var steps = _demoStepDurations.Length;
            _demoStepsRing.fillAmount = Mathf.Clamp01((Mathf.Min(index, steps) + Mathf.Clamp01(stepFraction)) / steps);
            _demoStepsBar.rectTransform.anchorMax = new Vector2(_demoTotal > 0f ? elapsed / _demoTotal : 0f, 1);
            var left = Mathf.Max(0, Mathf.CeilToInt(_demoTotal - elapsed));
            _demoStepsCaption.text = $"Bước đang xem\n<color=#{Hex(UiFactory.TextMuted)}>còn khoảng {left} giây</color>";
            _demoStepsTime.text = $"{Clock(elapsed)} / {Clock(_demoTotal)}";
        }

        private static string Clock(float seconds)
        {
            var s = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return $"{s / 60}:{s % 60:00}";
        }

        /// <summary>Rời chế độ demo: ẩn bảng chú thích, danh sách bước, cột tốc độ, mũi tên, nhãn; HUD hiện lại.</summary>
        public void HideDemo()
        {
            UiTween.Hide(_demoPanel, _demoHome, new Vector2(0, -40), 0.3f);
            if (_demoControls != null) UiTween.Hide(_demoControls, _demoControlsHome, new Vector2(40, 0), 0.3f);
            if (_demoStepsPanel != null) UiTween.Hide(_demoStepsPanel, _demoStepsHome, new Vector2(-40, 0), 0.3f);
            UiTween.Fade(_hud, 1f, 0.4f);
            _hud.blocksRaycasts = true;
            _shownStep = -1;
            BeginDemoOverlay();
            EndDemoOverlay();
        }

        // ================================================================== CAMERA PHỤ (khung nhỏ)
        // Dựng lúc chạy (không lưu trong cảnh): khung hình từ camera thứ hai, góc trên phải, hiện khi bước có DemoStep.Inset.
        private RectTransform _insetRoot;
        private CanvasGroup _insetGroup;
        private RawImage _insetImage;
        private TMP_Text _insetTitle;

        /// <summary>Hiện / ẩn khung camera phụ; texture do ExploreController render.</summary>
        public void SetDemoInset(RenderTexture texture, bool show, string title)
        {
            if (_insetRoot == null)
            {
                if (!show || _demoLayer == null) return;
                var frame = UiFactory.Panel(_demoLayer, "DemoInset", 12, null, false);
                frame.rectTransform.Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-24, -24), new Vector2(448, 262));
                _insetRoot = frame.rectTransform;
                _insetGroup = UiFactory.Group(frame);
                _insetGroup.blocksRaycasts = false;
                _insetGroup.interactable = false;
                var view = UiFactory.Rect(_insetRoot, "View");
                view.Stretch(4, 4, 4, 30);
                _insetImage = view.gameObject.AddComponent<RawImage>();
                _insetImage.raycastTarget = false;
                _insetTitle = UiFactory.Label(_insetRoot, "Title", "", 14, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
                _insetTitle.rectTransform.Stretch(14, 14, 234, 0);
            }
            if (show)
            {
                _insetImage.texture = texture;
                _insetTitle.text = title ?? string.Empty;
                _insetGroup.alpha = 1f;
            }
            else _insetGroup.alpha = 0f;
            _insetRoot.gameObject.SetActive(show);
        }

        // ================================================================== MŨI TÊN + NHÃN 3D
        private sealed class Arrow
        {
            public RectTransform Root;
            public CanvasGroup Group;
            public readonly List<Image> Segments = new();
            public Image Head;
            public bool Used;
        }

        private sealed class DemoTag
        {
            public RectTransform Root;
            public CanvasGroup Group;
            public Image Dot, Line, Accent;
            public RectTransform Chip;
            public TMP_Text Text;
            public bool Used;
        }

        private const int ArrowSegments = 14;
        private readonly List<Arrow> _arrows = new();
        private readonly List<DemoTag> _tags = new();
        private readonly Vector2[] _arcScreen = new Vector2[ArrowSegments + 1];

        public void BeginDemoOverlay()
        {
            foreach (var a in _arrows) a.Used = false;
            foreach (var t in _tags) t.Used = false;
        }

        public void EndDemoOverlay()
        {
            foreach (var a in _arrows)
                if (!a.Used && a.Root.gameObject.activeSelf) a.Root.gameObject.SetActive(false);
            foreach (var t in _tags)
                if (!t.Used && t.Root.gameObject.activeSelf) t.Root.gameObject.SetActive(false);
        }

        /// <summary>
        /// Vẽ mũi tên theo đường cong 3D đã chiếu ra màn hình (điểm cuối = đầu mũi tên). Điểm z ≤ 0 (sau camera) thì bỏ.
        /// </summary>
        public void PushDemoArrow(IReadOnlyList<Vector3> screenPoints, Color color, float alpha)
        {
            if (screenPoints.Count < 2 || alpha <= 0.01f) return;
            for (var i = 0; i < screenPoints.Count; i++)
                if (screenPoints[i].z <= 0.05f) return;
            var a = _arrows.Find(x => !x.Used) ?? CreateArrow();
            a.Used = true;
            if (!a.Root.gameObject.activeSelf) a.Root.gameObject.SetActive(true);
            a.Group.alpha = alpha;
            var n = Mathf.Min(screenPoints.Count, ArrowSegments + 1);
            for (var i = 0; i < n; i++)
                RectTransformUtility.ScreenPointToLocalPointInRectangle(_demoOverlay, screenPoints[i], null, out _arcScreen[i]);
            for (var i = 0; i < ArrowSegments; i++)
            {
                var s = a.Segments[i];
                if (i >= n - 1) { s.enabled = false; continue; }
                s.enabled = true;
                PlaceLine(s.rectTransform, _arcScreen[i], _arcScreen[i + 1], 4f);
                s.color = color;
            }
            var end = _arcScreen[n - 1];
            var dir = end - _arcScreen[n - 2];
            a.Head.rectTransform.anchoredPosition = end;
            a.Head.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
            a.Head.color = color;
        }

        /// <summary>Nhãn ngắn: chấm tại object, đường dẫn lên chip chữ lệch lên trên.</summary>
        public void PushDemoLabel(Vector3 screenAnchor, Vector3 screenLabel, string text, Color color, float alpha)
        {
            if (screenAnchor.z <= 0.05f || screenLabel.z <= 0.05f || alpha <= 0.01f) return;
            var t = _tags.Find(x => !x.Used) ?? CreateTag();
            t.Used = true;
            if (!t.Root.gameObject.activeSelf) t.Root.gameObject.SetActive(true);
            t.Group.alpha = alpha;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_demoOverlay, screenAnchor, null, out var anchor);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_demoOverlay, screenLabel, null, out var label);
            // nhãn không chạm đáy màn hình (bảng chú thích) và không quá sát chấm
            if (label.y - anchor.y < 46f) label.y = anchor.y + 46f;
            t.Dot.rectTransform.anchoredPosition = anchor;
            t.Dot.color = color;
            PlaceLine(t.Line.rectTransform, anchor, label, 1.5f);
            t.Line.color = new Color(color.r, color.g, color.b, 0.85f);
            t.Chip.anchoredPosition = label;
            t.Accent.color = color;
            if (t.Text.text != text) t.Text.text = text;
        }

        private static void PlaceLine(RectTransform rt, Vector2 from, Vector2 to, float thickness)
        {
            var d = to - from;
            rt.anchoredPosition = from;
            rt.sizeDelta = new Vector2(d.magnitude + thickness * 0.5f, thickness);
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }

        private Arrow CreateArrow()
        {
            var root = UiFactory.Rect(_demoOverlay, "Arrow").Stretch();
            var a = new Arrow { Root = root, Group = UiFactory.Group(root) };
            a.Group.blocksRaycasts = false;
            for (var i = 0; i < ArrowSegments; i++)
            {
                var s = UiFactory.Image(root, "Seg", null, Color.white);
                s.rectTransform.anchorMin = s.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                s.rectTransform.pivot = new Vector2(0, 0.5f);
                a.Segments.Add(s);
            }
            a.Head = UiFactory.Image(root, "Head", UiSprites.Triangle(), Color.white);
            a.Head.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.55f, 0.5f), Vector2.zero, new Vector2(26, 26));
            _arrows.Add(a);
            return a;
        }

        private DemoTag CreateTag()
        {
            var root = UiFactory.Rect(_demoOverlay, "Tag").Stretch();
            var t = new DemoTag { Root = root, Group = UiFactory.Group(root) };
            t.Group.blocksRaycasts = false;
            t.Line = UiFactory.Image(root, "Line", null, Color.white);
            t.Line.rectTransform.anchorMin = t.Line.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            t.Line.rectTransform.pivot = new Vector2(0, 0.5f);
            t.Dot = UiFactory.Image(root, "Dot", UiSprites.Circle(), Color.white);
            t.Dot.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10, 10));

            var chip = UiFactory.Image(root, "Chip", UiSprites.Rounded(UiFactory.ControlRadius), new Color(0.04f, 0.05f, 0.065f, 0.95f));
            t.Chip = chip.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(10, 34));
            var row = chip.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.padding = new RectOffset(16, 14, 6, 7);
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            var fit = chip.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            t.Accent = UiFactory.Image(chip.transform, "Accent", UiSprites.Rounded(2), Color.white);
            t.Accent.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            t.Accent.rectTransform.anchorMin = new Vector2(0, 0.2f);
            t.Accent.rectTransform.anchorMax = new Vector2(0, 0.8f);
            t.Accent.rectTransform.pivot = new Vector2(0, 0.5f);
            t.Accent.rectTransform.sizeDelta = new Vector2(3, 0);
            t.Accent.rectTransform.anchoredPosition = new Vector2(6, 0);
            t.Text = UiFactory.Label(chip.transform, "Text", "", 16, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
            var ol = UiFactory.Image(chip.transform, "Outline", UiSprites.RoundedOutline(UiFactory.ControlRadius, 1.2f), new Color(1, 1, 1, 0.14f));
            ol.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            ol.rectTransform.Stretch();
            _tags.Add(t);
            return t;
        }
    }
}
