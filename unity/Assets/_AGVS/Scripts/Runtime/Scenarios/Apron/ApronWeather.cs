using UnityEngine;

namespace AGVS.Scenarios.Apron
{
    /// <summary>
    /// Độ ướt mặt đất sân đỗ dùng chung cho mọi material <c>AGVS/ApronSurface</c> (và vạch sơn MAP-03): đặt biến toàn cục
    /// <c>_AGVS_Wetness</c>, <c>_AGVS_Puddles</c>. Task thời tiết #39 gọi <see cref="Set"/>; chạy cả trong Editor để chỉnh thử
    /// bằng thanh trượt. Đổi dần theo <see cref="_transitionSeconds"/> để mưa xuống không bị "bật" ướt ngay.
    /// </summary>
    [ExecuteAlways]
    public sealed class ApronWeather : MonoBehaviour
    {
        private static readonly int WetnessId = Shader.PropertyToID("_AGVS_Wetness");
        private static readonly int PuddlesId = Shader.PropertyToID("_AGVS_Puddles");

        [Tooltip("Mặt đường ướt (0 = khô, 1 = ướt sũng)")]
        [Range(0f, 1f)] [SerializeField] private float _wetness;
        [Tooltip("Lượng vũng nước (0 = không, 1 = nhiều)")]
        [Range(0f, 1f)] [SerializeField] private float _puddles;
        [Tooltip("Thời gian chuyển khi gọi Set lúc đang chạy (giây)")]
        [SerializeField] private float _transitionSeconds = 20f;

        private float _wetNow, _puddleNow;

        public float Wetness => _wetNow;
        public float Puddles => _puddleNow;

        /// <param name="immediate">đổi ngay (đầu stage), không chuyển dần</param>
        public void Set(float wetness, float puddles, bool immediate = false)
        {
            _wetness = Mathf.Clamp01(wetness);
            _puddles = Mathf.Clamp01(puddles);
            if (immediate) Apply(_wetness, _puddles);
        }

        private void OnEnable() => Apply(_wetness, _puddles);

        private void OnDisable() => Apply(0f, 0f);

        private void Update()
        {
            if (!Application.isPlaying || _transitionSeconds <= 0f)
            {
                Apply(_wetness, _puddles);
                return;
            }
            var step = Time.deltaTime / _transitionSeconds;
            Apply(Mathf.MoveTowards(_wetNow, _wetness, step), Mathf.MoveTowards(_puddleNow, _puddles, step));
        }

        private void Apply(float wet, float puddles)
        {
            _wetNow = wet;
            _puddleNow = puddles;
            Shader.SetGlobalFloat(WetnessId, wet);
            Shader.SetGlobalFloat(PuddlesId, puddles);
        }
    }
}
