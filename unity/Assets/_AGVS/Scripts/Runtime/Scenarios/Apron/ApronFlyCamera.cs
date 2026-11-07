using UnityEngine;
using UnityEngine.InputSystem;

namespace AGVS.Scenarios.Apron
{
    /// <summary>
    /// Camera bay tự do để xem / kiểm tra bản đồ khi chưa có xe (chỉ dùng cho dev và chụp ảnh): giữ chuột phải + rê để
    /// nhìn, WASD đi, Q/E xuống / lên, Shift nhanh ×5, con lăn đổi tốc độ, phím 1–4 tới các góc chụp có sẵn;
    /// N ngày / đêm, F sương mù, R mặt đường ướt.
    /// </summary>
    public sealed class ApronFlyCamera : MonoBehaviour
    {
        [SerializeField] private float _speed = 20f;
        [SerializeField] private float _lookSensitivity = 0.12f;
        [Tooltip("Góc chụp có sẵn (vị trí + hướng nhìn euler) cho phím 1..n")]
        [SerializeField] private Vector3[] _viewPositions = new Vector3[0];
        [SerializeField] private Vector3[] _viewAngles = new Vector3[0];

        private float _yaw, _pitch;

        public void SetViews(Vector3[] positions, Vector3[] angles)
        {
            _viewPositions = positions;
            _viewAngles = angles;
        }

        private void Start()
        {
            var e = transform.eulerAngles;
            _yaw = e.y;
            _pitch = e.x > 180f ? e.x - 360f : e.x;
        }

        public void GoTo(int index)
        {
            if (index < 0 || index >= _viewPositions.Length) return;
            transform.position = _viewPositions[index];
            _pitch = _viewAngles[index].x;
            _yaw = _viewAngles[index].y;
            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        private void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (kb == null || mouse == null) return;
            for (var i = 0; i < Mathf.Min(9, _viewPositions.Length); i++)
                if (kb[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) GoTo(i);

            // phím thử môi trường (chỉ để kiểm tra bản đồ): N ngày / đêm, F sương mù (tắt → nhẹ → dày), R mặt đường ướt
            if (kb.nKey.wasPressedThisFrame || kb.fKey.wasPressedThisFrame)
            {
                var lighting = FindAnyObjectByType<ApronLighting>();
                if (lighting != null && kb.nKey.wasPressedThisFrame)
                    lighting.SetTimeOfDay(lighting.Mode == ApronLighting.TimeOfDayMode.Day ? ApronLighting.TimeOfDayMode.Night : ApronLighting.TimeOfDayMode.Day);
                if (lighting != null && kb.fKey.wasPressedThisFrame)
                    lighting.SetFog(lighting.FogVisibility <= 0f ? 1000f : lighting.FogVisibility > 500f ? 200f : 0f);
            }
            if (kb.pKey.wasPressedThisFrame) ApronQuality.Apply((ApronQualityLevel)(((int)ApronQuality.Saved + 1) % 3)); // P: đổi mức chất lượng thử
            if (kb.rKey.wasPressedThisFrame)
            {
                var weather = FindAnyObjectByType<ApronWeather>();
                if (weather != null) weather.Set(weather.Wetness > 0.5f ? 0f : 1f, weather.Wetness > 0.5f ? 0f : 0.7f);
            }

            if (mouse.rightButton.isPressed)
            {
                var d = mouse.delta.ReadValue() * _lookSensitivity;
                _yaw += d.x;
                _pitch = Mathf.Clamp(_pitch - d.y, -89f, 89f);
                transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            }
            var scroll = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f) _speed = Mathf.Clamp(_speed * (scroll > 0 ? 1.2f : 1f / 1.2f), 2f, 400f);

            var move = Vector3.zero;
            if (kb.wKey.isPressed) move += transform.forward;
            if (kb.sKey.isPressed) move -= transform.forward;
            if (kb.dKey.isPressed) move += transform.right;
            if (kb.aKey.isPressed) move -= transform.right;
            if (kb.eKey.isPressed) move += Vector3.up;
            if (kb.qKey.isPressed) move -= Vector3.up;
            var speed = _speed * (kb.leftShiftKey.isPressed ? 5f : 1f);
            transform.position += move * (speed * Time.unscaledDeltaTime);
        }
    }
}
