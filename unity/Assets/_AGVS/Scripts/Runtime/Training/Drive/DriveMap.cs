using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>
    /// Minimap tròn góc trên phải (bám xe, có quạt hướng nhìn của camera) và bản đồ lớn (phím M): một camera trực giao nhìn thẳng xuống, render vào texture rồi
    /// hiện qua RawImage. Bắc lên trên, mũi tên chỉ hướng xe. Mỗi vài khung hình mới render một lần để đỡ tốn.
    /// </summary>
    public sealed class DriveMap : MonoBehaviour
    {
        /// <summary>Góc mở của quạt hướng nhìn trên minimap, độ.</summary>
        public const float ViewAngle = 70f;
        private const float CameraHeight = 300f;
        private const int TextureSize = 768, RenderEvery = 3;

        [SerializeField] private Transform _vehicle;
        [SerializeField] private RawImage _mini, _full;
        [SerializeField] private RectTransform _miniArrow, _fullArrow, _viewCone;
        [SerializeField] private GameObject[] _miniParts = new GameObject[0];
        [SerializeField] private GameObject _fullPanel;
        [SerializeField] private InputActionAsset _actions;
        [SerializeField] private float _miniSize = 70f;
        [Tooltip("Tâm bản đồ lớn, x và z theo mét")]
        [SerializeField] private Vector2 _fullCenter = new(250f, 150f);
        [SerializeField] private float _fullSize = 340f;

        private Camera _camera;
        private RenderTexture _texture;
        private InputAction _toggle;
        private int _frame;

        public bool IsFullOpen => _fullPanel != null && _fullPanel.activeSelf;

        public void Setup(Transform vehicle, RawImage mini, RectTransform miniArrow, RectTransform viewCone, RawImage full, RectTransform fullArrow, GameObject fullPanel, GameObject[] miniParts)
        {
            _vehicle = vehicle;
            _mini = mini;
            _miniArrow = miniArrow;
            _viewCone = viewCone;
            _miniParts = miniParts;
            _full = full;
            _fullArrow = fullArrow;
            _fullPanel = fullPanel;
        }

        public void SetActions(InputActionAsset actions) => _actions = actions;

        /// <summary>Đổi đối tượng bản đồ bám theo: xe, hoặc người khi đã xuống xe.</summary>
        public void Follow(Transform target) => _vehicle = target;

        public void Toggle() => _fullPanel.SetActive(!_fullPanel.activeSelf);

        private void Awake()
        {
            if (_actions != null) _toggle = _actions.FindActionMap("Vehicle", true).FindAction("MapToggle", true);
            _texture = new RenderTexture(TextureSize, TextureSize, 16) { name = "DriveMap" };
            var go = new GameObject("MapCamera", typeof(Camera));
            go.transform.SetPositionAndRotation(Vector3.up * CameraHeight, Quaternion.Euler(90f, 0f, 0f));
            _camera = go.GetComponent<Camera>();
            _camera.orthographic = true;
            _camera.nearClipPlane = 1f;
            _camera.farClipPlane = CameraHeight + 10f;
            _camera.targetTexture = _texture;
            _camera.depth = -10f;
            var data = _camera.GetUniversalAdditionalCameraData();
            data.renderShadows = false;
            data.renderPostProcessing = false;
            data.antialiasing = AntialiasingMode.None;
            _mini.texture = _texture;
            _full.texture = _texture;
        }

        private void OnDestroy()
        {
            if (_camera != null) Destroy(_camera.gameObject);
            if (_texture != null) _texture.Release();
        }

        private void LateUpdate()
        {
            if (_vehicle == null) return;
            if (_toggle != null && _toggle.WasPressedThisFrame()) Toggle();
            var open = IsFullOpen;
            var position = _vehicle.position;
            var center = open ? new Vector3(_fullCenter.x, 0f, _fullCenter.y) : position;
            _camera.transform.position = center + Vector3.up * CameraHeight;
            _camera.orthographicSize = open ? _fullSize : _miniSize;
            _camera.enabled = open || ++_frame % RenderEvery == 0;

            var rotation = new Vector3(0f, 0f, 90f - _vehicle.eulerAngles.y); // sprite tam giác chỉ sang phải
            _miniArrow.localEulerAngles = rotation;
            _fullArrow.localEulerAngles = rotation;
            // Bản đồ lớn dùng chung texture nên minimap tạm ẩn cho khỏi lệch tâm
            foreach (var part in _miniParts) part.SetActive(!open);
            var view = Camera.main;
            if (view != null)
                _viewCone.localEulerAngles = new Vector3(0f, 0f, ViewAngle / 2f - view.transform.eulerAngles.y);
            var half = _full.rectTransform.rect.width / 2f;
            _fullArrow.anchoredPosition = new Vector2(position.x - _fullCenter.x, position.z - _fullCenter.y) / _fullSize * half;
        }
    }
}
