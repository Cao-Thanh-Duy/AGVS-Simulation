using UnityEngine;
using UnityEngine.Rendering;

namespace AGVS.Vehicles
{
    /// <summary>
    /// Gương phẳng phản chiếu thật cho camera chính: mỗi khung hình đặt một camera đối xứng qua mặt gương, render vào
    /// RenderTexture rồi shader <c>AGVS/PlanarMirror</c> lấy mẫu theo toạ độ màn hình. Chỉ render khi gương đang hiện
    /// trên màn hình, camera ở phía trước mặt gương và trong khoảng cách tối đa.
    /// Mặt phẳng gương được tính sẵn ở Editor (mesh FBX không bật Read/Write nên lúc chạy không đọc được đỉnh).
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    [DefaultExecutionOrder(1000)] // sau khi camera người chơi đã di chuyển trong LateUpdate
    public sealed class PlanarMirror : MonoBehaviour
    {
        private static readonly int ReflectionTexId = Shader.PropertyToID("_ReflectionTex");
        private static readonly int UsePlanarId = Shader.PropertyToID("_UsePlanar");

        [Tooltip("Vị trí material mặt gương trong Renderer (mesh có cả vỏ gương)")]
        [SerializeField] private int _materialIndex;
        [Tooltip("Một điểm trên mặt gương (toạ độ cục bộ)")]
        [SerializeField] private Vector3 _planePointLocal;
        [Tooltip("Pháp tuyến mặt gương, hướng về phía người nhìn (toạ độ cục bộ)")]
        [SerializeField] private Vector3 _planeNormalLocal = Vector3.forward;
        [Tooltip("Độ phân giải ảnh phản chiếu so với màn hình")]
        [SerializeField, Range(0.25f, 1f)] private float _resolutionScale = 0.5f;
        [Tooltip("Không cập nhật khi camera xa gương hơn (m)")]
        [SerializeField] private float _maxDistance = 25f;
        [Tooltip("Dương: đẩy mặt cắt vào trong gương để không cắt mất vật sát mặt gương. Âm: đẩy ra phía người nhìn để bỏ vỏ gương khi pháp tuyến đã chỉnh lệch mesh (m)")]
        [SerializeField] private float _clipOffset = 0.005f;

        private Renderer _renderer;
        private Material _material;
        private Camera _reflectionCamera;
        private RenderTexture _texture;

        public void Setup(int materialIndex, Vector3 planePointLocal, Vector3 planeNormalLocal, float clipOffset = 0.005f)
        {
            _materialIndex = materialIndex;
            _planePointLocal = planePointLocal;
            _planeNormalLocal = planeNormalLocal.normalized;
            _clipOffset = clipOffset;
        }

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            _material = _renderer.materials[_materialIndex]; // bản sao riêng: mỗi gương một ảnh phản chiếu
        }

        private void OnDisable()
        {
            if (_material != null) _material.SetFloat(UsePlanarId, 0f);
            if (_reflectionCamera != null) Destroy(_reflectionCamera.gameObject);
            if (_texture != null) { _texture.Release(); Destroy(_texture); }
            _reflectionCamera = null;
            _texture = null;
        }

        private void LateUpdate()
        {
            var cam = Camera.main;
            if (cam == null || !_renderer.isVisible) return;

            var p = transform.TransformPoint(_planePointLocal);
            var n = transform.TransformDirection(_planeNormalLocal).normalized;
            var toCam = cam.transform.position - p;
            if (Vector3.Dot(toCam, n) <= 0f || toCam.sqrMagnitude > _maxDistance * _maxDistance) return; // sau lưng gương / quá xa

            EnsureTargets(cam);
            var reflection = ReflectionMatrix(new Vector4(n.x, n.y, n.z, -Vector3.Dot(n, p)));

            _reflectionCamera.CopyFrom(cam);
            _reflectionCamera.enabled = false;
            _reflectionCamera.targetTexture = _texture;
            _reflectionCamera.worldToCameraMatrix = cam.worldToCameraMatrix * reflection;
            _reflectionCamera.transform.position = reflection.MultiplyPoint(cam.transform.position);
            // Mặt cắt xiên trùng mặt gương: bỏ mọi thứ nằm sau gương.
            _reflectionCamera.projectionMatrix = cam.CalculateObliqueMatrix(CameraSpacePlane(_reflectionCamera.worldToCameraMatrix, p, n));

            var request = new RenderPipeline.StandardRequest { destination = _texture };
            if (!RenderPipeline.SupportsRenderRequest(_reflectionCamera, request)) return;

            _material.SetFloat(UsePlanarId, 0f); // không lấy mẫu chính ảnh đang được render vào
            GL.invertCulling = true;             // ma trận phản chiếu đảo chiều mặt tam giác
            RenderPipeline.SubmitRenderRequest(_reflectionCamera, request);
            GL.invertCulling = false;
            _material.SetTexture(ReflectionTexId, _texture);
            _material.SetFloat(UsePlanarId, 1f);
        }

        private void EnsureTargets(Camera cam)
        {
            int w = Mathf.Max(64, Mathf.RoundToInt(cam.pixelWidth * _resolutionScale));
            int h = Mathf.Max(64, Mathf.RoundToInt(cam.pixelHeight * _resolutionScale));
            if (_texture == null || _texture.width != w || _texture.height != h)
            {
                if (_texture != null) { _texture.Release(); Destroy(_texture); }
                _texture = new RenderTexture(w, h, 24, cam.allowHDR ? RenderTextureFormat.DefaultHDR : RenderTextureFormat.Default)
                {
                    name = $"MirrorRT_{name}"
                };
            }
            if (_reflectionCamera == null)
            {
                var go = new GameObject($"MirrorCamera_{name}") { hideFlags = HideFlags.HideAndDontSave };
                _reflectionCamera = go.AddComponent<Camera>();
                _reflectionCamera.enabled = false;
            }
        }

        private Vector4 CameraSpacePlane(Matrix4x4 worldToCamera, Vector3 point, Vector3 normal)
        {
            var cp = worldToCamera.MultiplyPoint(point - normal * _clipOffset);
            var cn = worldToCamera.MultiplyVector(normal).normalized;
            return new Vector4(cn.x, cn.y, cn.z, -Vector3.Dot(cp, cn));
        }

        /// <summary>Ma trận đối xứng qua mặt phẳng ax+by+cz+d=0 (a,b,c đã chuẩn hoá).</summary>
        private static Matrix4x4 ReflectionMatrix(Vector4 plane)
        {
            var m = Matrix4x4.identity;
            m.m00 = 1f - 2f * plane.x * plane.x; m.m01 = -2f * plane.x * plane.y; m.m02 = -2f * plane.x * plane.z; m.m03 = -2f * plane.w * plane.x;
            m.m10 = -2f * plane.y * plane.x; m.m11 = 1f - 2f * plane.y * plane.y; m.m12 = -2f * plane.y * plane.z; m.m13 = -2f * plane.w * plane.y;
            m.m20 = -2f * plane.z * plane.x; m.m21 = -2f * plane.z * plane.y; m.m22 = 1f - 2f * plane.z * plane.z; m.m23 = -2f * plane.w * plane.z;
            return m;
        }
    }
}
