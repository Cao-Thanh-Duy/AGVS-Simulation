using UnityEngine;
using UnityEngine.InputSystem;

namespace AGVS.Training
{
    /// <summary>
    /// Camera chế độ xem 360°: giữ chuột (trái hoặc phải) kéo để xoay, cuộn để phóng to/thu nhỏ.
    /// - Ngoại thất: xoay quanh một điểm (tâm xe hoặc bộ phận đang chọn), giữ khoảng cách.
    /// - Cabin: camera đứng tại mắt người lái, kéo chuột để nhìn quanh, cuộn để đổi góc nhìn (zoom).
    /// Mọi giá trị đi tới đích theo hàm mũ (mượt, không phụ thuộc FPS). Không chạm/kéo một lúc thì tự xoay chậm.
    /// Không tự đọc cú click: ExploreController hỏi <see cref="WasClick"/> để biết nhả chuột là bấm hay là kéo.
    /// </summary>
    public sealed class OrbitCameraController : MonoBehaviour
    {
        public enum Mode { Orbit, Look }

        [Tooltip("Độ nhạy kéo (độ / pixel)")]
        [SerializeField] private float _dragSensitivity = 0.22f;
        [Tooltip("Độ mượt (lớn = bám nhanh hơn)")]
        [SerializeField] private float _sharpness = 9f;
        [Tooltip("Khoảng cách gần nhất / xa nhất khi xoay quanh xe (m)")]
        [SerializeField] private Vector2 _distanceRange = new(1.2f, 14f);
        [Tooltip("Giới hạn góc ngẩng (độ)")]
        [SerializeField] private Vector2 _pitchRange = new(-8f, 75f);
        [Tooltip("Tốc độ tự xoay khi để yên (độ/giây), 0 = tắt")]
        [SerializeField] private float _idleSpinSpeed = 5f;
        [Tooltip("Để yên bao lâu thì bắt đầu tự xoay (giây)")]
        [SerializeField] private float _idleDelay = 8f;
        [Tooltip("Mặt sàn: camera không xuống thấp hơn độ cao này (m)")]
        [SerializeField] private float _minHeight = 0.25f;

        private const float ClickPixels = 6f;
        private Camera _camera;
        private Mode _mode;
        private Vector3 _pivot, _pivotTarget;
        private float _yaw, _yawTarget, _pitch, _pitchTarget, _distance, _distanceTarget;
        private float _fov, _fovTarget = 50f;
        private Vector2 _yawLimit = new(-360f, 360f);
        private float _yawCenter;
        private Vector2 _pitchLimits = new(-8f, 75f);
        private bool _dragging;
        private Vector2 _pressPos;
        private float _dragTravel;
        private float _lastInput;
        private bool _clickReleased;
        private OrbitSettings _settings = new();

        public bool IsDragging => _dragging && _dragTravel > ClickPixels;
        public Mode CurrentMode => _mode;
        /// <summary>True đúng khung hình nhả chuột trái mà gần như không kéo → coi là bấm chọn.</summary>
        public bool WasClick => _clickReleased;
        /// <summary>Có tương tác chuột trong khung hình này không (để ẩn gợi ý).</summary>
        public float IdleSeconds => Time.unscaledTime - _lastInput;
        /// <summary>Cho phép tự xoay chậm khi để yên (tắt trong lúc "Xem hoạt động" — camera đứng ở góc demo chọn).</summary>
        public bool AutoSpin
        {
            get => _autoSpin;
            set
            {
                _autoSpin = value;
                _lastInput = Time.unscaledTime; // bật lại thì đợi đủ thời gian để yên mới xoay
            }
        }
        private bool _autoSpin = true;

        /// <summary>Cài đặt chuột (đảo trục Y, tốc độ zoom) — ExploreController gán bản đọc từ PlayerPrefs.</summary>
        public OrbitSettings Settings
        {
            get => _settings;
            set => _settings = value ?? new OrbitSettings();
        }

        public void Bind(Camera cam)
        {
            _camera = cam;
            _fov = _fovTarget = cam.fieldOfView;
        }

        /// <summary>Bắt đầu xoay quanh điểm pivot, nhìn theo hướng forward từ khoảng cách cho trước. snap = nhảy ngay.</summary>
        public void BeginOrbit(Vector3 pivot, Vector3 forward, float distance, bool snap)
        {
            _mode = Mode.Orbit;
            _pitchLimits = _pitchRange;
            _yawLimit = new Vector2(-100000f, 100000f);
            SetTargets(pivot, forward, distance);
            _fovTarget = 45f;
            if (snap) Snap();
        }

        /// <summary>Đứng tại mắt và nhìn quanh trong giới hạn ±yawLimit quanh hướng forward.</summary>
        public void BeginLook(Vector3 eye, Vector3 forward, float yawLimit, bool snap)
        {
            _mode = Mode.Look;
            _pitchLimits = new Vector2(-55f, 70f);
            SetTargets(eye, forward, 0f);
            // giới hạn quanh góc đã "mở cuộn" theo _yaw (có thể ngoài −180..180 sau khi xoay 360°); lấy atan2 thô thì
            // xe quay đầu về −Z (yaw ±180) bị kẹp lệch, camera trong cabin nhìn ra phía sau
            _yawCenter = _yawTarget;
            _yawLimit = new Vector2(_yawCenter - yawLimit, _yawCenter + yawLimit);
            _fovTarget = 62f;
            if (snap) Snap();
        }

        /// <summary>Chế độ cabin: đưa camera tới điểm nhìn (không bị che) và hướng về bộ phận.</summary>
        public void FocusFrom(Vector3 viewPoint, Vector3 center, float radius)
        {
            _pivotTarget = viewPoint;
            _distanceTarget = 0f;
            var dir = center - viewPoint;
            SetAngles(dir);
            _fovTarget = Mathf.Clamp(2f * Mathf.Atan(radius * 1.8f / Mathf.Max(dir.magnitude, 0.05f)) * Mathf.Rad2Deg, 30f, 70f);
            _lastInput = Time.unscaledTime;
        }

        /// <summary>Đưa camera tới nhìn bộ phận (chế độ ngoại thất: xoay quanh bộ phận; cabin: quay đầu nhìn về nó).</summary>
        public void Focus(Vector3 center, Vector3 viewDirection, float radius)
        {
            if (_mode == Mode.Look)
            {
                var dir = center - _pivotTarget;
                SetAngles(dir);
                _fovTarget = Mathf.Clamp(Mathf.Atan2(radius * 2.4f, dir.magnitude) * Mathf.Rad2Deg * 2f, 22f, 62f);
                return;
            }
            var distance = Mathf.Clamp(radius * 1.8f / Mathf.Tan(_fovTarget * 0.5f * Mathf.Deg2Rad), _distanceRange.x, _distanceRange.y);
            // giữ hướng nhìn hiện tại nếu gần đúng, tránh camera quay vòng lớn mỗi lần chọn bộ phận cạnh nhau
            var current = Quaternion.Euler(_pitchTarget, _yawTarget, 0f) * Vector3.forward;
            var dirWanted = Vector3.Dot(current, viewDirection) > 0.55f ? Vector3.Slerp(current, viewDirection, 0.35f) : viewDirection;
            SetTargets(center, dirWanted, distance);
            _lastInput = Time.unscaledTime;
        }

        public void Snap()
        {
            _pivot = _pivotTarget;
            _yaw = _yawTarget;
            _pitch = _pitchTarget;
            _distance = _distanceTarget;
            _fov = _fovTarget;
            Apply();
        }

        /// <summary>Vị trí/hướng camera mà bộ điều khiển sẽ đưa tới (để chuyển cảnh mượt từ góc nhìn khác).</summary>
        public void GetTargetPose(out Vector3 position, out Quaternion rotation, out float fov)
        {
            rotation = Quaternion.Euler(_pitchTarget, _yawTarget, 0f);
            position = _pivotTarget - rotation * Vector3.forward * _distanceTarget;
            fov = _fovTarget;
        }

        private void SetTargets(Vector3 pivot, Vector3 forward, float distance)
        {
            _pivotTarget = pivot;
            _distanceTarget = distance;
            SetAngles(forward);
            // xoay đường ngắn nhất về góc mới
            _yawTarget = _yaw + Mathf.DeltaAngle(_yaw, _yawTarget);
        }

        private void SetAngles(Vector3 forward)
        {
            if (forward.sqrMagnitude < 1e-6f) forward = Vector3.forward;
            forward.Normalize();
            _yawTarget = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
            _yawTarget = _yaw + Mathf.DeltaAngle(_yaw, _yawTarget);
            _pitchTarget = Mathf.Clamp(-Mathf.Asin(forward.y) * Mathf.Rad2Deg, _pitchLimits.x, _pitchLimits.y);
        }

        /// <summary>Gọi mỗi khung hình khi chế độ 360° đang bật. allowInput = false khi chuột đang trên UI.</summary>
        public void Tick(bool allowInput)
        {
            if (_camera == null) return;
            _clickReleased = false;
            var mouse = Mouse.current;
            if (mouse != null)
            {
                var anyDown = mouse.leftButton.isPressed || mouse.rightButton.isPressed;
                if (!_dragging && allowInput && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame))
                {
                    _dragging = true;
                    _pressPos = mouse.position.ReadValue();
                    _dragTravel = 0f;
                }
                if (_dragging)
                {
                    var delta = mouse.delta.ReadValue();
                    _dragTravel = Mathf.Max(_dragTravel, (mouse.position.ReadValue() - _pressPos).magnitude);
                    if (_dragTravel > ClickPixels)
                    {
                        // ngoại thất: kéo sang phải thì xe quay sang phải (camera đi ngược lại), kéo xuống thì nhìn từ cao;
                        // cabin: hướng nhìn đi theo chuột như góc nhìn thứ nhất
                        var sign = _mode == Mode.Look ? 1f : -1f;
                        _yawTarget += delta.x * _dragSensitivity * sign * _settings.YawSign;
                        _pitchTarget = Mathf.Clamp(_pitchTarget - delta.y * _dragSensitivity, _pitchLimits.x, _pitchLimits.y);
                        _lastInput = Time.unscaledTime;
                    }
                    if (!anyDown)
                    {
                        _clickReleased = _dragTravel <= ClickPixels && mouse.leftButton.wasReleasedThisFrame;
                        _dragging = false;
                    }
                }
                var scroll = allowInput ? mouse.scroll.ReadValue().y : 0f;
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    var steps = Mathf.Sign(scroll) * Mathf.Min(Mathf.Abs(scroll) / 120f, 3f);
                    if (steps == 0f) steps = Mathf.Sign(scroll);
                    steps = _settings.ScaleZoomSteps(steps);
                    if (_mode == Mode.Orbit) _distanceTarget = Mathf.Clamp(_distanceTarget * Mathf.Pow(0.88f, steps), _distanceRange.x, _distanceRange.y);
                    else _fovTarget = Mathf.Clamp(_fovTarget * Mathf.Pow(0.9f, steps), 22f, 70f);
                    _lastInput = Time.unscaledTime;
                }
            }

            if (_mode == Mode.Orbit && AutoSpin && _idleSpinSpeed > 0f && IdleSeconds > _idleDelay)
                _yawTarget += _idleSpinSpeed * Time.unscaledDeltaTime;
            if (_mode == Mode.Look) _yawTarget = Mathf.Clamp(_yawTarget, _yawLimit.x, _yawLimit.y);

            var k = 1f - Mathf.Exp(-_sharpness * Time.unscaledDeltaTime);
            _pivot = Vector3.Lerp(_pivot, _pivotTarget, k);
            _yaw = Mathf.Lerp(_yaw, _yawTarget, k);
            _pitch = Mathf.Lerp(_pitch, _pitchTarget, k);
            _distance = Mathf.Lerp(_distance, _distanceTarget, k);
            _fov = Mathf.Lerp(_fov, _fovTarget, k);
            Apply();
        }

        private void Apply()
        {
            var rot = Quaternion.Euler(_pitch, _yaw, 0f);
            var pos = _pivot - rot * Vector3.forward * _distance;
            if (_mode == Mode.Orbit && pos.y < _minHeight) pos.y = _minHeight;
            _camera.transform.SetPositionAndRotation(pos, rot);
            _camera.fieldOfView = _fov;
        }
    }
}
