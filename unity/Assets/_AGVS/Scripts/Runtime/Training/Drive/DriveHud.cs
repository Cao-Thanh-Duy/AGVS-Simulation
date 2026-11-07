using AGVS.Scenarios.Apron;
using AGVS.UI;
using AGVS.Vehicles;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>
    /// HUD lái xe theo bố cục bảng đồng hồ F4D: mũi tên xi-nhan + số trên cùng, đồng hồ nhiệt độ dầu hộp số bên trái, đồng
    /// hồ nhiên liệu bên phải, màn hình LCD giữa (điện áp, giờ máy, km/h, rpm, quãng đường), đèn báo hai bên. Thêm bảng phím
    /// ở giữa mép trái, trạng thái góc trên trái, minimap góc trên phải, nút Z ẩn hiện HUD góc dưới trái, màn tạm dừng.
    /// Dựng sẵn vào cảnh bằng <see cref="Build"/>.
    /// </summary>
    public sealed class DriveHud : MonoBehaviour
    {
        private const float NoticeSeconds = 2.5f;
        private const int TurnSprite = 12;
        private const float DashSlideSeconds = 0.35f;
        private const float Sweep = 240f; // kim đi từ 7 giờ qua 12 giờ tới 5 giờ
        private const float NeedleLength = 84f;
        private static readonly Vector2 ShellSize = new(1060f, 300f), ArtSize = new(1060f, 330f);
        private const float DashScale = 0.87f;
        // Nền cao hơn khung nên tính thêm phần dư để viền dưới sát mép màn hình
        private static float ShownY => 6f + (ArtSize.y - ShellSize.y) * DashScale;
        private static readonly Vector2 OilDial = new(-285f, -40f), FuelDial = new(285f, -40f);
        private const float OilMin = 40f, OilMax = 120f;
        private const float LampOff = 0.14f;
        private const float LowFuel = 15f, HotCoolant = 105f;
        private static readonly Vector2 Center = new(0.5f, 0.5f);
        private static readonly Color LcdText = new Color32(0xE6, 0xF4, 0xFF, 0xFF);
        private static readonly Color KeyCapFill = new(0f, 0f, 0f, 0.62f);
        private static readonly Color GearOff = new(0.05f, 0.22f, 0.12f, 1f);
        private static readonly Color TurnOff = new(0.1f, 0.5f, 0.22f, 1f);
        private static readonly F4DGear[] Gears = { F4DGear.L, F4DGear.D, F4DGear.N, F4DGear.R };
        private static readonly (string keys, string text)[] KeyRows =
        {
            ("B", "Nguồn chính"), ("K", "Chìa, giữ để đề"), ("W", "Ga"), ("S", "Phanh"), ("A D", "Lái"), ("Q E", "Giảm / tăng số"),
            ("Space", "Phanh tay"), ("F", "Lên / xuống xe"), ("V", "Đổi góc nhìn"), ("M", "Bản đồ"), ("Chuột", "Nhìn quanh"), ("Alt", "Hiện chuột"), ("Esc", "Tạm dừng"),
        };

        [SerializeField] private TMP_FontAsset _regular, _semibold, _bold;
        [SerializeField] private Material _keyTextMaterial;
        [SerializeField] private TractorController _vehicle;
        [SerializeField] private TextMeshProUGUI _speed, _rpm, _volts, _hours, _odometer, _limit, _zone, _notice, _engine, _torque;
        [SerializeField] private TextMeshProUGUI[] _gearLabels = new TextMeshProUGUI[0];
        [SerializeField] private Sprite _shellSprite;
        [SerializeField] private Sprite[] _lampSprites = new Sprite[0];
        [SerializeField] private Image _lampOil, _lampCharge, _lampGlow, _lampCoolant, _lampBrake, _lampFuel, _lampEngine, _lampBeamLow, _lampBeamHigh, _lampParking, _lampBelt, _lampFault;
        [SerializeField] private RectTransform _oilNeedle, _fuelNeedle, _dash;
        [SerializeField] private TextMeshProUGUI _hudToggleText, _prompt;
        [SerializeField] private GameObject _pausePanel;
        [SerializeField] private UiHoverFx _resume, _quit;

        [SerializeField] private VehicleAudioSettingsUI _vehicleAudioSettings;

        private float _noticeUntil, _dashShown = 1f;
        private bool _dashWanted = true, _onFoot;

        /// <summary>Bấm Tiếp tục trên màn tạm dừng.</summary>
        public event System.Action Resumed;
        /// <summary>Bấm Thoát trên màn tạm dừng.</summary>
        public event System.Action QuitRequested;

        public void SetAssets(TMP_FontAsset regular, TMP_FontAsset semibold, TMP_FontAsset bold, TractorController vehicle, Sprite shell, Sprite[] lamps, Material keyTextMaterial)
        {
            _keyTextMaterial = keyTextMaterial;
            _shellSprite = shell;
            _lampSprites = lamps;
            _regular = regular;
            _semibold = semibold;
            _bold = bold;
            _vehicle = vehicle;
        }

        public void Build()
        {
            UiFactory.UseFonts(_regular, _semibold, _bold);
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            // Toạ độ đèn, kim, LCD tính từ tâm khung 1060 × 300; nền cao hơn khung để viền dưới ôm hết hai đồng hồ
            var shell = UiFactory.Rect(transform, "DashShell");
            shell.Place(new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, ShownY), ShellSize);
            shell.localScale = Vector3.one * DashScale;
            var art = UiFactory.Image(shell, "Art", _shellSprite, Color.white, false).rectTransform;
            art.Place(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, ArtSize);
            _dash = shell;

            BuildTopRow(shell);
            BuildLcd(shell);
            _oilNeedle = Needle(shell, "OilNeedle", OilDial);
            _fuelNeedle = Needle(shell, "FuelNeedle", FuelDial);

            // Vị trí đèn báo theo ảnh bảng đồng hồ, toạ độ tính từ tâm nền (cùng hệ với make_dash.js)
            _lampBelt = Lamp(shell, 0, -462f, -78f);
            _lampCoolant = Lamp(shell, 1, -452f, -24f);
            _lampOil = Lamp(shell, 2, -424f, 24f);
            _lampCharge = Lamp(shell, 3, -380f, 62f);
            _lampGlow = Lamp(shell, 4, -322f, 86f);
            _lampParking = Lamp(shell, 5, -262f, 98f);
            _lampBeamLow = Lamp(shell, 6, -216f, 70f);
            _lampBeamHigh = Lamp(shell, 7, 216f, 70f);
            _lampFuel = Lamp(shell, 8, 262f, 98f);
            _lampBrake = Lamp(shell, 9, 322f, 86f);
            _lampEngine = Lamp(shell, 10, 380f, 62f);
            _lampFault = Lamp(shell, 11, 424f, 24f);

            BuildKeys();
            BuildStatus();
            _notice = UiFactory.Label(transform, "Notice", "", 22, UiFactory.WarnText, _semibold, TextAnchor.MiddleCenter, false);
            _notice.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -90f), new Vector2(900f, 36f));
            BuildMap();
            BuildHudToggle();
            BuildPause();
            BuildVehicleAudioSettings();
        }

        private void BuildHudToggle()
        {
            var bottomLeft = Vector2.zero;
            var caps = UiFactory.Rect(transform, "HudToggle");
            caps.Place(bottomLeft, bottomLeft, new Vector2(20f, 18f), new Vector2(40f, 30f));
            var row = caps.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = row.childForceExpandHeight = false;
            UiFactory.KeyCap(caps, "Z");
            _hudToggleText = UiFactory.Label(transform, "HudToggleText", "Ẩn HUD", 15, Color.white, _semibold, TextAnchor.MiddleLeft, false);
            _hudToggleText.rectTransform.Place(bottomLeft, bottomLeft, new Vector2(62f, 18f), new Vector2(160f, 28f));
            _prompt = UiFactory.Label(transform, "Prompt", "", 22, Color.white, _semibold, TextAnchor.MiddleCenter, false);
            _prompt.rectTransform.Place(new Vector2(0.5f, 0.5f), Center, new Vector2(0f, -120f), new Vector2(600f, 36f));
        }

        private void BuildPause()
        {
            var scrim = UiFactory.Image(transform, "Pause", null, new Color(0f, 0f, 0f, 0.55f), false).rectTransform;
            scrim.Stretch();
            var panel = UiFactory.Panel(scrim, "PausePanel", color: UiFactory.GlassDialog).rectTransform;
            panel.Place(Center, Center, Vector2.zero, new Vector2(420f, 250f));
            var title = UiFactory.Label(panel, "Title", "Tạm dừng", 28, Color.white, _bold, TextAnchor.MiddleCenter, false);
            title.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(360f, 40f));
            _resume = UiFactory.PrimaryButton(panel, "Resume", "Tiếp tục", 17);
            ((RectTransform)_resume.transform).Place(Center, Center, new Vector2(0f, -10f), new Vector2(300f, 52f));
            _quit = UiFactory.DefaultButton(panel, "Quit", "Thoát", 17);
            ((RectTransform)_quit.transform).Place(Center, Center, new Vector2(0f, -74f), new Vector2(300f, 52f));
            _pausePanel = scrim.gameObject;
            _pausePanel.SetActive(false);
        }

        /// <summary>Bổ sung control âm xe dùng chung, không dựng lại đồng hồ/bản đồ/các phần HUD khác.</summary>
        public void BuildVehicleAudioSettings()
        {
            if (_pausePanel == null) return;
            UiFactory.UseFonts(_regular, _semibold, _bold);
            var panel = (RectTransform)_pausePanel.transform.Find("PausePanel");
            if (panel == null) return;
            panel.sizeDelta = new Vector2(480, 430);
            if (_vehicleAudioSettings == null)
            {
                var root = UiFactory.Rect(panel, "VehicleAudioSettings");
                root.Place(new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -100), new Vector2(420, 130));
                _vehicleAudioSettings = root.gameObject.AddComponent<VehicleAudioSettingsUI>();
                _vehicleAudioSettings.Build();
            }
            _resume.PlayClickSound = false; // ShowPause phát một Click cho cả Esc và nút Tiếp tục.
            _resume.GetComponent<RectTransform>().Place(Center, Center, new Vector2(0, -95), new Vector2(300, 52));
            _quit.GetComponent<RectTransform>().Place(Center, Center, new Vector2(0, -159), new Vector2(300, 52));
            var keys = transform.Find("Keys");
            if (keys == null || keys.Find("VehicleAudioKeys") != null) return;
            var hints = UiFactory.Rect(keys, "VehicleAudioKeys");
            hints.Place(Vector2.zero, new Vector2(0, 1), new Vector2(0, -6), new Vector2(262, 72));
            var entries = new[] { (key: "H", text: "Còi (bật nguồn chính)"), (key: "G", text: "Quạt cabin") };
            for (var i = 0; i < entries.Length; i++)
            {
                var row = UiFactory.Rect(hints, "AudioKey");
                row.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -36 * i), new Vector2(262, 36));
                var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
                layout.spacing = 8; layout.childAlignment = TextAnchor.MiddleLeft;
                layout.childControlWidth = layout.childControlHeight = true;
                layout.childForceExpandWidth = layout.childForceExpandHeight = false;
                UiFactory.KeyCap(row, entries[i].key, 14).GetComponent<Image>().color = KeyCapFill;
                var label = UiFactory.Label(row, "Text", entries[i].text, 15, Color.white, _semibold, TextAnchor.MiddleLeft, false);
                label.fontSharedMaterial = _keyTextMaterial; label.extraPadding = true;
            }
        }

        /// <summary>Z: trượt bảng đồng hồ xuống ẩn / lên hiện.</summary>
        public void ToggleDash() => _dashWanted = !_dashWanted;

        public void ShowPause(bool show)
        {
            if (_pausePanel.activeSelf != show) UiAudio.Play(UiSound.Click);
            _pausePanel.SetActive(show);
        }

        public void SetPrompt(string text)
        {
            if (_prompt.text != text) _prompt.text = text;
        }

        /// <summary>Xuống xe: ẩn bảng đồng hồ, bản đồ bám theo người.</summary>
        public void SetOnFoot(bool onFoot, Transform follow)
        {
            _onFoot = onFoot;
            GetComponent<DriveMap>().Follow(follow);
            SetPrompt("");
        }

        private void Awake()
        {
            _resume.PlayClickSound = false;
            _resume.Clicked += () => Resumed?.Invoke();
            _quit.Clicked += () => QuitRequested?.Invoke();
        }

        private void SlideDash()
        {
            var show = _dashWanted && !_onFoot;
            _dashShown = Mathf.MoveTowards(_dashShown, show ? 1f : 0f, Time.unscaledDeltaTime / DashSlideSeconds);
            var hiddenY = -ShellSize.y;
            var eased = Mathf.SmoothStep(0f, 1f, _dashShown);
            var position = _dash.anchoredPosition;
            position.y = Mathf.Lerp(hiddenY, ShownY, eased);
            _dash.anchoredPosition = position;
            _hudToggleText.text = _dashWanted ? "Ẩn HUD" : "Hiện HUD";
        }

        private void BuildTopRow(Transform shell)
        {
            Arrow(shell, "TurnLeft", -174f, false);
            Arrow(shell, "TurnRight", 174f, true);
            _gearLabels = new TextMeshProUGUI[Gears.Length];
            for (var i = 0; i < Gears.Length; i++)
            {
                _gearLabels[i] = UiFactory.Label(shell, "Gear_" + Gears[i], Gears[i].ToString(), 34, GearOff, _bold, TextAnchor.MiddleCenter, false);
                _gearLabels[i].rectTransform.Place(Center, Center, new Vector2(-84f + i * 56f, 92f), new Vector2(52f, 44f));
            }
        }

        // Xi-nhan chưa nối điều khiển lái nên để tắt, giữ đúng chỗ trên bảng đồng hồ
        private void Arrow(Transform shell, string name, float x, bool flip)
        {
            var arrow = UiFactory.Image(shell, name, _lampSprites[TurnSprite], TurnOff, false).rectTransform;
            arrow.Place(Center, Center, new Vector2(x, 106f), new Vector2(30f, 30f));
            if (flip) arrow.localScale = new Vector3(-1f, 1f, 1f);
        }

        private void BuildLcd(Transform shell)
        {
            _volts = LcdLabel(shell, "Volts", 16, new Vector2(-48f, 23f), new Vector2(90f, 24f));
            _hours = LcdLabel(shell, "Hours", 16, new Vector2(60f, 23f), new Vector2(90f, 24f));
            _speed = LcdLabel(shell, "Speed", 42, new Vector2(-58f, -30f), new Vector2(110f, 52f));
            _rpm = LcdLabel(shell, "Rpm", 34, new Vector2(58f, -30f), new Vector2(110f, 52f));
            LcdLabel(shell, "SpeedUnit", 13, new Vector2(-58f, -66f), new Vector2(110f, 18f)).text = "km/h";
            LcdLabel(shell, "RpmUnit", 13, new Vector2(58f, -66f), new Vector2(110f, 18f)).text = "rpm";
            _odometer = LcdLabel(shell, "Odometer", 17, new Vector2(0f, -106f), new Vector2(200f, 26f));
        }

        private TextMeshProUGUI LcdLabel(Transform parent, string name, int size, Vector2 pos, Vector2 box)
        {
            var t = UiFactory.Label(parent, name, "", size, LcdText, _bold, TextAnchor.MiddleCenter, false);
            t.rectTransform.Place(Center, Center, pos, box);
            return t;
        }

        private RectTransform Needle(Transform shell, string name, Vector2 center)
        {
            var needle = UiFactory.Block(shell, name, UiTheme.Danger, null, 2).rectTransform;
            needle.Place(Center, new Vector2(0.5f, 0.06f), center, new Vector2(4f, NeedleLength));
            UiFactory.Image(shell, name + "Hub", UiSprites.Circle(), UiFactory.GlassStrong, false).rectTransform.Place(Center, Center, center, new Vector2(22f, 22f));
            return needle;
        }

        // Góc kim tính từ 12 giờ theo chiều kim đồng hồ
        private static float Angle(float fraction) => -Sweep / 2f + Mathf.Clamp01(fraction) * Sweep;

        private Image Lamp(Transform shell, int sprite, float x, float y)
        {
            var lamp = UiFactory.Image(shell, "Lamp_" + _lampSprites[sprite].name, _lampSprites[sprite], Color.white, false);
            lamp.rectTransform.Place(Center, Center, new Vector2(x, y), new Vector2(36f, 36f));
            return lamp;
        }

        private void BuildKeys()
        {
            const float rowHeight = 36f;
            var panel = UiFactory.Rect(transform, "Keys"); // không nền: chữ có bóng, phím nền tối để đọc được trên mọi cảnh
            panel.Place(new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(30f, 0f), new Vector2(262f, KeyRows.Length * rowHeight));
            for (var i = 0; i < KeyRows.Length; i++)
            {
                var item = UiFactory.Rect(panel, "Key");
                item.Place(new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -i * rowHeight), new Vector2(262f, rowHeight));
                var row = item.gameObject.AddComponent<HorizontalLayoutGroup>();
                row.spacing = 8f;
                row.childAlignment = TextAnchor.MiddleLeft;
                row.childControlWidth = row.childControlHeight = true;
                row.childForceExpandWidth = row.childForceExpandHeight = false;
                foreach (var key in KeyRows[i].keys.Split(' ')) UiFactory.KeyCap(item, key, 14).GetComponent<Image>().color = KeyCapFill;
                var label = UiFactory.Label(item, "Text", KeyRows[i].text, 15, Color.white, _semibold, TextAnchor.MiddleLeft, false);
                label.fontSharedMaterial = _keyTextMaterial;
                label.extraPadding = true;
            }
        }

        private void BuildStatus()
        {
            var topLeft = new Vector2(0f, 1f);
            _zone = UiFactory.Label(transform, "Zone", "", 18, Color.white, _semibold, TextAnchor.MiddleLeft, false);
            _zone.rectTransform.Place(topLeft, topLeft, new Vector2(32f, -24f), new Vector2(520f, 28f));
            _limit = UiFactory.Label(transform, "Limit", "", 16, Color.white, _semibold, TextAnchor.MiddleLeft, false);
            _limit.rectTransform.Place(topLeft, topLeft, new Vector2(32f, -54f), new Vector2(520f, 24f));
            _engine = UiFactory.Label(transform, "Engine", "", 16, Color.white, _semibold, TextAnchor.MiddleLeft, false);
            _engine.rectTransform.Place(topLeft, topLeft, new Vector2(32f, -80f), new Vector2(520f, 24f));
            _torque = UiFactory.Label(transform, "Torque", "", 16, Color.white, _semibold, TextAnchor.MiddleLeft, false);
            _torque.rectTransform.Place(topLeft, topLeft, new Vector2(32f, -106f), new Vector2(520f, 24f));
        }

        private void BuildMap()
        {
            const float mini = 270f;
            var topRight = new Vector2(1f, 1f);
            var mask = UiFactory.Image(transform, "MiniMap", UiSprites.Circle(), Color.white, false).rectTransform;
            mask.Place(topRight, topRight, new Vector2(-24f, -24f), new Vector2(mini, mini));
            mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var miniImage = Raw(mask, "View", mini);
            var cone = UiFactory.Image(mask, "ViewCone", UiSprites.Circle(), new Color(1f, 1f, 1f, 0.28f), false);
            cone.rectTransform.Place(Center, Center, Vector2.zero, new Vector2(mini * 0.8f, mini * 0.8f));
            cone.type = UnityEngine.UI.Image.Type.Filled;
            cone.fillMethod = UnityEngine.UI.Image.FillMethod.Radial360;
            cone.fillOrigin = (int)UnityEngine.UI.Image.Origin360.Top;
            cone.fillClockwise = true;
            cone.fillAmount = DriveMap.ViewAngle / 360f;
            var miniArrow = MapArrow(mask);
            var ring = UiFactory.Image(transform, "MiniMapRing", UiSprites.Ring(3f), UiFactory.StrokeStrong, false).rectTransform;
            ring.Place(topRight, topRight, new Vector2(-24f, -24f), new Vector2(mini, mini));
            var north = UiFactory.Label(transform, "North", "B", 16, Color.white, _bold, TextAnchor.MiddleCenter, false);
            north.rectTransform.Place(topRight, new Vector2(0.5f, 0.5f), new Vector2(-24f - mini / 2f, -38f), new Vector2(24f, 22f));

            var full = UiFactory.Panel(transform, "FullMap", color: UiFactory.GlassDialog).rectTransform;
            full.Place(Center, Center, Vector2.zero, new Vector2(900f, 900f));
            var fullImage = Raw(full, "View", 876f);
            var fullArrow = MapArrow(fullImage.rectTransform);
            var title = UiFactory.Label(full, "Title", "Sân đỗ TSN  ·  M để đóng", 16, Color.white, _semibold, TextAnchor.MiddleLeft, false);
            title.rectTransform.Place(new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(26f, -20f), new Vector2(500f, 26f));
            full.gameObject.SetActive(false);

            gameObject.AddComponent<DriveMap>().Setup(_vehicle.transform, miniImage, miniArrow, cone.rectTransform, fullImage, fullArrow, full.gameObject, new[] { mask.gameObject, ring.gameObject, north.gameObject });
        }

        private static RawImage Raw(Transform parent, string name, float size)
        {
            var rt = UiFactory.Rect(parent, name);
            rt.Place(Center, Center, Vector2.zero, new Vector2(size, size));
            var raw = rt.gameObject.AddComponent<RawImage>();
            raw.raycastTarget = false;
            return raw;
        }

        private static RectTransform MapArrow(Transform parent)
        {
            var arrow = UiFactory.Image(parent, "Car", UiSprites.Triangle(), UiTheme.Accent, false).rectTransform;
            arrow.Place(Center, Center, Vector2.zero, new Vector2(22f, 28f));
            return arrow;
        }

        private void OnEnable()
        {
            if (_vehicle == null) return;
            _vehicle.Model.Rejected += ShowNotice;
            _vehicle.Notice += ShowNotice;
            _vehicle.Collided += OnCollided;
        }

        private void OnDisable()
        {
            if (_vehicle == null) return;
            _vehicle.Model.Rejected -= ShowNotice;
            _vehicle.Notice -= ShowNotice;
            _vehicle.Collided -= OnCollided;
        }

        private void OnCollided(Collision collision) => ShowNotice("Va chạm: " + collision.collider.name);

        public void ShowNotice(string text)
        {
            _notice.text = text;
            _noticeUntil = Time.time + NoticeSeconds;
        }

        private void Update()
        {
            if (_vehicle == null) return;
            SlideDash();
            var model = _vehicle.Model;
            var engine = model.Powertrain;
            var cabin = _vehicle.Cabin;
            var limit = ReadLimit(out var zone);
            var over = limit > 0f && model.SpeedKmh > limit;

            _speed.text = Mathf.RoundToInt(model.SpeedKmh).ToString();
            _speed.color = over ? UiFactory.DangerText : LcdText;
            _rpm.text = Mathf.RoundToInt(engine.Rpm).ToString();
            _volts.text = (cabin.Engine == EngineState.Running ? 27.6f : cabin.Powered ? 24.2f : 0f).ToString("0.0") + "V";
            _hours.text = model.EngineHours.ToString("0.0") + "h";
            _odometer.text = $"{model.OdometerKm:0.0}km";
            _torque.text = $"{engine.EngineTorque:0} N·m  ·  lực kéo {Mathf.Max(0f, engine.WheelForce) / 1000f:0.0} kN  ·  {engine.PowerKw:0} kW";

            SetNeedle(_oilNeedle, Mathf.InverseLerp(OilMin, OilMax, engine.TransmissionOilC));
            SetNeedle(_fuelNeedle, model.FuelPercent / 100f);
            for (var i = 0; i < Gears.Length; i++)
                _gearLabels[i].color = cabin.Powered && Gears[i] == model.Gear ? UiTheme.Ok : GearOff;

            SetLamp(_lampOil, cabin.OilAndChargeLampsOn, UiTheme.Danger);
            SetLamp(_lampCharge, cabin.OilAndChargeLampsOn, UiTheme.Danger);
            SetLamp(_lampGlow, cabin.GlowLampOn, UiTheme.Warn);
            SetLamp(_lampCoolant, cabin.Powered && engine.CoolantC > HotCoolant, UiTheme.Danger);
            SetLamp(_lampBrake, cabin.Powered && model.ParkingBrake, UiTheme.Danger);
            SetLamp(_lampFuel, cabin.Powered && model.FuelPercent < LowFuel, UiTheme.Warn);
            SetLamp(_lampEngine, cabin.Powered && cabin.Engine != EngineState.Running, UiTheme.Warn);
            // Chưa có hệ đèn và dây an toàn trong lái xe nên các đèn này luôn tắt
            SetLamp(_lampBelt, false, UiTheme.Danger);
            SetLamp(_lampFault, false, UiTheme.Danger);
            SetLamp(_lampParking, false, UiTheme.Ok);
            SetLamp(_lampBeamLow, false, UiTheme.Ok);
            SetLamp(_lampBeamHigh, false, UiFactory.Follow);

            _zone.text = zone;
            _limit.text = limit > 0f ? $"Giới hạn {limit:0} km/h" : "Khu vực không được vào";
            _limit.color = limit > 0f && !over ? Color.white : UiFactory.DangerText;
            _engine.text = EngineStatus(cabin);
            if (_noticeUntil > 0f && Time.time > _noticeUntil)
            {
                _notice.text = "";
                _noticeUntil = 0f;
            }
        }

        private static void SetNeedle(RectTransform needle, float fraction) => needle.localEulerAngles = new Vector3(0f, 0f, -Angle(fraction));

        private static void SetLamp(Image lamp, bool on, Color color) => lamp.color = on ? color : new Color(1f, 1f, 1f, LampOff);

        private static string EngineStatus(F4DCabinLogic cabin)
        {
            if (cabin.Engine == EngineState.Running) return "Động cơ đang chạy";
            if (cabin.Engine == EngineState.Cranking) return "Đang đề…";
            if (cabin.GlowLampOn) return "Đang xông máy";
            if (!cabin.MainSwitch) return "Động cơ tắt, chưa bật nguồn";
            return cabin.Key == KeyPosition.Off ? "Động cơ tắt, chìa OFF" : "Sẵn sàng đề";
        }

        private float ReadLimit(out string zone)
        {
            zone = "";
            var map = ApronMap.Current;
            if (map == null) return 0f;
            var governing = map.GoverningZoneAt(_vehicle.Position);
            if (governing != null) zone = governing.Id;
            return map.SpeedLimitAt(_vehicle.Position, VehicleMask.F4D);
        }
    }
}
