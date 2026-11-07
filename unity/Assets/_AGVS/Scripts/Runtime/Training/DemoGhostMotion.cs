using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Chuyển động của "bản mờ" trong Xem hoạt động (vd. càng dolly trượt vào họng móc kéo — LVS-ANIM-F4D-08): khi bật,
    /// object dời từ <c>_from</c> (local) về vị trí gốc trong <c>_duration</c> giây, rồi (tuỳ chọn) rung nhẹ dọc trục
    /// <c>_wiggleAxis</c>. Theo thời gian có tỉ lệ (Time.time) như PartDemoPlayer — chạy nhanh/chậm cùng demo.
    /// Prefab hiệu ứng (MotionAction.Effect) bị gỡ khi hết thời gian của hành động nên không cần tự dừng.
    /// </summary>
    public sealed class DemoGhostMotion : MonoBehaviour
    {
        [Tooltip("Vị trí bắt đầu (local, so với vị trí gốc)")]
        [SerializeField] private Vector3 _from;
        [Tooltip("Thời gian trượt về vị trí gốc (giây)")]
        [SerializeField] private float _duration = 1f;
        [Tooltip("Biên độ rung sau khi tới nơi (m); 0 = không rung")]
        [SerializeField] private float _wiggle;
        [SerializeField] private Vector3 _wiggleAxis = Vector3.forward;
        [Tooltip("Rung bắt đầu sau khi tới nơi (giây)")]
        [SerializeField] private float _wiggleDelay = 0.4f;
        [Tooltip("Số chu kỳ rung")]
        [SerializeField] private float _wiggleCycles = 1.5f;
        [SerializeField] private float _wiggleSeconds = 0.6f;

        private Vector3 _rest;
        private float _start;

        public void Configure(Vector3 from, float duration, float wiggle, Vector3 wiggleAxis)
        {
            _from = from;
            _duration = duration;
            _wiggle = wiggle;
            _wiggleAxis = wiggleAxis;
        }

        private void OnEnable()
        {
            _rest = transform.localPosition;
            _start = Time.time;
            Apply();
        }

        private void Update() => Apply();

        private void Apply()
        {
            var t = Time.time - _start;
            var k = _duration > 0f ? Mathf.Clamp01(t / _duration) : 1f;
            k = k * k * (3f - 2f * k);   // êm đầu, êm cuối
            var p = _rest + _from * (1f - k);
            var w = t - _duration - _wiggleDelay;
            if (_wiggle > 0f && w > 0f && w < _wiggleSeconds)
                p += _wiggleAxis.normalized * (_wiggle * Mathf.Sin(w / _wiggleSeconds * _wiggleCycles * 2f * Mathf.PI));
            transform.localPosition = p;
        }
    }
}
