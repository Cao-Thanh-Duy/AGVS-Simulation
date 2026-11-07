using System.Collections.Generic;
using AGVS.Vehicles;
using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Vẽ trạng thái <see cref="F4DCabinLogic"/> lên mô hình F4D: chìa khoá, núm nguồn chính, cần số, phanh tay, đèn báo,
    /// kim nhiên liệu / nhiệt độ, màn LCD. Trục và góc khớp demo "Xem hoạt động" (F4DExploreCatalog — đo trên model);
    /// góc cần số và phanh tay là giá trị minh hoạ (giáo trình không ghi). Chuyển động mượt bằng nội suy mỗi khung hình.
    /// </summary>
    public sealed class F4DCabinView : MonoBehaviour
    {
        // khớp F4DExploreCatalog (Editor) — đo trên F4D.fbx
        private static readonly Vector3 KeyAxis = new(0.013f, -0.643f, -0.766f);
        private static readonly Vector3 DashNormal = new(-0.102f, 0.682f, -0.724f);
        private static readonly Vector3 TempGaugeAxis = new(-0.100f, 0.695f, -0.712f);
        private static readonly Vector3 FuelGaugeAxis = new(-0.098f, 0.707f, -0.700f);
        private const float KeyOn = 90f, KeyStart = 120f, SwitchOff = -90f, TempCold = -106f, TempWarm = -88f, FuelEmpty = -110f;
        // Góc cần số theo khe chữ L D N R trên model (xem F4DExploreCatalog); phanh tay hạ xuống khi nhả (minh hoạ)
        private const float GearL = 17f, GearD = 8f, GearN = -6f, GearR = -17f, BrakeReleased = 24f;
        // Thang đồng hồ đo trên model: dầu 80 °C = 0°, nhiên liệu 50 % = 0°
        private const float TempDegPerC = 107f / 40f, TempCenterC = 80f, FuelDegPerPercent = 110f / 50f, FuelCenter = 50f;

        private static readonly string[] AllDashLamps =
        {
            "Dash_Warn_AirFilter", "Dash_Warn_Battery", "Dash_Warn_CoolantTemp", "Dash_Warn_FuelEmpty", "Dash_Warn_OilPressure", "Dash_Warn_ParkingBrake",
            "Dash_Warn_SeatBelt", "Dash_Warn_WaterInFuel", "Dash_Icon_01", "Dash_Icon_02", "Dash_Icon_03", "Dash_Gear_L", "Dash_Gear_D", "Dash_Gear_N", "Dash_Gear_R",
            "Dash_Lamp_HighBeam", "Dash_Lamp_LowBeam", "Dash_Lamp_Position", "Dash_Turn_L", "Dash_Turn_R",
        };
        private static readonly string[] LcdParts = { "Dash_LCD_Screen", "Dash_Icon_Display_01", "Dash_Icon_Display_02" };
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [Tooltip("Gốc xe F4D (tìm bộ phận theo tên bên dưới)")]
        [SerializeField] private Transform _vehicle;
        [Tooltip("Tốc độ chuyển động của tay nắm, chìa (độ/giây)")]
        [SerializeField] private float _degreesPerSecond = 360f;
        [Tooltip("Độ sáng đèn báo (nhân với màu gốc)")]
        [SerializeField] private float _lampIntensity = 2.5f;

        private sealed class Moving
        {
            public Transform T;
            public Vector3 RestPos, Axis, Pivot;
            public Quaternion RestRot;
            public float Angle, Target;
        }

        private readonly Dictionary<string, Transform> _byName = new();
        private readonly Dictionary<Renderer, bool> _lampState = new();
        private Moving _key, _switch, _gear, _brake, _fuel, _temp;
        private F4DCabinLogic _cabin;
        private float _runningTime;
        private bool _liveGauges;
        private float _oilC, _fuelPercent;

        public Transform Vehicle => _vehicle;
        public void Setup(Transform vehicle) => _vehicle = vehicle;

        /// <summary>Lái xe: kim đồng hồ theo số liệu thật thay vì mô phỏng lúc nổ máy của chế độ học.</summary>
        public void SetGauges(float oilC, float fuelPercent)
        {
            _liveGauges = true;
            _oilC = oilC;
            _fuelPercent = fuelPercent;
        }

        public Transform Find(string name) => _byName.TryGetValue(name, out var t) ? t : null;

        public void Bind(F4DCabinLogic cabin)
        {
            _cabin = cabin;
            Index();
            _key = Make("Interior_Key", KeyAxis, false);
            _switch = Make("Dash_MainSwitch", DashNormal, false);
            _gear = Make("Interior_GearLever", Vector3.right, true);
            _brake = Make("Interior_HandBrake_Lever", Vector3.right, true);
            _fuel = Make("Dash_FuelGauge_Needle", FuelGaugeAxis, false);
            _temp = Make("Dash_TempGauge_Needle", TempGaugeAxis, false);
            ApplyTargets(true);
            ApplyLamps(true);
        }

        private void Index()
        {
            _byName.Clear();
            if (_vehicle == null) return;
            foreach (var t in _vehicle.GetComponentsInChildren<Transform>(true))
                if (!_byName.ContainsKey(t.name)) _byName[t.name] = t;
        }

        /// <param name="pivotAtBottom">xoay quanh chân bộ phận (cần số, phanh tay) thay vì pivot của object</param>
        private Moving Make(string name, Vector3 axis, bool pivotAtBottom)
        {
            var t = Find(name);
            if (t == null) return null;
            var m = new Moving { T = t, RestPos = t.localPosition, RestRot = t.localRotation, Axis = axis.normalized, Pivot = t.localPosition };
            var r = t.GetComponent<Renderer>();
            if (pivotAtBottom && r != null && t.parent != null)
            {
                var b = r.bounds;
                var bottom = t.parent.InverseTransformPoint(new Vector3(b.center.x, b.min.y, b.center.z));
                m.Pivot = new Vector3(t.localPosition.x, bottom.y, t.localPosition.z);
            }
            return m;
        }

        private void Update()
        {
            if (_cabin == null) return;
            _runningTime = _cabin.Engine == EngineState.Running ? _runningTime + Time.deltaTime : 0f;
            ApplyTargets(false);
            ApplyLamps(false);
        }

        private void ApplyTargets(bool snap)
        {
            Set(_key, _cabin.Key switch { KeyPosition.On => KeyOn, KeyPosition.Start => KeyStart, _ => 0f }, snap);
            Set(_switch, _cabin.MainSwitch ? 0f : SwitchOff, snap);
            Set(_gear, _cabin.Gear switch { F4DGear.L => GearL, F4DGear.D => GearD, F4DGear.R => GearR, _ => GearN }, snap);
            Set(_brake, _cabin.ParkingBrake ? 0f : BrakeReleased, snap);
            if (_liveGauges)
            {
                Set(_fuel, _cabin.Powered ? (_fuelPercent - FuelCenter) * FuelDegPerPercent : FuelEmpty, snap, 0.35f);
                Set(_temp, (_oilC - TempCenterC) * TempDegPerC, snap, 0.5f);
                return;
            }
            Set(_fuel, _cabin.Powered ? 0f : FuelEmpty, snap, 0.35f);
            // nhiệt độ dầu hộp số lên chậm sau khi nổ máy (minh hoạ)
            Set(_temp, Mathf.Lerp(TempCold, TempWarm, Mathf.Clamp01(_runningTime / 4f)), snap, 0.5f);
        }

        private void Set(Moving m, float target, bool snap, float speedScale = 1f)
        {
            if (m == null) return;
            m.Target = target;
            m.Angle = snap ? target : Mathf.MoveTowards(m.Angle, target, _degreesPerSecond * speedScale * Time.deltaTime);
            var q = Quaternion.AngleAxis(m.Angle, m.Axis);
            m.T.localRotation = q * m.RestRot;
            m.T.localPosition = m.Pivot + q * (m.RestPos - m.Pivot);
        }

        private void ApplyLamps(bool force)
        {
            var powered = _cabin.Powered;
            foreach (var name in AllDashLamps) Lamp(name, powered && LampOn(name), force, _lampIntensity, true);
            foreach (var name in LcdParts) Lamp(name, powered, force, 0.35f, true);
        }

        private bool LampOn(string name) => name switch
        {
            "Dash_Gear_L" => _cabin.Gear == F4DGear.L,
            "Dash_Gear_N" => _cabin.Gear == F4DGear.N,
            "Dash_Gear_D" => _cabin.Gear == F4DGear.D,
            "Dash_Gear_R" => _cabin.Gear == F4DGear.R,
            "Dash_Warn_ParkingBrake" => _cabin.ParkingBrakeLampOn,
            "Dash_Warn_OilPressure" or "Dash_Warn_Battery" => _cabin.OilAndChargeLampsOn,
            "Dash_Icon_01" => _cabin.GlowLampOn,
            _ => false,
        };

        /// <param name="dark">tắt thì tối hẳn cả màu gốc (màn hình in sẵn chữ)</param>
        private void Lamp(string name, bool on, bool force, float intensity, bool dark)
        {
            var t = Find(name);
            if (t == null) return;
            foreach (var r in t.GetComponentsInChildren<Renderer>())
            {
                if (!force && _lampState.TryGetValue(r, out var was) && was == on) continue;
                _lampState[r] = on;
                EnsureEmission(r);
                var mat = r.sharedMaterial;
                var baseColor = mat != null && mat.HasProperty(BaseColorId) ? mat.GetColor(BaseColorId) : Color.white;
                var block = new MaterialPropertyBlock();
                r.GetPropertyBlock(block);
                block.SetColor(EmissionColorId, on ? baseColor * intensity : Color.black);
                if (dark) block.SetColor(BaseColorId, on ? baseColor : baseColor * 0.06f);
                r.SetPropertyBlock(block);
            }
        }

        /// <summary>_EmissionColor chỉ có tác dụng khi material bật _EMISSION — bật trên bản sao riêng của renderer.</summary>
        private static void EnsureEmission(Renderer r)
        {
            foreach (var m in r.sharedMaterials)
                if (m != null && m.HasProperty(EmissionColorId) && !m.IsKeywordEnabled("_EMISSION"))
                {
                    foreach (var inst in r.materials)
                    {
                        if (inst == null || !inst.HasProperty(EmissionColorId)) continue;
                        inst.EnableKeyword("_EMISSION");
                        inst.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                        inst.SetColor(EmissionColorId, Color.black);
                    }
                    return;
                }
        }

        /// <summary>Renderer của các object theo tên (để làm nổi bật).</summary>
        public List<Renderer> Renderers(IEnumerable<string> names)
        {
            var list = new List<Renderer>();
            foreach (var n in names)
            {
                var t = Find(n);
                if (t != null) list.AddRange(t.GetComponentsInChildren<Renderer>());
            }
            return list;
        }
    }
}
