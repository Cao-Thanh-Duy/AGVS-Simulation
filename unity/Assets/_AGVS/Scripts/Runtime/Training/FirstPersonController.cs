using UnityEngine;
using UnityEngine.InputSystem;

namespace AGVS.Training
{
    /// <summary>
    /// Camera góc nhìn thứ nhất, không có nhân vật: WASD di chuyển, Shift đi nhanh, chuột nhìn.
    /// Khi ngồi ghế lái: camera gắn vào điểm ngồi, chỉ xoay nhìn, F hoặc tay nắm cửa để ra.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonController : MonoBehaviour
    {
        public static FirstPersonController Instance { get; private set; }

        [Tooltip("Transform chứa Camera (con của Player)")]
        [SerializeField] private Transform _cameraPivot;
        [Tooltip("Chiều cao mắt khi đứng (m)")]
        [SerializeField] private float _eyeHeight = 1.65f;
        [Tooltip("Tốc độ đi bộ (m/s)")]
        [SerializeField] private float _walkSpeed = 3.5f;
        [Tooltip("Tốc độ khi giữ Shift (m/s)")]
        [SerializeField] private float _runSpeed = 6.5f;
        [Tooltip("Độ nhạy chuột (độ / pixel)")]
        [SerializeField] private float _mouseSensitivity = 0.12f;
        [Tooltip("Góc quay đầu tối đa sang hai bên khi ngồi ghế lái")]
        [SerializeField] private float _seatedYawLimit = 120f;
        [Tooltip("Tự xử lý phím F để ra khỏi ghế. Tắt khi cảnh có bộ điều khiển riêng (vd. ExploreController làm hiệu ứng chuyển cảnh)")]
        [SerializeField] private bool _handleExitKey = true;

        private const float Gravity = -20f;
        private CharacterController _controller;
        private float _yaw;
        private float _pitch;
        private float _verticalSpeed;
        private Transform _exitPoint;
        private bool _standalone;
        private Camera _cam;
        private float _baseFov = 62f;
        private readonly FreeZoom _zoom = new();

        public bool Seated { get; private set; }

        /// <summary>Do TrainingUI bật khi đang mở bảng / tạm dừng: khoá di chuyển và nhìn.</summary>
        public bool InputBlocked { get; set; }

        /// <summary>Chỉ khoá nhìn (chuột), vẫn đi được — giữ Alt để hiện con trỏ chuột ở chế độ Khám phá tự do.</summary>
        public bool LookBlocked { get; set; }

        /// <summary>Hệ số độ nhạy chuột (phóng to ×n thì đặt 1/n để nhìn không bị giật).</summary>
        public float LookScale { get; set; } = 1f;

        public void Setup(Transform cameraPivot) => _cameraPivot = cameraPivot;

        /// <summary>Đặt thông số di chuyển (builder cảnh dùng): tốc độ đi, chạy, chiều cao mắt, có tự xử lý phím F không.</summary>
        public void Configure(float walkSpeed, float runSpeed, float eyeHeight, bool handleExitKey)
        {
            _walkSpeed = walkSpeed;
            _runSpeed = runSpeed;
            _eyeHeight = eyeHeight;
            _handleExitKey = handleExitKey;
        }

        public Transform CameraPivot => _cameraPivot;
        public float EyeHeight => _eyeHeight;

        private void Awake()
        {
            Instance = this;
            _controller = GetComponent<CharacterController>();
            _yaw = transform.eulerAngles.y;
            if (_cameraPivot != null) _pitch = _cameraPivot.localEulerAngles.x > 180f ? _cameraPivot.localEulerAngles.x - 360f : _cameraPivot.localEulerAngles.x;
        }

        private void Start()
        {
            _standalone = FindAnyObjectByType<ExploreController>() == null && FindAnyObjectByType<TrainingUI>() == null;
            if (_standalone)
            {
                _cam = _cameraPivot != null ? _cameraPivot.GetComponent<Camera>() : GetComponentInChildren<Camera>();
                if (_cam != null) _baseFov = _cam.fieldOfView;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            if (InputBlocked) return;
            var mouse = Mouse.current;
            var keyboard = Keyboard.current;

            if (_standalone)
            {
                bool altHeld = keyboard != null && (keyboard.leftAltKey.isPressed || keyboard.rightAltKey.isPressed);
                if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
                else if (altHeld)
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
                else if (mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
                LookBlocked = Cursor.lockState != CursorLockMode.Locked;

                if (mouse != null && _cam != null)
                {
                    var notches = FreeZoom.Notches(mouse.scroll.ReadValue().y);
                    if (_zoom.Step(notches)) LookScale = 1f / _zoom.Level;
                    var targetFov = FreeZoom.Fov(_baseFov, _zoom.Level);
                    _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, targetFov, 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime));
                }
            }

            if (mouse != null && !LookBlocked)
            {
                var delta = mouse.delta.ReadValue() * (_mouseSensitivity * LookScale);
                _yaw += delta.x;
                _pitch = Mathf.Clamp(_pitch - delta.y, -85f, 85f);
            }

            if (Seated)
            {
                _yaw = Mathf.Clamp(_yaw, -_seatedYawLimit, _seatedYawLimit);
                _cameraPivot.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
                if (_handleExitKey && keyboard != null && keyboard.fKey.wasPressedThisFrame) ExitSeat();
                return;
            }

            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
            _cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);

            var move = Vector2.zero;
            var running = false;
            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed) move.y += 1f;
                if (keyboard.sKey.isPressed) move.y -= 1f;
                if (keyboard.dKey.isPressed) move.x += 1f;
                if (keyboard.aKey.isPressed) move.x -= 1f;
                running = keyboard.leftShiftKey.isPressed;
            }

            var speed = running ? _runSpeed : _walkSpeed;
            var horizontal = (transform.forward * move.y + transform.right * move.x).normalized * speed;
            // Giữ nhẹ xuống đất khi đang chạm để không "nảy" ở mép bậc.
            _verticalSpeed = _controller.isGrounded ? -2f : _verticalSpeed + Gravity * Time.deltaTime;
            _controller.Move((horizontal + Vector3.up * _verticalSpeed) * Time.deltaTime);
        }

        /// <summary>Quay đầu nhìn thẳng vào một điểm (kịch bản / test); khi ngồi vẫn bị giới hạn góc quay đầu.</summary>
        public void LookAt(Vector3 worldPoint)
        {
            var dir = worldPoint - _cameraPivot.position;
            if (dir.sqrMagnitude < 1e-6f) return;
            var local = Seated ? _cameraPivot.parent.InverseTransformDirection(dir.normalized) : dir.normalized;
            _yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
            _pitch = Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(local.y, -1f, 1f)) * Mathf.Rad2Deg, -85f, 85f);
            if (Seated)
            {
                _yaw = Mathf.Clamp(_yaw, -_seatedYawLimit, _seatedYawLimit);
                _cameraPivot.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
            }
            else
            {
                transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
                _cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }
        }

        public void EnterSeat(Transform seatAnchor, Transform exitPoint)
        {
            if (Seated || seatAnchor == null) return;
            Seated = true;
            _exitPoint = exitPoint;
            _controller.enabled = false;
            _cameraPivot.SetParent(seatAnchor, false);
            _cameraPivot.localPosition = Vector3.zero;
            _yaw = 0f;
            _pitch = 8f;
            _cameraPivot.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);
            if (TrainingUI.Instance != null) TrainingUI.Instance.Toast("Đã ngồi vào ghế lái. Nhìn vào bảng đồng hồ để mở bảng điều khiển. Bấm F để ra.", false);
        }

        /// <summary>Ra khỏi ghế, đứng ở <paramref name="exitPoint"/> (vd. trước cửa vừa đi ra) thay cho chỗ đã gán lúc vào.</summary>
        public void ExitSeat(Transform exitPoint)
        {
            if (exitPoint != null) _exitPoint = exitPoint;
            ExitSeat();
        }

        public void ExitSeat()
        {
            if (!Seated) return;
            Seated = false;
            _cameraPivot.SetParent(transform, false);
            _cameraPivot.localPosition = new Vector3(0f, _eyeHeight, 0f);
            if (_exitPoint != null)
            {
                transform.SetPositionAndRotation(_exitPoint.position, Quaternion.Euler(0f, _exitPoint.eulerAngles.y, 0f));
                _yaw = _exitPoint.eulerAngles.y;
            }
            _pitch = 0f;
            _controller.enabled = true;
        }
    }
}
