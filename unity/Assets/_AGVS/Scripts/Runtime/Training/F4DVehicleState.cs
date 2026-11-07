using System;
using System.Collections.Generic;
using System.Text;
using AGVS.Core;
using AGVS.UI;
using AGVS.Vehicles;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AGVS.Training
{
    /// <summary>
    /// Trạng thái điện + đèn xe F4D trong cảnh tìm hiểu xe: vào cảnh chìa OFF, mọi đèn tắt. Ngồi ghế lái (Khám phá tự do)
    /// thì điều khiển được: K chìa khoá (OFF → ON → đề → máy nổ → OFF), Z / X xi-nhan, H khẩn nguy, L đèn, J đèn xoay.
    /// Logic ở <see cref="F4DElectrics"/>; class này chỉ áp lên mesh (phát sáng qua MaterialPropertyBlock), Light thật,
    /// chìa khoá xoay và tiếng tích tắc xi-nhan.
    /// </summary>
    public sealed class F4DVehicleState : ExploreVehicleControls
    {
        public static F4DVehicleState Instance { get; private set; }

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static MaterialPropertyBlock _block;

        [Serializable]
        public sealed class LightGroup
        {
            [Tooltip("Mesh bóng đèn sẽ phát sáng (emission) khi bật")]
            [SerializeField] private List<Renderer> _renderers = new();
            [Tooltip("Nguồn sáng thật (Light) bật/tắt theo nhóm")]
            [SerializeField] private List<Light> _lights = new();
            [Tooltip("Màu phát sáng")]
            [SerializeField] private Color _color = Color.white;
            [Tooltip("Cường độ phát sáng của mesh")]
            [SerializeField] private float _emission = 4f;
            [Tooltip("Phát sáng theo màu gốc (Base Color) của từng material thay vì Màu phát sáng — dùng cho đèn báo nhiều màu")]
            [SerializeField] private bool _tintFromBaseColor;

            private bool _prepared;
            private bool _hasLook;
            private Color _lookColor;
            private float _lookLevel;
            private int _state = -1;

            public List<Renderer> Renderers => _renderers;
            public List<Light> Lights => _lights;

            public LightGroup(Color color, float emission, bool tintFromBaseColor = false)
            {
                _color = color;
                _emission = emission;
                _tintFromBaseColor = tintFromBaseColor;
            }

            /// <summary>Dùng độ sáng chuẩn F4DLampLook (màu × mức, bù alpha kính) thay cho Màu / Cường độ lưu trong cảnh.</summary>
            public void SetLook(Color color, float level)
            {
                _hasLook = true;
                _lookColor = color;
                _lookLevel = level;
                _state = -1;
            }

            /// <summary>Bật / tắt cả nhóm; chỉ ghi khi đổi trạng thái (force = ghi lại dù như cũ).</summary>
            public void Apply(bool on, bool force = false)
            {
                var s = on ? 1 : 0;
                if (s == _state && !force) return;
                _state = s;
                if (!_prepared)
                {
                    _prepared = true;
                    foreach (var r in _renderers) EnsureEmission(r);
                }
                foreach (var r in _renderers)
                {
                    if (r == null) continue;
                    var glow = _hasLook ? F4DLampLook.For(r, _lookColor, _lookLevel) : (_tintFromBaseColor ? BaseColor(r) : _color) * _emission;
                    SetEmission(r, on ? glow : Color.black);
                }
                foreach (var l in _lights)
                    if (l != null) l.enabled = on;
            }
        }

        [Tooltip("Đèn pha trước")]
        [SerializeField] private LightGroup _headlights = new(new Color(1f, 0.95f, 0.85f), 3f);
        [Tooltip("Đèn xi nhan bên trái (trước + sau)")]
        [SerializeField] private LightGroup _indicatorLeft = new(new Color(1f, 0.55f, 0.1f), 6f);
        [Tooltip("Đèn xi nhan bên phải (trước + sau)")]
        [SerializeField] private LightGroup _indicatorRight = new(new Color(1f, 0.55f, 0.1f), 6f);
        [Tooltip("Đèn hậu (đỏ) — sáng theo đèn kích thước / đèn cốt")]
        [SerializeField] private LightGroup _tailLights = new(new Color(1f, 0.1f, 0.05f), 3f);
        [Tooltip("Đèn xoay cảnh báo trên nóc cabin")]
        [SerializeField] private LightGroup _beacon = new(new Color(1f, 0.55f, 0.1f), 6f);
        [Tooltip("Đèn báo trên bảng đồng hồ (builder gom; từng đèn được nhận lại theo tên object)")]
        [SerializeField] private LightGroup _dashboardLamps = new(Color.white, 1.2f, true);
        [Tooltip("Transform quay của đèn xoay (Light Spot con)")]
        [SerializeField] private Transform _beaconRotor;
        [Tooltip("Tiếng tích tắc xi-nhan (để trống = tự tạo tiếng click ngắn)")]
        [SerializeField] private AudioClip _tickClip;

        // Trục xoay chìa Interior_Key (local, như demo "Khởi động động cơ" trong F4DExploreCatalog): dương = theo chiều kim
        // đồng hồ khi người lái nhìn; OFF 0°, ON 90° (¼ vòng), START 120°.
        private static readonly Vector3 KeyAxis = new(0.013f, -0.643f, -0.766f);
        private const float KeyOnAngle = 90f, KeyStartAngle = 120f, KeyTurnSpeed = 420f;
        private const float DashEmission = F4DLampLook.Dash, DashOffDim = F4DLampLook.DashOff;
        private static readonly Color Red = F4DLampLook.DashRedBase, Amber = F4DLampLook.Amber;

        private static readonly DashLamp[] AllLamps = (DashLamp[])Enum.GetValues(typeof(DashLamp));
        private readonly F4DElectrics _electrics = new();
        private readonly Dictionary<DashLamp, List<Renderer>> _dash = new();
        private readonly Dictionary<DashLamp, Color> _dashColor = new();
        private readonly List<Renderer> _dashAll = new();
        private int _dashState = -1;
        private int _blinkEdges;
        private Transform _key;
        private Quaternion _keyRest;
        private float _keyAngle;
        private AudioSource _audio;
        private AudioClip _tock;
        private string _status;
        private int _statusHash = int.MinValue;
        private char _gearShown;

        public F4DElectrics Electrics => _electrics;
        public bool BatteryOn => _electrics.Powered;
        public bool EngineRunning => _electrics.EngineRunning;
        public bool Headlights => _electrics.Lights == HeadlightMode.LowBeam;
        public bool Beacon => _electrics.Beacon;
        public bool IndicatorLeft => _electrics.TurnLeft;
        public bool IndicatorRight => _electrics.TurnRight;
        public bool Hazard => _electrics.Hazard;

        public LightGroup HeadlightGroup => _headlights;
        public LightGroup IndicatorLeftGroup => _indicatorLeft;
        public LightGroup IndicatorRightGroup => _indicatorRight;
        public LightGroup TailGroup => _tailLights;
        public LightGroup BeaconGroup => _beacon;
        public LightGroup DashboardGroup => _dashboardLamps;

        public void SetBeaconRotor(Transform rotor) => _beaconRotor = rotor;

        private void Awake()
        {
            Instance = this;
            // cùng độ sáng với "Xem hoạt động" (F4DLampLook) — bỏ qua Màu / Cường độ cũ lưu trong cảnh
            _headlights.SetLook(F4DLampLook.White, F4DLampLook.Exterior);
            _tailLights.SetLook(F4DLampLook.Red, F4DLampLook.Exterior);
            _indicatorLeft.SetLook(F4DLampLook.Amber, F4DLampLook.Exterior);
            _indicatorRight.SetLook(F4DLampLook.Amber, F4DLampLook.Exterior);
            _beacon.SetLook(F4DLampLook.Amber, F4DLampLook.Exterior);
            // đèn nhận biết chớp tại chỗ, không xoay: Spot quét (cảnh dựng trước) đứng yên sẽ chiếu lệch một phía → đổi sang Point
            foreach (var l in _beacon.Lights)
                if (l != null && l.type == LightType.Spot) { l.type = LightType.Point; l.range = 5f; }
            // đèn cốt: thêm vệt sáng nhìn thấy trong không khí như demo "Bật đèn pha" (LightBeamCone tự tắt theo Light)
            foreach (var l in _headlights.Lights)
                if (l != null && l.type == LightType.Spot && !l.TryGetComponent<LightBeamCone>(out _))
                    l.gameObject.AddComponent<LightBeamCone>().Configure(null, 0.8f, 0.35f, 0.5f); // Light 40 / 30 m: vệt nhạt, ngắn hơn demo
            CollectDashLamps();
            AddMissingLights();
            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (t.name == "Interior_Key") { _key = t; break; }
            if (_key != null) _keyRest = _key.localRotation;
            SetupAudio();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            ApplyAll(true);
            AgvsLog.Info("Training", "F4D: chìa khoá OFF, mọi đèn tắt — ngồi ghế lái, K để bật khoá điện");
        }

        // ------------------------------------------------------------------ đầu vào (ngồi ghế lái)
        public override string StatusText
        {
            get
            {
                var e = _electrics;
                var hash = HashCode.Combine((int)e.Key, e.EngineRunning, e.GlowLeft > 0f ? Mathf.CeilToInt(e.GlowLeft) : 0,
                    HashCode.Combine(e.TurnLeft, e.TurnRight, e.Hazard, e.Beacon, (int)e.Lights, e.ParkingBrake, e.Gear));
                if (hash != _statusHash || _status == null)
                {
                    _statusHash = hash;
                    _status = BuildStatus();
                }
                return _status;
            }
        }

        public override void HandleInput(Keyboard kb)
        {
            if (kb == null || Suspended) return;
            if (kb.kKey.wasPressedThisFrame) TurnKey();
            var lights = kb.zKey.wasPressedThisFrame || kb.xKey.wasPressedThisFrame || kb.hKey.wasPressedThisFrame ||
                         kb.lKey.wasPressedThisFrame || kb.jKey.wasPressedThisFrame;
            if (!lights) return;
            if (!_electrics.Powered)
            {
                Say("Chưa có điện — bấm K để bật khoá điện (ON) trước.", true);
                return;
            }
            if (kb.zKey.wasPressedThisFrame) _electrics.ToggleTurnLeft();
            if (kb.xKey.wasPressedThisFrame) _electrics.ToggleTurnRight();
            if (kb.hKey.wasPressedThisFrame) _electrics.ToggleHazard();
            if (kb.lKey.wasPressedThisFrame) _electrics.CycleLights();
            if (kb.jKey.wasPressedThisFrame) _electrics.ToggleBeacon();
        }

        /// <summary>Xoay chìa (như bấm K): OFF → ON, ON → đề (khi đèn xông đã tắt), máy chạy → OFF.</summary>
        public KeyTurnResult TurnKey()
        {
            var result = _electrics.TurnKey();
            switch (result)
            {
                case KeyTurnResult.SwitchedOn:
                    Say("Khoá điện ON — kiểm tra đèn báo; chờ đèn xông tắt rồi bấm K để khởi động.");
                    break;
                case KeyTurnResult.WaitGlowPlug:
                    Say($"Chờ đèn xông (vàng) tắt rồi mới khởi động — còn {Mathf.CeilToInt(_electrics.GlowLeft)} giây.", true);
                    break;
                case KeyTurnResult.Cranking:
                    Say("Đang khởi động…");
                    break;
                case KeyTurnResult.SwitchedOff:
                    Say("Chìa về OFF — động cơ tắt, mọi đèn tắt.");
                    break;
            }
            return result;
        }

        /// <summary>Đèn trên bảng đồng hồ / ngoài xe đang phát sáng thật không (đọc MaterialPropertyBlock, cho test).</summary>
        public static bool IsGlowing(Renderer r)
        {
            if (r == null || !r.HasPropertyBlock()) return false;
            _block ??= new MaterialPropertyBlock();
            r.GetPropertyBlock(_block);
            var c = _block.GetColor(EmissionColorId);
            return c.maxColorComponent > 0.01f;
        }

        public override void ResetState()
        {
            _electrics.Reset();
            _keyAngle = 0f;
            if (_key != null) _key.localRotation = _keyRest;
            ApplyAll(true);
        }

        // ------------------------------------------------------------------ API cũ (TrainingUI)
        public void SetHeadlights(bool on)
        {
            while (Headlights != on) _electrics.CycleLights();
        }

        public void SetBeacon(bool on)
        {
            if (Beacon != on) _electrics.ToggleBeacon();
        }

        public void SetIndicatorLeft(bool on)
        {
            if (IndicatorLeft != on) _electrics.ToggleTurnLeft();
        }

        public void SetIndicatorRight(bool on)
        {
            if (IndicatorRight != on) _electrics.ToggleTurnRight();
        }

        public void SetHazard(bool on)
        {
            if (Hazard != on) _electrics.ToggleHazard();
        }

        // ------------------------------------------------------------------ vòng lặp
        private void Update()
        {
            if (Suspended) return;
            var wasRunning = _electrics.EngineRunning;
            _electrics.Tick(Time.deltaTime);
            if (!wasRunning && _electrics.EngineRunning) Say("Động cơ đã nổ — đèn cảnh báo tắt, đèn phanh tay còn sáng vì phanh tay đang gài.");
            ApplyAll(false);

            if (_electrics.BlinkEdges != _blinkEdges)
            {
                _blinkEdges = _electrics.BlinkEdges;
                if (_audio != null && _electrics.Blinking) _audio.PlayOneShot(_electrics.BlinkOn ? _tickClip : _tock);
            }

            if (_key != null)
            {
                var target = _electrics.Key switch { KeyPosition.On => KeyOnAngle, KeyPosition.Start => KeyStartAngle, _ => 0f };
                if (!Mathf.Approximately(_keyAngle, target))
                {
                    _keyAngle = Mathf.MoveTowards(_keyAngle, target, KeyTurnSpeed * Time.deltaTime);
                    _key.localRotation = _keyRest * Quaternion.AngleAxis(_keyAngle, KeyAxis);
                }
            }
        }

        private void ApplyAll(bool force)
        {
            var e = _electrics;
            _headlights.Apply(e.HeadlightsOn, force);
            _tailLights.Apply(e.TailLightsOn, force);
            _indicatorLeft.Apply(e.LeftIndicatorOn, force);
            _indicatorRight.Apply(e.RightIndicatorOn, force);
            _beacon.Apply(e.BeaconLit, force); // chớp 4 lần + nghỉ (BeaconFlash), không xoay

            if (e.Gear != _gearShown)
            {
                _gearShown = e.Gear;
                _dash[DashLamp.Gear] = FindDash("Dash_Gear_" + e.Gear);
                force = true;
            }
            var mask = 0;
            foreach (var lamp in AllLamps)
                if (e.IsOn(lamp)) mask |= 1 << (int)lamp;
            if (mask == _dashState && !force) return;
            if (force)
                foreach (var r in _dashAll) SetLamp(r, false, Color.black);
            foreach (var pair in _dash)
            {
                var on = (mask & (1 << (int)pair.Key)) != 0;
                if (!force && on == ((_dashState & (1 << (int)pair.Key)) != 0)) continue;
                var hasTint = _dashColor.TryGetValue(pair.Key, out var c);
                foreach (var r in pair.Value) SetLamp(r, on, hasTint ? c : BaseColor(r));
            }
            _dashState = mask;
        }

        /// <summary>
        /// Đèn báo trên đồng hồ: icon in màu sáng sẵn trong material → tắt thì tối hẳn màu gốc (như EmissionMode.Dark của
        /// demo), sáng thì màu đèn + phát sáng. Không có bước này thì đèn tắt / sáng trông gần như nhau.
        /// </summary>
        private static void SetLamp(Renderer r, bool on, Color tint)
        {
            if (r == null) return;
            _block ??= new MaterialPropertyBlock();
            r.GetPropertyBlock(_block);
            _block.SetColor(EmissionColorId, on ? tint * DashEmission : Color.black);
            _block.SetColor(BaseColorId, on ? tint : BaseColor(r) * DashOffDim);
            r.SetPropertyBlock(_block);
        }

        // ------------------------------------------------------------------ dựng lúc chạy
        private void CollectDashLamps()
        {
            foreach (var r in _dashboardLamps.Renderers) EnsureEmission(r);
            _dashAll.AddRange(_dashboardLamps.Renderers);
            // đèn số L dựng sau (FBX riêng, F4DExploreBuilder) nên không có trong nhóm builder cũ gom
            foreach (var r in GetComponentsInChildren<Renderer>(true))
                if (r.name.StartsWith("Dash_Gear_") && !_dashAll.Contains(r)) { EnsureEmission(r); _dashAll.Add(r); }
            void Add(DashLamp lamp, string name, Color? color = null)
            {
                _dash[lamp] = FindDash(name);
                if (color.HasValue) _dashColor[lamp] = color.Value;
            }
            Add(DashLamp.CoolantTemp, "Dash_Warn_CoolantTemp", Red);
            Add(DashLamp.OilPressure, "Dash_Warn_OilPressure", Red);
            Add(DashLamp.Battery, "Dash_Warn_Battery", Red);
            Add(DashLamp.ParkingBrake, "Dash_Warn_ParkingBrake", Red);
            Add(DashLamp.FuelLow, "Dash_Warn_FuelEmpty", Amber);
            Add(DashLamp.WaterInFuel, "Dash_Warn_WaterInFuel", Amber);
            Add(DashLamp.AirFilter, "Dash_Warn_AirFilter", Amber);
            // đèn xông = Dash_Icon_01 (biểu tượng cuộn dây cạnh đồng hồ nhiên liệu, xem F4DExploreCatalog)
            Add(DashLamp.GlowPlug, "Dash_Icon_01", Amber);
            Add(DashLamp.TurnLeft, "Dash_Turn_L");
            Add(DashLamp.TurnRight, "Dash_Turn_R");
            Add(DashLamp.Position, "Dash_Lamp_Position");
            Add(DashLamp.LowBeam, "Dash_Lamp_LowBeam");
        }

        private List<Renderer> FindDash(string name)
        {
            var list = new List<Renderer>();
            foreach (var r in GetComponentsInChildren<Renderer>(true))
                if (r.name == name)
                {
                    EnsureEmission(r);
                    list.Add(r);
                }
            return list;
        }

        /// <summary>
        /// Builder cũ chỉ đặt 1 Light cho mỗi bên xi-nhan và không có Light cho đèn hậu → thêm lúc chạy (không lưu vào
        /// cảnh): mỗi bóng xi-nhan trước / sau một Point nhỏ, đèn hậu trái / phải một Point đỏ. Không đổ bóng.
        /// </summary>
        private void AddMissingLights()
        {
            foreach (var group in new[] { _indicatorLeft, _indicatorRight })
            {
                var front = Extreme(group.Renderers, 1f);
                var rear = Extreme(group.Renderers, -1f);
                foreach (var r in new[] { front, rear })
                    if (r != null && r.GetComponentInChildren<Light>() == null)
                        group.Lights.Add(NewPoint(r, "IndicatorLight", new Color(1f, 0.55f, 0.1f), 2.5f, 1.6f));
                // Light builder cũ đặt (tầm 3 m, cường độ 3) loang cam cả cản trước → hạ về như Light mới
                foreach (var l in group.Lights)
                    if (l != null) { l.range = 2.5f; l.intensity = 1.6f; l.shadows = LightShadows.None; }
            }
            if (_tailLights.Lights.Count == 0)
            {
                var left = ExtremeX(_tailLights.Renderers, -1f);
                var right = ExtremeX(_tailLights.Renderers, 1f);
                foreach (var r in new[] { left, right })
                    if (r != null) _tailLights.Lights.Add(NewPoint(r, "TailLight", new Color(1f, 0.08f, 0.04f), 2f, 0.9f));
            }
            foreach (var l in _headlights.Lights)
                if (l != null) l.shadows = LightShadows.None;
        }

        private Renderer Extreme(List<Renderer> list, float sign)
        {
            Renderer best = null;
            var bestZ = float.NegativeInfinity;
            foreach (var r in list)
            {
                if (r == null) continue;
                var z = transform.InverseTransformPoint(r.bounds.center).z * sign;
                if (z > bestZ) { bestZ = z; best = r; }
            }
            return best;
        }

        private Renderer ExtremeX(List<Renderer> list, float sign)
        {
            Renderer best = null;
            var bestX = float.NegativeInfinity;
            foreach (var r in list)
            {
                if (r == null) continue;
                var x = transform.InverseTransformPoint(r.bounds.center).x * sign;
                if (x > bestX) { bestX = x; best = r; }
            }
            return best;
        }

        private Light NewPoint(Renderer at, string name, Color color, float range, float intensity)
        {
            var go = new GameObject(name);
            go.transform.SetParent(at.transform, false);
            go.transform.position = at.bounds.center;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.range = range;
            l.intensity = intensity;
            l.shadows = LightShadows.None;
            l.enabled = false;
            return l;
        }

        private void SetupAudio()
        {
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.spatialBlend = 0f;
            _audio.volume = 0.35f;
            if (_tickClip == null) _tickClip = Click("F4D_Tick", 2300f);
            _tock = Click("F4D_Tock", 1700f);
        }

        /// <summary>Tiếng click 25 ms (sóng sin tắt dần) — thay cho tiếng rơ-le xi-nhan khi chưa có file âm thanh.</summary>
        private static AudioClip Click(string name, float hz)
        {
            const int rate = 44100;
            var n = rate / 40;
            var data = new float[n];
            for (var i = 0; i < n; i++)
            {
                var t = i / (float)rate;
                data[i] = Mathf.Sin(2f * Mathf.PI * hz * t) * Mathf.Exp(-t * 220f);
            }
            var clip = AudioClip.Create(name, n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // ------------------------------------------------------------------ bảng trạng thái
        private string BuildStatus()
        {
            var e = _electrics;
            var sb = new StringBuilder(320);
            sb.Append("<b>Bảng điều khiển F4D</b>\n");
            var key = e.Key switch
            {
                KeyPosition.Start => Hl("START", Amber),
                KeyPosition.On => e.EngineRunning ? Hl("ON · máy chạy", UiTheme.Ok) : Hl("ON", Amber),
                _ => "OFF",
            };
            sb.Append("<b>K</b>  Chìa khoá: ").Append(key).Append('\n');
            if (e.Powered && !e.EngineRunning)
                sb.Append(e.GlowLeft > 0f ? $"     <size=85%>Đèn xông: còn {Mathf.CeilToInt(e.GlowLeft)} s</size>\n" : "     <size=85%>K lần nữa: khởi động</size>\n");
            var turn = e.Hazard ? Hl("KHẨN NGUY", Amber) : e.TurnLeft ? Hl("TRÁI", Amber) : e.TurnRight ? Hl("PHẢI", Amber) : "TẮT";
            sb.Append("<b>Z / X</b>  Xi-nhan: ").Append(e.Hazard ? "TẮT" : turn).Append('\n');
            sb.Append("<b>H</b>  Đèn khẩn nguy: ").Append(e.Hazard ? Hl("BẬT", Amber) : "TẮT").Append('\n');
            var lights = e.Lights switch { HeadlightMode.Position => Hl("KÍCH THƯỚC", UiTheme.Ok), HeadlightMode.LowBeam => Hl("CỐT", UiTheme.Ok), _ => "TẮT" };
            sb.Append("<b>L</b>  Đèn: ").Append(lights).Append('\n');
            sb.Append("<b>J</b>  Đèn xoay: ").Append(e.Beacon ? Hl("BẬT", Amber) : "TẮT").Append('\n');
            sb.Append("<size=85%>Phanh tay: ").Append(e.ParkingBrake ? "GÀI" : "NHẢ").Append("  ·  Số: ").Append(e.Gear).Append("</size>");
            return sb.ToString();
        }

        private static string Hl(string text, Color c) => $"<color=#{ColorUtility.ToHtmlStringRGB(c)}>{text}</color>";

        // ------------------------------------------------------------------ phát sáng
        /// <summary>
        /// _EmissionColor chỉ có tác dụng khi material bật _EMISSION → bật trên bản sao material riêng của renderer (không
        /// làm sáng vật khác dùng chung material), phát sáng gốc về đen; bật / tắt sau đó qua MaterialPropertyBlock (giống
        /// PartDemoPlayer: demo lưu block của đèn lúc bắt đầu và trả lại khi xong).
        /// </summary>
        private static void EnsureEmission(Renderer r)
        {
            if (r == null) return;
            var needs = false;
            foreach (var m in r.sharedMaterials)
                if (m != null && m.HasProperty(EmissionColorId) && !m.IsKeywordEnabled("_EMISSION")) needs = true;
            if (!needs) return;
            foreach (var m in r.materials)
            {
                if (m == null || !m.HasProperty(EmissionColorId) || m.IsKeywordEnabled("_EMISSION")) continue;
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                m.SetColor(EmissionColorId, Color.black);
            }
        }

        private static void SetEmission(Renderer r, Color c)
        {
            if (r == null) return;
            _block ??= new MaterialPropertyBlock();
            r.GetPropertyBlock(_block);
            _block.SetColor(EmissionColorId, c);
            r.SetPropertyBlock(_block);
        }

        private static Color BaseColor(Renderer r)
        {
            var m = r.sharedMaterial;
            return m != null && m.HasProperty(BaseColorId) ? m.GetColor(BaseColorId) : Color.white;
        }
    }
}
