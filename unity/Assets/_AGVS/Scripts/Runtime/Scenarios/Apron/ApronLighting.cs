using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace AGVS.Scenarios.Apron
{
    /// <summary>
    /// Ánh sáng sân đỗ ngày / đêm và sương mù (MAP-06). Một bài tập đặt <see cref="SetTimeOfDay"/> đầu phiên (BR-21:
    /// thời gian trong ngày cố định theo bài) và <see cref="SetFog"/> theo thời tiết của từng stage (#39). Chuyển cảnh
    /// trong <see cref="_blendSeconds"/> bằng nội suy mọi tham số — không nạp lại cảnh, không bake lại.
    /// Đèn pha sân đỗ là đèn realtime không bóng (Forward+), chỉ bật ban đêm; đèn mép đường lăn là mesh phát sáng
    /// (không phải Light) nên gần như không tốn.
    /// </summary>
    [ExecuteAlways]
    public sealed class ApronLighting : MonoBehaviour
    {
        [Serializable]
        public sealed class Preset
        {
            [Tooltip("Hướng mặt trời / trăng (euler, độ)")]
            public Vector3 sunEuler = new(52f, 120f, 0f);
            public Color sunColor = new(1f, 0.96f, 0.9f);
            public float sunIntensity = 1.6f;
            public bool sunShadows = true;
            public Color ambientSky = new(0.62f, 0.72f, 0.86f);
            public Color ambientEquator = new(0.55f, 0.56f, 0.55f);
            public Color ambientGround = new(0.32f, 0.3f, 0.26f);
            [Tooltip("Độ sáng bầu trời (Skybox/Procedural _Exposure)")]
            public float skyExposure = 1.2f;
            public Color skyTint = new(0.5f, 0.5f, 0.5f);
            public float atmosphere = 1f;
            [Tooltip("Màu sương mù / chân trời")]
            public Color fogColor = new(0.72f, 0.78f, 0.85f);
            [Tooltip("Sương mù nền (tầm nhìn khi trời quang, m) — giấu mép bản đồ")]
            public float clearVisibility = 6000f;
            [Tooltip("Hệ số độ sáng đèn pha sân đỗ (0 = tắt)")]
            public float floodlights;
            [Tooltip("Hệ số phát sáng đèn mép đường lăn, chóa đèn pha")]
            public float emissive;
        }

        public enum TimeOfDayMode
        {
            Day,
            Night,
        }

        [SerializeField] private Light _sun;
        [SerializeField] private Material _skybox;
        [SerializeField] private Volume _dayVolume;
        [SerializeField] private Volume _nightVolume;
        [SerializeField] private ReflectionProbe _probe;
        [SerializeField] private List<Light> _floodlights = new();
        [Tooltip("Renderer phát sáng theo đêm (chóa đèn, đèn mép đường lăn) — đổi _EmissionColor bằng MaterialPropertyBlock")]
        [SerializeField] private List<Renderer> _emissives = new();
        [SerializeField] private Preset _day = new();
        [SerializeField] private Preset _night = new();
        [SerializeField] private TimeOfDayMode _mode = TimeOfDayMode.Day;
        [Tooltip("Tầm nhìn khi có sương mù (m); 0 = không sương mù thời tiết")]
        [SerializeField] private float _fogVisibility;
        [SerializeField] private float _blendSeconds = 1f;

        private static readonly int ExposureId = Shader.PropertyToID("_Exposure");
        private static readonly int TintId = Shader.PropertyToID("_SkyTint");
        private static readonly int AtmosphereId = Shader.PropertyToID("_AtmosphereThickness");
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        private float _t = -1f; // 0 = ngày, 1 = đêm (đang nội suy)
        private float _fogNow = -1f;
        private MaterialPropertyBlock _block;
        private readonly Dictionary<Renderer, Color> _baseEmission = new();

        public TimeOfDayMode Mode => _mode;
        public float NightBlend => _t;
        public float FogVisibility => _fogVisibility;

        public void Setup(Light sun, Material skybox, Volume day, Volume night, ReflectionProbe probe, List<Light> floodlights, List<Renderer> emissives)
        {
            _sun = sun;
            _skybox = skybox;
            _dayVolume = day;
            _nightVolume = night;
            _probe = probe;
            _floodlights = floodlights;
            _emissives = emissives;
        }

        /// <param name="immediate">đổi ngay (đầu phiên); false = chuyển dần trong <see cref="_blendSeconds"/></param>
        public void SetTimeOfDay(TimeOfDayMode mode, bool immediate = false)
        {
            _mode = mode;
            if (immediate) Apply(mode == TimeOfDayMode.Night ? 1f : 0f, _fogVisibility);
        }

        public void SetTimeOfDay(TimeOfDay time, bool immediate = false) =>
            SetTimeOfDay(time == TimeOfDay.Night ? TimeOfDayMode.Night : TimeOfDayMode.Day, immediate);

        /// <summary>Sương mù theo tầm nhìn (m): 0 = tắt; 200 = sương dày; 1000 = sương nhẹ.</summary>
        public void SetFog(float visibilityMeters, bool immediate = false)
        {
            _fogVisibility = Mathf.Max(0f, visibilityMeters);
            if (immediate) Apply(_t < 0f ? Target : _t, _fogVisibility);
        }

        private float Target => _mode == TimeOfDayMode.Night ? 1f : 0f;

        private void OnEnable()
        {
            _baseEmission.Clear();
            Apply(Target, _fogVisibility);
        }

        private void Update()
        {
            if (!Application.isPlaying || _blendSeconds <= 0f)
            {
                Apply(Target, _fogVisibility);
                return;
            }
            var t = Mathf.MoveTowards(_t, Target, Time.deltaTime / _blendSeconds);
            var fog = _fogNow < 0f ? _fogVisibility : Mathf.MoveTowards(_fogNow, _fogVisibility, Time.deltaTime * 400f);
            if (!Mathf.Approximately(t, _t) || !Mathf.Approximately(fog, _fogNow)) Apply(t, fog);
        }

        private void Apply(float t, float fogVisibility)
        {
            var changedPhase = _t < 0f || (_t < 0.5f) != (t < 0.5f);
            _t = t;
            _fogNow = fogVisibility;
            var d = _day;
            var n = _night;
            var k = Mathf.SmoothStep(0f, 1f, t);

            if (_sun != null)
            {
                _sun.transform.rotation = Quaternion.Slerp(Quaternion.Euler(d.sunEuler), Quaternion.Euler(n.sunEuler), k);
                _sun.color = Color.Lerp(d.sunColor, n.sunColor, k);
                _sun.intensity = Mathf.Lerp(d.sunIntensity, n.sunIntensity, k);
                _sun.shadows = (k < 0.5f ? d.sunShadows : n.sunShadows) ? LightShadows.Soft : LightShadows.None;
                RenderSettings.sun = _sun;
            }
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(d.ambientSky, n.ambientSky, k);
            RenderSettings.ambientEquatorColor = Color.Lerp(d.ambientEquator, n.ambientEquator, k);
            RenderSettings.ambientGroundColor = Color.Lerp(d.ambientGround, n.ambientGround, k);

            if (_skybox != null)
            {
                RenderSettings.skybox = _skybox;
                _skybox.SetFloat(ExposureId, Mathf.Lerp(d.skyExposure, n.skyExposure, k));
                _skybox.SetColor(TintId, Color.Lerp(d.skyTint, n.skyTint, k));
                _skybox.SetFloat(AtmosphereId, Mathf.Lerp(d.atmosphere, n.atmosphere, k));
            }

            // sương mù: luôn có một lớp rất mỏng để giấu mép bản đồ; thời tiết thêm sương dày hơn (lấy tầm nhìn nhỏ hơn)
            var clear = Mathf.Lerp(d.clearVisibility, n.clearVisibility, k);
            var vis = fogVisibility > 0f ? Mathf.Min(fogVisibility, clear) : clear;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            // exp²: tầm nhìn (độ tương phản còn 5 %) ≈ √(−ln 0,05) / mật độ ≈ 1,73 / mật độ
            RenderSettings.fogDensity = 1.73f / Mathf.Max(vis, 10f);
            var fogColor = Color.Lerp(d.fogColor, n.fogColor, k);
            // sương ban đêm sáng lên vì đèn pha tán xạ
            if (fogVisibility > 0f) fogColor = Color.Lerp(fogColor, fogColor * 1.6f + new Color(0.05f, 0.04f, 0.03f), k * 0.5f);
            RenderSettings.fogColor = fogColor;

            if (_dayVolume != null) _dayVolume.weight = 1f - k;
            if (_nightVolume != null) _nightVolume.weight = k;

            var flood = Mathf.Lerp(d.floodlights, n.floodlights, k);
            foreach (var l in _floodlights)
            {
                if (l == null) continue;
                l.enabled = flood > 0.01f;
                l.intensity = flood;
            }

            var glow = Mathf.Lerp(d.emissive, n.emissive, k);
            _block ??= new MaterialPropertyBlock();
            foreach (var r in _emissives)
            {
                if (r == null) continue;
                if (!_baseEmission.TryGetValue(r, out var baseColor))
                {
                    var mat = r.sharedMaterial;
                    baseColor = mat != null && mat.HasProperty(EmissionId) ? mat.GetColor(EmissionId) : Color.white;
                    if (baseColor.maxColorComponent < 1e-3f) baseColor = mat != null && mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : Color.white;
                    _baseEmission[r] = baseColor;
                }
                r.GetPropertyBlock(_block);
                _block.SetColor(EmissionId, baseColor * glow);
                r.SetPropertyBlock(_block);
            }

            // phản chiếu (mặt đường ướt) đổi theo ngày / đêm: chỉ render lại probe khi qua ngưỡng, không mỗi khung hình
            if (changedPhase && _probe != null && _probe.mode == ReflectionProbeMode.Realtime) _probe.RenderProbe();
        }
    }
}
