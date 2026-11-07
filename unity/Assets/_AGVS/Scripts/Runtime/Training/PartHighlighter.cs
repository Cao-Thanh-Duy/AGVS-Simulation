using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace AGVS.Training
{
    /// <summary>
    /// Làm sáng bộ phận bằng cách vẽ lại mesh của nó với material PartHighlight mỗi khung hình (không sửa material của
    /// xe, không cần layer riêng). Sáng/tắt có chuyển mượt: bộ phận vừa rời tia nhắm mờ dần thay vì tắt phụt.
    /// Khi "Xem hoạt động": bộ phận chạy chính sáng màu chính, bộ phận chạy theo sáng màu phụ, phần còn lại của xe phủ tối
    /// (material PartDim); hover/chọn tạm không vẽ.
    /// </summary>
    public sealed class PartHighlighter : MonoBehaviour
    {
        [Tooltip("Material dùng shader AGVS/PartHighlight")]
        [SerializeField] private Material _material;
        [Tooltip("Độ sáng khi đang nhắm (hover)")]
        [SerializeField] private float _hoverIntensity = 0.9f;
        [Tooltip("Độ sáng khi đang chọn (đã mở thẻ)")]
        [SerializeField] private float _selectedIntensity = 0.55f;
        [Tooltip("Thời gian sáng lên / mờ đi (giây)")]
        [SerializeField] private float _fadeSeconds = 0.18f;

        [Header("Xem hoạt động")]
        [Tooltip("Material dùng shader AGVS/PartDim — phủ tối phần xe không tham gia demo")]
        [SerializeField] private Material _dimMaterial;
        [Tooltip("Màu bộ phận chạy chính")]
        [SerializeField] private Color _primaryColor = new(1f, 0.6f, 0.28f, 1f);
        [Tooltip("Màu bộ phận chạy theo")]
        [SerializeField] private Color _secondaryColor = new(0.32f, 0.78f, 1f, 1f);
        [Tooltip("Độ sáng bộ phận chính / phụ khi demo (cao quá thì bloom làm màu cam thành trắng)")]
        [SerializeField] private float _demoIntensity = 0.8f;
        // Linear color space: phủ đen alpha 0,55 chỉ làm tối ~30% theo mắt nhìn → cần ~0,8 mới thấy rõ phần còn lại mờ đi
        [Tooltip("Độ phủ tối phần còn lại (0..1)")]
        [SerializeField] private float _dimAmount = 0.8f;
        [Tooltip("Thời gian vào / ra chế độ demo (giây)")]
        [SerializeField] private float _demoFadeSeconds = 0.45f;

        private static readonly int IntensityId = Shader.PropertyToID("_Intensity");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private readonly Dictionary<VehiclePart, float> _levels = new();
        private readonly List<VehiclePart> _scratch = new();
        private readonly List<Renderer> _demoPrimary = new(), _demoSecondary = new(), _demoDim = new();
        private MaterialPropertyBlock _block, _primaryBlock, _secondaryBlock, _dimBlock;
        private VehiclePart _hover;
        private VehiclePart _selected;
        private float _demoLevel, _demoTarget;

        public Color PrimaryColor => _primaryColor;
        public Color SecondaryColor => _secondaryColor;

        public void Setup(Material material) => _material = material;
        public void SetupDemo(Material dimMaterial) => _dimMaterial = dimMaterial;

        public void SetHover(VehiclePart part) => _hover = part;
        public void SetSelected(VehiclePart part) => _selected = part;

        /// <summary>Bật chế độ demo: tô màu chính / phụ, phủ tối phần còn lại (sáng dần lên).</summary>
        public void SetDemo(IEnumerable<Renderer> primary, IEnumerable<Renderer> secondary, IEnumerable<Renderer> dimmed)
        {
            _demoPrimary.Clear();
            _demoSecondary.Clear();
            _demoDim.Clear();
            _demoPrimary.AddRange(primary);
            _demoSecondary.AddRange(secondary);
            _demoDim.AddRange(dimmed);
            _demoTarget = 1f;
        }

        /// <summary>Tắt chế độ demo (mờ dần rồi xoá danh sách).</summary>
        public void ClearDemo() => _demoTarget = 0f;

        public bool DemoActive => _demoLevel > 0f || _demoTarget > 0f;

        private void LateUpdate()
        {
            if (DemoActive)
            {
                DrawDemo();
                return;
            }
            if (_material == null) return;
            if (_hover != null && !_levels.ContainsKey(_hover)) _levels[_hover] = 0f;
            if (_selected != null && !_levels.ContainsKey(_selected)) _levels[_selected] = 0f;

            var step = _fadeSeconds <= 0f ? 1f : Time.unscaledDeltaTime / _fadeSeconds;
            // nhịp thở nhẹ cho bộ phận đang chọn để người học thấy nó vẫn đang được chọn
            var pulse = 0.85f + 0.15f * Mathf.Sin(Time.unscaledTime * 3.2f);

            _scratch.Clear();
            _scratch.AddRange(_levels.Keys);
            foreach (var part in _scratch)
            {
                if (part == null) { _levels.Remove(part); continue; }
                var target = part == _hover ? _hoverIntensity : part == _selected ? _selectedIntensity * pulse : 0f;
                var level = Mathf.MoveTowards(_levels[part], target, step * Mathf.Max(_hoverIntensity, 0.01f));
                if (level <= 0.001f && target <= 0f) { _levels.Remove(part); continue; }
                _levels[part] = level;
                // bộ phận lớn (thân xe, cabin) sáng nhẹ hơn để không phủ màu cả chiếc xe
                Draw(part, level * (part.Radius > 1.2f ? 0.5f : 1f));
            }
        }

        private void DrawDemo()
        {
            var step = _demoFadeSeconds <= 0f ? 1f : Time.unscaledDeltaTime / _demoFadeSeconds;
            _demoLevel = Mathf.MoveTowards(_demoLevel, _demoTarget, step);
            if (_demoLevel <= 0f && _demoTarget <= 0f)
            {
                _demoPrimary.Clear();
                _demoSecondary.Clear();
                _demoDim.Clear();
                // hover/chọn sáng lại từ 0, không nháy về mức cũ
                _levels.Clear();
                return;
            }
            var k = Mathf.SmoothStep(0f, 1f, _demoLevel);
            var pulse = 0.9f + 0.1f * Mathf.Sin(Time.unscaledTime * 4f);
            if (_dimMaterial != null)
            {
                _dimBlock ??= new MaterialPropertyBlock();
                _dimBlock.SetFloat(IntensityId, _dimAmount * k);
                DrawRenderers(_demoDim, _dimMaterial, _dimBlock);
            }
            if (_material == null) return;
            _primaryBlock ??= new MaterialPropertyBlock();
            _primaryBlock.SetFloat(IntensityId, _demoIntensity * k * pulse);
            _primaryBlock.SetColor(ColorId, _primaryColor);
            DrawRenderers(_demoPrimary, _material, _primaryBlock);
            _secondaryBlock ??= new MaterialPropertyBlock();
            _secondaryBlock.SetFloat(IntensityId, _demoIntensity * k * pulse);
            _secondaryBlock.SetColor(ColorId, _secondaryColor);
            DrawRenderers(_demoSecondary, _material, _secondaryBlock);
        }

        private void Draw(VehiclePart part, float level)
        {
            // tạo lười: sau khi Unity biên dịch lại lúc đang Play, Awake không chạy lại
            _block ??= new MaterialPropertyBlock();
            _block.SetFloat(IntensityId, level);
            DrawRenderers(part.Renderers, _material, _block);
        }

        private void DrawRenderers(IReadOnlyList<Renderer> renderers, Material material, MaterialPropertyBlock block)
        {
            var rp = new RenderParams(material)
            {
                matProps = block,
                shadowCastingMode = ShadowCastingMode.Off,
                receiveShadows = false,
                layer = gameObject.layer,
            };
            foreach (var r in renderers)
            {
                if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                var filter = r.GetComponent<MeshFilter>();
                var mesh = filter != null ? filter.sharedMesh : null;
                if (mesh == null) continue;
                var matrix = r.localToWorldMatrix;
                for (var s = 0; s < mesh.subMeshCount; s++) Graphics.RenderMesh(rp, mesh, s, matrix);
            }
        }
    }
}
