using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Ảnh xem trước của bộ phận cho thẻ thông tin và dải ảnh nhỏ ở chế độ 360°: một camera ẩn chụp bộ phận ngay trên
    /// mô hình (đúng bối cảnh trong xưởng) vào RenderTexture. Chụp lười, mỗi khung hình tối đa một ảnh để không giật;
    /// ảnh đã chụp được giữ lại. Giảng viên gán ảnh thật vào PartInfo.Image thì dùng ảnh đó.
    /// </summary>
    public sealed class PartPreviewRenderer : MonoBehaviour
    {
        [Tooltip("Kích thước ảnh (px)")]
        [SerializeField] private Vector2Int _size = new(640, 360);
        [Tooltip("Góc nhìn dọc của camera chụp")]
        [SerializeField] private float _fieldOfView = 32f;

        private readonly Dictionary<VehiclePart, RenderTexture> _cache = new();
        private readonly Queue<VehiclePart> _queue = new();
        private Camera _camera;

        /// <summary>Ảnh của bộ phận; null nếu chưa chụp xong (gọi lại ở khung hình sau).</summary>
        public Texture Get(VehiclePart part)
        {
            if (part == null) return null;
            if (_cache.TryGetValue(part, out var rt) && rt != null) return rt;
            if (!_queue.Contains(part)) _queue.Enqueue(part);
            return null;
        }

        /// <summary>Chụp ngay (dùng cho thẻ vừa mở, không chờ hàng đợi).</summary>
        public Texture GetNow(VehiclePart part)
        {
            if (part == null) return null;
            if (!_cache.TryGetValue(part, out var rt) || rt == null) rt = Render(part);
            return rt;
        }

        private void LateUpdate()
        {
            while (_queue.Count > 0)
            {
                var part = _queue.Dequeue();
                if (part == null || (_cache.TryGetValue(part, out var rt) && rt != null)) continue;
                Render(part);
                break;
            }
        }

        private RenderTexture Render(VehiclePart part)
        {
            EnsureCamera();
            var rt = new RenderTexture(_size.x, _size.y, 24, RenderTextureFormat.ARGB32) { name = "Preview_" + part.Id, antiAliasing = 4 };
            rt.Create();
            var dir = part.ViewDirection;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            // lùi đủ xa để bộ phận chiếm ~60% khung hình; bộ phận rất nhỏ (công tắc) vẫn giữ tối thiểu 25 cm
            var distance = Mathf.Max(part.Radius * 1.25f / Mathf.Tan(_fieldOfView * 0.5f * Mathf.Deg2Rad), 0.25f);
            if (part.PreviewMaxDistance > 0f) distance = Mathf.Min(distance, part.PreviewMaxDistance);
            var center = part.Center;
            if (part.HasViewPoint)
            {
                // bộ phận trong cabin: đứng ở điểm nhìn đã dò, chỉnh góc nhìn cho bộ phận chiếm ~60% khung
                var from = part.ViewPoint;
                distance = Vector3.Distance(from, center);
                dir = (center - from) / Mathf.Max(distance, 1e-3f);
                _camera.fieldOfView = Mathf.Clamp(2f * Mathf.Atan(part.Radius * 1.6f / distance) * Mathf.Rad2Deg, 24f, 75f);
            }
            else _camera.fieldOfView = _fieldOfView;
            _camera.transform.position = center - dir * distance;
            _camera.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
            _camera.nearClipPlane = Mathf.Clamp(distance * 0.05f, 0.01f, 0.3f);
            _camera.targetTexture = rt;
            _camera.Render();
            _camera.targetTexture = null;
            _cache[part] = rt;
            return rt;
        }

        private void EnsureCamera()
        {
            if (_camera != null) return;
            var go = new GameObject("PreviewCamera");
            go.transform.SetParent(transform, false);
            _camera = go.AddComponent<Camera>();
            _camera.enabled = false;
            _camera.fieldOfView = _fieldOfView;
            _camera.farClipPlane = 120f;
            _camera.clearFlags = CameraClearFlags.Skybox;
            var main = Camera.main;
            if (main != null)
            {
                _camera.cullingMask = main.cullingMask;
                _camera.allowHDR = main.allowHDR;
            }
        }

        private void OnDestroy()
        {
            foreach (var rt in _cache.Values)
                if (rt != null) rt.Release();
            _cache.Clear();
        }
    }
}
