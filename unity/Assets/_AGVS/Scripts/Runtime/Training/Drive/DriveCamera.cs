using UnityEngine;
using UnityEngine.InputSystem;

namespace AGVS.Training
{
    /// <summary>
    /// Camera lái xe, phím V đổi góc: bám sau xe · ghế lái · nhìn từ trên. Chuột luôn nhìn quanh kể cả khi đang chạy, thôi
    /// rê chuột thì tự về sau lưng xe; giữ Alt hiện chuột như Khám phá tự do.
    /// </summary>
    public sealed class DriveCamera : MonoBehaviour
    {
        public enum Mode { Chase, Cabin, Top }

        private const float CabinNearClip = 0.03f, OutsideNearClip = 0.1f;
        private const float RecenterDelay = 2f, RecenterSpeed = 2.5f;

        [SerializeField] private Transform _target;
        [SerializeField] private InputActionAsset _actions;
        [Tooltip("Mắt người lái, toạ độ local của xe")]
        [SerializeField] private Vector3 _eyeLocal = new(-0.34f, 1.59f, -0.75f);
        [SerializeField] private float _chaseDistance = 8f;
        [SerializeField] private float _chasePitch = 16f;
        [SerializeField] private float _topHeight = 16f;
        [SerializeField] private float _follow = 10f;
        [SerializeField] private float _lookSensitivity = 0.12f;

        private Camera _camera;
        private Transform _cabin;
        private InputAction _next;
        private float _lookYaw, _lookPitch, _sinceLook;
        private Vector3 _pivot;

        public Mode Current { get; private set; }
        /// <summary>Đang tạm dừng: không đọc chuột, không đổi con trỏ.</summary>
        public bool Frozen { get; set; }

        public void Setup(Transform target, InputActionAsset actions, Vector3 eyeLocal)
        {
            _target = target;
            _actions = actions;
            _eyeLocal = eyeLocal;
        }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            if (_target != null) _cabin = _target.Find("Interior"); // ghế lái đi theo thân treo nên mắt nhún cùng xe
            if (_actions != null) _next = _actions.FindActionMap("Vehicle", true).FindAction("CameraNext", true);
        }

        private void Start() => Apply(Mode.Chase);

        private void OnDisable() => SetCursor(true);

        public void Apply(Mode mode)
        {
            Current = mode;
            _lookYaw = _lookPitch = 0f;
            if (_camera != null) _camera.nearClipPlane = mode == Mode.Cabin ? CabinNearClip : OutsideNearClip;
            if (_target != null) _pivot = _target.position;
        }

        private static void SetCursor(bool free)
        {
            Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = free;
        }

        public void SetCursorLocked() => SetCursor(false);

        private void ReadLook()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            var alt = keyboard != null && keyboard.altKey.isPressed;
            SetCursor(alt);
            _sinceLook += Time.deltaTime;
            if (mouse != null && !alt)
            {
                Look(mouse.delta.ReadValue() * _lookSensitivity);
            }
            if (_sinceLook < RecenterDelay) return;
            var k = 1f - Mathf.Exp(-RecenterSpeed * Time.deltaTime);
            _lookYaw *= 1f - k;
            _lookPitch *= 1f - k;
        }

        /// <summary>Xoay góc nhìn theo độ; x sang phải, y lên trên.</summary>
        public void Look(Vector2 degrees)
        {
            if (degrees.sqrMagnitude > 0.0001f) _sinceLook = 0f;
            var chase = Current == Mode.Chase;
            _lookYaw = chase ? Mathf.Repeat(_lookYaw + degrees.x + 180f, 360f) - 180f : Mathf.Clamp(_lookYaw + degrees.x, -150f, 150f);
            _lookPitch = Mathf.Clamp(_lookPitch - degrees.y, chase ? -14f : -50f, 50f);
        }

        private void LateUpdate()
        {
            if (_target == null || Frozen) return;
            if (_next != null && _next.WasPressedThisFrame()) Apply((Mode)(((int)Current + 1) % 3));
            ReadLook();
            switch (Current)
            {
                case Mode.Chase:
                    // tâm nhìn bám xe có độ trễ nhẹ; góc nhìn theo chuột không trễ để không có cảm giác lướt
                    _pivot = Vector3.Lerp(_pivot, _target.position, 1f - Mathf.Exp(-_follow * Time.deltaTime));
                    var orbit = Quaternion.Euler(_chasePitch + _lookPitch, _target.eulerAngles.y + _lookYaw, 0f);
                    var look = _pivot + Vector3.up * 1.2f;
                    var position = look - orbit * Vector3.forward * _chaseDistance;
                    position.y = Mathf.Max(position.y, 0.4f);
                    transform.SetPositionAndRotation(position, Quaternion.LookRotation(look - position));
                    break;
                case Mode.Cabin:
                    var seat = _cabin != null ? _cabin : _target;
                    transform.SetPositionAndRotation(seat.TransformPoint(_eyeLocal), seat.rotation * Quaternion.Euler(_lookPitch, _lookYaw, 0f));
                    break;
                default:
                    transform.SetPositionAndRotation(_target.position + Vector3.up * _topHeight, Quaternion.Euler(90f, _target.eulerAngles.y, 0f));
                    break;
            }
        }
    }
}
