using UnityEngine;
using UnityEngine.Rendering;

namespace AGVS.Training
{
    /// <summary>
    /// Vệt sáng nhìn thấy được của đèn pha / cốt: hình nón mờ (shader <c>AGVS/LightBeam</c>, cộng sáng) dựng theo góc + tầm
    /// của Spot light cùng object, sáng / tắt theo Light (bật, cường độ) — dùng chung cho demo đèn F4D / F16D và đèn F4D ở
    /// Khám phá tự do. Light chỉ chiếu sáng bề mặt; không có nón này thì trong xưởng chỉ thấy vệt sáng trên sàn.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public sealed class LightBeamCone : MonoBehaviour
    {
        public const string ShaderName = "AGVS/LightBeam";

        [Tooltip("Material dùng shader AGVS/LightBeam (để trống: tự tạo từ shader lúc chạy)")]
        [SerializeField] private Material _material;
        [Tooltip("Chiều dài vệt sáng so với tầm chiếu của Light")]
        [SerializeField, Range(0.1f, 1f)] private float _lengthOfRange = 0.45f;
        [Tooltip("Độ mở nón so với góc Spot (lõi sáng hẹp hơn quầng ngoài)")]
        [SerializeField, Range(0.2f, 1f)] private float _angleOfSpot = 0.5f;
        [Tooltip("Bán kính đầu nón tại mặt kính đèn (m)")]
        [SerializeField] private float _startRadius = 0.07f;
        [Tooltip("Độ sáng vệt khi Light ở cường độ chuẩn")]
        [SerializeField, Range(0f, 4f)] private float _strength = 1.2f;
        [Tooltip("Cường độ Light ứng với vệt sáng đủ (0: lấy cường độ lúc khởi động)")]
        [SerializeField] private float _fullIntensity;

        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int IntensityId = Shader.PropertyToID("_Intensity");
        private static Material _sharedFallback;

        private Light _light;
        private MeshRenderer _renderer;
        private MaterialPropertyBlock _block;
        private float _builtRange, _builtAngle;

        public float Strength => _strength;
        public float LengthOfRange => _lengthOfRange;
        public float AngleOfSpot => _angleOfSpot;
        public Material Material => _material;

        public void Configure(Material material, float strength, float lengthOfRange, float angleOfSpot)
        {
            _material = material;
            _strength = strength;
            _lengthOfRange = lengthOfRange;
            _angleOfSpot = angleOfSpot;
            if (_renderer != null) Rebuild();
        }

        private void Awake()
        {
            _light = GetComponent<Light>();
            if (_fullIntensity <= 0f) _fullIntensity = _light.intensity > 0.01f ? _light.intensity : 6f;
            var mat = _material != null ? _material : Fallback();
            if (mat == null) { enabled = false; return; }

            var go = new GameObject("BeamCone");
            go.layer = gameObject.layer;
            go.transform.SetParent(transform, false);
            // Light có thể nằm dưới object tỉ lệ khác 1 (mesh xe lưu tỉ lệ nhỏ) → bù để nón đo bằng mét
            var s = transform.lossyScale;
            go.transform.localScale = new Vector3(1f / Mathf.Max(1e-4f, Mathf.Abs(s.x)), 1f / Mathf.Max(1e-4f, Mathf.Abs(s.y)), 1f / Mathf.Max(1e-4f, Mathf.Abs(s.z)));
            go.AddComponent<MeshFilter>();
            _renderer = go.AddComponent<MeshRenderer>();
            _renderer.sharedMaterial = mat;
            _renderer.shadowCastingMode = ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
            _renderer.lightProbeUsage = LightProbeUsage.Off;
            _renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            _block = new MaterialPropertyBlock();
            Rebuild();
            LateUpdate();
        }

        private static Material Fallback()
        {
            if (_sharedFallback != null) return _sharedFallback;
            var shader = Shader.Find(ShaderName);
            if (shader == null) return null;
            _sharedFallback = new Material(shader) { name = "M_VFX_LightBeam (runtime)" };
            return _sharedFallback;
        }

        private void Rebuild()
        {
            _builtRange = _light.range;
            _builtAngle = _light.spotAngle;
            var length = Mathf.Max(0.5f, _light.range * _lengthOfRange);
            var half = _light.type == LightType.Spot ? _light.spotAngle * 0.5f * _angleOfSpot : 20f;
            var endRadius = _startRadius + Mathf.Tan(half * Mathf.Deg2Rad) * length;
            var filter = _renderer.GetComponent<MeshFilter>();
            if (filter.sharedMesh != null) Destroy(filter.sharedMesh);
            filter.sharedMesh = BuildCone(_startRadius, endRadius, length, 28, 10);
        }

        /// <summary>Nón cụt hở hai đầu dọc +Z: uv.y = 0 ở đầu đèn → 1 ở cuối, pháp tuyến hướng ra ngoài thân nón.</summary>
        internal static Mesh BuildCone(float r0, float r1, float length, int sides, int rings)
        {
            var verts = new Vector3[(sides + 1) * (rings + 1)];
            var normals = new Vector3[verts.Length];
            var uvs = new Vector2[verts.Length];
            var slope = (r1 - r0) / length;
            for (var r = 0; r <= rings; r++)
            {
                var v = (float)r / rings;
                var z = v * length;
                var radius = Mathf.Lerp(r0, r1, v);
                for (var i = 0; i <= sides; i++)
                {
                    var a = (float)i / sides * Mathf.PI * 2f;
                    var dir = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
                    var k = r * (sides + 1) + i;
                    verts[k] = dir * radius + Vector3.forward * z;
                    normals[k] = (dir - Vector3.forward * slope).normalized;
                    uvs[k] = new Vector2((float)i / sides, v);
                }
            }
            var tris = new int[sides * rings * 6];
            var t = 0;
            for (var r = 0; r < rings; r++)
            for (var i = 0; i < sides; i++)
            {
                var a = r * (sides + 1) + i;
                var b = a + sides + 1;
                tris[t++] = a; tris[t++] = b; tris[t++] = a + 1;
                tris[t++] = a + 1; tris[t++] = b; tris[t++] = b + 1;
            }
            var mesh = new Mesh { name = "LightBeamCone", vertices = verts, normals = normals, uv = uvs, triangles = tris };
            mesh.RecalculateBounds();
            return mesh;
        }

        private void LateUpdate()
        {
            if (_renderer == null) return;
            if (!Mathf.Approximately(_builtRange, _light.range) || !Mathf.Approximately(_builtAngle, _light.spotAngle)) Rebuild();
            var k = _light.enabled ? Mathf.Clamp01(_light.intensity / _fullIntensity) : 0f;
            _renderer.enabled = k > 0.001f;
            if (!_renderer.enabled) return;
            _renderer.GetPropertyBlock(_block);
            _block.SetColor(ColorId, _light.color);
            _block.SetFloat(IntensityId, _strength * k);
            _renderer.SetPropertyBlock(_block);
        }

        private void OnDestroy()
        {
            if (_renderer != null)
            {
                var filter = _renderer.GetComponent<MeshFilter>();
                if (filter != null && filter.sharedMesh != null) Destroy(filter.sharedMesh);
            }
        }
    }
}
