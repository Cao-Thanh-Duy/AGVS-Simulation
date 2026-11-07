using System;
using System.Collections.Generic;
using System.Text;
using AGVS.Scenarios;
using AGVS.UI;
using AGVS.Vehicles;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>
    /// Giao diện Main Menu (S-01), Chọn phương tiện (S-02), Học quy trình tạm (S-09), Tham gia lớp (P-15), Cài đặt (S-08) và Xác nhận thoát.
    /// <see cref="Build"/> dựng sẵn toàn bộ cây uGUI vào cảnh trong Editor (01 §4); <see cref="Wire"/> nối sự kiện lúc chạy.
    /// </summary>
    public sealed class MainMenuUI : MonoBehaviour
    {
        [Header("Tài nguyên (builder gán)")]
        [SerializeField] private TMP_FontAsset _fontRegular;
        [SerializeField] private TMP_FontAsset _fontSemibold;
        [SerializeField] private TMP_FontAsset _fontBold;
        [SerializeField] private TMP_SpriteAsset _icons;
        [SerializeField] private Sprite _logo;
        [SerializeField] private PartInfo _f4dOverview;
        [SerializeField] private PartInfo _f16dOverview;
        [Tooltip("Bộ icon Design System (Art/Textures/UI/Icons/UiIcons.asset)")]
        [SerializeField] private UiIconSet _iconSet;

        public void SetIconSet(UiIconSet icons) => _iconSet = icons;

        // S-01 cột trái
        [SerializeField, HideInInspector] private CanvasGroup _s01Group;
        [SerializeField, HideInInspector] private RectTransform _leftPanel;
        [SerializeField, HideInInspector] private RectTransform _menuListRoot;
        [SerializeField, HideInInspector] private RectTransform _quitEntryRoot;

        // S-01 góc phải trên: chip tài khoản
        [SerializeField, HideInInspector] private TextMeshProUGUI _userInitials;
        [SerializeField, HideInInspector] private TextMeshProUGUI _userFullName;
        [SerializeField, HideInInspector] private TextMeshProUGUI _userRoleText;
        [SerializeField, HideInInspector] private TextMeshProUGUI _userClassText;

        // S-01 góc phải dưới: thẻ Tiếp tục
        [SerializeField, HideInInspector] private RectTransform _continueCard;
        [SerializeField, HideInInspector] private TextMeshProUGUI _continueCaption;
        [SerializeField, HideInInspector] private TextMeshProUGUI _continueTitle;
        [SerializeField, HideInInspector] private TextMeshProUGUI _continueMeta;
        [SerializeField, HideInInspector] private UiHoverFx _continueButton;
        [SerializeField, HideInInspector] private TextMeshProUGUI _continueButtonLabel;

        // Thanh trạng thái dưới cùng
        [SerializeField, HideInInspector] private Image _statusDot;
        [SerializeField, HideInInspector] private TextMeshProUGUI _statusConnection;
        [SerializeField, HideInInspector] private TextMeshProUGUI _statusVersion;
        [SerializeField, HideInInspector] private TextMeshProUGUI _statusHints;

        // S-02 Chọn phương tiện
        [SerializeField, HideInInspector] private CanvasGroup _s02Group;
        [SerializeField, HideInInspector] private Image _vehicleCardF4D;
        [SerializeField, HideInInspector] private Image _vehicleCardF16D;
        [SerializeField, HideInInspector] private Image _vehicleBorderF4D;
        [SerializeField, HideInInspector] private Image _vehicleBorderF16D;
        [SerializeField, HideInInspector] private TextMeshProUGUI _vehicleSpecsF4D;
        [SerializeField, HideInInspector] private TextMeshProUGUI _vehicleSpecsF16D;
        [SerializeField, HideInInspector] private UiHoverFx _vehicleSelectF4DFx;
        [SerializeField, HideInInspector] private UiHoverFx _vehicleSelectF16DFx;
        [SerializeField, HideInInspector] private UiHoverFx _vehicleExploreF4DBtn;
        [SerializeField, HideInInspector] private UiHoverFx _vehicleExploreF16DBtn;
        [SerializeField, HideInInspector] private UiHoverFx _s02BackBtn;

        // S-09 Học quy trình (thư viện 19 kịch bản)
        [SerializeField, HideInInspector] private CanvasGroup _s09Group;
        [SerializeField, HideInInspector] private RectTransform _s09ListContent;
        [SerializeField, HideInInspector] private ScrollRect _s09Scroll;
        [SerializeField, HideInInspector] private UiHoverFx _s09BackBtn;

        // P-15 Tham gia lớp
        [SerializeField, HideInInspector] private CanvasGroup _joinClassModal;
        [SerializeField, HideInInspector] private TMP_InputField _classCodeInput;
        [SerializeField, HideInInspector] private TextMeshProUGUI _joinClassFeedback;
        [SerializeField, HideInInspector] private UiHoverFx _joinClassSubmitBtn;
        [SerializeField, HideInInspector] private UiHoverFx _joinClassCloseBtn;

        // S-08 Cài đặt
        [SerializeField, HideInInspector] private CanvasGroup _settingsModal;
        [SerializeField, HideInInspector] private TextMeshProUGUI _volValueText;
        [SerializeField, HideInInspector] private TextMeshProUGUI _qualValueText;
        [SerializeField, HideInInspector] private TextMeshProUGUI _sensValueText;
        [SerializeField, HideInInspector] private UiHoverFx _volMinusBtn, _volPlusBtn;
        [SerializeField, HideInInspector] private UiHoverFx _qualMinusBtn, _qualPlusBtn;
        [SerializeField, HideInInspector] private UiHoverFx _sensMinusBtn, _sensPlusBtn;
        [SerializeField, HideInInspector] private UiHoverFx _settingsCloseBtn;

        // Hộp xác nhận thoát
        [SerializeField, HideInInspector] private CanvasGroup _quitModal;
        [SerializeField, HideInInspector] private UiHoverFx _quitConfirmBtn;
        [SerializeField, HideInInspector] private UiHoverFx _quitCancelBtn;

        // Toast + màn đen chuyển cảnh
        [SerializeField, HideInInspector] private CanvasGroup _toastGroup;
        [SerializeField, HideInInspector] private TextMeshProUGUI _toastText;
        [SerializeField, HideInInspector] private CanvasGroup _screenFade;

        /// <summary>Nền panel đậm thêm ~10 %: pha 10 % đen, tăng 10 % độ đặc (không vượt 1).</summary>
        private static Color Darker(Color c) => new Color(c.r * 0.9f, c.g * 0.9f, c.b * 0.9f, Mathf.Min(1f, c.a * 1.1f));

        private sealed class EntryRowView
        {
            public MenuEntry Entry;
            public RectTransform Root;
            public RectTransform Content;
            public CanvasGroup Group;
            public Image Background;
            public RectTransform AccentBar;
            public UiHoverFx Fx;
        }

        private readonly List<EntryRowView> _entryRows = new();
        private readonly List<(LearnScenarioItem item, Image bg, Image bar, UiHoverFx fx)> _scenarioRows = new();
        private float _toastUntil;
        private int _focusedEntryIndex;
        private VehicleKind _focusedVehicle = VehicleKind.BaggageTractor;
        private int _focusedScenarioIndex = 1; // mặc định trỏ vào T-02

        public event Action<MenuEntry> EntrySubmitted;
        public event Action<int> EntryFocused;
        public event Action ContinueRequested;
        public event Action<VehicleKind> VehicleCardFocused;
        public event Action<VehicleKind> VehicleExploreRequested;
        public event Action S02BackRequested;
        public event Action<LearnScenarioItem> ScenarioSubmitted;
        public event Action S09BackRequested;
        public event Action<string> JoinClassSubmitted;
        public event Action JoinClassClosed;
        public event Action<int> VolumeStepped;
        public event Action<int> QualityStepped;
        public event Action<int> SensitivityStepped;
        public event Action SettingsClosed;
        public event Action QuitConfirmed;
        public event Action QuitCancelled;

        public int FocusedEntryIndex => _focusedEntryIndex;
        public int EntryCount => _entryRows.Count;
        public VehicleKind FocusedVehicle => _focusedVehicle;
        public int FocusedScenarioIndex => _focusedScenarioIndex;
        public bool IsS02Open => _s02Group != null && _s02Group.gameObject.activeSelf;
        public bool IsS09Open => _s09Group != null && _s09Group.gameObject.activeSelf;
        public bool IsJoinClassOpen => _joinClassModal != null && _joinClassModal.gameObject.activeSelf;
        public bool IsSettingsOpen => _settingsModal != null && _settingsModal.gameObject.activeSelf;
        public bool IsQuitOpen => _quitModal != null && _quitModal.gameObject.activeSelf;
        public bool IsAnyModalOpen => IsJoinClassOpen || IsSettingsOpen || IsQuitOpen;

        public void SetAssets(TMP_FontAsset regular, TMP_FontAsset semibold, TMP_FontAsset bold, TMP_SpriteAsset icons, Sprite logo,
            PartInfo f4dOverview, PartInfo f16dOverview)
        {
            _fontRegular = regular;
            _fontSemibold = semibold;
            _fontBold = bold;
            _icons = icons;
            _logo = logo;
            _f4dOverview = f4dOverview;
            _f16dOverview = f16dOverview;
        }

        // ================================================================== DỰNG SẴN (EDITOR)
        public void Build()
        {
            for (var i = transform.childCount - 1; i >= 0; i--) DestroyImmediate(transform.GetChild(i).gameObject);
            UiFactory.UseFonts(_fontRegular, _fontSemibold, _fontBold);
            UiFactory.UseIcons(_icons);
            UiIcons.Use(_iconSet);

            var canvas = GetComponent<Canvas>();
            if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = GetComponent<CanvasScaler>();
            if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            if (GetComponent<GraphicRaycaster>() == null) gameObject.AddComponent<GraphicRaycaster>();

            BuildLeftVignette();
            BuildS01();
            BuildS02();
            BuildS09();
            BuildBottomStatusBar();
            BuildModals();
            BuildToast();
            BuildScreenFade();

            // Dựng sẵn danh sách mặc định (Trainee) để thấy ngay trong Scene/Game view khi chưa Play
            PopulateEntries(MainMenuCatalog.GetEntriesForRole(MenuUserRole.Trainee), false);
            RefreshVehicleSpecs();
        }

        /// <summary>Phủ tối nhẹ hai mép trên / dưới để chữ nổi trên nền nhà xưởng 3D (mockup mm1: kính trung tính, không ngả xanh).</summary>
        private void BuildLeftVignette()
        {
            var bg = UiFactory.Rect(transform, "BackdropShade").Stretch();
            var top = UiFactory.Image(bg, "TopShade", UiSprites.TopFade(), new Color(0, 0, 0, 0.45f), false);
            top.rectTransform.anchorMin = new Vector2(0, 1);
            top.rectTransform.anchorMax = new Vector2(1, 1);
            top.rectTransform.pivot = new Vector2(0.5f, 1);
            top.rectTransform.sizeDelta = new Vector2(0, 240);
            var bottomShade = UiFactory.Image(bg, "BottomShade", UiSprites.VerticalFade(), new Color(0, 0, 0, 0.6f), false);
            bottomShade.rectTransform.anchorMin = new Vector2(0, 0);
            bottomShade.rectTransform.anchorMax = new Vector2(1, 0);
            bottomShade.rectTransform.pivot = new Vector2(0.5f, 0);
            bottomShade.rectTransform.sizeDelta = new Vector2(0, 220);
        }

        private void BuildS01()
        {
            var root = UiFactory.Rect(transform, "S01_MainMenu").Stretch();
            _s01Group = UiFactory.Group(root);

            // Cột trái: panel kính đen (glass-deep) cách mép 36 px, chừa thanh trạng thái dưới
            var left = UiFactory.Panel(root, "LeftColumn", UiFactory.PanelRadius, UiFactory.GlassDeep, false);
            left.color = Darker(left.color);
            _leftPanel = left.rectTransform;
            _leftPanel.anchorMin = new Vector2(0, 0);
            _leftPanel.anchorMax = new Vector2(0, 1);
            _leftPanel.pivot = new Vector2(0, 0.5f);
            _leftPanel.offsetMin = new Vector2(36, 80);
            _leftPanel.offsetMax = new Vector2(36 + 470, -36);

            // Header: Logo AGVS + dòng phụ
            var header = UiFactory.Rect(left.transform, "Header").Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(28, -26), new Vector2(414, 80));
            if (_logo != null)
            {
                var logoImg = UiFactory.Image(header, "Logo", _logo, Color.white, false);
                logoImg.preserveAspect = true;
                logoImg.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(-6, 6), new Vector2(150, 50));
            }
            else
            {
                var logoTxt = UiFactory.Label(header, "LogoText", "AGVS", 30, UiFactory.TextPrimary, UiFactory.Bold, TextAnchor.MiddleLeft, false);
                logoTxt.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, new Vector2(200, 44));
            }
            var sub = UiFactory.Label(header, "Tagline", "Mô phỏng phương tiện mặt đất sân bay", 14, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.UpperLeft, false);
            sub.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -50), new Vector2(414, 22));

            var divTop = UiFactory.Image(left.transform, "HeaderDivider", null, new Color(1, 1, 1, 0.08f));
            divTop.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -108), new Vector2(426, 1));

            // Danh sách mục chính
            var listCol = UiFactory.Column(left.transform, "MenuList", 8);
            _menuListRoot = (RectTransform)listCol.transform;
            _menuListRoot.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -124), new Vector2(426, 640));

            // Mục Thoát luôn ở đáy cột
            var quitCol = UiFactory.Column(left.transform, "QuitSlot", 0);
            _quitEntryRoot = (RectTransform)quitCol.transform;
            _quitEntryRoot.Place(new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 22), new Vector2(426, 70));

            // Góc phải trên: thẻ tài khoản
            var accountCard = UiFactory.Panel(transform, "AccountChip", UiFactory.PanelRadius, UiFactory.Glass, false);
            accountCard.color = Darker(accountCard.color);
            accountCard.rectTransform.Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-36, -36), new Vector2(270, 72));
            var avatar = UiFactory.Image(accountCard.transform, "Avatar", UiSprites.Circle(), UiFactory.Accent, false);
            avatar.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(46, 46));
            _userInitials = UiFactory.Label(avatar.transform, "Initials", "HV", 16, UiFactory.OnAccent, UiFactory.Bold, TextAnchor.MiddleCenter, false);
            _userInitials.rectTransform.Stretch();

            _userFullName = UiFactory.Label(accountCard.transform, "FullName", "Nguyễn Văn An", 16, UiFactory.TextPrimary, UiFactory.Bold, TextAnchor.UpperLeft, false);
            _userFullName.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(74, -12), new Vector2(190, 24));

            _userRoleText = UiFactory.Chip(accountCard.transform, "RoleBadge", "Học viên", new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.12f), UiFactory.Accent, out var roleBg, 12);
            roleBg.rectTransform.Place(new Vector2(0, 0), new Vector2(0, 0), new Vector2(74, 12), new Vector2(80, 22));

            _userClassText = UiFactory.Label(accountCard.transform, "ClassInfo", "Lớp GSE-K26A", 13, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            _userClassText.rectTransform.Place(new Vector2(0, 0), new Vector2(0, 0), new Vector2(160, 12), new Vector2(110, 22));

            // Góc phải dưới: thẻ "Tiếp tục"
            var cont = UiFactory.Panel(root, "ContinueCard", UiFactory.PanelRadius, UiFactory.Glass, false);
            cont.color = Darker(cont.color);
            _continueCard = cont.rectTransform.Place(new Vector2(1, 0), new Vector2(1, 0), new Vector2(-36, 80), new Vector2(520, 230));

            _continueCaption = UiFactory.Caption(cont.transform, "TIẾP TỤC HOẠT ĐỘNG", UiFactory.Accent);
            _continueCaption.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -22), new Vector2(470, 18));

            _continueTitle = UiFactory.Label(cont.transform, "Title", "Bắt đầu với Tìm hiểu phương tiện", 24, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.UpperLeft, false);
            _continueTitle.overflowMode = TextOverflowModes.Ellipsis;
            _continueTitle.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -46), new Vector2(472, 34));

            _continueMeta = UiFactory.Label(cont.transform, "Meta", "Khám phá cấu tạo 35 bộ phận xe F4D và F16D trước khi vào bài học quy trình.", 15, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.UpperLeft);
            _continueMeta.lineSpacing = 8f;
            _continueMeta.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -90), new Vector2(472, 60));

            _continueButton = UiFactory.PrimaryButton(cont.transform, "ContinueButton", "Tìm hiểu ngay", 15, "play");
            _continueButton.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(1, 0), new Vector2(-24, 22), new Vector2(170, 46));
            _continueButtonLabel = _continueButton.GetComponentInChildren<TextMeshProUGUI>();
        }

        private void BuildS02()
        {
            var root = UiFactory.Rect(transform, "S02_VehicleSelect").Stretch();
            _s02Group = UiFactory.Group(root);

            // panel kính sau dòng nhãn + tiêu đề: chữ trắng nổi trên tường xưởng sáng
            var head = UiFactory.Panel(root, "HeaderPanel", UiFactory.PanelRadius, UiFactory.GlassStrong, false);
            head.color = Darker(head.color);
            head.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(36, -36), new Vector2(640, 112));
            var cap = UiFactory.Caption(root, "S-02 · Tìm hiểu phương tiện", UiFactory.TextSecondary);
            cap.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(60, -56), new Vector2(600, 20));
            var title = UiFactory.Label(root, "Title", "Chọn phương tiện cần tìm hiểu", 40, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.UpperLeft, false);
            title.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(58, -78), new Vector2(600, 56));

            BuildVehicleCard(root, true, out _vehicleCardF4D, out _vehicleBorderF4D, out _vehicleSpecsF4D, out _vehicleSelectF4DFx, out _vehicleExploreF4DBtn);
            BuildVehicleCard(root, false, out _vehicleCardF16D, out _vehicleBorderF16D, out _vehicleSpecsF16D, out _vehicleSelectF16DFx, out _vehicleExploreF16DBtn);

            _s02BackBtn = BackButton(root);
            root.gameObject.SetActive(false);
        }

        /// <summary>Nút "← Quay lại Menu chính" kèm phím Esc, góc dưới trái.</summary>
        private static UiHoverFx BackButton(Transform parent)
        {
            var back = UiFactory.DefaultButton(parent, "BackButton", "Quay lại Menu chính", 15, "chevron-left");
            back.GetComponent<RectTransform>().Place(new Vector2(0, 0), new Vector2(0, 0), new Vector2(36, 80), new Vector2(270, 46));
            var esc = UiFactory.KeyCap(back.transform, "Esc", 11);
            esc.GetComponent<LayoutElement>().ignoreLayout = true;
            esc.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(38, 22));
            var label = back.GetComponentInChildren<TextMeshProUGUI>();
            label.rectTransform.anchoredPosition += new Vector2(-24, 0);
            var icon = back.transform.Find("Icon_chevron-left");
            if (icon != null) ((RectTransform)icon).anchoredPosition += new Vector2(-24, 0);
            return back;
        }

        private void BuildVehicleCard(Transform parent, bool isF4D, out Image cardBg, out Image border, out TextMeshProUGUI specsText,
            out UiHoverFx selectFx, out UiHoverFx exploreBtn)
        {
            var code = isF4D ? "BLISS-FOX F4D" : "BLISS-FOX F16D";
            var sub = isF4D ? "Xe đầu kéo hành lý (Baggage Tractor)" : "Xe kéo đẩy tàu bay dùng cần kéo (Aircraft Tow Tractor)";
            var manual = isF4D ? "Giáo trình M-095 · 35 bộ phận" : "Giáo trình M-096 · 35 bộ phận";
            var yPos = isF4D ? -170f : -504f;

            cardBg = UiFactory.Panel(parent, isF4D ? "Card_F4D" : "Card_F16D", UiFactory.PanelRadius, UiFactory.Glass, false);
            cardBg.color = Darker(cardBg.color);
            cardBg.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(36, yPos), new Vector2(640, 316));
            cardBg.raycastTarget = true;

            border = UiFactory.Image(cardBg.transform, "SelectedBorder", UiSprites.RoundedOutline(UiFactory.PanelRadius, 1.5f), UiFactory.AccentLine);
            border.rectTransform.Stretch();

            selectFx = cardBg.gameObject.AddComponent<UiHoverFx>();
            selectFx.Setup(cardBg, UiFactory.Glass, UiFactory.GlassDeep, UiFactory.GlassDeep, 1.01f);

            UiFactory.Chip(cardBg.transform, "ManualChip", $"<color=#{ColorUtility.ToHtmlStringRGB(UiFactory.Accent)}>●</color>  {manual}", UiFactory.Fill2, UiFactory.TextSecondary, out var chipBg, 13);
            chipBg.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -22), new Vector2(230, 26));
            BuildProgressChip(cardBg.transform, code, new Vector2(24 + 230 + 8, -22));

            var title = UiFactory.Label(cardBg.transform, "Name", code, 30, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.UpperLeft, false);
            title.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -58), new Vector2(590, 40));

            var subtitle = UiFactory.Label(cardBg.transform, "Subtitle", sub, 14, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.UpperLeft, false);
            subtitle.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -100), new Vector2(590, 22));

            // 4 ô thông số (mockup mm3)
            string[,] specs = isF4D
                ? new[,] { { "Dài × rộng × cao", "3.295 × 1.440 × 1.980" }, { "Trọng lượng", "3.700 kg" }, { "Tốc độ tối đa", "27 km/h" }, { "Giáo trình", "M-095" } }
                : new[,] { { "Dài × rộng × cao", "5.706 × 2.300 × 2.100" }, { "Trọng lượng", "15.000 kg" }, { "Lực kéo", "15 tấn lực" }, { "Giáo trình", "M-096" } };
            const float tileW = 137f, gap = 12f;
            for (var i = 0; i < 4; i++)
            {
                var tile = UiFactory.Block(cardBg.transform, "Spec" + i, UiFactory.Fill1, new Color(1, 1, 1, 0.07f), UiFactory.InputRadius);
                tile.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(24 + i * (tileW + gap), -136), new Vector2(tileW, 84));
                var l = UiFactory.Label(tile.transform, "Label", specs[i, 0], 12, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.UpperLeft);
                l.rectTransform.Stretch(12, 10, 10, 50);
                var v = UiFactory.Label(tile.transform, "Value", specs[i, 1], 16, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.UpperLeft);
                v.rectTransform.Stretch(12, 10, 32, 6);
            }

            // dòng chữ thông số cũ (PartInfo tổng quan) giữ để RefreshVehicleSpecs ghi vào, không hiện
            specsText = UiFactory.Label(cardBg.transform, "Specs", "", 14, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.UpperLeft);
            specsText.gameObject.SetActive(false);

            exploreBtn = UiFactory.PrimaryButton(cardBg.transform, "ExploreBtn", $"Tìm hiểu {code}", 15, "play");
            exploreBtn.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(1, 0), new Vector2(-24, 22), new Vector2(250, 46));
        }

        // S-09: danh sách + bộ lọc theo xe (Tất cả / F4D / F16D)
        private IReadOnlyList<LearnScenarioItem> _allScenarios;
        [SerializeField, HideInInspector] private UiHoverFx[] _s09Tabs;
        [SerializeField, HideInInspector] private Image[] _s09TabLines;
        private int _s09Filter;

        private void BuildS09()
        {
            var root = UiFactory.Rect(transform, "S09_LearnCatalog").Stretch();
            _s09Group = UiFactory.Group(root);

            var dim = UiFactory.Image(root, "Dim", null, new Color(0.02f, 0.02f, 0.025f, 0.7f), false);
            dim.rectTransform.Stretch();
            dim.raycastTarget = true;

            var head = UiFactory.Panel(root, "HeaderPanel", UiFactory.PanelRadius, UiFactory.GlassStrong, false);
            head.color = Darker(head.color);
            head.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -32), new Vector2(760, 106));
            var cap = UiFactory.Caption(root, "S-09 · Thư viện kịch bản học quy trình", UiFactory.TextSecondary);
            cap.alignment = UiFactory.Align(TextAnchor.UpperCenter);
            cap.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -50), new Vector2(1000, 20));
            var title = UiFactory.Label(root, "Title", "Chọn kịch bản học từng bước", 40, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.UpperCenter, false);
            title.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -74), new Vector2(1200, 56));

            var panel = UiFactory.Panel(root, "CatalogPanel", UiFactory.PanelRadius, UiFactory.GlassDeep, false);
            panel.color = Darker(panel.color);
            panel.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(1240, 800));

            // tab lọc
            _s09Tabs = new UiHoverFx[3];
            _s09TabLines = new Image[3];
            string[] tabNames = { "Tất cả · 19", "F4D · 10", "F16D · 9" };
            var x = 24f;
            for (var i = 0; i < 3; i++)
            {
                var w = i == 0 ? 124f : 104f;
                var tab = UiFactory.Button(panel.transform, "Tab" + i, tabNames[i], UiFactory.Fill1, UiFactory.Fill2, UiFactory.TextSecondary, 15);
                tab.Setup(tab.GetComponent<Image>(), UiFactory.Fill1, UiFactory.Fill2, UiFactory.Fill3, 1f);
                tab.GetComponent<RectTransform>().Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(x, -22), new Vector2(w, 40));
                var line = UiFactory.Image(tab.transform, "Underline", UiSprites.Rounded(2), new Color(1, 1, 1, 0));
                line.rectTransform.anchorMin = Vector2.zero;
                line.rectTransform.anchorMax = new Vector2(1, 0);
                line.rectTransform.pivot = new Vector2(0.5f, 0);
                line.rectTransform.offsetMin = new Vector2(10, 0);
                line.rectTransform.offsetMax = new Vector2(-10, 2.5f);
                _s09Tabs[i] = tab;
                _s09TabLines[i] = line;
                x += w + 8;
            }
            var note = UiFactory.Label(panel.transform, "Note", "1 kịch bản đã có cảnh · 18 sắp có", 13, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.MiddleRight, false);
            note.rectTransform.Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-24, -22), new Vector2(400, 40));

            var view = UiFactory.Rect(panel.transform, "Viewport");
            view.Stretch(24, 24, 76, 24);
            view.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 60);
            var viewImg = view.gameObject.AddComponent<Image>();
            viewImg.color = new Color(0, 0, 0, 0);

            var col = UiFactory.Column(view, "Content", 6, new RectOffset(0, 0, 0, 60));
            _s09ListContent = (RectTransform)col.transform;
            _s09ListContent.anchorMin = new Vector2(0, 1);
            _s09ListContent.anchorMax = new Vector2(1, 1);
            _s09ListContent.pivot = new Vector2(0.5f, 1);
            _s09ListContent.sizeDelta = Vector2.zero;
            _s09ListContent.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _s09Scroll = view.gameObject.AddComponent<ScrollRect>();
            _s09Scroll.content = _s09ListContent;
            _s09Scroll.viewport = view;
            _s09Scroll.horizontal = false;
            _s09Scroll.movementType = ScrollRect.MovementType.Clamped;
            _s09Scroll.scrollSensitivity = 32f;

            _s09BackBtn = BackButton(root);
            root.gameObject.SetActive(false);
        }

        private void BuildBottomStatusBar()
        {
            // thanh kính mỏng sát đáy: chấm trạng thái + phiên bản trái, gợi ý phím phải (chữ trắng nổi trên sàn sáng)
            var plate = UiFactory.Panel(transform, "BottomStatusPanel", UiFactory.PanelRadius, UiFactory.GlassStrong, false);
            plate.rectTransform.anchorMin = new Vector2(0, 0);
            plate.rectTransform.anchorMax = new Vector2(1, 0);
            plate.rectTransform.pivot = new Vector2(0.5f, 0);
            plate.rectTransform.offsetMin = new Vector2(20, 16);
            plate.rectTransform.offsetMax = new Vector2(-20, 64);
            var bar = UiFactory.Rect(transform, "BottomStatusBar");
            bar.anchorMin = new Vector2(0, 0);
            bar.anchorMax = new Vector2(1, 0);
            bar.pivot = new Vector2(0.5f, 0);
            bar.offsetMin = new Vector2(40, 22);
            bar.offsetMax = new Vector2(-40, 58);

            _statusDot = UiFactory.Image(bar, "Dot", UiSprites.Circle(), UiTheme.Warn, false);
            _statusDot.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(8, 8));

            _statusConnection = UiFactory.Label(bar, "Connection", "Chế độ ngoại tuyến (Dev)", 13, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            _statusConnection.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(190, 26));
            _statusConnection.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.7f);

            _statusVersion = UiFactory.Label(bar, "Version", "Phiên bản v0.1.0", 13, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            _statusVersion.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(216, 0), new Vector2(240, 26));

            _statusHints = UiFactory.Label(bar, "Hints", "↑ ↓ hoặc Chuột: Chọn mục      Enter  Mở      Esc  Quay lại / Thoát",
                13, UiFactory.TextSecondary, UiFactory.Regular, TextAnchor.MiddleRight, false);
            _statusHints.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), Vector2.zero, new Vector2(720, 26));
        }

        private void BuildModals()
        {
            var modals = UiFactory.Rect(transform, "Modals").Stretch();
            BuildJoinClassModal(modals);
            BuildSettingsModal(modals);
            BuildQuitModal(modals);
        }

        /// <summary>Nền hộp thoại: cảnh làm mờ + scrim + panel kính hộp thoại 680 px, dòng nhãn + tiêu đề 32.</summary>
        private static Image Dialog(Transform parent, string name, string caption, Color captionColor, string title, float height, out CanvasGroup group)
        {
            // scrim nhạt hơn trước (0,72 → 0,55): cảnh phía sau đã được UiBackdropBlur làm mờ
            var dim = UiFactory.Image(parent, name, null, new Color(0.02f, 0.02f, 0.025f, 0.55f), false);
            dim.rectTransform.Stretch();
            dim.raycastTarget = true;
            group = UiFactory.Group(dim);
            dim.gameObject.AddComponent<UiBackdropBlur>();
            var card = UiFactory.Panel(dim.transform, "Card", UiFactory.PanelRadius, UiFactory.GlassDialog);
            card.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680, height));
            var cap = UiFactory.Caption(card.transform, caption, captionColor);
            cap.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(32, -32), new Vector2(616, 18));
            var t = UiFactory.Label(card.transform, "Title", title, 32, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.UpperLeft, false);
            t.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(32, -58), new Vector2(616, 44));
            return card;
        }

        private void BuildJoinClassModal(Transform parent)
        {
            var card = Dialog(parent, "JoinClassModal", "P-15 · Tham gia lớp học", UiFactory.TextSecondary, "Nhập mã lớp đào tạo", 360, out _joinClassModal);

            var desc = UiFactory.Label(card.transform, "Desc", "Nhập mã lớp gồm 6–10 ký tự do giảng viên cung cấp (ví dụ: GSE-K26A).", 15, UiFactory.TextSecondary);
            desc.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(32, -110), new Vector2(616, 26));

            var inputBg = UiFactory.Block(card.transform, "InputBox", new Color(1, 1, 1, 0.05f), UiFactory.StrokeStrong, UiFactory.InputRadius);
            inputBg.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(616, 58));
            inputBg.raycastTarget = true;

            var textArea = UiFactory.Rect(inputBg.transform, "TextArea").Stretch(18, 18, 6, 6);
            var placeholder = UiFactory.Label(textArea, "Placeholder", "Nhập mã lớp (vd: GSE-K26A)...", 20, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            placeholder.rectTransform.Stretch();
            var inputText = UiFactory.Label(textArea, "Text", "", 20, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.MiddleLeft, false);
            inputText.characterSpacing = 8f;
            inputText.rectTransform.Stretch();

            _classCodeInput = inputBg.gameObject.AddComponent<TMP_InputField>();
            _classCodeInput.textViewport = textArea;
            _classCodeInput.textComponent = inputText;
            _classCodeInput.placeholder = placeholder;
            _classCodeInput.characterLimit = 16;
            _classCodeInput.caretColor = UiFactory.Accent;
            _classCodeInput.customCaretColor = true;

            _joinClassFeedback = UiFactory.Label(card.transform, "Feedback", "", 15, UiFactory.WarnText, UiFactory.Regular, TextAnchor.MiddleLeft);
            _joinClassFeedback.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(32, -222), new Vector2(616, 30));

            _joinClassCloseBtn = UiFactory.DefaultButton(card.transform, "CancelBtn", "Đóng", 15, "close");
            _joinClassCloseBtn.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(1, 0), new Vector2(-32 - 220 - 12, 30), new Vector2(130, 46));

            _joinClassSubmitBtn = UiFactory.PrimaryButton(card.transform, "SubmitBtn", "Xác nhận tham gia", 15, "check");
            _joinClassSubmitBtn.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(1, 0), new Vector2(-32, 30), new Vector2(220, 46));

            _joinClassModal.gameObject.SetActive(false);
        }

        private void BuildSettingsModal(Transform parent)
        {
            var card = Dialog(parent, "SettingsModal", "S-08 · Cài đặt mô phỏng", UiFactory.TextSecondary, "Tuỳ chỉnh âm thanh, đồ hoạ & điều khiển", 470, out _settingsModal);
            card.rectTransform.sizeDelta = new Vector2(760, 470);

            BuildStepperRow(card.transform, "VolumeRow", "volume", "Âm lượng tổng", "0–100 %, bước 10 %", -118f, out _volValueText, out _volMinusBtn, out _volPlusBtn);
            BuildStepperRow(card.transform, "QualityRow", "stats-bars", "Chất lượng đồ hoạ", "Thấp · Trung bình · Cao", -206f, out _qualValueText, out _qualMinusBtn, out _qualPlusBtn);
            BuildStepperRow(card.transform, "SensitivityRow", "move", "Độ nhạy chuột", "0,2× – 3,0×, bước 0,2", -294f, out _sensValueText, out _sensMinusBtn, out _sensPlusBtn);

            _settingsCloseBtn = UiFactory.PrimaryButton(card.transform, "CloseBtn", "Lưu & Đóng", 15, "check");
            _settingsCloseBtn.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(1, 0), new Vector2(-32, 30), new Vector2(180, 46));

            _settingsModal.gameObject.SetActive(false);
        }

        private static void BuildStepperRow(Transform parent, string name, string icon, string label, string hint, float yOffset,
            out TextMeshProUGUI valueText, out UiHoverFx minusBtn, out UiHoverFx plusBtn)
        {
            var row = UiFactory.Rect(parent, name);
            row.anchorMin = new Vector2(0, 1);
            row.anchorMax = new Vector2(1, 1);
            row.pivot = new Vector2(0.5f, 1);
            row.offsetMin = new Vector2(32, yOffset - 80);
            row.offsetMax = new Vector2(-32, yOffset);

            var tile = UiFactory.IconTile(row, "Tile", icon, 44, UiFactory.Fill2);
            tile.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(44, 44));
            var lbl = UiFactory.Label(row, "Label", label, 17, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.LowerLeft, false);
            lbl.rectTransform.Stretch(60, 240, 12, 42);
            var sub = UiFactory.Label(row, "Hint", hint, 13, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.UpperLeft, false);
            sub.rectTransform.Stretch(60, 240, 42, 10);

            plusBtn = UiFactory.Button(row, "Plus", UiIcons.Get("plus") != null ? "" : "+", UiFactory.Fill2, UiFactory.Fill3, UiFactory.TextPrimary, 17, UiFactory.LeafRadius, UiFactory.Bold, "plus");
            plusBtn.GetComponent<RectTransform>().Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), Vector2.zero, new Vector2(44, 42));
            valueText = UiFactory.Label(row, "Value", "", 17, UiFactory.Accent, UiFactory.Semibold, TextAnchor.MiddleCenter, false);
            valueText.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-52, 0), new Vector2(110, 42));
            minusBtn = UiFactory.Button(row, "Minus", UiIcons.Get("minus") != null ? "" : "−", UiFactory.Fill2, UiFactory.Fill3, UiFactory.TextPrimary, 17, UiFactory.LeafRadius, UiFactory.Bold, "minus");
            minusBtn.GetComponent<RectTransform>().Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-170, 0), new Vector2(44, 42));

            var line = UiFactory.Image(row, "Divider", null, new Color(1, 1, 1, 0.07f));
            line.rectTransform.anchorMin = Vector2.zero;
            line.rectTransform.anchorMax = new Vector2(1, 0);
            line.rectTransform.pivot = new Vector2(0.5f, 0);
            line.rectTransform.sizeDelta = new Vector2(0, 1);
        }

        private void BuildQuitModal(Transform parent)
        {
            var card = Dialog(parent, "QuitModal", "Xác nhận thoát", UiTheme.Danger, "Đóng bản mô phỏng Unity?", 280, out _quitModal);

            var desc = UiFactory.Label(card.transform, "Desc", "Ứng dụng mô phỏng sẽ đóng lại. Cửa sổ AGVS Launcher trên máy tính vẫn mở (BR-42).", 15, UiFactory.TextSecondary);
            desc.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(32, -110), new Vector2(616, 48));

            _quitCancelBtn = UiFactory.DefaultButton(card.transform, "CancelBtn", "Ở lại", 15, "chevron-left");
            _quitCancelBtn.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(1, 0), new Vector2(-32 - 200 - 12, 30), new Vector2(130, 46));

            _quitConfirmBtn = UiFactory.Button(card.transform, "ConfirmBtn", "Thoát mô phỏng", UiFactory.DangerTint,
                new Color(1f, 0.353f, 0.373f, 0.3f), UiFactory.DangerText, 15, UiFactory.LeafRadius, UiFactory.Semibold, "log-out");
            var ol = _quitConfirmBtn.transform.Find("Outline");
            if (ol != null) ol.GetComponent<Image>().color = UiFactory.DangerLine;
            _quitConfirmBtn.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(1, 0), new Vector2(-32, 30), new Vector2(200, 46));

            _quitModal.gameObject.SetActive(false);
        }

        private void BuildToast()
        {
            var bg = UiFactory.Panel(transform, "Toast", UiFactory.PanelRadius, UiFactory.GlassStrong);
            bg.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -40), new Vector2(560, 48));
            var dot = UiFactory.Image(bg.transform, "Dot", UiSprites.Circle(), UiTheme.Warn);
            dot.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(22, 0), new Vector2(9, 9));
            _toastText = UiFactory.Label(bg.transform, "Text", "", 15, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.MiddleLeft);
            _toastText.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(42, 0), new Vector2(500, 40));
            _toastGroup = UiFactory.Group(bg);
            _toastGroup.alpha = 0f;
            _toastGroup.blocksRaycasts = false;
        }

        private void BuildScreenFade()
        {
            var fade = UiFactory.Image(transform, "ScreenFade", null, Color.black, false);
            fade.rectTransform.Stretch();
            fade.raycastTarget = false;
            _screenFade = UiFactory.Group(fade);
            _screenFade.alpha = 0f;
            _screenFade.blocksRaycasts = false;
        }

        // ================================================================== NỐI SỰ KIỆN LÚC CHẠY (WIRE)
        /// <summary>Nút có cue ở callback nghiệp vụ không phát thêm Click chung; Hover giữ cấu hình hiện có.</summary>
        public void PrepareAudioControls()
        {
            foreach (var button in new[] { _continueButton, _vehicleExploreF4DBtn, _vehicleExploreF16DBtn,
                _s02BackBtn, _s09BackBtn, _joinClassSubmitBtn, _joinClassCloseBtn, _settingsCloseBtn, _quitCancelBtn })
                if (button != null) button.PlayClickSound = false;
        }

        public void Wire()
        {
            PrepareAudioControls();
            UiFactory.UseFonts(_fontRegular, _fontSemibold, _fontBold);
            UiFactory.UseIcons(_icons);
            UiIcons.Use(_iconSet);
            if (_s09Tabs != null)
                for (var i = 0; i < _s09Tabs.Length; i++)
                {
                    var f = i;
                    _s09Tabs[i].Clicked += () => SetS09Filter(f);
                }

            if (_continueButton != null) _continueButton.Clicked += () => ContinueRequested?.Invoke();

            if (_vehicleSelectF4DFx != null)
            {
                _vehicleSelectF4DFx.HoverChanged += on => { if (on) SetFocusedVehicle(VehicleKind.BaggageTractor); };
                _vehicleSelectF4DFx.Clicked += () => SetFocusedVehicle(VehicleKind.BaggageTractor);
            }
            if (_vehicleSelectF16DFx != null)
            {
                _vehicleSelectF16DFx.HoverChanged += on => { if (on) SetFocusedVehicle(VehicleKind.TowbarTug); };
                _vehicleSelectF16DFx.Clicked += () => SetFocusedVehicle(VehicleKind.TowbarTug);
            }
            if (_vehicleExploreF4DBtn != null) _vehicleExploreF4DBtn.Clicked += () => VehicleExploreRequested?.Invoke(VehicleKind.BaggageTractor);
            if (_vehicleExploreF16DBtn != null) _vehicleExploreF16DBtn.Clicked += () => VehicleExploreRequested?.Invoke(VehicleKind.TowbarTug);
            if (_s02BackBtn != null) _s02BackBtn.Clicked += () => S02BackRequested?.Invoke();
            if (_s09BackBtn != null) _s09BackBtn.Clicked += () => S09BackRequested?.Invoke();

            if (_joinClassSubmitBtn != null) _joinClassSubmitBtn.Clicked += () => JoinClassSubmitted?.Invoke(_classCodeInput != null ? _classCodeInput.text : "");
            if (_joinClassCloseBtn != null) _joinClassCloseBtn.Clicked += () => JoinClassClosed?.Invoke();

            if (_volMinusBtn != null) _volMinusBtn.Clicked += () => VolumeStepped?.Invoke(-1);
            if (_volPlusBtn != null) _volPlusBtn.Clicked += () => VolumeStepped?.Invoke(1);
            if (_qualMinusBtn != null) _qualMinusBtn.Clicked += () => QualityStepped?.Invoke(-1);
            if (_qualPlusBtn != null) _qualPlusBtn.Clicked += () => QualityStepped?.Invoke(1);
            if (_sensMinusBtn != null) _sensMinusBtn.Clicked += () => SensitivityStepped?.Invoke(-1);
            if (_sensPlusBtn != null) _sensPlusBtn.Clicked += () => SensitivityStepped?.Invoke(1);
            if (_settingsCloseBtn != null) _settingsCloseBtn.Clicked += () => SettingsClosed?.Invoke();

            if (_quitConfirmBtn != null) _quitConfirmBtn.Clicked += () => QuitConfirmed?.Invoke();
            if (_quitCancelBtn != null) _quitCancelBtn.Clicked += () => QuitCancelled?.Invoke();

            RefreshVehicleSpecs();
        }

        private void Update()
        {
            if (_toastGroup != null && _toastGroup.alpha > 0f && Time.unscaledTime > _toastUntil)
                UiTween.Fade(_toastGroup, 0f, 0.35f);
        }

        // ================================================================== CẬP NHẬT DỮ LIỆU & HIỆU ỨNG
        public void PopulateEntries(IReadOnlyList<MenuEntry> entries, bool animateStagger)
        {
            UiFactory.UseFonts(_fontRegular, _fontSemibold, _fontBold);
            UiIcons.Use(_iconSet);
            ClearChildren(_menuListRoot);
            ClearChildren(_quitEntryRoot);
            _entryRows.Clear();

            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                var parent = entry.IsSeparatedAtBottom ? _quitEntryRoot : _menuListRoot;
                var row = CreateEntryRow(parent, entry, i);
                _entryRows.Add(row);

                if (animateStagger && Application.isPlaying)
                {
                    row.Group.alpha = 0f;
                    row.Content.anchoredPosition = new Vector2(-24f, 0f);
                    var delay = i * 0.04f; // stagger 40 ms
                    var duration = 0.28f;
                    UiTween.Value(row.Root, "stagger", delay + duration, UiTween.Ease.Linear, t =>
                    {
                        var total = delay + duration;
                        var local = Mathf.Clamp01((t * total - delay) / duration);
                        var eased = UiTween.Evaluate(UiTween.Ease.OutCubic, local);
                        row.Group.alpha = eased * (entry.IsComingSoon ? 0.62f : 1f);
                        row.Content.anchoredPosition = new Vector2(Mathf.Lerp(-24f, 0f, eased), 0f);
                    });
                }
            }

            SetFocusedEntry(0, false);
        }

        // icon Design System cho từng mục (MenuItem: icon trong vòng tròn, số thứ tự bên phải)
        private static string EntryIcon(MenuEntry entry) => entry.Id switch
        {
            "learn_vehicle" => "car-front",
            "learn_procedure" => "book",
            "practice" => "map-pin",
            "assigned" => "document",
            "approved_demo" => "eye",
            "history" => "stats-bars",
            "join_class" => "user",
            "settings" => "settings",
            "quit" => "log-out",
            _ => "chevron-right",
        };

        private EntryRowView CreateEntryRow(Transform parent, MenuEntry entry, int index)
        {
            var quit = entry.Action == MenuActionKind.Quit;
            var slot = UiFactory.Rect(parent, "Entry_" + entry.Id);
            slot.sizeDelta = new Vector2(426, 70);
            UiFactory.Fixed(slot, -1, 70);
            var group = UiFactory.Group(slot);
            group.alpha = entry.IsComingSoon ? 0.62f : 1f;

            var content = UiFactory.Rect(slot, "Content").Stretch();
            var bg = UiFactory.Image(content, "Bg", UiSprites.Leaf(UiFactory.LeafRadius, UiFactory.LeafSmallRadius), UiFactory.Fill1);
            bg.rectTransform.Stretch();
            bg.raycastTarget = true;
            var outline = UiFactory.Image(bg.transform, "Outline", UiSprites.LeafOutline(UiFactory.LeafRadius, UiFactory.LeafSmallRadius, 1.2f), new Color(1, 1, 1, 0.07f));
            outline.rectTransform.Stretch();

            // vạch accent 3 px bên trái khi đang chọn
            var bar = UiFactory.Image(content, "AccentBar", UiSprites.Rounded(2), quit ? UiTheme.Danger : UiFactory.Accent);
            bar.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(1, 0), new Vector2(0, 44));

            // Design System v8 (MenuItem): icon trong vòng, rồi tên; không số, không dòng phụ. Thu nhỏ 15 % theo yêu cầu: vòng 60 → 51, icon 45 → 38
            var circle = UiFactory.NumberCircle(content, "IconCircle", "", 51, quit ? UiFactory.DangerLine : new Color(1, 1, 1, 0.3f), UiFactory.TextSecondary);
            circle.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(6, 0), new Vector2(51, 51));
            var icon = UiFactory.Icon(circle.transform, EntryIcon(entry), 38, quit ? UiTheme.Danger : UiFactory.TextPrimary);
            icon.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            icon.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(38, 38));
            if (!icon.enabled) circle.transform.Find("Text").GetComponent<TMP_Text>().text = entry.Icon;

            var title = UiFactory.Label(content, "Title", entry.Title, 17, quit ? UiTheme.Danger : UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
            title.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(73, 0), new Vector2(260, 30));

            // dòng giải thích chức năng → tooltip bên phải mục, hiện khi rê chuột / chọn bằng bàn phím (SetFocusedEntry)
            if (!string.IsNullOrEmpty(entry.Subtitle))
            {
                var tip = UiFactory.Panel(content, "Tip", UiFactory.InputRadius, UiFactory.GlassDialog, false, false);
                tip.color = Darker(tip.color);
                var tipLine = UiFactory.Image(tip.transform, "Outline", UiSprites.RoundedOutline(UiFactory.InputRadius, 1.2f), UiFactory.StrokeStrong);
                tipLine.rectTransform.Stretch();
                var tipText = UiFactory.Label(tip.transform, "Text", entry.Subtitle, 14, UiFactory.TextPrimary, UiFactory.Regular, TextAnchor.MiddleLeft);
                var size = tipText.GetPreferredValues(entry.Subtitle, 252f, 0f);
                var w = Mathf.Min(280f, Mathf.Ceil(Mathf.Min(size.x, 252f)) + 28f);
                var h = Mathf.Ceil(tipText.GetPreferredValues(entry.Subtitle, w - 28f, 0f).y) + 20f;
                tipText.rectTransform.Stretch(14, 14, 10, 10);
                tip.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(0, 0.5f), new Vector2(14 + 20, 0), new Vector2(w, h));
                var tipGroup = UiFactory.Group(tip);
                tipGroup.alpha = 0f;
                tipGroup.blocksRaycasts = tipGroup.interactable = false;
            }

            var rightX = -14f;
            if (entry.IsComingSoon)
            {
                UiFactory.Chip(content, "SoonChip", "Sắp có", UiFactory.Fill2, UiFactory.TextSecondary, out var soonBg, 12);
                soonBg.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(rightX, 0), new Vector2(64, 22));
                rightX -= 74f;
            }
            if (!string.IsNullOrEmpty(entry.Badge))
            {
                var count = UiFactory.Image(content, "Badge", UiSprites.Circle(), UiFactory.Accent);
                count.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(rightX, 0), new Vector2(22, 22));
                var c = UiFactory.Label(count.transform, "Text", entry.Badge, 12, UiFactory.OnAccent, UiFactory.Bold, TextAnchor.MiddleCenter, false);
                c.rectTransform.Stretch();
            }

            var fx = bg.gameObject.AddComponent<UiHoverFx>();
            fx.Setup(bg, UiFactory.Fill1, UiFactory.Fill2, UiFactory.AccentTint, 1f);
            // Mở trang/modal hoặc Toast phát cue tại nơi đổi trạng thái, dùng chung chuột và bàn phím.
            fx.PlayClickSound = false;
            var idx = index;
            fx.HoverChanged += on =>
            {
                if (on) SetFocusedEntry(idx, true);
            };
            fx.Clicked += () =>
            {
                SetFocusedEntry(idx, false);
                EntrySubmitted?.Invoke(entry);
            };

            return new EntryRowView
            {
                Entry = entry,
                Root = slot,
                Content = content,
                Group = group,
                Background = bg,
                AccentBar = bar.rectTransform,
                Fx = fx,
            };
        }

        /// <summary>Mục đang chọn: nền accent-tint, viền accent-line, vạch trái 3 px, vòng + số màu accent.</summary>
        public void SetFocusedEntry(int index, bool notify)
        {
            if (_entryRows.Count == 0) return;
            _focusedEntryIndex = (index % _entryRows.Count + _entryRows.Count) % _entryRows.Count;
            for (var i = 0; i < _entryRows.Count; i++)
            {
                var row = _entryRows[i];
                var active = i == _focusedEntryIndex;
                var quit = row.Entry.Action == MenuActionKind.Quit;
                var accent = quit ? UiTheme.Danger : UiFactory.Accent;
                var barWidth = active ? 3f : 0f;
                var targetBg = active ? (quit ? UiFactory.DangerTint : UiFactory.AccentTint) : UiFactory.Fill1;
                if (Application.isPlaying) row.Fx.SetSelected(active); // ngoài Play: UiTween không chạy được
                var outline = row.Background.transform.Find("Outline");
                if (outline != null) outline.GetComponent<Image>().color = active ? (quit ? UiFactory.DangerLine : UiFactory.AccentLine) : new Color(1, 1, 1, 0.07f);
                // đang chọn: vòng đặc màu nhấn, icon on-accent (Thoát: viền + icon đỏ)
                var circle = row.Content.Find("IconCircle");
                if (circle != null)
                {
                    circle.Find("Ring").GetComponent<Image>().color = active ? (quit ? accent : new Color(0, 0, 0, 0)) : quit ? UiFactory.DangerLine : new Color(1, 1, 1, 0.3f);
                    circle.GetComponent<Image>().color = active && !quit ? accent : new Color(0, 0, 0, 0);
                    var ic = circle.GetComponentsInChildren<Image>(true);
                    foreach (var img in ic)
                        if (img.name.StartsWith("Icon_")) img.color = quit ? UiTheme.Danger : active ? UiFactory.OnAccent : UiFactory.TextPrimary;
                }
                var tip = row.Content.Find("Tip");
                if (tip != null)
                {
                    var g = tip.GetComponent<CanvasGroup>();
                    if (Application.isPlaying) UiTween.Fade(g, active ? 1f : 0f, 0.15f);
                    else g.alpha = 0f;
                }
                if (Application.isPlaying)
                {
                    UiTween.Size(row.AccentBar, new Vector2(barWidth, 44f), 0.18f, UiTween.Ease.OutCubic);
                    UiTween.Color(row.Background, targetBg, 0.15f);
                }
                else
                {
                    row.AccentBar.sizeDelta = new Vector2(barWidth, 44f);
                    row.Background.color = targetBg;
                }
            }
            if (notify) EntryFocused?.Invoke(_focusedEntryIndex);
        }

        public MenuEntry GetFocusedEntry() =>
            _entryRows.Count > 0 && _focusedEntryIndex >= 0 && _focusedEntryIndex < _entryRows.Count
                ? _entryRows[_focusedEntryIndex].Entry
                : null;

        public void SetAccountInfo(string initials, string fullName, string roleLabel, string classLabel)
        {
            if (_userInitials != null) _userInitials.text = initials;
            if (_userFullName != null) _userFullName.text = fullName;
            if (_userRoleText != null) _userRoleText.text = roleLabel;
            if (_userClassText != null) _userClassText.text = classLabel;
        }

        public void SetContinueCard(LearnSessionRecord latest)
        {
            if (_continueTitle == null) return;
            if (latest != null && !string.IsNullOrEmpty(latest.scenarioCode))
            {
                var title = latest.scenarioCode == "T-02" ? "T-02 Khởi động động cơ" : latest.scenarioCode;
                var status = latest.outcome == "COMPLETED" || LearnSessionRecord.IsLearned(latest.scenarioCode) ? "Đã học" : "Đang học dở";
                _continueCaption.text = "TIẾP TỤC HỌC QUY TRÌNH";
                _continueTitle.text = title;
                var dot = $"<color=#{ColorUtility.ToHtmlStringRGB(status == "Đã học" ? UiFactory.Ok : UiFactory.Accent)}>●</color>";
                _continueMeta.text = $"{dot} {status}   <color=#{ColorUtility.ToHtmlStringRGB(UiFactory.Accent)}>●</color> {latest.score} điểm   F4D · M-095 §3.1\nLượt gần nhất hoàn thành {latest.steps?.Count ?? 0} bước. Bấm Học lại để rèn luyện quy trình chuẩn M-095.";
                if (_continueButtonLabel != null) _continueButtonLabel.text = "Học lại";
            }
            else
            {
                _continueCaption.text = "BẮT ĐẦU LÀM QUEN";
                _continueTitle.text = "Bắt đầu với Tìm hiểu phương tiện";
                _continueMeta.text = "Khám phá cấu tạo 35 bộ phận xe F4D và F16D trước khi vào bài học quy trình.";
                if (_continueButtonLabel != null) _continueButtonLabel.text = "Tìm hiểu xe";
            }
        }

        public void SetStatusBar(bool connected, string version)
        {
            if (_statusDot != null) _statusDot.color = connected ? UiFactory.Ok : UiTheme.Warn;
            if (_statusConnection != null)
                _statusConnection.text = connected ? "Đã kết nối máy chủ AGVS" : "Chế độ ngoại tuyến (Dev)";
            if (_statusVersion != null)
                _statusVersion.text = $"Phiên bản v{version}";
        }

        /// <summary>
        /// Chip "Đã khám phá x/35" (Design System v8: icon màu theo tone + nhãn). Tên object = mã xe để
        /// <see cref="RefreshExploreProgress"/> tìm lại; số đọc từ <see cref="ExploreProgressStore"/> mỗi lần mở S-02.
        /// </summary>
        private static void BuildProgressChip(Transform card, string vehicle, Vector2 pos)
        {
            UiFactory.Chip(card, "ProgressChip_" + vehicle, "Đã khám phá 0/35", UiFactory.Fill2, UiFactory.TextSecondary, out var bg, 13);
            var row = bg.GetComponent<HorizontalLayoutGroup>();
            row.spacing = 7;
            row.childAlignment = TextAnchor.MiddleLeft;
            var icon = UiFactory.Icon(bg.transform, "eye", 17, UiFactory.TextSecondary);
            icon.transform.SetAsFirstSibling();
            bg.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), pos, new Vector2(170, 26)); // rộng tự co theo chữ
        }

        /// <summary>Đọc lại tiến độ khám phá F4D / F16D vào chip của 2 thẻ S-02 (tone: chưa xem = trung tính, đang xem = cam, đủ = xanh).</summary>
        public void RefreshExploreProgress()
        {
            foreach (var card in new[] { _vehicleCardF4D, _vehicleCardF16D })
            {
                if (card == null) continue;
                for (var i = 0; i < card.transform.childCount; i++)
                {
                    var chip = card.transform.GetChild(i);
                    if (!chip.name.StartsWith("ProgressChip_")) continue;
                    var (n, total) = ExploreProgressStore.Read(chip.name.Substring("ProgressChip_".Length));
                    var tone = n <= 0 ? UiFactory.TextSecondary : n >= total ? UiFactory.Ok : UiFactory.Accent;
                    chip.GetComponentInChildren<TMP_Text>().text = $"Đã khám phá {n}/{total}";
                    foreach (var img in chip.GetComponentsInChildren<Image>(true))
                        if (img.name.StartsWith("Icon_")) img.color = tone;
                }
            }
        }

        public void RefreshVehicleSpecs()
        {
            if (_vehicleSpecsF4D != null)
                _vehicleSpecsF4D.text = BuildSpecsSummary(_f4dOverview, "M-095 (Xe đầu kéo hành lý)",
                    ("Dài × rộng × cao", "3.295 × 1.440 × 1.980 mm"),
                    ("Động cơ", "Cummins QSF 2.8t3NA60, 43 kW"),
                    ("Tốc độ tối đa", "27 km/h"),
                    ("Lực kéo / Đoàn dolly", "25 kN · tối đa 40 tấn"));

            if (_vehicleSpecsF16D != null)
                _vehicleSpecsF16D.text = BuildSpecsSummary(_f16dOverview, "M-096 (Xe kéo đẩy tàu bay A320)",
                    ("Dài × rộng × cao", "5.706 × 2.300 × 2.100 mm"),
                    ("Động cơ", "DEUTZ TCD2011, 76 kW"),
                    ("Tốc độ tối đa", "30 km/h"),
                    ("Trọng lượng / Lực kéo", "15.000 kg · 15 tấn lực"));
        }

        private static string BuildSpecsSummary(PartInfo overview, string manualText, params (string label, string fallback)[] defaults)
        {
            var sb = new StringBuilder();
            if (overview != null && overview.Specs != null && overview.Specs.Count > 0)
            {
                var count = 0;
                foreach (var s in overview.Specs)
                {
                    if (count >= 3) break;
                    var val = string.IsNullOrWhiteSpace(s.Unit) ? s.Value : $"{s.Value} {s.Unit}";
                    sb.AppendLine($"• <color=#A3ADB8>{s.Label}:</color> <b>{val}</b>");
                    count++;
                }
            }
            else
            {
                for (var i = 0; i < Mathf.Min(3, defaults.Length); i++)
                    sb.AppendLine($"• <color=#A3ADB8>{defaults[i].label}:</color> <b>{defaults[i].fallback}</b>");
            }
            sb.Append($"• <color=#A3ADB8>Giáo trình:</color> <b><color=#CF8047>{manualText}</color></b>");
            return sb.ToString();
        }

        public void ShowS02(bool open)
        {
            if (_s02Group != null && IsS02Open != open) UiAudio.Play(UiSound.Click);
            if (_s01Group != null) _s01Group.gameObject.SetActive(!open);
            if (_s02Group != null)
            {
                _s02Group.gameObject.SetActive(open);
                if (open)
                {
                    RefreshExploreProgress();
                    _s02Group.alpha = 0f;
                    UiTween.Fade(_s02Group, 1f, 0.25f);
                    SetFocusedVehicle(_focusedVehicle);
                }
            }
        }

        public void SetFocusedVehicle(VehicleKind kind)
        {
            _focusedVehicle = kind;
            var f4d = kind == VehicleKind.BaggageTractor;
            if (_vehicleBorderF4D != null) _vehicleBorderF4D.color = f4d ? UiFactory.AccentLine : new Color(1, 1, 1, 0);
            if (_vehicleBorderF16D != null) _vehicleBorderF16D.color = !f4d ? UiFactory.AccentLine : new Color(1, 1, 1, 0);
            // thẻ đang chọn: kính đen; thẻ kia mờ bớt (mockup mm3)
            if (_vehicleSelectF4DFx != null) _vehicleSelectF4DFx.SetSelected(f4d);
            if (_vehicleSelectF16DFx != null) _vehicleSelectF16DFx.SetSelected(!f4d);
            if (_vehicleCardF4D != null) UiFactory.Group(_vehicleCardF4D).alpha = f4d ? 1f : 0.78f;
            if (_vehicleCardF16D != null) UiFactory.Group(_vehicleCardF16D).alpha = !f4d ? 1f : 0.78f;
            SetExploreButtonStyle(_vehicleExploreF4DBtn, f4d);
            SetExploreButtonStyle(_vehicleExploreF16DBtn, !f4d);
            VehicleCardFocused?.Invoke(kind);
        }

        // nút "Tìm hiểu …" của thẻ đang chọn là nút chính (accent), thẻ kia nút mặc định
        private static void SetExploreButtonStyle(UiHoverFx btn, bool primary)
        {
            if (btn == null) return;
            var bg = primary ? UiFactory.Accent : UiFactory.Fill2;
            btn.Setup(btn.GetComponent<Image>(), bg, primary ? Color.Lerp(UiFactory.Accent, Color.white, 0.15f) : UiFactory.Fill3, bg, 1.03f);
            var fg = primary ? UiFactory.OnAccent : UiFactory.TextPrimary;
            foreach (var t in btn.GetComponentsInChildren<TMP_Text>(true)) t.color = fg;
            foreach (var img in btn.GetComponentsInChildren<Image>(true))
                if (img.name.StartsWith("Icon_")) img.color = fg;
        }

        public void ShowS09(bool open, IReadOnlyList<LearnScenarioItem> scenarios)
        {
            if (_s09Group == null) return;
            if (IsS09Open != open) UiAudio.Play(UiSound.Click);
            _s09Group.gameObject.SetActive(open);
            if (_s01Group != null) _s01Group.gameObject.SetActive(!open);
            if (!open) return;
            _allScenarios = scenarios;
            SetS09Filter(0);
            _s09Group.alpha = 0f;
            UiTween.Fade(_s09Group, 1f, 0.22f);
        }

        /// <summary>Lọc danh sách S-09: 0 = tất cả, 1 = F4D, 2 = F16D.</summary>
        private void SetS09Filter(int filter)
        {
            _s09Filter = filter;
            if (_s09Tabs != null)
                for (var i = 0; i < _s09Tabs.Length; i++)
                {
                    var on = i == filter;
                    _s09Tabs[i].SetSelected(on);
                    var t = _s09Tabs[i].GetComponentInChildren<TMP_Text>();
                    t.color = on ? UiFactory.TextPrimary : UiFactory.TextSecondary;
                    t.font = on ? UiFactory.Semibold : UiFactory.Regular;
                    _s09TabLines[i].color = on ? UiFactory.Accent : new Color(1, 1, 1, 0);
                }

            ClearChildren(_s09ListContent);
            _scenarioRows.Clear();
            if (_allScenarios == null) return;
            var focus = 0;
            foreach (var sc in _allScenarios)
            {
                if (filter == 1 && sc.VehicleCode != "F4D") continue;
                if (filter == 2 && sc.VehicleCode != "F16D") continue;
                var i = _scenarioRows.Count;
                if (sc.Available && focus == 0) focus = i;
                var rowBg = i % 2 == 0 ? new Color(1, 1, 1, 0.03f) : new Color(1, 1, 1, 0f);
                var row = UiFactory.Image(_s09ListContent, "Scenario_" + sc.Code, UiSprites.Rounded(UiFactory.ThumbRadius), rowBg);
                row.raycastTarget = true;
                UiFactory.Fixed(row, -1, 62);

                var bar = UiFactory.Image(row.transform, "Outline", UiSprites.RoundedOutline(UiFactory.ThumbRadius, 1.2f), new Color(1, 1, 1, 0));
                bar.rectTransform.Stretch();

                var code = UiFactory.Label(row.transform, "Code", sc.Code, 14, sc.Available ? UiFactory.Accent : UiFactory.TextSecondary, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
                code.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(76, 30));

                var title = UiFactory.Label(row.transform, "Title", sc.Title, 17, sc.Available ? UiFactory.TextPrimary : UiFactory.TextSecondary,
                    sc.Available ? UiFactory.Semibold : UiFactory.Regular, TextAnchor.MiddleLeft, false);
                title.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(106, 0), new Vector2(660, 32));

                var meta = UiFactory.Label(row.transform, "Meta", $"{sc.VehicleCode} · {sc.Manual}", 13, UiFactory.TextMuted, UiFactory.Regular, TextAnchor.MiddleLeft, false);
                meta.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-150, 0), new Vector2(220, 28));

                var learned = LearnSessionRecord.IsLearned(sc.Code);
                var statusText = sc.Available ? (learned ? "Đã học" : "Sẵn sàng") : "Sắp có";
                var dot = sc.Available ? (learned ? UiFactory.Ok : UiFactory.Accent) : UiFactory.TextMuted;
                UiFactory.Chip(row.transform, "Status", $"<color=#{ColorUtility.ToHtmlStringRGB(dot)}>●</color>  {statusText}", UiFactory.Fill2, UiFactory.TextSecondary, out var chipBg, 13);
                chipBg.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-16, 0), new Vector2(110, 28));

                var fx = row.gameObject.AddComponent<UiHoverFx>();
                fx.Setup(row, rowBg, UiFactory.Fill2, UiFactory.Fill2, 1f);
                fx.PlayClickSound = false; // chọn bài phát Transition hoặc Toast tại callback
                var idx = i;
                var item = sc;
                fx.HoverChanged += on => { if (on) SetFocusedScenario(idx, false); };
                fx.Clicked += () =>
                {
                    SetFocusedScenario(idx, false);
                    ScenarioSubmitted?.Invoke(item);
                };
                _scenarioRows.Add((sc, row, bar, fx));
            }

            if (_s09ListContent != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(_s09ListContent);
                _s09ListContent.anchoredPosition = Vector2.zero;
            }
            if (_s09Scroll != null)
            {
                _s09Scroll.StopMovement();
                _s09Scroll.verticalNormalizedPosition = 1f;
            }
            SetFocusedScenario(focus, false); // mặc định chọn kịch bản đã có cảnh (T-02), giữ nguyên đỉnh cuộn
        }

        /// <summary>Kịch bản đang chọn: nền accent-tint + viền accent-line (mockup mm4).</summary>
        public void SetFocusedScenario(int index, bool scrollIntoView = true)
        {
            if (_scenarioRows.Count == 0) return;
            _focusedScenarioIndex = (index % _scenarioRows.Count + _scenarioRows.Count) % _scenarioRows.Count;
            for (var i = 0; i < _scenarioRows.Count; i++)
            {
                var (item, bg, line, fx) = _scenarioRows[i];
                var active = i == _focusedScenarioIndex;
                fx.SetSelected(active);
                bg.color = active ? new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.12f) : i % 2 == 0 ? new Color(1, 1, 1, 0.03f) : new Color(1, 1, 1, 0f);
                fx.Setup(bg, i % 2 == 0 ? new Color(1, 1, 1, 0.03f) : new Color(1, 1, 1, 0f), UiFactory.Fill2, new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.12f), 1f);
                fx.SetSelected(active);
                line.color = active ? new Color(UiFactory.Accent.r, UiFactory.Accent.g, UiFactory.Accent.b, 0.5f) : new Color(1, 1, 1, 0);
            }
            if (scrollIntoView && _s09Scroll != null && _s09ListContent != null)
            {
                Canvas.ForceUpdateCanvases();
                var viewportH = _s09Scroll.viewport.rect.height;
                var contentH = _s09ListContent.rect.height;
                var maxScroll = Mathf.Max(0f, contentH - viewportH);
                if (maxScroll > 0.5f)
                {
                    var rowRect = _scenarioRows[_focusedScenarioIndex].bg.rectTransform;
                    var itemTop = -rowRect.anchoredPosition.y - rowRect.rect.height * (1f - rowRect.pivot.y);
                    var itemBottom = itemTop + rowRect.rect.height;
                    var viewTop = _s09ListContent.anchoredPosition.y;
                    var viewBottom = viewTop + viewportH;
                    const float pad = 8f;
                    if (itemTop - pad < viewTop)
                        _s09ListContent.anchoredPosition = new Vector2(0f, Mathf.Max(0f, itemTop - pad));
                    else if (itemBottom + pad > viewBottom)
                        _s09ListContent.anchoredPosition = new Vector2(0f, Mathf.Min(maxScroll, itemBottom + pad - viewportH));
                }
            }
        }

        public LearnScenarioItem GetFocusedScenario() =>
            _scenarioRows.Count > 0 && _focusedScenarioIndex >= 0 && _focusedScenarioIndex < _scenarioRows.Count
                ? _scenarioRows[_focusedScenarioIndex].item
                : null;

        public void ShowJoinClassModal(bool open)
        {
            if (_joinClassModal == null) return;
            if (IsJoinClassOpen != open) UiAudio.Play(UiSound.Click);
            _joinClassModal.gameObject.SetActive(open);
            if (!open) return;
            _joinClassFeedback.text = "";
            if (_classCodeInput != null)
            {
                _classCodeInput.text = "";
                _classCodeInput.ActivateInputField();
            }
            _joinClassModal.alpha = 0f;
            UiTween.Fade(_joinClassModal, 1f, 0.2f);
        }

        public void SetJoinClassFeedback(string message, Color color)
        {
            if (_joinClassFeedback == null) return;
            _joinClassFeedback.text = message;
            _joinClassFeedback.color = color;
        }

        public void ShowSettingsModal(bool open, MainMenuSettings settings)
        {
            if (_settingsModal == null) return;
            if (IsSettingsOpen != open) UiAudio.Play(UiSound.Click);
            _settingsModal.gameObject.SetActive(open);
            if (!open) return;
            RefreshSettingsValues(settings);
            _settingsModal.alpha = 0f;
            UiTween.Fade(_settingsModal, 1f, 0.2f);
        }

        public void RefreshSettingsValues(MainMenuSettings settings)
        {
            if (settings == null) return;
            if (_volValueText != null) _volValueText.text = $"{Mathf.RoundToInt(settings.Volume * 100f)} %";
            if (_qualValueText != null) _qualValueText.text = settings.QualityLabel;
            if (_sensValueText != null) _sensValueText.text = $"{settings.MouseSensitivity:0.0}×";
        }

        public void ShowQuitModal(bool open)
        {
            if (_quitModal == null) return;
            if (IsQuitOpen != open) UiAudio.Play(UiSound.Click);
            _quitModal.gameObject.SetActive(open);
            if (!open) return;
            _quitModal.alpha = 0f;
            UiTween.Fade(_quitModal, 1f, 0.2f);
        }

        public void Toast(string message, float seconds = 3.2f, bool warning = false)
        {
            if (_toastGroup == null) return;
            UiAudio.Play(warning ? UiSound.ToastWarning : UiSound.ToastInfo);
            _toastText.text = message;
            _toastUntil = Time.unscaledTime + seconds;
            UiTween.Fade(_toastGroup, 1f, 0.18f);
        }

        public void FadeFromBlack(float duration = 0.45f)
        {
            if (_screenFade == null) return;
            _screenFade.gameObject.SetActive(true);
            _screenFade.alpha = 1f;
            _screenFade.blocksRaycasts = false;
            UiTween.Fade(_screenFade, 0f, duration, UiTween.Ease.OutCubic);
        }

        public void FadeToBlack(float duration, Action onComplete)
        {
            if (_screenFade == null) { onComplete?.Invoke(); return; }
            UiAudio.Play(UiSound.Transition);
            _screenFade.gameObject.SetActive(true);
            _screenFade.blocksRaycasts = true;
            UiTween.Fade(_screenFade, 1f, duration, UiTween.Ease.InOutCubic, onComplete);
        }

        private static void ClearChildren(Transform root)
        {
            if (root == null) return;
            for (var i = root.childCount - 1; i >= 0; i--)
            {
                if (Application.isPlaying) Destroy(root.GetChild(i).gameObject);
                else DestroyImmediate(root.GetChild(i).gameObject);
            }
        }
    }
}
