using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Hiệu ứng "bản mờ" trong "Xem hoạt động": object (vd. cần kéo đẩy trong suốt) trượt từ vị trí lệch <see cref="_from"/>
    /// (local) về chỗ đặt sẵn trong prefab, rồi lắc nhẹ dọc <see cref="_shakeAxis"/> (kiểm tra đã khoá). Chạy theo thời gian
    /// có tỉ lệ (Time.deltaTime) nên khớp tốc độ demo. Prefab chứa component được tạo bằng code Editor.
    /// </summary>
    public sealed class DemoSlideIn : MonoBehaviour
    {
        [Tooltip("Độ lệch ban đầu so với chỗ đặt (local, m); 0 = đứng sẵn tại chỗ")]
        [SerializeField] private Vector3 _from;
        [Tooltip("Thời gian trượt về chỗ (giây)")]
        [SerializeField] private float _duration = 1f;
        [Tooltip("Biên độ lắc sau khi về chỗ (m); 0 = không lắc")]
        [SerializeField] private float _shake;
        [SerializeField] private Vector3 _shakeAxis = Vector3.right;

        private Vector3 _rest;
        private float _t;

        public void Configure(Vector3 from, float duration, float shake, Vector3 shakeAxis)
        {
            _from = from;
            _duration = duration;
            _shake = shake;
            _shakeAxis = shakeAxis;
        }

        private void Awake()
        {
            _rest = transform.localPosition;
            transform.localPosition = _rest + _from;
        }

        private void Update()
        {
            _t += Time.deltaTime;
            var k = _duration > 0f ? Mathf.Clamp01(_t / _duration) : 1f;
            k = k * k * (3f - 2f * k);
            var p = _rest + _from * (1f - k);
            var after = _t - _duration;
            if (_shake > 0f && after > 0f)
                p += _shakeAxis.normalized * (_shake * Mathf.Sin(after * Mathf.PI * 2f * 3f) * Mathf.Exp(-after * 2.5f));
            transform.localPosition = p;
        }
    }
}
