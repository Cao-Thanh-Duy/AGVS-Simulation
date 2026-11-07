using UnityEngine;

namespace AGVS.Scenarios.Apron
{
    /// <summary>
    /// Đèn tín hiệu nhấp nháy ở chỗ cắt (hai đèn xen kẽ, kiểu đèn cảnh báo đường sắt). Chỉ đổi phát sáng bằng
    /// MaterialPropertyBlock nên không tạo material mới; không dùng Light để rẻ trong Forward+.
    /// </summary>
    public sealed class ApronBlinker : MonoBehaviour
    {
        [SerializeField] private Renderer[] _lamps = new Renderer[0];
        [SerializeField] private Color _color = new(1f, 0.55f, 0.05f);
        [Tooltip("Chu kỳ một lần đổi bên (giây)")]
        [SerializeField] private float _period = 1f;
        [SerializeField] private float _glow = 5f;

        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
        private MaterialPropertyBlock _block;

        public void Setup(Renderer[] lamps, Color color)
        {
            _lamps = lamps;
            _color = color;
        }

        private void OnEnable() => Apply(0f);

        private void Update() => Apply(Time.time);

        private void Apply(float time)
        {
            if (_lamps == null || _lamps.Length == 0) return;
            _block ??= new MaterialPropertyBlock();
            var phase = Mathf.FloorToInt(time / Mathf.Max(0.1f, _period)) & 1;
            for (var i = 0; i < _lamps.Length; i++)
            {
                if (_lamps[i] == null) continue;
                var on = (i & 1) == phase;
                _lamps[i].GetPropertyBlock(_block);
                _block.SetColor(EmissionId, on ? _color * _glow : _color * 0.03f);
                _lamps[i].SetPropertyBlock(_block);
            }
        }
    }
}
