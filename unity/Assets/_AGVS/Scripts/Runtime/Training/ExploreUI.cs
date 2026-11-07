using System;
using System.Collections.Generic;
using System.Text;
using AGVS.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>
    /// Giao diện cảnh tìm hiểu cấu tạo xe (UC Learn Vehicle Structure), dựng bằng code khi chạy:
    /// thanh trên (logo, chọn chế độ, tên xe), bảng tiến độ khám phá, chấm + tên bộ phận gắn theo vị trí 3D, thẻ thông
    /// tin, bảng chi tiết, dải ảnh bộ phận (360°), gợi ý phím, thông báo, màn chọn chế độ, tạm dừng, chuyển cảnh mờ.
    /// Chỉ hiển thị + phát sự kiện; quyết định nằm ở <see cref="ExploreController"/>.
    /// </summary>
    public sealed partial class ExploreUI : MonoBehaviour
    {
        public enum ViewMode { Free, Orbit }

        /// <summary>Dữ liệu một chấm bộ phận cho khung hình hiện tại.</summary>
        public struct MarkerState
        {
            public VehiclePart Part;
            public Vector2 ScreenPosition;
            public bool Discovered;
            public bool Hovered;
            public bool Selected;
            public bool ShowLabel;
            /// <summary>0..1: mờ dần theo khoảng cách / rìa màn hình.</summary>
            public float Visibility;
        }

        [Tooltip("Logo AGVS (chữ trắng, nền trong suốt)")]
        [SerializeField] private Sprite _logo;
        [Tooltip("Logo AGVS không có dòng chữ dưới — dùng ở thanh trên (cỡ nhỏ, dòng chữ không đọc được)")]
        [SerializeField] private Sprite _logoCompact;
        [Tooltip("Biểu tượng AGVS (không chữ) — thanh trên đặt cạnh chữ AGVS")]
        [SerializeField] private Sprite _logoIcon;
        [Tooltip("Chữ AGVS riêng (T_AGVS_Wordmark_White) — có cả biểu tượng thì thanh trên dùng cặp này thay logo không dòng chữ")]
        [SerializeField] private Sprite _wordmark;
        [Header("Icon chuột (thay phím chữ \"Chuột\" trên thanh gợi ý)")]
        [SerializeField] private Sprite _mouseLeft;
        [SerializeField] private Sprite _mouseRight;
        [SerializeField] private Sprite _mouseWheel;
        [SerializeField] private Sprite _mouseMove;
        [Tooltip("TMP Sprite Asset icon chuột — chèn vào chữ hướng dẫn bằng IconLeft/IconRight/IconWheel/IconMove")]
        [SerializeField] private TMP_SpriteAsset _inlineIcons;

        /// <summary>Icon chuột chèn giữa chữ nếu có sprite asset; không có thì dùng chữ thay thế.</summary>
        public string Mouse(string iconTag, string fallback) => _inlineIcons != null ? iconTag : fallback;

        /// <summary>Thẻ chèn icon chuột vào chữ TMP (cần sprite asset TMP_MouseIcons, xem UiFactory.UseIcons).</summary>
        public const string IconLeft = "<sprite name=\"mouse_left\">", IconRight = "<sprite name=\"mouse_right\">",
            IconWheel = "<sprite name=\"mouse_wheel\">", IconMove = "<sprite name=\"mouse_move\">";
        [Tooltip("Tên xe hiển thị góc phải thanh trên")]
        [SerializeField] private string _vehicleName = "BLISS-FOX F16D";
        [Tooltip("Mô tả ngắn dưới tên xe")]
        [SerializeField] private string _vehicleSubtitle = "Xe kéo đẩy tàu bay dùng cần kéo đẩy";
        [Tooltip("Có cabin (xe) hay không (thiết bị: cần kéo đẩy, dolly) — không có thì bỏ nút/phím ngoại thất ↔ cabin, F vào ghế lái")]
        [SerializeField] private bool _hasCabin = true;
        [Tooltip("Danh từ chỉ đối tượng trong câu hướng dẫn: \"xe\", \"cần kéo đẩy\", \"dolly\"…")]
        [SerializeField] private string _noun = "xe";

        public string Noun => _noun;
        /// <summary>Tên xe / thiết bị ("BLISS-FOX F4D") — khoá lưu tiến độ khám phá.</summary>
        public string VehicleName => _vehicleName;
        [Header("Font (TextMeshPro, Be Vietnam Pro)")]
        [SerializeField] private TMP_FontAsset _fontRegular;
        [SerializeField] private TMP_FontAsset _fontSemibold;
        [SerializeField] private TMP_FontAsset _fontBold;
        [Tooltip("Bộ icon Design System (Art/Textures/UI/Icons/UiIcons.asset)")]
        [SerializeField] private UiIconSet _iconSet;

        public event Action<ViewMode> ModeRequested;
        public event Action<ViewMode> StartRequested;
        public event Action<PartZone> ZoneRequested;
        public event Action<VehiclePart> PartRequested;
        public event Action CardCloseRequested;
        public event Action DetailRequested;
        /// <summary>Người học bấm nút "Xem hoạt động" ở chân thẻ: mở bảng chi tiết ở tab Xem hoạt động.</summary>
        public event Action DetailDemosRequested;
        public event Action ResumeRequested;
        public event Action ChooseModeRequested;
        public event Action ExitRequested;
        /// <summary>Người học bấm "Đảo trục X" trong menu Tạm dừng.</summary>
        public event Action InvertXToggled;
        /// <summary>Người học bấm − / + tốc độ zoom (−1 / +1).</summary>
        public event Action<int> ZoomSpeedStepped;

        public bool IsDetailOpen => _detail != null && _detail.gameObject.activeSelf && _detail.blocksRaycasts;
        public bool IsPauseOpen => _pause != null && _pause.gameObject.activeSelf && _pause.blocksRaycasts;
        public bool IsIntroOpen => _intro != null && _intro.gameObject.activeSelf && _intro.blocksRaycasts;
        public bool IsCardOpen => _card != null && _card.gameObject.activeSelf && _card.blocksRaycasts;
        public bool IsModalOpen => IsDetailOpen || IsPauseOpen || IsIntroOpen;

        public bool IsPointerOverUI
        {
            get
            {
                var es = EventSystem.current;
                return es != null && es.IsPointerOverGameObject();
            }
        }

        // ------------------------------------------------------------------ dựng
        // Giao diện được dựng SẴN vào cảnh (F16DExploreBuilder gọi Build() trong Editor) để thấy và chỉnh được trong
        // Hierarchy / Game view khi chưa Play. Các tham chiếu bên dưới vì thế phải [SerializeField]; chỉ phần sinh theo dữ
        // liệu (dòng danh sách, ô ảnh, chấm bộ phận) mới tạo lúc chạy. Sự kiện nút (lambda) không lưu được → nối ở Wire().
        [SerializeField, HideInInspector] private bool _built;
        // tăng khi đổi bố cục giao diện: cảnh dựng bằng bản cũ tự dựng lại lúc chạy (5 = mockup v5; 6 = Design System v8: làm mờ nền, bước demo icon + số bên phải; 7 = nút Tạm dừng hẹp + tooltip; 8 = tab chế độ có icon, thẻ 2 nút Thông tin / Xem hoạt động, menu Tạm dừng căn giữa)
        private const int UiVersion = 10;
        [SerializeField, HideInInspector] private int _uiVersion;
        [SerializeField, HideInInspector] private RectTransform _root, _markerLayer, _hudLayer, _modalLayer;
        [SerializeField, HideInInspector] private CanvasGroup _hud;
        private readonly Vector2 _cardHome = new(-36, -100);

        public void Setup(Sprite logo, string vehicleName, string vehicleSubtitle)
        {
            _logo = logo;
            _vehicleName = vehicleName;
            _vehicleSubtitle = vehicleSubtitle;
        }

        /// <summary>Đối tượng tìm hiểu: có cabin hay không, danh từ dùng trong câu hướng dẫn (gọi trước Build()).</summary>
        public void SetSubject(bool hasCabin, string noun)
        {
            _hasCabin = hasCabin;
            _noun = noun;
        }

        /// <summary>Logo không dòng chữ cho thanh trên + 3 icon chuột (bấm trái, bấm phải, con lăn).</summary>
        public void SetIcons(Sprite logoCompact, Sprite mouseLeft, Sprite mouseRight, Sprite mouseWheel, Sprite mouseMove,
            TMP_SpriteAsset inlineIcons)
        {
            _logoCompact = logoCompact;
            _mouseLeft = mouseLeft;
            _mouseRight = mouseRight;
            _mouseWheel = mouseWheel;
            _mouseMove = mouseMove;
            _inlineIcons = inlineIcons;
        }

        /// <summary>Biểu tượng + chữ AGVS cho thanh trên (bố cục Thái Minh Hoàng chỉnh ở cảnh F4D, 30/10).</summary>
        public void SetBrandMarks(Sprite icon, Sprite wordmark)
        {
            _logoIcon = icon;
            _wordmark = wordmark;
        }

        public void SetFonts(TMP_FontAsset regular, TMP_FontAsset semibold, TMP_FontAsset bold)
        {
            _fontRegular = regular;
            _fontSemibold = semibold;
            _fontBold = bold;
        }

        public void SetIconSet(UiIconSet icons) => _iconSet = icons;

        private void Awake()
        {
            // chữ tạo lúc chạy (dòng danh sách, ô ảnh, chấm bộ phận) dùng cùng font với phần dựng sẵn
            UiFactory.UseFonts(_fontRegular, _fontSemibold, _fontBold);
            UiFactory.UseIcons(_inlineIcons);
            UiIcons.Use(_iconSet);
            // cảnh cũ / object tạo bằng code lúc chạy chưa có giao diện dựng sẵn → dựng tại chỗ
            if (!_built || _root == null || _demoLayer == null || _detailRight == null || _uiVersion < UiVersion) Build();
            else if (_vehicleStatus == null)
            {
                // cảnh dựng trước khi có Alt / phóng to + bảng điều khiển xe (F16D, cần kéo, dolly): chỉ dựng lại thanh gợi ý
                // và thêm bảng (lúc chạy, không lưu vào cảnh) — không phải dựng lại cả giao diện
                if (_hintsFree != null) DestroyImmediate(_hintsFree.gameObject);
                if (_hintsOrbit != null) DestroyImmediate(_hintsOrbit.gameObject);
                BuildHints();
                BuildVehicleStatus();
            }
            if (_uiVolume == null) BuildAudioSettings();
            EnsureEventSystem();
            Wire();
            WireAudioSettings();
            // vào cảnh: từ đen mờ dần ra (lúc dựng để alpha 0 cho Game view ở Editor không bị che)
            _fade.alpha = 1f;
            UiTween.Fade(_fade, 0f, 0.9f, UiTween.Ease.InOutCubic);
        }

        /// <summary>
        /// Dựng toàn bộ giao diện tĩnh làm con của object này (object chính là Canvas). Gọi lại được: xoá con cũ rồi dựng
        /// mới. Trạng thái sau khi dựng: HUD hiện, các bảng (thẻ, chi tiết, tạm dừng, màn chọn chế độ) ẩn.
        /// </summary>
        public void Build()
        {
            for (var i = transform.childCount - 1; i >= 0; i--) DestroyImmediate(transform.GetChild(i).gameObject);
            _cardSpecRows.Clear();
            _detailSpecRows.Clear();
            UiFactory.UseFonts(_fontRegular, _fontSemibold, _fontBold);
            UiFactory.UseIcons(_inlineIcons);
            UiIcons.Use(_iconSet);

            gameObject.layer = 5;
            var canvas = GetComponent<Canvas>();
            if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            canvas.pixelPerfect = false;
            var scaler = GetComponent<CanvasScaler>();
            if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            if (GetComponent<GraphicRaycaster>() == null) gameObject.AddComponent<GraphicRaycaster>();
            _root = (RectTransform)transform;

            _markerLayer = UiFactory.Rect(_root, "Markers").Stretch();
            _hudLayer = UiFactory.Rect(_root, "HUD").Stretch();
            _hud = UiFactory.Group(_hudLayer);
            // "Xem hoạt động": mũi tên, nhãn 3D, bảng chú thích — trên HUD, dưới các bảng modal
            _demoLayer = UiFactory.Rect(_root, "Demo").Stretch();
            _modalLayer = UiFactory.Rect(_root, "Modals").Stretch();

            BuildCrosshair();
            BuildTopBar();
            BuildProgressPanel();
            BuildCard();
            BuildStrip();
            BuildHints();
            BuildVehicleStatus();
            BuildToast();
            BuildDemoOverlay();
            BuildDetail();
            BuildPause();
            BuildIntro();
            BuildFade();
            _built = true;
            _uiVersion = UiVersion;
        }

        /// <summary>Nối sự kiện các nút dựng sẵn (gọi một lần lúc chạy).</summary>
        private void Wire()
        {
            for (var i = 0; i < 2; i++)
            {
                var mode = i == 0 ? ViewMode.Free : ViewMode.Orbit;
                _tabs[i].Clicked += () => ModeRequested?.Invoke(mode);
                var zone = (PartZone)i;
                _zoneButtons[i].Clicked += () => ZoneRequested?.Invoke(zone);
                var outline = _modeOutlines[i];
                var rest = i == 1 ? UiFactory.AccentLine : UiFactory.Stroke;
                _modeCards[i].HoverChanged += on => { if (outline != null) UiTween.Color(outline, on ? UiFactory.Accent : rest, 0.2f); };
                _modeCards[i].Clicked += () => StartRequested?.Invoke(mode);
                if (_modeStarts != null && i < _modeStarts.Length && _modeStarts[i] != null) _modeStarts[i].Clicked += () => StartRequested?.Invoke(mode);
            }
            if (_introSettings != null) _introSettings.Clicked += () => SettingsRequested?.Invoke();
            if (_introExit != null) _introExit.Clicked += () => ExitRequested?.Invoke();
            if (_pauseSettingsButton != null) _pauseSettingsButton.Clicked += () => ShowPausePage(true, true);
            if (_pauseBack != null)
                _pauseBack.Clicked += () =>
                {
                    if (_settingsOnly) ResumeRequested?.Invoke();
                    else ShowPausePage(false, true);
                };
            _cardClose.Clicked += () => CardCloseRequested?.Invoke();
            _cardDetailButton.Clicked += () => DetailRequested?.Invoke();
            if (_cardDemoButton != null) _cardDemoButton.Clicked += () => DetailDemosRequested?.Invoke();
            WireDetail();
            _pauseResume.Clicked += () => ResumeRequested?.Invoke();
            _pauseModes.Clicked += () => ChooseModeRequested?.Invoke();
            _pauseExit.Clicked += () => ExitRequested?.Invoke();
            PrepareAudioControls();
            _invertButton.Clicked += () => InvertXToggled?.Invoke();
            _zoomMinus.Clicked += () => ZoomSpeedStepped?.Invoke(-1);
            _zoomPlus.Clicked += () => ZoomSpeedStepped?.Invoke(1);
            // cảnh dựng trước khi có "Xem hoạt động" chưa có hai nút này (Awake tự dựng lại nếu thiếu giao diện)
            WireDetailDemos();
            if (_demoStop != null) _demoStop.Clicked += () => DemoStopRequested?.Invoke();
            WireDemoControls();
        }

        private static void EnsureEventSystem()
        {
            // builder đặt sẵn EventSystem trong nhóm UI của cảnh; thiếu (cảnh khác) thì tạo tạm
            if (EventSystem.current != null) return;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        private void Update()
        {
            if (_toast.gameObject.activeSelf && _toast.blocksRaycasts == false && Time.unscaledTime > _toastUntil && _toast.alpha > 0.99f)
                UiTween.Hide(_toast, _toastHome, new Vector2(0, 24), 0.3f);
            AnimateCrosshair();
            AnimateMarkers();
        }

        // ================================================================== THANH TRÊN
        [SerializeField, HideInInspector] private RectTransform _tabIndicator;
        [SerializeField, HideInInspector] private UiHoverFx[] _tabs = new UiHoverFx[2];
        [SerializeField, HideInInspector] private TMP_Text[] _tabTexts = new TMP_Text[2];
        [SerializeField, HideInInspector] private Image[] _tabOutlines = new Image[2];
        [SerializeField, HideInInspector] private Image[] _tabIcons = new Image[2];
        [SerializeField, HideInInspector] private float[] _tabFullWidths = new float[2];
        private const float TabWidth = 190f, TabGap = 8f, TabIconSize = 20f, TabPad = 13f;
        // tab thu gọn: vuông vừa icon (lề 13 hai bên)
        private const float TabCollapsed = TabPad * 2 + TabIconSize;

        private void BuildTopBar()
        {
            // panel kính nổi cách mép 20 / 14 px (mockup 2/9): logo trái, 2 tab chế độ giữa, tên xe phải
            var bar = UiFactory.Panel(_hudLayer, "TopBar", UiFactory.PanelRadius, UiFactory.Glass, false); // không bóng: vệt mờ dưới thanh bị chê
            var content = bar.rectTransform;
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.offsetMin = new Vector2(20, -14 - 64);
            content.offsetMax = new Vector2(-20, -14);

            var topLogo = _logoCompact != null ? _logoCompact : _logo;
            if (_logoIcon != null && _wordmark != null)
            {
                // biểu tượng + chữ AGVS (đúng vị trí Thái Minh Hoàng đặt tay ở cảnh F4D)
                var icon = UiFactory.Image(content, "Logo", _logoIcon, Color.white, false);
                icon.preserveAspect = true;
                icon.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(18, 0), new Vector2(150, 54));
                var word = UiFactory.Image(content, "AGVS", _wordmark, Color.white, false);
                word.preserveAspect = true;
                word.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(64, 0), new Vector2(150, 54));
            }
            else if (topLogo != null)
            {
                var logo = UiFactory.Image(content, "Logo", topLogo, Color.white, false);
                logo.preserveAspect = true;
                // logo gốc có lề trong suốt ~8% → khung cao hơn chữ một chút
                logo.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(18, 0), new Vector2(150, 54));
            }

            // chọn chế độ: 2 nút lá có icon; đang chọn = icon + chữ, nền fill-3 + viền + gạch chân accent; chế độ kia chỉ icon
            var tabs = UiFactory.Rect(content, "Tabs").Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(TabWidth * 2 + TabGap, 46));
            _tabs = new UiHoverFx[2];
            _tabTexts = new TMP_Text[2];
            _tabOutlines = new Image[2];
            _tabIcons = new Image[2];
            _tabFullWidths = new float[2];
            for (var i = 0; i < 2; i++)
            {
                var label = i == 0 ? "Khám phá tự do" : "Xem 360°";
                var fx = UiFactory.Button(tabs, i == 0 ? "Tab_Free" : "Tab_Orbit", "", new Color(1, 1, 1, 0f), UiFactory.Fill2, UiFactory.TextSecondary, 15);
                var rt = fx.GetComponent<RectTransform>();
                rt.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(TabX(i), 0), new Vector2(TabWidth, 42));
                fx.Setup(fx.GetComponent<Image>(), new Color(1, 1, 1, 0f), UiFactory.Fill2, UiFactory.Fill3, 1f);
                fx.gameObject.AddComponent<RectMask2D>();   // chữ của tab đang thu gọn không tràn ra ngoài khi co / giãn
                fx.transform.Find("Text").gameObject.SetActive(false);
                var icon = UiFactory.Icon(fx.transform, i == 0 ? "move" : "rotate-360", TabIconSize, UiFactory.TextSecondary);
                icon.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(TabPad, 0), new Vector2(TabIconSize, TabIconSize));
                _tabIcons[i] = icon;
                var text = UiFactory.Label(fx.transform, "Label", label, 15, UiFactory.TextSecondary, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
                text.rectTransform.Stretch(TabPad + TabIconSize + 8, 0, 0, 0);
                _tabFullWidths[i] = Mathf.Ceil(TabPad + TabIconSize + 8 + text.GetPreferredValues(label).x + 18);
                var ol = UiFactory.Image(fx.transform, "Outline", UiSprites.LeafOutline(UiFactory.LeafRadius, UiFactory.LeafSmallRadius, 1.2f), new Color(1, 1, 1, 0f));
                ol.rectTransform.Stretch();
                _tabOutlines[i] = ol;
                _tabs[i] = fx;
                _tabTexts[i] = text;
            }
            var ind = UiFactory.Image(tabs, "Indicator", UiSprites.Rounded(2), UiFactory.Accent);
            _tabIndicator = ind.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(TabX(1), -19.5f), new Vector2(TabWidth - 24, 2.5f));
            LayoutTabs(1, false);

            // tên xe + mô tả
            var right = UiFactory.Rect(content, "Vehicle").Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-22, 0), new Vector2(360, 46));
            var name = UiFactory.Label(right, "Name", _vehicleName, 18, UiFactory.TextPrimary, UiFactory.Bold, TextAnchor.UpperRight, false);
            name.rectTransform.Place(new Vector2(1, 1), new Vector2(1, 1), Vector2.zero, new Vector2(360, 26));
            var sub = UiFactory.Label(right, "Sub", _vehicleSubtitle, 13, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.UpperRight, false);
            sub.rectTransform.Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(0, -26), new Vector2(360, 20));
        }

        private static float TabX(int i) => (i == 0 ? -1 : 1) * (TabWidth + TabGap) / 2f;

        /// <summary>
        /// Tab đang chọn giãn đủ icon + chữ, tab kia thu còn ô icon; cặp tab luôn căn giữa thanh trên, gạch chân chạy theo.
        /// Cảnh dựng trước khi có icon (thiếu _tabIcons) giữ bố cục 2 tab bằng nhau.
        /// </summary>
        private void LayoutTabs(int active, bool animate)
        {
            const float d = 0.35f;
            var hasIcons = _tabIcons != null && _tabIcons.Length == 2 && _tabIcons[0] != null && _tabIcons[1] != null &&
                           _tabFullWidths != null && _tabFullWidths.Length == 2;
            var widths = new float[2];
            for (var t = 0; t < 2; t++) widths[t] = !hasIcons ? TabWidth : t == active ? _tabFullWidths[t] : TabCollapsed;
            var left = -(widths[0] + TabGap + widths[1]) / 2f;
            var hidden = new Color(UiFactory.TextSecondary.r, UiFactory.TextSecondary.g, UiFactory.TextSecondary.b, 0f);
            for (var t = 0; t < 2; t++)
            {
                var on = t == active;
                var x = t == 0 ? left + widths[0] / 2f : left + widths[0] + TabGap + widths[1] / 2f;
                var rt = (RectTransform)_tabs[t].transform;
                var textColor = on ? UiFactory.TextPrimary : hasIcons ? hidden : UiFactory.TextSecondary;
                _tabTexts[t].font = on || hasIcons ? UiFactory.Semibold : UiFactory.Regular;
                if (animate)
                {
                    UiTween.Move(rt, new Vector2(x, 0), d, UiTween.Ease.OutQuint);
                    UiTween.Size(rt, new Vector2(widths[t], 42), d, UiTween.Ease.OutQuint);
                    UiTween.Color(_tabTexts[t], textColor, on ? 0.3f : 0.15f);
                    if (hasIcons) UiTween.Color(_tabIcons[t], on ? UiFactory.TextPrimary : UiFactory.TextSecondary, 0.2f);
                }
                else
                {
                    rt.anchoredPosition = new Vector2(x, 0);
                    rt.sizeDelta = new Vector2(widths[t], 42);
                    _tabTexts[t].color = textColor;
                    if (hasIcons) _tabIcons[t].color = on ? UiFactory.TextPrimary : UiFactory.TextSecondary;
                }
                if (!on) continue;
                var ind = new Vector2(x, -19.5f);
                var size = new Vector2(widths[t] - 24, 2.5f);
                if (animate)
                {
                    UiTween.Move(_tabIndicator, ind, d, UiTween.Ease.OutQuint);
                    UiTween.Size(_tabIndicator, size, d, UiTween.Ease.OutQuint);
                }
                else
                {
                    _tabIndicator.anchoredPosition = ind;
                    _tabIndicator.sizeDelta = size;
                }
            }
        }

        public void SetMode(ViewMode mode)
        {
            var i = mode == ViewMode.Free ? 0 : 1;
            for (var t = 0; t < 2; t++)
            {
                var on = t == i;
                _tabs[t].SetSelected(on);
                if (_tabOutlines != null && t < _tabOutlines.Length && _tabOutlines[t] != null)
                    UiTween.Color(_tabOutlines[t], on ? UiFactory.StrokeStrong : new Color(1, 1, 1, 0f), 0.2f);
            }
            LayoutTabs(i, true);

            SetVisible(_crosshairGroup, mode == ViewMode.Free);
            if (mode == ViewMode.Orbit) UiTween.Show(_strip, _stripHome, new Vector2(0, -40));
            else UiTween.Hide(_strip, _stripHome, new Vector2(0, -40));
            SetVisible(_hintsFree, mode == ViewMode.Free);
            SetVisible(_hintsOrbit, mode == ViewMode.Orbit);
            foreach (var row in _rows.Values) row.Fx.enabled = mode == ViewMode.Orbit;
        }

        private static void SetVisible(CanvasGroup g, bool visible, float duration = 0.25f)
        {
            if (visible && !g.gameObject.activeSelf) { g.gameObject.SetActive(true); g.alpha = 0f; }
            UiTween.Fade(g, visible ? 1f : 0f, duration, UiTween.Ease.OutCubic, visible ? null : () => g.gameObject.SetActive(false));
        }

        // ================================================================== TÂM NGẮM
        [SerializeField, HideInInspector] private CanvasGroup _crosshairGroup;
        [SerializeField, HideInInspector] private RectTransform _crossRing;
        [SerializeField, HideInInspector] private Image _crossDot, _crossRingImg;
        [SerializeField, HideInInspector] private TMP_Text _crossHint;
        private float _crossHover;
        private bool _crossHoverTarget;

        private void BuildCrosshair()
        {
            var root = UiFactory.Rect(_hudLayer, "Crosshair").Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(80, 80));
            _crosshairGroup = UiFactory.Group(root);
            _crossRingImg = UiFactory.Image(root, "Ring", UiSprites.Ring(7f), new Color(1, 1, 1, 0f));
            _crossRing = _crossRingImg.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(30, 30));
            _crossDot = UiFactory.Image(root, "Dot", UiSprites.Circle(), new Color(1, 1, 1, 0.9f));
            _crossDot.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(6, 6));
            var shadow = _crossDot.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.6f);
            _crossHint = UiFactory.Label(root, "Hint", "", 14, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.UpperCenter, false);
            _crossHint.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(400, 24));
            _crossHint.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.7f);
        }

        /// <summary>Tâm ngắm: phình vòng cam khi đang nhắm vào thứ tương tác được, kèm gợi ý phím.</summary>
        public void SetCrosshair(bool hovering, string hint)
        {
            _crossHoverTarget = hovering;
            _crossHint.text = hovering ? hint : string.Empty;
        }

        private void AnimateCrosshair()
        {
            var k = 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime);
            _crossHover = Mathf.Lerp(_crossHover, _crossHoverTarget ? 1f : 0f, k);
            var s = Mathf.Lerp(10f, 30f, _crossHover);
            _crossRing.sizeDelta = new Vector2(s, s);
            _crossRingImg.color = new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, _crossHover * 0.95f);
            _crossDot.color = Color.Lerp(new Color(1, 1, 1, 0.9f), UiFactory.Accent, _crossHover);
            _crossHint.color = new Color(1, 1, 1, _crossHover);
        }

        // ================================================================== BẢNG TIẾN ĐỘ (TRÁI)
        private sealed class Row
        {
            public RectTransform Rt;
            public UiHoverFx Fx;
            public Image Status;
            public TMP_Text Name;
            public VehiclePart Part;
        }

        [SerializeField, HideInInspector] private Image _ring;
        [SerializeField, HideInInspector] private TMP_Text _ringText, _progressCaption;
        private TMP_Text _exteriorCount, _cabinCount;
        [SerializeField, HideInInspector] private Image _bar;
        [SerializeField, HideInInspector] private RectTransform _listContent;
        [SerializeField, HideInInspector] private ScrollRect _listScroll;
        private readonly Dictionary<VehiclePart, Row> _rows = new();
        private RectTransform _exteriorHeader, _cabinHeader;
        private float _shownFraction;

        private void BuildProgressPanel()
        {
            // panel "Khám phá cấu tạo": kính đen (glass-deep) — dùng chung cho danh sách bước khi xem hoạt động (6/9)
            var panel = UiFactory.Panel(_hudLayer, "ProgressPanel", UiFactory.PanelRadius, UiFactory.GlassDeep, false);
            panel.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(36, -100), new Vector2(330, 628));
            panel.raycastTarget = true;

            var cap = UiFactory.Caption(panel.transform, "Khám phá cấu tạo");
            cap.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(22, -20), new Vector2(290, 18));
            var title = UiFactory.Label(panel.transform, "Vehicle", _vehicleName, 21, UiFactory.TextPrimary, UiFactory.Bold, TextAnchor.UpperLeft, false);
            title.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(22, -40), new Vector2(290, 28));

            // vòng tiến độ
            var ringBg = UiFactory.Image(panel.transform, "RingBg", UiSprites.Ring(9f), UiFactory.Track);
            ringBg.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(22, -82), new Vector2(70, 70));
            _ring = UiFactory.Image(ringBg.transform, "Ring", UiSprites.Ring(9f), UiFactory.Accent, false);
            _ring.rectTransform.Stretch();
            _ring.type = UnityEngine.UI.Image.Type.Filled;
            _ring.fillMethod = UnityEngine.UI.Image.FillMethod.Radial360;
            _ring.fillOrigin = (int)UnityEngine.UI.Image.Origin360.Top;
            _ring.fillClockwise = true;
            _ring.fillAmount = 0f;
            _ringText = UiFactory.Label(ringBg.transform, "Count", "0/0", 15, UiFactory.TextPrimary, UiFactory.Bold, TextAnchor.MiddleCenter, false);
            _ringText.rectTransform.Stretch();

            _progressCaption = UiFactory.Label(panel.transform, "Caption", "Bộ phận đã khám phá", 14, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.UpperLeft);
            _progressCaption.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(108, -92), new Vector2(200, 40));
            var barBg = UiFactory.Image(panel.transform, "BarBg", UiSprites.Rounded(3), new Color(1, 1, 1, 0.1f));
            barBg.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(108, -134), new Vector2(198, 6));
            _bar = UiFactory.Image(barBg.transform, "Bar", UiSprites.Rounded(3), UiFactory.Accent);
            _bar.rectTransform.anchorMin = Vector2.zero;
            _bar.rectTransform.anchorMax = new Vector2(0, 1);
            _bar.rectTransform.pivot = new Vector2(0, 0.5f);
            _bar.rectTransform.sizeDelta = Vector2.zero;

            var div = UiFactory.Image(panel.transform, "Divider", null, UiFactory.Hairline);
            div.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -172), new Vector2(286, 1));

            // danh sách bộ phận cuộn được
            var view = UiFactory.Rect(panel.transform, "List").Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -180), new Vector2(310, 432));
            view.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 18);
            var img = view.gameObject.AddComponent<Image>();
            img.color = new Color(0, 0, 0, 0);
            _listContent = UiFactory.Column(view, "Content", 2, new RectOffset(12, 12, 8, 16)).GetComponent<RectTransform>();
            _listContent.anchorMin = new Vector2(0, 1);
            _listContent.anchorMax = new Vector2(1, 1);
            _listContent.pivot = new Vector2(0.5f, 1);
            _listContent.sizeDelta = Vector2.zero;
            _listContent.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            _listScroll = view.gameObject.AddComponent<ScrollRect>();
            _listScroll.content = _listContent;
            _listScroll.horizontal = false;
            _listScroll.movementType = ScrollRect.MovementType.Elastic;
            _listScroll.scrollSensitivity = 24f;
            _listScroll.inertia = true;
            _listScroll.decelerationRate = 0.12f;
        }

        private RectTransform SectionHeader(string text, out TMP_Text count)
        {
            var row = UiFactory.Rect(_listContent, "Header_" + text);
            UiFactory.Fixed(row, -1, 30);
            var t = UiFactory.Caption(row, text);
            t.rectTransform.Stretch(0, 60, 10, 0);
            count = UiFactory.Label(row, "Count", "", 12, UiFactory.TextMuted, UiFactory.Semibold, TextAnchor.LowerRight, false);
            count.rectTransform.Stretch(0, 0, 10, 2);
            return row;
        }

        /// <summary>Khai báo danh sách bộ phận (gọi một lần lúc vào cảnh).</summary>
        public void SetParts(IReadOnlyList<VehiclePart> parts)
        {
            _exteriorHeader = SectionHeader(_hasCabin ? "Ngoại thất" : "Bộ phận", out _exteriorCount);
            foreach (var p in parts) if (p.Zone == PartZone.Exterior) AddRow(p);
            if (_hasCabin)
            {
                _cabinHeader = SectionHeader("Trong cabin", out _cabinCount);
                foreach (var p in parts) if (p.Zone == PartZone.Cabin) AddRow(p);
            }
            foreach (var p in parts) AddTile(p);
        }

        private void AddRow(VehiclePart part)
        {
            var bg = UiFactory.Image(_listContent, "Row_" + part.Id, UiSprites.Leaf(UiFactory.LeafRadius, UiFactory.LeafSmallRadius), new Color(1, 1, 1, 0));
            bg.raycastTarget = true;
            UiFactory.Fixed(bg, -1, 32);
            var status = UiFactory.Image(bg.transform, "Status", UiSprites.Ring(14f), new Color(1, 1, 1, 0.35f));
            status.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(14, 0), new Vector2(12, 12));
            // tên dài mờ dần ở mép phải (trước icon ▶) thay vì chui xuống dưới icon. RectMask2D làm mờ cả hai mép ngang nên
            // khung cắt lùi sang trái đúng bằng độ mờ — phần mờ bên trái rơi vào khoảng trống trước tên
            const float fade = 18f;
            var hasDemo = HasDemo(part);
            var clip = UiFactory.Rect(bg.transform, "NameClip").Stretch(30 - fade, hasDemo ? 30 : 6, 0, 0);
            clip.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int((int)fade, 0);
            var name = UiFactory.Label(clip, "Name", part.DisplayName, 15, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            name.rectTransform.Stretch(fade, 0, 0, 0);
            var fx = bg.gameObject.AddComponent<UiHoverFx>();
            fx.Setup(bg, new Color(1, 1, 1, 0), new Color(1, 1, 1, 0.06f), new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.18f), 1f);
            fx.Clicked += () => PartRequested?.Invoke(part);
            // bộ phận có "Xem hoạt động": biểu tượng ▶ trong vòng tròn ở cuối dòng
            if (hasDemo)
            {
                var ring = UiFactory.Image(bg.transform, "DemoIcon", UiSprites.Ring(10f), UiFactory.Accent, false);
                ring.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-15, 0), new Vector2(18, 18));
                var play = UiFactory.Image(ring.transform, "Play", UiSprites.Triangle(), UiFactory.Accent);
                play.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1, 0), new Vector2(8, 8));
            }
            _rows[part] = new Row { Rt = bg.rectTransform, Fx = fx, Status = status, Name = name, Part = part };
        }

        public void SetProgress(ExploreProgress progress)
        {
            _ringText.text = $"{progress.DiscoveredCount}/{progress.Total}";
            _progressCaption.text = progress.IsComplete
                ? $"<color=#{Hex(UiFactory.Ok)}>Đã khám phá toàn bộ</color>\n{progress.Total} bộ phận"
                : $"Bộ phận đã khám phá\n<color=#{Hex(UiFactory.TextMuted)}>còn {progress.Total - progress.DiscoveredCount} bộ phận</color>";
            if (_exteriorCount != null) _exteriorCount.text = $"{progress.DiscoveredIn(PartZone.Exterior)}/{progress.TotalIn(PartZone.Exterior)}";
            if (_cabinCount != null) _cabinCount.text = $"{progress.DiscoveredIn(PartZone.Cabin)}/{progress.TotalIn(PartZone.Cabin)}";
            var from = _shownFraction;
            var to = progress.Fraction;
            _shownFraction = to;
            UiTween.Value(_ring, "fill", 0.8f, UiTween.Ease.OutCubic, t =>
            {
                var f = Mathf.Lerp(from, to, t);
                _ring.fillAmount = f;
                _bar.rectTransform.anchorMax = new Vector2(f, 1);
            });
            if (progress.IsComplete) { _ring.color = UiFactory.Ok; _bar.color = UiFactory.Ok; }
            SetIntroProgress(progress);
            foreach (var row in _rows.Values)
            {
                var done = progress.IsDiscovered(row.Part.Id);
                row.Status.sprite = done ? UiSprites.Circle() : UiSprites.Ring(14f);
                row.Status.color = done ? UiFactory.Ok : new Color(1, 1, 1, 0.35f);
                row.Name.color = done ? UiFactory.TextPrimary : UiFactory.TextSecondary;
            }
            foreach (var tile in _tiles.Values)
                tile.Status.color = progress.IsDiscovered(tile.Part.Id) ? UiFactory.Ok : new Color(1, 1, 1, 0f);
        }

        /// <summary>Đánh dấu bộ phận đang chọn trong danh sách + dải ảnh, cuộn tới nó.</summary>
        public void SetSelected(VehiclePart part)
        {
            foreach (var row in _rows.Values) row.Fx.SetSelected(row.Part == part);
            foreach (var tile in _tiles.Values)
            {
                var on = tile.Part == part;
                UiTween.Color(tile.Outline, on ? UiFactory.Accent : UiFactory.Hairline, 0.2f);
                if (on) ScrollStripTo(tile);
            }
            if (part != null && _rows.TryGetValue(part, out var r)) ScrollListTo(r.Rt);
        }

        private void ScrollListTo(RectTransform item)
        {
            Canvas.ForceUpdateCanvases();
            var viewH = ((RectTransform)_listScroll.transform).rect.height;
            var contentH = _listContent.rect.height;
            if (contentH <= viewH) return;
            var y = -item.anchoredPosition.y - viewH * 0.4f;
            var target = 1f - Mathf.Clamp01(y / (contentH - viewH));
            var from = _listScroll.verticalNormalizedPosition;
            UiTween.Value(_listScroll, "scroll", 0.45f, UiTween.Ease.OutCubic, t => _listScroll.verticalNormalizedPosition = Mathf.Lerp(from, target, t));
        }

        // ================================================================== THẺ THÔNG TIN (PHẢI)
        /// <summary>Một dòng "nhãn ……… giá trị" trong bảng thông số (lưu được vào cảnh, khác tuple).</summary>
        [Serializable]
        private sealed class SpecRowRef
        {
            public RectTransform rt;
            public TMP_Text label, value;
        }

        [SerializeField, HideInInspector] private CanvasGroup _card;
        [SerializeField, HideInInspector] private TMP_Text _cardCategory, _cardCode, _cardTitle, _cardSummary, _cardCheck, _cardBadge, _cardZone, _cardDetailHint;
        [SerializeField, HideInInspector] private Image _cardCategoryBg, _cardBadgeBg;
        [SerializeField, HideInInspector] private RawImage _cardImage;
        [SerializeField, HideInInspector] private Image _cardImageFallback;
        [SerializeField, HideInInspector] private RectTransform _cardSpecs;
        [SerializeField, HideInInspector] private List<SpecRowRef> _cardSpecRows = new();
        [SerializeField, HideInInspector] private GameObject _cardCheckBlock, _cardSpecBlock;
        [SerializeField, HideInInspector] private UiHoverFx _cardClose, _cardDetailButton, _cardDemoButton;

        // trạng thái bộ phận đang mở thẻ — bảng chi tiết hiện lại (dòng "• ĐÃ KHÁM PHÁ", chip khu vực trên ảnh)
        private bool _lastDiscovered;
        private string _lastZone = "";

        private void BuildCard()
        {
            var panel = UiFactory.Panel(_hudLayer, "Card", UiFactory.PanelRadius, UiFactory.Glass, false);
            panel.raycastTarget = true;
            var rt = panel.rectTransform;
            rt.Place(new Vector2(1, 1), new Vector2(1, 1), _cardHome, new Vector2(420, 0));
            _card = UiFactory.Group(panel);
            var col = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            col.padding = new RectOffset(24, 24, 22, 22);
            col.spacing = 12;
            col.childControlWidth = col.childControlHeight = true;
            col.childForceExpandWidth = true;
            col.childForceExpandHeight = false;
            panel.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // dòng đầu: chip nhóm + mã + nút đóng
            var head = UiFactory.Rect(panel.transform, "Head");
            UiFactory.Fixed(head, -1, 24);
            var chipRow = UiFactory.Row(head, "Chips", 8);
            chipRow.GetComponent<RectTransform>().Stretch(0, 40, 0, 0);
            _cardCategory = UiFactory.Chip(chipRow.transform, "Category", "", UiFactory.AccentTint, UiFactory.Accent, out _cardCategoryBg);
            _cardCode = UiFactory.Label(chipRow.transform, "Code", "", 13, UiFactory.TextMuted, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
            _cardClose = UiFactory.Button(head, "Close", UiIcons.Get("close") != null ? "" : "×", UiFactory.Fill2, UiFactory.Fill3, UiFactory.TextPrimary, 17, UiFactory.LeafRadius, null, "close");
            _cardClose.GetComponent<RectTransform>().Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(4, -4), new Vector2(38, 38));

            _cardTitle = UiFactory.Label(panel.transform, "Title", "", 28, UiFactory.TextPrimary, UiFactory.Semibold);

            // ảnh: khung bo góc làm mặt nạ
            var frame = UiFactory.Image(panel.transform, "ImageFrame", UiSprites.Rounded(UiFactory.ThumbRadius), new Color(1, 1, 1, 0.05f));
            UiFactory.Fixed(frame, -1, 200);
            frame.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            _cardImageFallback = frame;
            var raw = UiFactory.Rect(frame.transform, "Image").Stretch();
            _cardImage = raw.gameObject.AddComponent<RawImage>();
            _cardImage.raycastTarget = false;
            var fade = UiFactory.Image(frame.transform, "Fade", UiSprites.VerticalFade(), new Color(0, 0, 0, 0.55f), false);
            fade.rectTransform.anchorMin = Vector2.zero;
            fade.rectTransform.anchorMax = new Vector2(1, 0.45f);
            fade.rectTransform.offsetMin = fade.rectTransform.offsetMax = Vector2.zero;
            var zoneChip = UiFactory.Chip(frame.transform, "Zone", "", new Color(0, 0, 0, 0.55f), UiFactory.TextPrimary, out var zoneBg, 11);
            zoneBg.rectTransform.Place(new Vector2(0, 0), new Vector2(0, 0), new Vector2(12, 12), new Vector2(80, 22));
            _cardZone = zoneChip;
            _cardBadge = UiFactory.Chip(frame.transform, "Badge", "Đã khám phá", new Color(UiFactory.Ok.r, UiFactory.Ok.g, UiFactory.Ok.b, 0.9f), new Color(0.02f, 0.1f, 0.06f), out _cardBadgeBg, 12);
            _cardBadgeBg.rectTransform.Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-12, -12), new Vector2(120, 24));

            _cardSummary = UiFactory.Label(panel.transform, "Summary", "", 15, UiFactory.TextSecondary);

            // "▶ Xem hoạt động" không đặt trong thẻ (thẻ dài quá) — nằm trong bảng Xem chi tiết; danh sách bên trái có icon ▶

            // thông số chính
            var specBlock = UiFactory.Column(panel.transform, "Specs", 0);
            _cardSpecBlock = specBlock.gameObject;
            UiFactory.Divider(specBlock.transform);
            var specCap = UiFactory.Caption(specBlock.transform, "Thông số chính");
            UiFactory.Fixed(specCap, -1, 30).minHeight = 30;
            specCap.alignment = UiFactory.Align(TextAnchor.LowerLeft);
            _cardSpecs = specBlock.GetComponent<RectTransform>();
            for (var i = 0; i < 5; i++) _cardSpecRows.Add(SpecRow(specBlock.transform, 15));

            // kiểm tra trước ca
            var checkBlock = UiFactory.Column(panel.transform, "Check", 6);
            _cardCheckBlock = checkBlock.gameObject;
            UiFactory.Divider(checkBlock.transform);
            var checkCap = UiFactory.Caption(checkBlock.transform, "Kiểm tra trước ca");
            UiFactory.Fixed(checkCap, -1, 30);
            checkCap.alignment = UiFactory.Align(TextAnchor.LowerLeft);
            _cardCheck = UiFactory.Label(checkBlock.transform, "Text", "", 14, UiFactory.TextSecondary);

            // 2 nút ứng với 2 tab của bảng Xem chi tiết: Thông tin (R) và Xem hoạt động (chỉ khi bộ phận có demo)
            var foot = UiFactory.Rect(panel.transform, "Foot");
            UiFactory.Fixed(foot, -1, 46);
            _cardDetailButton = UiFactory.PrimaryButton(foot, "Detail", "Thông tin", 15, "info");
            _cardDetailButton.GetComponent<RectTransform>().Stretch(0, 0, 0, 0);
            _cardDemoButton = UiFactory.DefaultButton(foot, "Demos", "Xem hoạt động", 15, "play");
            _cardDemoButton.GetComponent<RectTransform>().Stretch(0, 0, 0, 0);
            _cardDetailHint = UiFactory.Label(_cardDetailButton.transform, "Key", "R", 12, new Color(UiFactory.OnAccent.r, UiFactory.OnAccent.g, UiFactory.OnAccent.b, 0.75f), UiFactory.Bold, TextAnchor.MiddleRight, false);
            _cardDetailHint.rectTransform.Stretch(0, 16, 0, 0);

            LayoutCardFoot(false);
            panel.gameObject.SetActive(false);
        }

        /// <summary>Chân thẻ: có demo → 2 nút chia đôi; không → chỉ nút Thông tin kín bề ngang.</summary>
        private void LayoutCardFoot(bool hasDemo)
        {
            if (_cardDetailButton == null) return;
            var a = (RectTransform)_cardDetailButton.transform;
            a.anchorMin = Vector2.zero;
            a.anchorMax = new Vector2(hasDemo ? 0.5f : 1f, 1f);
            a.offsetMin = Vector2.zero;
            a.offsetMax = new Vector2(hasDemo ? -5f : 0f, 0f);
            if (_cardDemoButton == null) return;
            _cardDemoButton.gameObject.SetActive(hasDemo);
            var b = (RectTransform)_cardDemoButton.transform;
            b.anchorMin = new Vector2(0.5f, 0f);
            b.anchorMax = Vector2.one;
            b.offsetMin = new Vector2(5f, 0f);
            b.offsetMax = Vector2.zero;
        }

        private static SpecRowRef SpecRow(Transform parent, int size)
        {
            var row = UiFactory.Rect(parent, "Spec");
            UiFactory.Fixed(row, -1, size + 16);
            var label = UiFactory.Label(row, "Label", "", size - 1, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            label.rectTransform.Stretch(0, 0, 0, 0);
            var value = UiFactory.Label(row, "Value", "", size - 1, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.MiddleRight, false);
            value.rectTransform.Stretch(120, 0, 0, 0);
            var line = UiFactory.Image(row, "Line", null, new Color(1, 1, 1, 0.05f));
            line.rectTransform.anchorMin = new Vector2(0, 0);
            line.rectTransform.anchorMax = new Vector2(1, 0);
            line.rectTransform.sizeDelta = new Vector2(0, 1);
            return new SpecRowRef { rt = row, label = label, value = value };
        }

        /// <summary>Mở / thay thẻ. freeMode: hiện gợi ý phím R, ẩn nút đóng (chuột đang khoá).</summary>
        public void ShowCard(PartInfo info, PartZone zone, Texture preview, bool discovered, bool justDiscovered, bool freeMode)
        {
            var wasOpen = IsCardOpen;
            if (!wasOpen) UiAudio.Play(UiSound.CardOpen);
            _lastDiscovered = discovered;
            _lastZone = zone == PartZone.Cabin ? "Trong cabin" : _hasCabin ? "Ngoại thất" : "Bên ngoài";
            _cardCategory.text = info != null && !string.IsNullOrEmpty(info.Category) ? info.Category : "Bộ phận";
            _cardCode.text = info != null ? info.Code : string.Empty;
            _cardTitle.text = info != null ? info.Title : "Chưa gắn dữ liệu";
            _cardSummary.text = info != null && !string.IsNullOrWhiteSpace(info.Summary) ? info.Summary : "<i>Nội dung đang được cập nhật.</i>";
            _cardZone.text = zone == PartZone.Cabin ? "Trong cabin" : _hasCabin ? "Ngoại thất" : "Bên ngoài";
            SetCardPreview(info != null && info.Image != null ? info.Image.texture : preview);

            var specCount = info != null ? Mathf.Min(info.Specs.Count, _cardSpecRows.Count) : 0;
            for (var i = 0; i < _cardSpecRows.Count; i++)
            {
                var on = i < specCount;
                _cardSpecRows[i].rt.gameObject.SetActive(on);
                if (!on) continue;
                var s = info.Specs[i];
                _cardSpecRows[i].label.text = s.Label;
                _cardSpecRows[i].value.text = string.IsNullOrEmpty(s.Unit) ? s.Value : $"{s.Value} {s.Unit}";
            }
            _cardSpecBlock.SetActive(specCount > 0);
            var check = info != null ? FirstSentences(info.Inspection, 170) : string.Empty;
            _cardCheckBlock.SetActive(!string.IsNullOrEmpty(check));
            _cardCheck.text = check;

            _cardClose.gameObject.SetActive(!freeMode);
            _cardDetailHint.gameObject.SetActive(freeMode);
            LayoutCardFoot(false); // SetCardDemos (gọi ngay sau) bật nút Xem hoạt động nếu bộ phận có demo
            _cardBadgeBg.gameObject.SetActive(discovered);
            if (justDiscovered)
            {
                _cardBadgeBg.transform.localScale = Vector3.one * 0.6f;
                UiTween.Scale(_cardBadgeBg.transform, Vector3.one, 0.5f, UiTween.Ease.OutBack);
            }

            if (wasOpen)
            {
                // thay nội dung: nháy nhẹ thay vì trượt lại từ đầu
                _card.alpha = 0.4f;
                UiTween.Fade(_card, 1f, 0.25f);
                var rt = (RectTransform)_card.transform;
                rt.anchoredPosition = _cardHome + new Vector2(12, 0);
                UiTween.Move(rt, _cardHome, 0.3f, UiTween.Ease.OutQuint);
            }
            else UiTween.Show(_card, _cardHome, new Vector2(60, 0), 0.38f);
        }

        public void SetCardPreview(Texture tex)
        {
            _cardImage.texture = tex;
            _cardImage.color = tex != null ? Color.white : new Color(1, 1, 1, 0);
            if (tex != null)
            {
                // ảnh phủ kín khung 16:9, cắt phần thừa
                var frameAspect = 372f / 200f;
                var texAspect = (float)tex.width / Mathf.Max(1, tex.height);
                _cardImage.uvRect = texAspect > frameAspect
                    ? new Rect((1 - frameAspect / texAspect) / 2, 0, frameAspect / texAspect, 1)
                    : new Rect(0, (1 - texAspect / frameAspect) / 2, 1, texAspect / frameAspect);
            }
        }

        public void HideCard()
        {
            if (IsCardOpen) UiAudio.Play(UiSound.CardClose);
            UiTween.Hide(_card, _cardHome, new Vector2(60, 0), 0.25f);
        }

        // ================================================================== CHI TIẾT (MODAL)
        // Mockup 4/9 – 5/9: dòng nhãn (nhóm | mã | • đã khám phá), tiêu đề lớn, 2 tab lá dưới tiêu đề ("Thông tin", "Xem hoạt
        // động" + số demo — chỉ có khi bộ phận có demo). Cột trái (ảnh + thông số) luôn hiện; cột phải đổi theo tab: các
        // khối chữ (Tác dụng, Vị trí & nhận dạng + Cách sử dụng cạnh nhau, Kiểm tra trước ca, Lưu ý an toàn) hoặc lưới thẻ
        // demo 2 cột. Kéo giãn 8 hướng, kéo vùng tiêu đề để dời, nút phóng to (hoặc bấm đúp tiêu đề) kín màn hình ↔ thu về.
        [SerializeField, HideInInspector] private CanvasGroup _detail, _detailDim, _detailInfoPage, _detailDemoPage;
        [SerializeField, HideInInspector] private TMP_Text _detailTitle, _detailCategory, _detailCode, _detailSource, _detailOverline, _detailZone;
        [SerializeField, HideInInspector] private Image _detailCategoryBg;
        [SerializeField, HideInInspector] private RawImage _detailImage;
        [SerializeField, HideInInspector] private RectTransform _detailSpecs, _detailScrollContent, _detailPanel, _detailLeft, _detailRight;
        [SerializeField, HideInInspector] private LayoutElement _detailImageSize;
        [SerializeField, HideInInspector] private ScrollRect _detailScroll, _detailLeftScroll;
        [SerializeField, HideInInspector] private List<SpecRowRef> _detailSpecRows = new();
        [SerializeField, HideInInspector] private UiHoverFx _detailClose, _detailMaximize;
        [SerializeField, HideInInspector] private GameObject _detailSpecCaption, _detailMaxIcon, _detailRestoreIcon, _detailBadge, _detailPair;
        [SerializeField, HideInInspector] private UiResizable _detailResize;
        [SerializeField, HideInInspector] private UiHoverFx[] _detailTabs;
        [SerializeField, HideInInspector] private TMP_Text[] _detailTabLabels;
        [SerializeField, HideInInspector] private Image[] _detailTabLines, _detailTabIcons, _detailTabOutlines;
        [SerializeField, HideInInspector] private TMP_Text _detailTabCount;
        // khối chữ tab Thông tin: 0 Tác dụng, 1 Vị trí & nhận dạng, 2 Cách sử dụng, 3 Kiểm tra trước ca, 4 Lưu ý an toàn
        [SerializeField, HideInInspector] private GameObject[] _detailBlocks;
        [SerializeField, HideInInspector] private TMP_Text[] _detailBlockTexts;
        private int _detailTab;

        private const float DetailPadX = 40f, DetailContentTop = 222f, DetailTabsTop = 154f, DetailTabsHeight = 46f, DetailGap = 34f;
        private static readonly Vector2 DetailDefaultSize = new(1480, 900), DetailMinSize = new(860, 560);
        private static readonly string[] DetailBlockTitles = { "Tác dụng", "Vị trí & nhận dạng", "Cách sử dụng", "Kiểm tra trước ca", "Lưu ý an toàn" };

        private void BuildDetail()
        {
            var dim = UiFactory.Image(_modalLayer, "DetailDim", null, new Color(0.02f, 0.02f, 0.025f, 0.6f));
            dim.rectTransform.Stretch();
            dim.raycastTarget = true;
            _detailDim = UiFactory.Group(dim);
            dim.gameObject.AddComponent<UiBackdropBlur>(); // cảnh phía sau mờ đi → scrim nhạt hơn (0,84 → 0,6)
            dim.gameObject.SetActive(false);

            var panel = UiFactory.Panel(_modalLayer, "Detail", UiFactory.PanelRadius, UiFactory.GlassStrong);
            panel.raycastTarget = true;
            _detailPanel = panel.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -12), DetailDefaultSize);
            _detail = UiFactory.Group(panel);
            _detailResize = panel.gameObject.AddComponent<UiResizable>();
            _detailResize.Setup(DetailMinSize, DetailDefaultSize);

            // vùng tiêu đề: kéo để dời bảng, bấm đúp để phóng to / thu về (nằm dưới chữ và nút)
            var header = UiFactory.Image(panel.transform, "HeaderDrag", null, new Color(0, 0, 0, 0));
            header.raycastTarget = true;
            header.rectTransform.anchorMin = new Vector2(0, 1);
            header.rectTransform.anchorMax = new Vector2(1, 1);
            header.rectTransform.pivot = new Vector2(0.5f, 1);
            header.rectTransform.anchoredPosition = Vector2.zero;
            header.rectTransform.sizeDelta = new Vector2(0, DetailTabsTop - 8);
            header.gameObject.AddComponent<UiResizeHandle>().Setup(_detailResize, Vector2Int.zero, null);

            // dòng nhãn: NHÓM | MÃ | • ĐÃ KHÁM PHÁ (overline, giãn chữ)
            _detailOverline = UiFactory.Caption(panel.transform, "");
            _detailOverline.color = UiFactory.TextSecondary;
            _detailOverline.textWrappingMode = TextWrappingModes.NoWrap;
            var orr = _detailOverline.rectTransform;
            orr.anchorMin = new Vector2(0, 1);
            orr.anchorMax = new Vector2(1, 1);
            orr.pivot = new Vector2(0, 1);
            orr.offsetMin = new Vector2(DetailPadX, -54);
            orr.offsetMax = new Vector2(-300, -34);
            // chip nhóm / mã cũ không hiện nữa (dòng nhãn thay thế) nhưng giữ object cho code đọc
            var chipRow = UiFactory.Row(panel.transform, "Chips", 10);
            chipRow.GetComponent<RectTransform>().Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(DetailPadX, -28), new Vector2(600, 24));
            _detailCategory = UiFactory.Chip(chipRow.transform, "Category", "", UiFactory.AccentTint, UiFactory.Accent, out _detailCategoryBg);
            _detailCode = UiFactory.Label(chipRow.transform, "Code", "", 13, UiFactory.TextMuted, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
            chipRow.gameObject.SetActive(false);

            _detailTitle = UiFactory.Label(panel.transform, "Title", "", 46, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.UpperLeft, false);
            _detailTitle.overflowMode = TextOverflowModes.Ellipsis;
            var tr = _detailTitle.rectTransform;
            tr.anchorMin = new Vector2(0, 1);
            tr.anchorMax = new Vector2(1, 1);
            tr.pivot = new Vector2(0, 1);
            tr.offsetMin = new Vector2(DetailPadX, -128);
            tr.offsetMax = new Vector2(-260, -62);

            // nút góc phải: phóng to / thu về và đóng — nút lá vuông 46 px
            var close = UiFactory.Button(panel.transform, "Close", UiIcons.Get("close") != null ? "" : "×", UiFactory.Fill2, UiFactory.Fill3, UiFactory.TextPrimary, 19, UiFactory.LeafRadius, null, "close");
            close.GetComponent<RectTransform>().Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-DetailPadX, -34), new Vector2(46, 46));
            _detailClose = close;
            var max = UiFactory.Button(panel.transform, "Maximize", "", UiFactory.Fill2, UiFactory.Fill3, UiFactory.TextPrimary, 14);
            max.GetComponent<RectTransform>().Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-DetailPadX - 58, -34), new Vector2(46, 46));
            _detailMaximize = max;
            // icon phóng to: 2 góc chéo của Design System; thu về: 2 khung chồng (vẽ bằng vạch)
            var maxIcon = UiIcons.Get("fullscreen-corners") != null
                ? UiFactory.Icon(max.transform, "fullscreen-corners", 22, UiFactory.TextPrimary).rectTransform
                : IconFrame(max.transform, "MaxIcon", Vector2.zero, 14, UiFactory.TextPrimary, false);
            maxIcon.anchorMin = maxIcon.anchorMax = maxIcon.pivot = new Vector2(0.5f, 0.5f);
            maxIcon.anchoredPosition = Vector2.zero;
            _detailMaxIcon = maxIcon.gameObject;
            var restore = UiFactory.Rect(max.transform, "RestoreIcon").Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(16, 16));
            IconFrame(restore, "Back", new Vector2(2.5f, 2.5f), 11, new Color(1, 1, 1, 0.55f), false);
            IconFrame(restore, "Front", new Vector2(-2.5f, -2.5f), 11, UiFactory.TextPrimary, true);
            _detailRestoreIcon = restore.gameObject;
            restore.gameObject.SetActive(false);
            var escHint = UiFactory.Label(panel.transform, "Esc", "Esc để đóng", 13, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.MiddleRight, false);
            escHint.rectTransform.Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-DetailPadX - 118, -46), new Vector2(140, 22));

            BuildDetailTabs(panel.transform);

            // ---- vùng nội dung: cột trái (ảnh + thông số) không đổi theo tab; cột phải là trang của tab; dòng nguồn ở đáy
            var body = UiFactory.Rect(panel.transform, "Content").Stretch(DetailPadX, DetailPadX, DetailContentTop, 22);

            var leftView = UiFactory.Rect(body, "Left");
            leftView.anchorMin = new Vector2(0, 0);
            leftView.anchorMax = new Vector2(0, 1);
            leftView.pivot = new Vector2(0, 1);
            leftView.offsetMin = new Vector2(0, 40);
            // vùng cuộn kéo lên 16 px vào khoảng trống phía trên + đệm 18 px: vệt mờ đầu cột nằm ngoài nội dung, không che mép ảnh
            leftView.offsetMax = new Vector2(560, 16);
            _detailLeft = leftView;
            leftView.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 16);
            leftView.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0);
            var leftCol = UiFactory.Column(leftView, "Content", 18, new RectOffset(0, 0, 18, 16));
            var leftContent = leftCol.GetComponent<RectTransform>();
            leftContent.anchorMin = new Vector2(0, 1);
            leftContent.anchorMax = new Vector2(1, 1);
            leftContent.pivot = new Vector2(0.5f, 1);
            leftContent.sizeDelta = Vector2.zero;
            leftCol.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            _detailLeftScroll = leftView.gameObject.AddComponent<ScrollRect>();
            _detailLeftScroll.content = leftContent;
            _detailLeftScroll.horizontal = false;
            _detailLeftScroll.movementType = ScrollRect.MovementType.Clamped;
            _detailLeftScroll.scrollSensitivity = 28f;

            var frame = UiFactory.Image(leftContent, "ImageFrame", UiSprites.Rounded(UiFactory.BlockRadius), new Color(1, 1, 1, 0.05f));
            frame.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            _detailImageSize = UiFactory.Fixed(frame, -1, 312);
            var raw = UiFactory.Rect(frame.transform, "Image").Stretch();
            _detailImage = raw.gameObject.AddComponent<RawImage>();
            _detailImage.raycastTarget = false;
            var frameLine = UiFactory.Image(frame.transform, "Outline", UiSprites.RoundedOutline(UiFactory.BlockRadius, 1.2f), UiFactory.Stroke);
            frameLine.rectTransform.Stretch();
            _detailZone = UiFactory.Chip(frame.transform, "Zone", "", new Color(0.08f, 0.09f, 0.12f, 0.7f), UiFactory.TextPrimary, out var zoneBg, 13);
            zoneBg.rectTransform.Place(new Vector2(0, 0), new Vector2(0, 0), new Vector2(14, 14), new Vector2(100, 26));
            UiFactory.Chip(frame.transform, "Badge", "Đã khám phá", new Color(UiFactory.Ok.r, UiFactory.Ok.g, UiFactory.Ok.b, 0.9f), new Color(0.02f, 0.1f, 0.06f), out var badgeBg, 14);
            badgeBg.rectTransform.Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-14, -14), new Vector2(130, 28));
            _detailBadge = badgeBg.gameObject;

            var specCol = UiFactory.Column(leftContent, "Specs", 0);
            _detailSpecs = specCol.GetComponent<RectTransform>();
            var cap = UiFactory.Caption(specCol.transform, "Thông số");
            UiFactory.Fixed(cap, -1, 26);
            _detailSpecCaption = cap.gameObject;
            for (var i = 0; i < 10; i++) _detailSpecRows.Add(SpecRow(specCol.transform, 15));

            // cột phải: trang của tab đang chọn
            var right = UiFactory.Rect(body, "Right");
            right.anchorMin = Vector2.zero;
            right.anchorMax = Vector2.one;
            right.pivot = new Vector2(0.5f, 1);
            right.offsetMin = new Vector2(560 + DetailGap, 40);
            right.offsetMax = Vector2.zero;
            _detailRight = right;

            // tab "Thông tin": các khối chữ, cuộn được
            var view = UiFactory.Rect(right, "InfoPage").Stretch();
            view.offsetMax = new Vector2(0, 22); // kéo vùng cuộn lên 22 px (khoảng trống dưới tab) để vệt mờ không che khối "Tác dụng"
            _detailInfoPage = UiFactory.Group(view);
            view.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 24);
            view.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0);
            var content = UiFactory.Column(view, "Content", 14, new RectOffset(0, 6, 26, 24));
            _detailScrollContent = content.GetComponent<RectTransform>();
            _detailScrollContent.anchorMin = new Vector2(0, 1);
            _detailScrollContent.anchorMax = new Vector2(1, 1);
            _detailScrollContent.pivot = new Vector2(0.5f, 1);
            _detailScrollContent.sizeDelta = Vector2.zero;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            _detailBlocks = new GameObject[DetailBlockTitles.Length];
            _detailBlockTexts = new TMP_Text[DetailBlockTitles.Length];
            InfoBlock(content.transform, 0);
            var pair = UiFactory.Row(content.transform, "Pair", 14, TextAnchor.UpperLeft);
            pair.childForceExpandWidth = true;
            _detailPair = pair.gameObject;
            InfoBlock(pair.transform, 1);
            InfoBlock(pair.transform, 2);
            InfoBlock(content.transform, 3);
            InfoBlock(content.transform, 4);
            _detailScroll = view.gameObject.AddComponent<ScrollRect>();
            _detailScroll.content = _detailScrollContent;
            _detailScroll.horizontal = false;
            _detailScroll.scrollSensitivity = 28f;
            _detailScroll.decelerationRate = 0.12f;

            // tab "Xem hoạt động": lưới thẻ các demo (ExploreUI.Demo)
            var demos = UiFactory.Rect(right, "DemoPage").Stretch();
            _detailDemoPage = UiFactory.Group(demos);
            BuildDetailDemoPage(demos);
            demos.gameObject.SetActive(false);

            _detailSource = UiFactory.Label(body, "Source", "", 12, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.LowerLeft);
            _detailSource.overflowMode = TextOverflowModes.Ellipsis;
            var sr = _detailSource.rectTransform;
            sr.anchorMin = Vector2.zero;
            sr.anchorMax = new Vector2(1, 0);
            sr.pivot = new Vector2(0.5f, 0);
            sr.offsetMin = Vector2.zero;
            sr.offsetMax = new Vector2(0, 30);

            BuildResizeHandles(panel.rectTransform);
            panel.gameObject.SetActive(false);
        }

        /// <summary>Một khối chữ (InfoBlock): nhãn đầu khối viết hoa + đoạn nội dung; khối 4 là cảnh báo (vàng).</summary>
        private void InfoBlock(Transform parent, int index)
        {
            var warn = index == 4;
            var bg = UiFactory.Block(parent, "Block_" + index, warn ? UiFactory.WarnTint : UiFactory.Fill1, warn ? UiFactory.WarnLine : null);
            var col = bg.gameObject.AddComponent<VerticalLayoutGroup>();
            col.padding = new RectOffset(20, 20, 16, 18);
            col.spacing = 8;
            col.childControlWidth = col.childControlHeight = true;
            col.childForceExpandWidth = true;
            col.childForceExpandHeight = false;
            if (parent.GetComponent<HorizontalLayoutGroup>() != null) bg.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            var cap = UiFactory.Caption(bg.transform, DetailBlockTitles[index], warn ? UiFactory.Warn : UiFactory.TextMuted);
            if (warn)
            {
                cap.text = DetailBlockTitles[index].ToUpperInvariant();
                var ic = UiFactory.Icon(cap.transform, "alert-triangle", 15, UiFactory.Warn);
                ic.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                ic.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(15, 15));
                if (ic.enabled) cap.margin = new Vector4(22, 0, 0, 0);
            }
            var text = UiFactory.Label(bg.transform, "Text", "", 16, UiFactory.TextPrimary);
            text.lineSpacing = 14f;
            _detailBlocks[index] = bg.gameObject;
            _detailBlockTexts[index] = text;
        }

        // khung vuông rỗng cạnh size px từ 4 vạch; filled: lót nền bảng bên trong để che khung phía sau
        private static RectTransform IconFrame(Transform parent, string name, Vector2 pos, float size, Color color, bool filled)
        {
            var box = UiFactory.Rect(parent, name).Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(size, size));
            if (filled) UiFactory.Image(box, "Fill", null, UiFactory.GlassLight).rectTransform.Stretch();
            const float t = 1.5f;
            void Line(string n, Vector2 aMin, Vector2 aMax, Vector2 sz)
            {
                var l = UiFactory.Image(box, n, null, color).rectTransform;
                l.anchorMin = aMin;
                l.anchorMax = aMax;
                l.pivot = new Vector2(aMin.x == aMax.x ? aMin.x : 0.5f, aMin.y == aMax.y ? aMin.y : 0.5f);
                l.anchoredPosition = Vector2.zero;
                l.sizeDelta = sz;
            }
            Line("Top", new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, t));
            Line("Bottom", new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, t));
            Line("Left", new Vector2(0, 0), new Vector2(0, 1), new Vector2(t, 0));
            Line("Right", new Vector2(1, 0), new Vector2(1, 1), new Vector2(t, 0));
            return box;
        }

        /// <summary>
        /// Hai tab lá dưới tiêu đề: "ⓘ Thông tin" và "▷ Xem hoạt động" (kèm số demo). Tab đang chọn: nền fill-3, viền, chữ
        /// đậm, gạch chân accent; tab kia viền mảnh, chữ phụ.
        /// </summary>
        private void BuildDetailTabs(Transform parent)
        {
            var row = UiFactory.Row(parent, "Tabs", 10);
            var bar = row.GetComponent<RectTransform>();
            bar.anchorMin = new Vector2(0, 1);
            bar.anchorMax = new Vector2(0, 1);
            bar.pivot = new Vector2(0, 1);
            bar.anchoredPosition = new Vector2(DetailPadX, -DetailTabsTop);
            bar.sizeDelta = new Vector2(420, DetailTabsHeight);
            row.childForceExpandHeight = true;

            _detailTabs = new UiHoverFx[2];
            _detailTabLabels = new TMP_Text[2];
            _detailTabLines = new Image[2];
            _detailTabIcons = new Image[2];
            _detailTabOutlines = new Image[2];
            string[] names = { "Thông tin", "Xem hoạt động" };
            string[] icons = { "info", "play" };
            for (var i = 0; i < 2; i++)
            {
                var bg = UiFactory.Image(row.transform, "Tab" + i, UiSprites.Leaf(UiFactory.LeafRadius, UiFactory.LeafSmallRadius), new Color(1, 1, 1, 0f));
                bg.raycastTarget = true;
                var h = bg.gameObject.AddComponent<HorizontalLayoutGroup>();
                h.padding = new RectOffset(20, 20, 0, 0);
                h.spacing = 10;
                h.childAlignment = TextAnchor.MiddleCenter;
                h.childControlWidth = h.childControlHeight = true;
                h.childForceExpandWidth = h.childForceExpandHeight = false;
                var fx = bg.gameObject.AddComponent<UiHoverFx>();
                fx.Setup(bg, new Color(1, 1, 1, 0f), UiFactory.Fill2, UiFactory.Fill3, 1f);
                _detailTabs[i] = fx;

                var icon = UiFactory.Icon(bg.transform, icons[i], 18, UiFactory.TextSecondary);
                if (!icon.enabled) icon.gameObject.SetActive(false);
                _detailTabIcons[i] = icon;
                _detailTabLabels[i] = UiFactory.Label(bg.transform, "Text", names[i], 15, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
                if (i == 1) _detailTabCount = UiFactory.Chip(bg.transform, "Count", "0", new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.25f), UiFactory.Accent, out _, 12);

                var outline = UiFactory.Image(bg.transform, "Outline", UiSprites.LeafOutline(UiFactory.LeafRadius, UiFactory.LeafSmallRadius, 1.2f), UiFactory.StrokeStrong);
                outline.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                outline.rectTransform.Stretch();
                _detailTabOutlines[i] = outline;
                // gạch chân accent của tab đang chọn
                var line = UiFactory.Image(bg.transform, "Underline", UiSprites.Rounded(2), new Color(1, 1, 1, 0f));
                line.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                line.rectTransform.anchorMin = new Vector2(0, 0);
                line.rectTransform.anchorMax = new Vector2(1, 0);
                line.rectTransform.pivot = new Vector2(0.5f, 0);
                line.rectTransform.offsetMin = new Vector2(12, 0);
                line.rectTransform.offsetMax = new Vector2(-12, 2.5f);
                _detailTabLines[i] = line;
                UiFactory.Fixed(bg, i == 0 ? 150 : 230, DetailTabsHeight);
            }
        }

        /// <summary>8 tay kéo giãn: 4 cạnh (dải 10 px vắt qua mép) + 4 góc (ô 22 px); vạch / chấm màu nhấn khi rê chuột.</summary>
        private void BuildResizeHandles(RectTransform panel)
        {
            const float edge = 10f, corner = 22f;
            var clear = new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0f);
            for (var dx = -1; dx <= 1; dx++)
            for (var dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                var name = (dy > 0 ? "Top" : dy < 0 ? "Bottom" : "") + (dx < 0 ? "Left" : dx > 0 ? "Right" : "");
                var hit = UiFactory.Image(panel, "Resize" + name, null, new Color(0, 0, 0, 0));
                hit.raycastTarget = true;
                var rt = hit.rectTransform;
                var a = new Vector2((dx + 1) / 2f, (dy + 1) / 2f);
                Image glow;
                if (dx != 0 && dy != 0)
                {
                    // góc: chấm tròn nhỏ ngay đỉnh góc bảng
                    rt.Place(a, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(corner, corner));
                    glow = UiFactory.Image(rt, "Glow", UiSprites.Circle(), clear);
                    glow.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10, 10));
                }
                else
                {
                    // cạnh: dải phủ dọc mép, chừa hai góc; vạch sáng 2 px đúng mép bảng
                    rt.anchorMin = new Vector2(dx == 0 ? 0 : a.x, dy == 0 ? 0 : a.y);
                    rt.anchorMax = new Vector2(dx == 0 ? 1 : a.x, dy == 0 ? 1 : a.y);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.anchoredPosition = Vector2.zero;
                    rt.sizeDelta = dx == 0 ? new Vector2(-corner, edge) : new Vector2(edge, -corner);
                    glow = UiFactory.Image(rt, "Glow", null, clear);
                    glow.rectTransform.anchorMin = dx == 0 ? new Vector2(0.15f, 0.5f) : new Vector2(0.5f, 0.15f);
                    glow.rectTransform.anchorMax = dx == 0 ? new Vector2(0.85f, 0.5f) : new Vector2(0.5f, 0.85f);
                    glow.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                    glow.rectTransform.anchoredPosition = Vector2.zero;
                    glow.rectTransform.sizeDelta = dx == 0 ? new Vector2(0, 2) : new Vector2(2, 0);
                }
                hit.gameObject.AddComponent<UiResizeHandle>().Setup(_detailResize, new Vector2Int(dx, dy), glow);
            }
        }

        private void WireDetail()
        {
            _detailClose.Clicked += HideDetail;
            _detailMaximize.Clicked += () => _detailResize.ToggleMaximize();
            _detailResize.SizeChanged += LayoutDetail;
            _detailResize.MaximizedChanged += SetMaximizedIcon;
            for (var i = 0; i < _detailTabs.Length; i++)
            {
                var tab = i;
                _detailTabs[i].Clicked += () => SetDetailTab(tab, true);
            }
        }

        private void SetMaximizedIcon(bool maximized)
        {
            _detailMaxIcon.SetActive(!maximized);
            _detailRestoreIcon.SetActive(maximized);
        }

        /// <summary>Chuyển tab bảng chi tiết: 0 = Thông tin, 1 = Xem hoạt động (bỏ qua khi bộ phận không có demo).</summary>
        public void SetDetailTab(int tab, bool animate)
        {
            if (tab == 1 && _detailDemoCount == 0) tab = 0;
            _detailTab = tab;
            for (var i = 0; i < _detailTabs.Length; i++)
            {
                var on = i == tab;
                var c = on ? UiFactory.TextPrimary : UiFactory.TextSecondary;
                var lc = on ? UiFactory.Accent : new Color(1, 1, 1, 0f);
                _detailTabs[i].SetSelected(on);
                _detailTabLabels[i].font = on ? UiFactory.Semibold : UiFactory.Regular;
                if (animate)
                {
                    UiTween.Color(_detailTabLabels[i], c, 0.15f);
                    UiTween.Color(_detailTabLines[i], lc, 0.2f);
                    UiTween.Color(_detailTabIcons[i], c, 0.15f);
                }
                else
                {
                    _detailTabLabels[i].color = c;
                    _detailTabLines[i].color = lc;
                    _detailTabIcons[i].color = c;
                }
            }
            ShowPage(_detailInfoPage, tab == 0, animate);
            ShowPage(_detailDemoPage, tab == 1, animate);
        }

        private static void ShowPage(CanvasGroup page, bool on, bool animate)
        {
            page.blocksRaycasts = on;
            if (!animate)
            {
                UiTween.Kill(page);
                page.gameObject.SetActive(on);
                page.alpha = on ? 1f : 0f;
                return;
            }
            if (on)
            {
                if (!page.gameObject.activeSelf) { page.gameObject.SetActive(true); page.alpha = 0f; }
                UiTween.Fade(page, 1f, 0.2f);
            }
            else if (page.gameObject.activeSelf) UiTween.Fade(page, 0f, 0.12f, UiTween.Ease.OutCubic, () => page.gameObject.SetActive(false));
        }

        /// <summary>Tính lại bố cục theo kích thước bảng: cột ảnh + thông số rộng theo bảng, lưới thẻ demo đổi số cột.</summary>
        private void LayoutDetail()
        {
            if (_detailLeft == null || _detailRight == null) return;
            // bề rộng cả vùng nội dung (cha của 2 cột) — không lấy cột phải, vì cột phải co theo chính lw
            var w = ((RectTransform)_detailRight.parent).rect.width;
            var lw = Mathf.Round(Mathf.Clamp(w * 0.4f, 320f, 560f));
            _detailLeft.offsetMax = new Vector2(lw, _detailLeft.offsetMax.y);
            // khung ảnh giữ tỉ lệ 560 : 312 dù cột trái rộng hẹp theo bảng
            _detailImageSize.minHeight = _detailImageSize.preferredHeight = Mathf.Round(lw * 312f / 560f);
            _detailRight.offsetMin = new Vector2(lw + DetailGap, _detailRight.offsetMin.y);
            foreach (var row in _detailSpecRows)
                if (row.rt.gameObject.activeSelf) FitSpecRow(row, lw, 15);
            // cột phải hẹp thì "Vị trí" và "Cách sử dụng" xếp dọc thay vì cạnh nhau
            if (_detailPair != null)
            {
                var narrow = w - lw - DetailGap < 640f;
                var h = _detailPair.GetComponent<HorizontalLayoutGroup>();
                var v = _detailPair.GetComponent<VerticalLayoutGroup>();
                if (narrow && h != null) { DestroyImmediate(h); v = _detailPair.AddComponent<VerticalLayoutGroup>(); v.spacing = 14; v.childControlWidth = v.childControlHeight = true; v.childForceExpandWidth = true; v.childForceExpandHeight = false; }
                else if (!narrow && v != null) { DestroyImmediate(v); h = _detailPair.AddComponent<HorizontalLayoutGroup>(); h.spacing = 14; h.childAlignment = TextAnchor.UpperLeft; h.childControlWidth = h.childControlHeight = true; h.childForceExpandWidth = true; h.childForceExpandHeight = false; }
            }
            LayoutDetailDemos();
        }

        /// <summary>
        /// Nhãn + giá trị không đủ chỗ trên một dòng (vd. "Đèn xông (hâm nóng)" — "Cuộn dây, cạnh đồng hồ nhiên liệu") →
        /// giá trị xuống dòng dưới, căn phải, để không chữ nào đè lên chữ nào.
        /// </summary>
        private static void FitSpecRow(SpecRowRef row, float width, int size)
        {
            var lineH = size + 22f;
            var need = row.label.GetPreferredValues(row.label.text).x + row.value.GetPreferredValues(row.value.text).x + 16f;
            var twoLines = need > width;
            UiFactory.Fixed(row.rt, -1, twoLines ? lineH * 2f - 14f : lineH);
            if (twoLines)
            {
                row.label.rectTransform.Stretch(0, 0, 0, lineH - 14f);
                row.value.rectTransform.Stretch(0, 0, lineH - 14f, 0);
            }
            else
            {
                row.label.rectTransform.Stretch(0, 0, 0, 0);
                row.value.rectTransform.Stretch(120, 0, 0, 0);
            }
        }

        public void ShowDetail(PartInfo info, Texture preview)
        {
            if (info == null) return;
            if (!IsDetailOpen) UiAudio.Play(UiSound.CardOpen);
            _detailCategory.text = string.IsNullOrEmpty(info.Category) ? "Bộ phận" : info.Category;
            _detailCode.text = info.Code;
            var sep = $"   <color=#{Hex(UiFactory.TextMuted)}>|</color>   ";
            var over = _detailCategory.text.ToUpperInvariant();
            if (!string.IsNullOrEmpty(info.Code)) over += sep + info.Code.ToUpperInvariant();
            if (_lastDiscovered) over += sep + $"<color=#{Hex(UiFactory.Ok)}>• ĐÃ KHÁM PHÁ</color>";
            _detailOverline.text = over;
            _detailTitle.text = info.Title;
            _detailZone.text = _lastZone;
            _detailZone.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(_lastZone));
            _detailBadge.SetActive(_lastDiscovered);
            var tex = info.Image != null ? info.Image.texture : preview;
            _detailImage.texture = tex;
            _detailImage.color = tex != null ? Color.white : new Color(1, 1, 1, 0);
            if (tex != null)
            {
                var a = 560f / 312f;
                var ta = (float)tex.width / Mathf.Max(1, tex.height);
                _detailImage.uvRect = ta > a ? new Rect((1 - a / ta) / 2, 0, a / ta, 1) : new Rect(0, (1 - ta / a) / 2, 1, ta / a);
            }
            for (var i = 0; i < _detailSpecRows.Count; i++)
            {
                var on = i < info.Specs.Count;
                _detailSpecRows[i].rt.gameObject.SetActive(on);
                if (!on) continue;
                _detailSpecRows[i].label.text = info.Specs[i].Label;
                _detailSpecRows[i].value.text = string.IsNullOrEmpty(info.Specs[i].Unit) ? info.Specs[i].Value : $"{info.Specs[i].Value} {info.Specs[i].Unit}";
            }
            if (_detailSpecCaption != null) _detailSpecCaption.SetActive(info.Specs.Count > 0);
            _detailSpecs.gameObject.SetActive(info.Specs.Count > 0);

            // khối chữ: khối trống thì ẩn; "Vị trí" / "Cách sử dụng" thiếu một thì khối kia giãn hết hàng
            string[] texts = { info.Summary, info.Location, info.Usage, info.Inspection, info.SafetyNote };
            for (var i = 0; i < _detailBlocks.Length; i++)
            {
                var has = !string.IsNullOrWhiteSpace(texts[i]);
                _detailBlocks[i].SetActive(has);
                _detailBlockTexts[i].text = has ? texts[i].Trim() : string.Empty;
            }
            _detailPair.SetActive(_detailBlocks[1].activeSelf || _detailBlocks[2].activeSelf);
            _detailSource.text = string.IsNullOrEmpty(info.Source) ? string.Empty : "Nguồn: " + info.Source;
            _detailScroll.verticalNormalizedPosition = 1f;
            _detailLeftScroll.verticalNormalizedPosition = 1f;

            // tab "Xem hoạt động" chỉ có khi bộ phận có demo; mỗi lần mở bắt đầu ở tab Thông tin
            _detailTabs[1].gameObject.SetActive(_detailDemoCount > 0);
            _detailTabCount.text = _detailDemoCount.ToString();
            SetDetailTab(0, false);

            SetVisible(_detailDim, true, 0.3f);
            _detailDim.blocksRaycasts = true;
            if (!_detail.gameObject.activeSelf) { _detail.gameObject.SetActive(true); _detail.alpha = 0f; }
            _detail.blocksRaycasts = true;
            _detailResize.Fit();
            LayoutDetail();
            _detailPanel.localScale = Vector3.one * 0.94f;
            UiTween.Fade(_detail, 1f, 0.28f);
            UiTween.Scale(_detailPanel, Vector3.one, 0.42f, UiTween.Ease.OutQuint);
        }

        public void HideDetail()
        {
            if (!_detail.gameObject.activeSelf) return;
            if (IsDetailOpen) UiAudio.Play(UiSound.CardClose);
            _detail.blocksRaycasts = false;
            _detailDim.blocksRaycasts = false;
            UiTween.Fade(_detail, 0f, 0.2f, UiTween.Ease.InOutCubic, () => _detail.gameObject.SetActive(false));
            UiTween.Scale(_detailPanel, Vector3.one * 0.96f, 0.2f, UiTween.Ease.InOutCubic);
            SetVisible(_detailDim, false, 0.22f);
        }

        // ================================================================== DẢI ẢNH (360°)
        private sealed class Tile
        {
            public RectTransform Rt;
            public RawImage Image;
            public Image Outline;
            public Image Status;
            public VehiclePart Part;
        }

        [SerializeField, HideInInspector] private CanvasGroup _strip;
        [SerializeField, HideInInspector] private RectTransform _stripContent;
        [SerializeField, HideInInspector] private ScrollRect _stripScroll;
        [SerializeField, HideInInspector] private Vector2 _stripHome;
        private readonly Dictionary<VehiclePart, Tile> _tiles = new();
        [SerializeField, HideInInspector] private UiHoverFx[] _zoneButtons = new UiHoverFx[2];
        private PartZone _stripZone;

        private void BuildStrip()
        {
            var root = UiFactory.Rect(_hudLayer, "Strip");
            root.anchorMin = new Vector2(0, 0);
            root.anchorMax = new Vector2(1, 0);
            root.pivot = new Vector2(0.5f, 0);
            root.sizeDelta = new Vector2(-64 - 362 - 32, 168);
            root.anchoredPosition = new Vector2(0, 64);
            // chừa chỗ bảng tiến độ bên trái; bên phải chừa bằng bên trái → dải ảnh nằm giữa, thẳng hàng thanh gợi ý phím
            root.offsetMin = new Vector2(32 + 330 + 20, root.offsetMin.y);
            root.offsetMax = new Vector2(-(32 + 330 + 20), root.offsetMax.y);
            _stripHome = root.anchoredPosition;
            _strip = UiFactory.Group(root);

            // chọn khu vực
            // 2 nút lá riêng: khu vực đang xem = nền accent-tint, chữ accent (nút "active" của Design System)
            var seg = UiFactory.Rect(root, "Zones").Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(14, 0), new Vector2(340, 38));
            _zoneButtons = new UiHoverFx[2];
            for (var i = 0; i < 2; i++)
            {
                // icon đứng trước chữ: xe nhìn từ ngoài (ngoại thất) / bảng táp-lô + vô-lăng (trong cabin)
                var b = UiFactory.Button(seg, i == 0 ? "Zone_Exterior" : "Zone_Cabin", i == 0 ? "Ngoại thất" : "Trong cabin", UiFactory.Glass, UiFactory.GlassLight, UiFactory.TextPrimary, 14,
                    UiFactory.LeafRadius, null, i == 0 ? "car_exterior" : "cabin_dashboard");
                b.GetComponent<RectTransform>().Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(i * 174, 0), new Vector2(166, 38));
                b.Setup(b.GetComponent<Image>(), UiFactory.Glass, UiFactory.GlassLight, new Color(0.30f, 0.19f, 0.11f, 0.85f), 1.02f);
                _zoneButtons[i] = b;
            }
            // thiết bị không có cabin: vẫn dựng nút (Wire/SetZone dùng) nhưng ẩn đi
            seg.gameObject.SetActive(_hasCabin);

            var view = UiFactory.Rect(root, "View");
            view.anchorMin = Vector2.zero;
            view.anchorMax = new Vector2(1, 1);
            view.offsetMin = Vector2.zero;
            view.offsetMax = new Vector2(0, -48);
            view.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(32, 0);
            view.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0);
            var row = UiFactory.Row(view, "Content", 12);
            row.padding = new RectOffset(4, 24, 4, 4);
            row.childControlWidth = row.childControlHeight = false;
            _stripContent = row.GetComponent<RectTransform>();
            _stripContent.anchorMin = new Vector2(0, 0);
            _stripContent.anchorMax = new Vector2(0, 1);
            _stripContent.pivot = new Vector2(0, 0.5f);
            _stripContent.sizeDelta = Vector2.zero;
            _stripContent.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            _stripScroll = view.gameObject.AddComponent<ScrollRect>();
            _stripScroll.content = _stripContent;
            _stripScroll.vertical = false;
            _stripScroll.scrollSensitivity = 40f;
            _stripScroll.decelerationRate = 0.1f;
            // vạch ngăn hai đầu dải ảnh: ô cuộn tới đây thì mờ dần và bị cắt, không tràn ra ngoài
            for (var i = 0; i < 2; i++)
            {
                var edge = UiFactory.Image(root, i == 0 ? "EdgeLeft" : "EdgeRight", null, new Color(1, 1, 1, 0.35f));
                edge.rectTransform.anchorMin = new Vector2(i, 0);
                edge.rectTransform.anchorMax = new Vector2(i, 1);
                edge.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                edge.rectTransform.sizeDelta = new Vector2(2, -48 - 16);
                edge.rectTransform.anchoredPosition = new Vector2(i == 0 ? -10 : 10, -24);
            }
            root.gameObject.SetActive(false);
        }

        private void AddTile(VehiclePart part)
        {
            var bg = UiFactory.Image(_stripContent, "Tile_" + part.Id, UiSprites.Rounded(UiFactory.ThumbRadius), UiFactory.Glass);
            bg.raycastTarget = true;
            bg.rectTransform.sizeDelta = new Vector2(176, 112);
            var frame = UiFactory.Image(bg.transform, "Frame", UiSprites.Rounded(9), new Color(1, 1, 1, 0.04f));
            frame.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(164, 66));
            frame.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            var raw = UiFactory.Rect(frame.transform, "Image").Stretch().gameObject.AddComponent<RawImage>();
            raw.color = new Color(1, 1, 1, 0);
            raw.raycastTarget = false;
            var name = UiFactory.Label(bg.transform, "Name", part.DisplayName, 13, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
            name.rectTransform.Place(new Vector2(0, 0), new Vector2(0, 0), new Vector2(12, 4), new Vector2(140, 28));
            name.textWrappingMode = TextWrappingModes.Normal;
            name.enableAutoSizing = true;
            name.fontSizeMin = 10;
            name.fontSizeMax = 13;
            var status = UiFactory.Image(bg.transform, "Status", UiSprites.Circle(), new Color(1, 1, 1, 0));
            status.rectTransform.Place(new Vector2(1, 0), new Vector2(0.5f, 0.5f), new Vector2(-14, 18), new Vector2(9, 9));
            var outline = UiFactory.Image(bg.transform, "Outline", UiSprites.RoundedOutline(UiFactory.ThumbRadius, 1.5f), UiFactory.Stroke);
            outline.rectTransform.Stretch();
            var fx = bg.gameObject.AddComponent<UiHoverFx>();
            fx.Setup(bg, UiFactory.Glass, UiFactory.GlassLight, UiFactory.GlassLight, 1.04f);
            fx.Clicked += () => PartRequested?.Invoke(part);
            _tiles[part] = new Tile { Rt = bg.rectTransform, Image = raw, Outline = outline, Status = status, Part = part };
        }

        /// <summary>Chỉ hiện ô của khu vực đang xem; đổi màu nút khu vực.</summary>
        public void SetZone(PartZone zone)
        {
            _stripZone = zone;
            foreach (var t in _tiles.Values) t.Rt.gameObject.SetActive(t.Part.Zone == zone);
            for (var i = 0; i < 2; i++)
            {
                var on = i == (int)zone;
                _zoneButtons[i].SetSelected(on);
                var t = _zoneButtons[i].GetComponentInChildren<TMP_Text>();
                var color = on ? UiFactory.Accent : UiFactory.TextPrimary;
                if (t != null) t.color = color;
                foreach (var ic in _zoneButtons[i].GetComponentsInChildren<Image>(true))
                    if (ic.gameObject.name.StartsWith("Icon_")) ic.color = color; // icon đổi màu cùng chữ
            }
            _stripScroll.horizontalNormalizedPosition = 0f;
        }

        /// <summary>Gán ảnh cho các ô đang hiện (ảnh chụp lười, gọi mỗi khung hình đến khi đủ).</summary>
        public void FillThumbnails(Func<VehiclePart, Texture> get)
        {
            if (!_strip.gameObject.activeSelf) return;
            foreach (var t in _tiles.Values)
            {
                if (t.Part.Zone != _stripZone || t.Image.texture != null) continue;
                var tex = t.Part.Info != null && t.Part.Info.Image != null ? t.Part.Info.Image.texture : get(t.Part);
                if (tex == null) continue;
                t.Image.texture = tex;
                var a = 164f / 66f;
                var ta = (float)tex.width / Mathf.Max(1, tex.height);
                t.Image.uvRect = ta > a ? new Rect((1 - a / ta) / 2, 0, a / ta, 1) : new Rect(0, (1 - ta / a) / 2, 1, ta / a);
                UiTween.Color(t.Image, Color.white, 0.4f);
            }
        }

        private void ScrollStripTo(Tile tile)
        {
            if (!tile.Rt.gameObject.activeInHierarchy) return;
            Canvas.ForceUpdateCanvases();
            var viewW = ((RectTransform)_stripScroll.transform).rect.width;
            var contentW = _stripContent.rect.width;
            if (contentW <= viewW) return;
            var x = tile.Rt.anchoredPosition.x - viewW * 0.5f;
            var target = Mathf.Clamp01(x / (contentW - viewW));
            var from = _stripScroll.horizontalNormalizedPosition;
            UiTween.Value(_stripScroll, "scroll", 0.45f, UiTween.Ease.OutCubic, t => _stripScroll.horizontalNormalizedPosition = Mathf.Lerp(from, target, t));
        }

        // ================================================================== GỢI Ý PHÍM
        [SerializeField, HideInInspector] private CanvasGroup _hintsFree, _hintsOrbit;

        private void BuildHints()
        {
            var free = new List<(string, string)> { ("W A S D", "Di chuyển"), (MouseMove, "Nhìn quanh"), ("E", "Xem thông tin"), ("R", "Chi tiết") };
            if (_hasCabin) free.Add(("F", "Vào / ra cabin"));
            free.Add(("Alt", "Hiện chuột"));
            free.Add((MouseWheel, "Phóng to ×1–×4"));
            free.Add(("Tab", "Xem 360°"));
            free.Add(("Esc", "Cài đặt"));
            var orbit = new List<(string, string)> { (MouseRight, "Kéo để xoay"), (MouseWheel, "Phóng to"), (MouseLeft, "Chọn bộ phận") };
            if (_hasCabin) orbit.Add(("C", "Ngoại thất / cabin"));
            orbit.AddRange(new[] { ("H", "Hiện tất cả tên"), ("Tab", "Khám phá tự do"), ("Esc", "Cài đặt") });
            _hintsFree = BuildHintBar("HintsFree", free.ToArray());
            _hintsOrbit = BuildHintBar("HintsOrbit", orbit.ToArray());
            _hintsOrbit.gameObject.SetActive(false);
        }

        // ================================================================== BẢNG ĐIỀU KHIỂN XE (ngồi ghế lái, Khám phá tự do)
        [SerializeField, HideInInspector] private CanvasGroup _vehicleStatus;
        [SerializeField, HideInInspector] private TMP_Text _vehicleStatusText;
        [SerializeField, HideInInspector] private CanvasGroup _zoomBadge;
        [SerializeField, HideInInspector] private TMP_Text _zoomText;
        private string _vehicleStatusShown;

        /// <summary>Góc dưới trái: phím + trạng thái chìa khoá / đèn (ExploreVehicleControls); nhãn mức phóng to.</summary>
        private void BuildVehicleStatus()
        {
            var panel = UiFactory.Panel(_hudLayer, "VehicleStatus", UiFactory.PanelRadius, UiFactory.GlassDeep, false);
            panel.rectTransform.Place(new Vector2(0, 0), new Vector2(0, 0), new Vector2(36, 80), new Vector2(300, 0));
            var col = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            col.padding = new RectOffset(16, 16, 12, 12);
            col.childControlWidth = col.childControlHeight = true;
            col.childForceExpandWidth = true;
            col.childForceExpandHeight = false;
            panel.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            _vehicleStatusText = UiFactory.Label(panel.transform, "Text", "", 15, new Color(0.86f, 0.88f, 0.91f, 1f), UiFactory.Regular, TextAnchor.UpperLeft, false);
            _vehicleStatusText.lineSpacing = 8f;
            _vehicleStatus = UiFactory.Group(panel);
            _vehicleStatus.blocksRaycasts = false;
            panel.gameObject.SetActive(false);

            var badge = UiFactory.Panel(_hudLayer, "ZoomBadge", UiFactory.PanelRadius, UiFactory.Glass, false);
            // trên thanh gợi ý (dưới tâm ngắm thì che đúng chỗ đang phóng to)
            badge.rectTransform.Place(new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 80), new Vector2(150, 30));
            _zoomText = UiFactory.Label(badge.transform, "Text", "×1", 15, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.MiddleCenter, false);
            _zoomText.rectTransform.Stretch();
            _zoomBadge = UiFactory.Group(badge);
            _zoomBadge.blocksRaycasts = false;
            badge.gameObject.SetActive(false);
        }

        /// <summary>null / rỗng = ẩn bảng điều khiển xe; chỉ ghi chữ khi đổi.</summary>
        public void SetVehicleStatus(string text)
        {
            if (_vehicleStatus == null) return;
            var show = !string.IsNullOrEmpty(text);
            if (show && !ReferenceEquals(text, _vehicleStatusShown)) _vehicleStatusText.text = text;
            if (show == (_vehicleStatusShown != null)) { _vehicleStatusShown = show ? text : null; return; }
            _vehicleStatusShown = show ? text : null;
            SetVisible(_vehicleStatus, show);
        }

        /// <summary>Nhãn "Phóng to ×2" trên thanh gợi ý khi đang phóng to (×1 thì ẩn).</summary>
        public void SetZoomLabel(float level)
        {
            if (_zoomBadge == null) return;
            var zoomed = level > FreeZoom.Min + 0.01f;
            if (zoomed) _zoomText.text = "Phóng to " + FreeZoom.Label(level);
            if (zoomed != _zoomBadge.gameObject.activeSelf || (!zoomed && _zoomBadge.alpha > 0f)) SetVisible(_zoomBadge, zoomed, 0.15f);
        }

        // khoá thay cho tên phím: vẽ icon chuột thay vì phím chữ
        private const string MouseLeft = "[Chuột trái]", MouseRight = "[Chuột phải]", MouseWheel = "[Con lăn]", MouseMove = "[Rê chuột]";

        /// <summary>Phím chữ, hoặc icon chuột với các khoá MouseLeft/MouseRight/MouseWheel (thiếu sprite → phím chữ).</summary>
        private void KeyOrMouse(Transform parent, string key)
        {
            var sprite = key == MouseLeft ? _mouseLeft : key == MouseRight ? _mouseRight : key == MouseWheel ? _mouseWheel
                : key == MouseMove ? _mouseMove : null;
            if (sprite == null)
            {
                UiFactory.KeyCap(parent, key.Trim('[', ']'));
                return;
            }
            var icon = UiFactory.Image(parent, "Mouse_" + key.Trim('[', ']'), sprite, Color.white, false);
            icon.preserveAspect = true;
            UiFactory.Fixed(icon, 32, 32);
        }

        private CanvasGroup BuildHintBar(string name, (string key, string label)[] items)
        {
            // Thanh phẳng tối đặc, mỗi nhóm = phím sáng + nhãn trắng nhạt, cách nhau rộng (không vạch ngăn) cho dễ đọc
            var panel = UiFactory.Panel(_hudLayer, name, UiFactory.PanelRadius, UiFactory.Glass, false);
            panel.rectTransform.Place(new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 14), new Vector2(0, 46));
            var row = panel.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.padding = new RectOffset(20, 22, 9, 9);
            row.spacing = 22;
            row.childAlignment = TextAnchor.MiddleCenter;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            panel.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            foreach (var (keys, label) in items)
            {
                var group = UiFactory.Row(panel.transform, "Hint_" + label, 7, TextAnchor.MiddleLeft);
                // "W A S D" (toàn chữ cái đơn) = nhiều phím; tên có dấu cách như "Giữ chuột" là một phím
                var tokens = keys.Split(' ');
                var keyRow = UiFactory.Row(group.transform, "Keys", 3, TextAnchor.MiddleLeft);
                foreach (var key in Array.TrueForAll(tokens, t => t.Length == 1) ? tokens : new[] { keys })
                    KeyOrMouse(keyRow.transform, key);
                // nhãn để layout tự đo chiều rộng (đo preferredWidth lúc dựng có thể sai khi font chưa nạp glyph)
                UiFactory.Label(group.transform, "Label", label, 15, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            }
            return UiFactory.Group(panel);
        }

        // ================================================================== THÔNG BÁO
        [SerializeField, HideInInspector] private CanvasGroup _toast;
        [SerializeField, HideInInspector] private TMP_Text _toastText;
        [SerializeField, HideInInspector] private Image _toastDot;
        private float _toastUntil;
        private readonly Vector2 _toastHome = new(0, -92);

        private void BuildToast()
        {
            var panel = UiFactory.Panel(_hudLayer, "Toast", UiFactory.PanelRadius, UiFactory.GlassStrong);
            panel.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), _toastHome, new Vector2(0, 44));
            var row = panel.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.padding = new RectOffset(18, 20, 11, 11);
            row.spacing = 12;
            row.childAlignment = TextAnchor.MiddleCenter;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            panel.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            _toastDot = UiFactory.Image(panel.transform, "Dot", UiSprites.Circle(), UiFactory.Ok);
            UiFactory.Fixed(_toastDot, 10, 10);
            _toastText = UiFactory.Label(panel.transform, "Text", "", 15, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
            _toast = UiFactory.Group(panel);
            _toast.blocksRaycasts = false;
            panel.gameObject.SetActive(false);
        }

        public void Toast(string message, Color? dot = null, float seconds = 2.8f, bool playSound = true)
        {
            if (playSound) UiAudio.Play(dot == UiFactory.Warn || dot == UiTheme.Danger ? UiSound.ToastWarning : UiSound.ToastInfo);
            _toastText.text = message;
            _toastDot.color = dot ?? UiFactory.Ok;
            _toastUntil = Time.unscaledTime + seconds;
            UiTween.Show(_toast, _toastHome, new Vector2(0, 24), 0.35f);
            _toast.blocksRaycasts = false;
        }

        // ================================================================== TẠM DỪNG
        // Mockup 7/9: nền tối (scrim), logo góc trái, tiêu đề lớn giữa màn, 4 mục menu dạng lá (ô icon + tên + dòng phụ):
        // Tiếp tục (chính), Chọn chế độ khác, Cài đặt › (mở trang cài đặt camera 360° ngay trong menu), Thoát (đỏ).
        [SerializeField, HideInInspector] private CanvasGroup _pause, _pauseDim, _pauseMenu, _pauseSettings;
        [SerializeField, HideInInspector] private RectTransform _pausePanel, _invertKnob;
        [SerializeField, HideInInspector] private Image _invertTrack;
        [SerializeField, HideInInspector] private TMP_Text _pauseTitle;
        [SerializeField, HideInInspector] private UiHoverFx _pauseResume, _pauseModes, _pauseExit, _pauseSettingsButton, _pauseBack;
        [SerializeField, HideInInspector] private UiHoverFx _invertButton, _zoomMinus, _zoomPlus;
        [SerializeField, HideInInspector] private TMP_Text _invertValue, _zoomValue, _invertLabel;
        private string InvertLabelText => "Đảo trục X chuột";
        // mở thẳng trang cài đặt (từ màn chọn chế độ): "Quay lại" đóng luôn tạm dừng thay vì về menu
        private bool _settingsOnly;

        /// <summary>Người học bấm "Cài đặt" ở màn chọn chế độ (controller tạm dừng rồi gọi <see cref="ShowSettings"/>).</summary>
        public event Action SettingsRequested;

        private void BuildPause()
        {
            var dim = UiFactory.Image(_modalLayer, "PauseDim", null, new Color(0.02f, 0.02f, 0.025f, 0.6f));
            dim.rectTransform.Stretch();
            dim.raycastTarget = true;
            _pauseDim = UiFactory.Group(dim);
            dim.gameObject.AddComponent<UiBackdropBlur>(); // cảnh phía sau mờ đi → scrim nhạt hơn (0,84 → 0,6)
            dim.gameObject.SetActive(false);

            var root = UiFactory.Rect(_modalLayer, "Pause").Stretch();
            _pause = UiFactory.Group(root);
            Brand(root, $"Tìm hiểu {_noun}");

            var cap = UiFactory.Caption(root, $"Tìm hiểu cấu tạo {_noun}   |   {_vehicleName}", UiFactory.TextSecondary);
            cap.alignment = UiFactory.Align(TextAnchor.UpperCenter);
            cap.characterSpacing = 18f;
            cap.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -152), new Vector2(1000, 20));
            _pauseTitle = UiFactory.Label(root, "Title", "Tạm dừng", 72, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.UpperCenter, false);
            _pauseTitle.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -176), new Vector2(1000, 96));

            // ---- trang menu
            // nút hẹp 360 (Thái Minh Hoàng cắt bỏ phần thừa bên phải, chừa chỗ bên phải cho tooltip); 30/10 Hoàng dời cột sang
            // phải 80 px cho cột nút nằm giữa màn hình (chỉnh tay ở cảnh F4D, chép vào đây để mọi cảnh giống nhau)
            var menu = UiFactory.Rect(root, "Menu").Place(new Vector2(0.5f, 1), new Vector2(0, 1), new Vector2(-200, -330), new Vector2(PauseButtonWidth, 4 * 78 + 3 * 14));
            _pausePanel = menu;
            _pauseMenu = UiFactory.Group(menu);
            var col = menu.gameObject.AddComponent<VerticalLayoutGroup>();
            col.spacing = 14;
            col.childControlWidth = col.childControlHeight = true;
            col.childForceExpandWidth = true;
            col.childForceExpandHeight = false;
            _pauseResume = MenuButton(menu, "Resume", "play", "Tiếp tục", "Quay lại đúng chỗ đang xem · Esc", MenuKind.Primary);
            _pauseModes = MenuButton(menu, "Modes", "grid", "Chọn chế độ khác", "Khám phá tự do · Xem 360°", MenuKind.Default);
            _pauseSettingsButton = MenuButton(menu, "Settings", "settings", "Cài đặt", "Camera 360°: đảo trục X, tốc độ zoom", MenuKind.Chevron);
            _pauseExit = MenuButton(menu, "Exit", "log-out", "Thoát", $"Rời cảnh tìm hiểu {_noun}", MenuKind.Danger);

            BuildCameraSettings(root);
            _uiVolume = null;
            BuildAudioSettings();
            root.gameObject.SetActive(false);
        }

        private enum MenuKind { Default, Primary, Chevron, Danger }
        private const float PauseButtonWidth = 360f;

        /// <summary>
        /// Mục menu lá cao 78: ô icon 46 + tên 20 (+ mũi tên › cho mục mở trang con). Dòng chỉ dẫn là tooltip bên phải nút
        /// (như MenuItem ở Main Menu), hiện khi rê chuột / chọn bằng phím (<see cref="UiHoverTip"/>).
        /// </summary>
        private static UiHoverFx MenuButton(Transform parent, string name, string icon, string title, string sub, MenuKind kind)
        {
            var primary = kind == MenuKind.Primary;
            var bg = primary ? new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.22f) : UiFactory.Glass;
            var hover = primary ? new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.32f) : UiFactory.GlassLight;
            var fx = UiFactory.Button(parent, name, "", bg, hover, UiFactory.TextPrimary, 20);
            fx.Setup(fx.GetComponent<Image>(), bg, hover, hover, 1.015f);
            UiFactory.Fixed(fx, -1, 78);
            var outline = fx.transform.Find("Outline");
            if (outline == null)
            {
                var ol = UiFactory.Image(fx.transform, "Outline", UiSprites.LeafOutline(UiFactory.LeafRadius, UiFactory.LeafSmallRadius, 1.2f), UiFactory.StrokeStrong);
                ol.rectTransform.Stretch();
                outline = ol.transform;
            }
            outline.GetComponent<Image>().color = primary ? UiFactory.AccentLine : UiFactory.StrokeStrong;
            fx.transform.Find("Text").gameObject.SetActive(false);

            var tileFill = primary ? UiFactory.Accent : new Color(1, 1, 1, 0.09f);
            var iconColor = primary ? UiFactory.OnAccent : kind == MenuKind.Danger ? UiFactory.Danger : UiFactory.TextPrimary;
            var tile = UiFactory.IconTile(fx.transform, "Tile", icon, 46, tileFill, iconColor, true);
            if (primary)
            {
                // Tiếp tục: tam giác đặc trên nền accent (icon "play" của bộ nét là tam giác rỗng)
                var outlineIcon = tile.transform.Find("Icon_" + icon);
                if (outlineIcon != null) outlineIcon.gameObject.SetActive(false);
                var tri = UiFactory.Image(tile.transform, "Play", UiSprites.Triangle(), UiFactory.OnAccent);
                tri.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(2, 0), new Vector2(18, 18));
                tile.transform.Find("Outline").gameObject.SetActive(false);
            }
            tile.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(18, 0), new Vector2(46, 46));

            var t = UiFactory.Label(fx.transform, "Title", title, 20, kind == MenuKind.Danger ? UiFactory.Danger : UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            t.rectTransform.Stretch(82, 40, 0, 0);

            var tip = UiFactory.Panel(fx.transform, "Tip", UiFactory.PanelRadius, UiFactory.GlassDialog, true, true);
            tip.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var tipText = UiFactory.Label(tip.transform, "Text", sub, 14, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.MiddleLeft);
            var w = Mathf.Min(280f, Mathf.Ceil(tipText.GetPreferredValues(sub, 252f, 0f).x) + 28f);
            var h = Mathf.Ceil(tipText.GetPreferredValues(sub, w - 28f, 0f).y) + 20f;
            tipText.rectTransform.Stretch(14, 14, 10, 10);
            tip.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(w, h));
            fx.gameObject.AddComponent<UiHoverTip>().Setup(UiFactory.Group(tip));
            if (kind == MenuKind.Chevron)
            {
                var ch = UiFactory.Icon(fx.transform, "chevron-right", 20, UiFactory.TextSecondary);
                ch.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-18, 0), new Vector2(20, 20));
            }
            return fx;
        }

        /// <summary>Logo AGVS + "| Tìm hiểu xe" ở góc trên trái màn hình (màn chọn chế độ, tạm dừng).</summary>
        private void Brand(Transform parent, string label)
        {
            // panel kính sau logo: chữ trắng vẫn nổi khi sau lưng là tường xưởng sáng
            var plate = UiFactory.Panel(parent, "BrandPanel", UiFactory.PanelRadius, new Color(0.075f, 0.105f, 0.14f, 0.82f), false);
            plate.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -22), new Vector2(124 + 16 + Mathf.Max(90f, label.Length * 8.6f), 60));
            var row = UiFactory.Rect(parent, "Brand").Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(40, -30), new Vector2(420, 44));
            var logoSprite = _logoCompact != null ? _logoCompact : _logo;
            if (logoSprite != null)
            {
                var logo = UiFactory.Image(row, "Logo", logoSprite, Color.white, false);
                logo.preserveAspect = true;
                logo.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(-8, 0), new Vector2(110, 44));
            }
            var line = UiFactory.Image(row, "Divider", null, UiFactory.StrokeStrong);
            line.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(110, 0), new Vector2(1, 18));
            var t = UiFactory.Label(row, "Label", label, 15, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            t.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(124, 0), new Vector2(280, 24));
        }

        /// <summary>
        /// Trang "Cài đặt" (thay chỗ menu): panel 640 px, hàng cài đặt có ô icon — đảo trục X (công tắc), tốc độ zoom (− giá
        /// trị +) — và nút "Quay lại".
        /// </summary>
        private void BuildCameraSettings(Transform root)
        {
            var panel = UiFactory.Panel(root, "Settings", UiFactory.PanelRadius, UiFactory.GlassDialog);
            panel.raycastTarget = true;
            panel.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -330), new Vector2(640, 330));
            _pauseSettings = UiFactory.Group(panel);

            var cap = UiFactory.Caption(panel.transform, "Cài đặt camera 360°", UiFactory.TextSecondary);
            cap.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(28, -26), new Vector2(560, 18));

            // hàng 1: đảo trục X — công tắc (rãnh 64×34, núm trắng)
            var row1 = SettingRow(panel.transform, "InvertRow", "move", InvertLabelText, "Bật: kéo chuột sang trái thì xe quay ngược chiều", -58);
            _invertLabel = row1.title;
            _invertButton = UiFactory.Button(row1.rt, "InvertX", "", UiFactory.Fill2, UiFactory.Fill3, UiFactory.TextPrimary, 14);
            _invertButton.GetComponent<RectTransform>().Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), Vector2.zero, new Vector2(120, 42));
            _invertButton.GetComponent<Image>().color = new Color(0, 0, 0, 0);
            _invertButton.Setup(_invertButton.GetComponent<Image>(), new Color(0, 0, 0, 0), new Color(0, 0, 0, 0), new Color(0, 0, 0, 0), 1f);
            var outline = _invertButton.transform.Find("Outline");
            if (outline != null) outline.gameObject.SetActive(false);
            _invertValue = _invertButton.GetComponentInChildren<TMP_Text>();
            _invertValue.alignment = TextAlignmentOptions.MidlineLeft;
            _invertValue.rectTransform.Stretch(0, 70, 0, 0);
            _invertValue.fontSize = 14;
            _invertTrack = UiFactory.Image(_invertButton.transform, "Track", UiSprites.Rounded(17), new Color32(0x39, 0x43, 0x4F, 0xFF));
            _invertTrack.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), Vector2.zero, new Vector2(64, 34));
            var knob = UiFactory.Image(_invertTrack.transform, "Knob", UiSprites.Circle(), Color.white);
            _invertKnob = knob.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(4, 0), new Vector2(26, 26));

            // hàng 2: tốc độ zoom — stepper
            var row2 = SettingRow(panel.transform, "ZoomRow", "zoom-in", "Tốc độ zoom", "Con lăn chuột ở Xem 360°, 0,5× – 4×", -146);
            _zoomPlus = UiFactory.Button(row2.rt, "ZoomPlus", UiIcons.Get("plus") != null ? "" : "+", UiFactory.Fill2, UiFactory.Fill3, UiFactory.TextPrimary, 17, UiFactory.LeafRadius, UiFactory.Bold, "plus");
            _zoomPlus.GetComponent<RectTransform>().Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), Vector2.zero, new Vector2(44, 42));
            _zoomValue = UiFactory.Label(row2.rt, "ZoomValue", "2×", 18, UiFactory.Accent, UiFactory.Semibold, TextAnchor.MiddleCenter, false);
            _zoomValue.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-52, 0), new Vector2(70, 42));
            _zoomMinus = UiFactory.Button(row2.rt, "ZoomMinus", UiIcons.Get("minus") != null ? "" : "−", UiFactory.Fill2, UiFactory.Fill3, UiFactory.TextPrimary, 17, UiFactory.LeafRadius, UiFactory.Bold, "minus");
            _zoomMinus.GetComponent<RectTransform>().Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-130, 0), new Vector2(44, 42));

            _pauseBack = UiFactory.DefaultButton(panel.transform, "Back", "Quay lại", 15, "chevron-left");
            _pauseBack.GetComponent<RectTransform>().Place(new Vector2(0, 0), new Vector2(0, 0), new Vector2(28, 26), new Vector2(160, 46));
            panel.gameObject.SetActive(false);
        }

        private (RectTransform rt, TMP_Text title) SettingRow(Transform panel, string name, string icon, string title, string sub, float y)
        {
            var row = UiFactory.Rect(panel, name);
            row.anchorMin = new Vector2(0, 1);
            row.anchorMax = new Vector2(1, 1);
            row.pivot = new Vector2(0.5f, 1);
            row.offsetMin = new Vector2(28, y - 80);
            row.offsetMax = new Vector2(-28, y);
            var tile = UiFactory.IconTile(row, "Tile", icon, 44, UiFactory.Fill2);
            tile.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(44, 44));
            var t = UiFactory.Label(row, "Title", title, 18, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.LowerLeft, false);
            t.rectTransform.Stretch(60, 200, 12, 42);
            var s = UiFactory.Label(row, "Sub", sub, 13, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.UpperLeft, false);
            s.rectTransform.Stretch(60, 200, 42, 10);
            var line = UiFactory.Image(row, "Divider", null, new Color(1, 1, 1, 0.07f));
            line.rectTransform.anchorMin = Vector2.zero;
            line.rectTransform.anchorMax = new Vector2(1, 0);
            line.rectTransform.pivot = new Vector2(0.5f, 0);
            line.rectTransform.sizeDelta = new Vector2(0, 1);
            return (row, t);
        }

        /// <summary>Hiển thị giá trị cài đặt camera hiện tại trong menu Tạm dừng.</summary>
        public void SetCameraSettings(OrbitSettings settings)
        {
            if (_invertValue == null) return;
            if (_invertLabel != null && _invertLabel.text != InvertLabelText) _invertLabel.text = InvertLabelText;
            _invertValue.text = settings.InvertX ? "Bật" : "Tắt";
            _invertValue.color = settings.InvertX ? UiFactory.Accent : UiFactory.TextSecondary;
            if (_invertTrack != null)
            {
                UiTween.Color(_invertTrack, settings.InvertX ? UiFactory.Accent : (Color)new Color32(0x39, 0x43, 0x4F, 0xFF), 0.2f);
                UiTween.Move(_invertKnob, new Vector2(settings.InvertX ? 34 : 4, 0), 0.2f, UiTween.Ease.OutCubic);
            }
            _zoomValue.text = settings.ZoomSpeed.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + "×";
        }

        public void ShowPause()
        {
            if (!IsPauseOpen) UiAudio.Play(UiSound.Click);
            _settingsOnly = false;
            ShowPausePage(false, false);
            SetVisible(_pauseDim, true);
            _pauseDim.blocksRaycasts = true;
            if (!_pause.gameObject.activeSelf) { _pause.gameObject.SetActive(true); _pause.alpha = 0f; }
            _pause.blocksRaycasts = true;
            _pausePanel.localScale = Vector3.one * 0.96f;
            UiTween.Fade(_pause, 1f, 0.25f);
            UiTween.Scale(_pausePanel, Vector3.one, 0.4f, UiTween.Ease.OutQuint);
            // nền chỉ còn cảnh 3D phủ tối (mockup 7/9): ẩn HUD + chấm bộ phận
            if (!IsIntroOpen) UiTween.Fade(_hud, 0f, 0.25f);
            UiTween.Fade(UiFactory.Group(_markerLayer), 0f, 0.2f);
        }

        /// <summary>Mở tạm dừng ở trang Cài đặt (nút "Cài đặt" của màn chọn chế độ); "Quay lại" đóng luôn.</summary>
        public void ShowSettings()
        {
            ShowPause();
            _settingsOnly = true;
            ShowPausePage(true, false);
        }

        private void ShowPausePage(bool settings, bool animate)
        {
            if (_pauseSettings == null) return;
            _pauseTitle.text = settings ? "Cài đặt" : "Tạm dừng";
            ShowPage(_pauseMenu, !settings, animate);
            ShowPage(_pauseSettings, settings, animate);
        }

        public void HidePause()
        {
            if (!_pause.gameObject.activeSelf) return;
            if (IsPauseOpen) UiAudio.Play(UiSound.Click);
            _pause.blocksRaycasts = false;
            _pauseDim.blocksRaycasts = false;
            UiTween.Fade(_pause, 0f, 0.2f, UiTween.Ease.InOutCubic, () => _pause.gameObject.SetActive(false));
            SetVisible(_pauseDim, false, 0.2f);
            if (!IsIntroOpen) UiTween.Fade(_hud, 1f, 0.3f);
            UiTween.Fade(UiFactory.Group(_markerLayer), 1f, 0.3f);
        }

        // ================================================================== MÀN CHỌN CHẾ ĐỘ
        // Mockup 1/9 (màn duy nhất giữ tông xanh đậm): logo trái, Cài đặt / Thoát phải, tiêu đề lớn giữa trên, 3 thẻ dưới —
        // 2 thẻ chế độ (ô icon, tên, mô tả, phím, nút "Bắt đầu") và thẻ tiến độ (vòng x/N, số bộ phận chưa khám phá, chip khu vực).
        [SerializeField, HideInInspector] private CanvasGroup _intro;
        [SerializeField, HideInInspector] private RectTransform _introPanel;
        [SerializeField, HideInInspector] private UiHoverFx[] _modeCards = new UiHoverFx[2];
        [SerializeField, HideInInspector] private UiHoverFx[] _modeStarts = new UiHoverFx[2];
        [SerializeField, HideInInspector] private Image[] _modeOutlines = new Image[2];
        [SerializeField, HideInInspector] private UiHoverFx _introSettings, _introExit;
        [SerializeField, HideInInspector] private Image _introRing;
        [SerializeField, HideInInspector] private TMP_Text _introRingText, _introRemaining, _introRemainingCaption, _introChipExt, _introChipCab;
        private const float IntroCardWidth = 520f, IntroCardHeight = 262f, IntroCardGap = 18f;

        private void BuildIntro()
        {
            var root = UiFactory.Image(_modalLayer, "Intro", null, new Color(0.07f, 0.12f, 0.17f, 0.30f));
            root.rectTransform.Stretch();
            root.raycastTarget = true;
            _intro = UiFactory.Group(root);
            // tông xanh đậm: dải tối trên + dưới, giữa để lộ xe
            var top = UiFactory.Image(root.transform, "TopTint", UiSprites.TopFade(), new Color(0.06f, 0.10f, 0.15f, 0.92f), false);
            top.rectTransform.anchorMin = new Vector2(0, 1);
            top.rectTransform.anchorMax = new Vector2(1, 1);
            top.rectTransform.pivot = new Vector2(0.5f, 1);
            top.rectTransform.sizeDelta = new Vector2(0, 380);
            var bottom = UiFactory.Image(root.transform, "BottomTint", UiSprites.VerticalFade(), new Color(0.045f, 0.075f, 0.11f, 0.95f), false);
            bottom.rectTransform.anchorMin = Vector2.zero;
            bottom.rectTransform.anchorMax = new Vector2(1, 0);
            bottom.rectTransform.pivot = new Vector2(0.5f, 0);
            bottom.rectTransform.sizeDelta = new Vector2(0, 520);

            Brand(root.transform, $"Tìm hiểu {_noun}");
            _introExit = UiFactory.Button(root.transform, "Exit", "Thoát", UiFactory.Fill2, UiFactory.DangerTint, UiTheme.Danger, 15, UiFactory.LeafRadius, UiFactory.Semibold, "log-out");
            _introExit.GetComponent<RectTransform>().Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-40, -30), new Vector2(126, 46));
            _introSettings = UiFactory.DefaultButton(root.transform, "Settings", "Cài đặt", 15, "settings");
            _introSettings.GetComponent<RectTransform>().Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-40 - 126 - 10, -30), new Vector2(140, 46));

            // panel kính sau cụm tiêu đề (theo yêu cầu: chữ trắng nổi trên nền xưởng sáng)
            var titlePlate = UiFactory.Panel(root.transform, "TitlePanel", UiFactory.PanelRadius, new Color(0.075f, 0.105f, 0.14f, 0.78f), false);
            titlePlate.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -98), new Vector2(980, 186));
            var cap = UiFactory.Caption(root.transform, $"Tìm hiểu cấu tạo {_noun}   |   {_vehicleSubtitle}", UiFactory.TextSecondary);
            cap.alignment = UiFactory.Align(TextAnchor.UpperCenter);
            cap.characterSpacing = 18f;
            cap.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -122), new Vector2(1400, 20));
            var title = UiFactory.Label(root.transform, "Title", SplitTitle(_vehicleName), 72, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.UpperCenter, false);
            title.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -144), new Vector2(1400, 96));
            var sub = UiFactory.Label(root.transform, "Sub", "Chọn cách bạn muốn khám phá", 18, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.UpperCenter, false);
            sub.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -236), new Vector2(1000, 28));

            var cards = UiFactory.Rect(root.transform, "Cards").Place(new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 54), new Vector2(IntroCardWidth * 3 + IntroCardGap * 2, IntroCardHeight));
            _introPanel = cards;
            _modeCards = new UiHoverFx[2];
            _modeStarts = new UiHoverFx[2];
            _modeOutlines = new Image[2];
            var x0 = -(IntroCardWidth + IntroCardGap);
            ModeCard(cards, x0, "Khám phá tự do", $"Đi bộ quanh {_noun}", $"Đi quanh {_noun} như trong xưởng thật. Nhìn vào bộ phận nào, bộ phận đó sáng lên kèm chấm và tên. Bấm E để xem thông tin" + (_hasCabin ? ", F để ngồi vào cabin." : ", R để xem chi tiết."),
                _hasCabin ? new[] { "W", "A", "S", "D", "E", "F" } : new[] { "W", "A", "S", "D", "E", "R" }, ViewMode.Free, "move");
            ModeCard(cards, 0, "Xem 360°", "Xoay mô hình", $"Giữ chuột kéo để xoay mô hình, cuộn để phóng to. Rê chuột lên bộ phận để làm sáng, bấm để mở thông tin" + (_hasCabin ? ". Chuyển sang cabin để xem bảng điều khiển." : "; H hiện tên tất cả bộ phận."),
                _hasCabin ? new[] { "Kéo", "Cuộn", "C", "H" } : new[] { "Kéo", "Cuộn", "H" }, ViewMode.Orbit, "rotate-360");
            ProgressCard(cards, IntroCardWidth + IntroCardGap);
            // màn chọn chế độ chỉ bật khi chạy (controller gọi ShowIntro) — ở Editor để ẩn cho thấy HUD phía sau
            root.gameObject.SetActive(false);
        }

        // "BLISS-FOX F4D" → "BLISS-FOX" trắng + "F4D" xám (phần phụ của tiêu đề in fg-2)
        private static string SplitTitle(string name)
        {
            var i = string.IsNullOrEmpty(name) ? -1 : name.LastIndexOf(' ');
            return i <= 0 ? name : $"{name.Substring(0, i)} <color=#{Hex(UiFactory.TextSecondary)}>{name.Substring(i + 1)}</color>";
        }

        private void ModeCard(RectTransform parent, float x, string title, string subtitle, string body, string[] keys, ViewMode mode, string icon)
        {
            var orbit = mode == ViewMode.Orbit;
            var card = UiFactory.Panel(parent, "Mode_" + mode, UiFactory.PanelRadius, UiFactory.GlassSlate, false);
            card.raycastTarget = true;
            card.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(IntroCardWidth, IntroCardHeight));
            var tile = UiFactory.IconTile(card.transform, "Tile", icon, 46, UiFactory.Fill2);
            tile.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -22), new Vector2(46, 46));
            var t = UiFactory.Label(card.transform, "Title", title, 19, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.LowerLeft, false);
            t.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(84, -22), new Vector2(400, 26));
            var st = UiFactory.Label(card.transform, "Subtitle", subtitle, 13, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.UpperLeft, false);
            st.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(84, -48), new Vector2(400, 20));
            var b = UiFactory.Label(card.transform, "Body", body, 15, UiFactory.TextSecondary);
            b.lineSpacing = 10f;
            b.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -86), new Vector2(IntroCardWidth - 48, 90));
            var row = UiFactory.Row(card.transform, "Keys", 8);
            row.GetComponent<RectTransform>().Place(new Vector2(0, 0), new Vector2(0, 0), new Vector2(24, 26), new Vector2(300, 28));
            foreach (var k in keys) UiFactory.KeyCap(row.transform, k);
            var go = orbit ? UiFactory.PrimaryButton(card.transform, "Start", "Bắt đầu", 15, "play") : UiFactory.DefaultButton(card.transform, "Start", "Bắt đầu", 15, "play");
            go.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(1, 0), new Vector2(-24, 22), new Vector2(150, 46));
            var fx = card.gameObject.AddComponent<UiHoverFx>();
            fx.Setup(card, UiFactory.GlassSlate, new Color(0.17f, 0.24f, 0.31f, 0.72f), new Color(0.17f, 0.24f, 0.31f, 0.72f), 1.015f);
            var i = orbit ? 1 : 0;
            _modeCards[i] = fx;
            _modeStarts[i] = go;
            var outline = card.transform.Find("Outline");
            _modeOutlines[i] = outline != null ? outline.GetComponent<Image>() : null;
            // thẻ chế độ chính (Xem 360°) viền accent sẵn như mockup
            if (orbit && _modeOutlines[i] != null) _modeOutlines[i].color = UiFactory.AccentLine;
        }

        private void ProgressCard(RectTransform parent, float x)
        {
            var card = UiFactory.Panel(parent, "Progress", UiFactory.PanelRadius, UiFactory.GlassSlate, false);
            card.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(IntroCardWidth, IntroCardHeight));
            var ringBg = UiFactory.Image(card.transform, "RingBg", UiSprites.Ring(6f), UiFactory.Track);
            ringBg.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(30, 0), new Vector2(110, 110));
            _introRing = UiFactory.Image(ringBg.transform, "Ring", UiSprites.Ring(6f), UiFactory.Accent, false);
            _introRing.rectTransform.Stretch();
            _introRing.type = UnityEngine.UI.Image.Type.Filled;
            _introRing.fillMethod = UnityEngine.UI.Image.FillMethod.Radial360;
            _introRing.fillOrigin = (int)UnityEngine.UI.Image.Origin360.Top;
            _introRing.fillAmount = 0f;
            _introRingText = UiFactory.Label(ringBg.transform, "Count", "0/0", 26, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.MiddleCenter, false);
            _introRingText.rectTransform.Stretch();
            _introRemaining = UiFactory.Label(card.transform, "Remaining", "", 44, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.LowerLeft, false);
            _introRemaining.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0), new Vector2(170, 6), new Vector2(330, 56));
            _introRemainingCaption = UiFactory.Label(card.transform, "Caption", "chưa khám phá", 15, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.UpperLeft, false);
            _introRemainingCaption.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 1), new Vector2(170, 2), new Vector2(330, 22));
            var chips = UiFactory.Row(card.transform, "Chips", 8);
            chips.GetComponent<RectTransform>().Place(new Vector2(0, 0.5f), new Vector2(0, 1), new Vector2(170, -32), new Vector2(330, 26));
            _introChipExt = UiFactory.Chip(chips.transform, "Exterior", "", UiFactory.Fill2, UiFactory.TextSecondary, out _, 13);
            _introChipCab = UiFactory.Chip(chips.transform, "Cabin", "", UiFactory.Fill2, UiFactory.TextSecondary, out var cabBg, 13);
            cabBg.gameObject.SetActive(_hasCabin);
        }

        private void SetIntroProgress(ExploreProgress progress)
        {
            if (_introRing == null) return;
            _introRing.fillAmount = progress.Fraction;
            _introRingText.text = $"{progress.DiscoveredCount}/{progress.Total}";
            var left = progress.Total - progress.DiscoveredCount;
            _introRemaining.text = progress.IsComplete
                ? $"{progress.Total}<size=21><color=#{Hex(UiFactory.TextSecondary)}> bộ phận</color></size>"
                : $"{left}<size=21><color=#{Hex(UiFactory.TextSecondary)}> bộ phận</color></size>";
            _introRemainingCaption.text = progress.IsComplete ? "đã khám phá toàn bộ" : "chưa khám phá";
            _introChipExt.text = (_hasCabin ? "Ngoại thất " : "Bộ phận ") + $"{progress.DiscoveredIn(PartZone.Exterior)}/{progress.TotalIn(PartZone.Exterior)}";
            _introChipCab.text = $"Cabin {progress.DiscoveredIn(PartZone.Cabin)}/{progress.TotalIn(PartZone.Cabin)}";
        }

        public void ShowIntro()
        {
            if (!_intro.gameObject.activeSelf) { _intro.gameObject.SetActive(true); _intro.alpha = 0f; }
            _intro.blocksRaycasts = true;
            UiTween.Fade(_intro, 1f, 0.4f);
            _introPanel.anchoredPosition = new Vector2(0, 24);
            UiTween.Move(_introPanel, new Vector2(0, 54), 0.6f, UiTween.Ease.OutQuint);
            UiTween.Fade(_hud, 0f, 0.3f);
        }

        public void HideIntro()
        {
            _intro.blocksRaycasts = false;
            UiTween.Fade(_intro, 0f, 0.35f, UiTween.Ease.InOutCubic, () => _intro.gameObject.SetActive(false));
            UiTween.Move(_introPanel, new Vector2(0, 84), 0.35f, UiTween.Ease.InOutCubic);
            UiTween.Fade(_hud, 1f, 0.5f);
        }

        // ================================================================== CHUYỂN CẢNH MỜ
        [SerializeField, HideInInspector] private CanvasGroup _fade;

        private void BuildFade()
        {
            var img = UiFactory.Image(_root, "Fade", null, new Color(0.01f, 0.012f, 0.016f, 1f));
            img.rectTransform.Stretch();
            _fade = UiFactory.Group(img);
            _fade.blocksRaycasts = false;
            _fade.alpha = 0f; // Awake đặt 1 rồi mờ dần ra khi vào cảnh
        }

        /// <summary>Mờ tối → làm việc ở giữa (đổi camera, vào cabin...) → sáng lại.</summary>
        public void FadeThrough(Action middle, float duration = 0.5f)
        {
            UiAudio.Play(UiSound.Transition);
            UiTween.Fade(_fade, 1f, duration * 0.45f, UiTween.Ease.InOutCubic, () =>
            {
                middle?.Invoke();
                UiTween.Fade(_fade, 0f, duration * 0.55f, UiTween.Ease.InOutCubic);
            });
        }

        // ================================================================== CHẤM + TÊN BỘ PHẬN
        private sealed class Marker
        {
            public RectTransform Root;
            public CanvasGroup Group;
            public Image Glow, Ring, Dot, Line;
            public RectTransform Label;
            public CanvasGroup LabelGroup;
            public TMP_Text Name, Hint;
            public Image LabelBg, LabelAccent;
            public float Alpha, LabelAlpha, Hover;
            public float TargetAlpha, TargetLabel, TargetHover;
            public bool Discovered, Pushed;
            public Vector2 Position;
        }

        private readonly Dictionary<VehiclePart, Marker> _markers = new();
        private readonly Stack<Marker> _markerPool = new();
        private string _markerHint = "";

        /// <summary>Gợi ý phím in dưới tên bộ phận đang nhắm (vd. "E  Xem thông tin").</summary>
        public void SetMarkerHint(string hint) => _markerHint = hint;

        public void BeginMarkers()
        {
            foreach (var m in _markers.Values) m.Pushed = false;
        }

        public void PushMarker(in MarkerState s)
        {
            if (!_markers.TryGetValue(s.Part, out var m))
            {
                m = _markerPool.Count > 0 ? _markerPool.Pop() : CreateMarker();
                m.Root.gameObject.SetActive(true);
                m.Alpha = m.LabelAlpha = m.Hover = 0f;
                m.Name.text = s.Part.DisplayName;
                _markers[s.Part] = m;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(_markerLayer, s.ScreenPosition, null, out m.Position);
            }
            m.Pushed = true;
            // gán thẳng vị trí (không nội suy): chấm phải dính chặt vào mô hình, nội suy làm chấm "đuổi theo" và lắc khi
            // camera quay; ExploreController gọi trong LateUpdate, sau khi camera đã di chuyển ở khung hình này
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_markerLayer, s.ScreenPosition, null, out m.Position);
            m.Root.anchoredPosition = m.Position;
            m.TargetAlpha = Mathf.Clamp01(s.Visibility) * (s.Hovered || s.Selected ? 1f : 0.85f);
            m.TargetLabel = s.ShowLabel || s.Hovered || s.Selected ? 1f : 0f;
            m.TargetHover = s.Hovered || s.Selected ? 1f : 0f;
            m.Discovered = s.Discovered;
            var hint = s.Hovered ? _markerHint : string.Empty;
            if (m.Hint.text != hint)
            {
                m.Hint.text = hint;
                m.Hint.gameObject.SetActive(hint.Length > 0);
            }
        }

        public void EndMarkers()
        {
            foreach (var m in _markers.Values)
                if (!m.Pushed) { m.TargetAlpha = 0f; m.TargetLabel = 0f; m.TargetHover = 0f; }
        }

        private Marker CreateMarker()
        {
            var root = UiFactory.Rect(_markerLayer, "Marker").Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10, 10));
            var m = new Marker { Root = root, Group = UiFactory.Group(root) };
            m.Group.blocksRaycasts = false;
            m.Glow = UiFactory.Image(root, "Glow", UiSprites.Glow(), new Color(1, 1, 1, 0.25f));
            m.Glow.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46, 46));
            m.Ring = UiFactory.Image(root, "Ring", UiSprites.Ring(12f), Color.white);
            m.Ring.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(22, 22));
            m.Dot = UiFactory.Image(root, "Dot", UiSprites.Circle(), Color.white);
            m.Dot.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(9, 9));
            m.Line = UiFactory.Image(root, "Line", null, new Color(1, 1, 1, 0.7f));
            m.Line.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(10, 1.5f));

            var label = UiFactory.Image(root, "Label", UiSprites.Rounded(UiFactory.ControlRadius), new Color(0.04f, 0.05f, 0.065f, 0.95f));
            m.LabelBg = label;
            m.Label = label.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, 0.5f), new Vector2(40, 34), new Vector2(10, 32));
            m.LabelGroup = UiFactory.Group(label);
            var lrow = label.gameObject.AddComponent<VerticalLayoutGroup>();
            lrow.padding = new RectOffset(14, 14, 6, 7);
            lrow.spacing = 0;
            lrow.childControlWidth = lrow.childControlHeight = true;
            lrow.childForceExpandWidth = lrow.childForceExpandHeight = false;
            var fit = label.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            m.LabelAccent = UiFactory.Image(label.transform, "Accent", UiSprites.Rounded(2), UiFactory.Accent);
            m.LabelAccent.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            m.LabelAccent.rectTransform.anchorMin = new Vector2(0, 0.2f);
            m.LabelAccent.rectTransform.anchorMax = new Vector2(0, 0.8f);
            m.LabelAccent.rectTransform.pivot = new Vector2(0, 0.5f);
            m.LabelAccent.rectTransform.sizeDelta = new Vector2(3, 0);
            m.LabelAccent.rectTransform.anchoredPosition = new Vector2(5, 0);
            m.Name = UiFactory.Label(label.transform, "Name", "", 17, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
            m.Hint = UiFactory.Label(label.transform, "Hint", "", 13, UiFactory.Accent, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
            m.Hint.gameObject.SetActive(false);
            var ol = UiFactory.Image(label.transform, "Outline", UiSprites.RoundedOutline(UiFactory.ControlRadius, 1.2f), new Color(1, 1, 1, 0.14f));
            ol.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            ol.rectTransform.Stretch();
            return m;
        }

        private readonly List<VehiclePart> _deadMarkers = new();

        private void AnimateMarkers()
        {
            var dt = Time.unscaledDeltaTime;
            var k = 1f - Mathf.Exp(-12f * dt);
            var pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3.5f);
            var screen = _markerLayer.rect;
            _deadMarkers.Clear();
            foreach (var pair in _markers)
            {
                var m = pair.Value;
                m.Alpha = Mathf.Lerp(m.Alpha, m.TargetAlpha, k);
                m.LabelAlpha = Mathf.Lerp(m.LabelAlpha, m.TargetLabel, k);
                m.Hover = Mathf.Lerp(m.Hover, m.TargetHover, k);
                if (!m.Pushed && m.Alpha < 0.01f)
                {
                    _deadMarkers.Add(pair.Key);
                    continue;
                }
                m.Root.anchoredPosition = m.Position;
                m.Group.alpha = m.Alpha;

                // chấm: chưa khám phá = trắng có vòng nhấp nháy; đã khám phá = xanh; đang nhắm = cam phồng to
                var baseColor = m.Discovered ? UiFactory.Ok : Color.white;
                var color = Color.Lerp(baseColor, UiFactory.Accent, m.Hover);
                m.Dot.color = color;
                var dotSize = Mathf.Lerp(8f, 12f, m.Hover);
                m.Dot.rectTransform.sizeDelta = new Vector2(dotSize, dotSize);
                var ringSize = Mathf.Lerp(m.Discovered ? 16f : 18f + pulse * 6f, 30f, m.Hover);
                m.Ring.rectTransform.sizeDelta = new Vector2(ringSize, ringSize);
                m.Ring.color = new Color(color.r, color.g, color.b, Mathf.Lerp(m.Discovered ? 0.45f : 0.75f - pulse * 0.4f, 0.95f, m.Hover));
                m.Glow.color = new Color(color.r, color.g, color.b, Mathf.Lerp(0.12f, 0.45f, m.Hover));
                var glow = Mathf.Lerp(34f, 70f, m.Hover);
                m.Glow.rectTransform.sizeDelta = new Vector2(glow, glow);

                // nhãn: lệch lên phải; sát mép phải thì lật sang trái
                var flip = m.Position.x > screen.xMax - 320f;
                var offset = new Vector2(flip ? -46f : 46f, 38f) * Mathf.Lerp(0.85f, 1f, m.LabelAlpha);
                m.Label.pivot = new Vector2(flip ? 1f : 0f, 0.5f);
                m.Label.anchoredPosition = offset;
                m.LabelGroup.alpha = m.LabelAlpha;
                m.Label.localScale = Vector3.one * Mathf.Lerp(0.92f, 1f, m.LabelAlpha);
                m.LabelAccent.color = Color.Lerp(m.Discovered ? UiFactory.Ok : new Color(1, 1, 1, 0.5f), UiFactory.Accent, m.Hover);
                // đường dẫn từ chấm tới nhãn
                var start = offset.normalized * (ringSize * 0.5f + 2f);
                var len = Mathf.Max(0f, offset.magnitude - start.magnitude - 2f) * m.LabelAlpha;
                m.Line.rectTransform.anchoredPosition = start;
                m.Line.rectTransform.sizeDelta = new Vector2(len, 1.5f);
                m.Line.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg);
                m.Line.color = new Color(1, 1, 1, 0.75f * m.LabelAlpha);
            }
            foreach (var part in _deadMarkers)
            {
                var m = _markers[part];
                m.Root.gameObject.SetActive(false);
                _markers.Remove(part);
                _markerPool.Push(m);
            }
        }

        // ------------------------------------------------------------------ tiện ích
        private static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);

        /// <summary>Lấy các câu đầu tới khi đủ ~maxChars (thẻ chỉ tóm tắt; đầy đủ trong bảng chi tiết).</summary>
        private static string FirstSentences(string text, int maxChars)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            text = text.Trim();
            if (text.Length <= maxChars) return text;
            var cut = text.LastIndexOfAny(new[] { '.', ';' }, maxChars);
            return cut > 40 ? text.Substring(0, cut + 1) : text.Substring(0, maxChars).TrimEnd() + "…";
        }
    }
}
