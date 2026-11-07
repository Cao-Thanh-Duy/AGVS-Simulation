using System.Collections.Generic;
using AGVS.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace AGVS.Training
{
    /// <summary>
    /// Hạ đèn nhà xưởng (đèn trần + ánh sáng chung) một lúc để đèn xe nổi bật khi xem demo đèn: hạ dần
    /// <see cref="FadeOutSeconds"/>, giữ tối <see cref="DarkSeconds"/> giây, bật lại dần. Mọi Light dưới nhóm gốc
    /// <c>Environment</c> (01 §4) và ánh sáng môi trường (ambient probe, phản chiếu) giảm còn <see cref="DarkLevel"/> —
    /// không tắt hẳn để vẫn thấy rõ xe (tắt về 0 thì phòng tối đen). Tự gắn vào nhóm Environment khi cần
    /// (<see cref="Find"/>) — không phải sửa cảnh.
    /// Chạy theo thời gian có tỉ lệ: menu Tạm dừng (timeScale = 0) thì giữ nguyên.
    /// </summary>
    public sealed class RoomLights : MonoBehaviour
    {
        public const float DarkSeconds = 5f;
        public const float FadeOutSeconds = 0.4f, FadeInSeconds = 0.8f;
        /// <summary>Mức sáng còn lại của nhà xưởng khi tắt đèn trần (đèn + ánh sáng môi trường, so với bình thường).</summary>
        public const float DarkLevel = 0.2f;

        private readonly List<(Light light, float intensity)> _lights = new();
        private SphericalHarmonicsL2 _ambient;
        private float _reflection;
        private float _level = 1f;
        private float _darkLeft;
        private bool _collected;

        /// <summary>Mức sáng hiện tại của nhà xưởng (1 = bình thường, <see cref="DarkLevel"/> = đang tắt đèn trần).</summary>
        public float Level => _level;
        public bool IsDark => _darkLeft > 0f || _level < 1f;

        /// <summary>RoomLights của cảnh đang mở (tạo trên nhóm Environment nếu chưa có); null khi cảnh không có nhóm này.</summary>
        public static RoomLights Find()
        {
            var scene = SceneManager.GetActiveScene();
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name != "Environment") continue;
                return root.TryGetComponent<RoomLights>(out var rl) ? rl : root.AddComponent<RoomLights>();
            }
            return null;
        }

        /// <summary>Tắt đèn trần <paramref name="seconds"/> giây rồi bật lại (gọi lại khi đang tối thì tính lại từ đầu).</summary>
        public void Darken(float seconds = DarkSeconds)
        {
            Collect();
            _darkLeft = seconds + FadeOutSeconds;
            enabled = true;
            AgvsLog.Info("Training", $"Tắt đèn nhà xưởng {seconds:0.#} giây để xem đèn xe");
        }

        /// <summary>Bật lại đèn ngay (bắt đầu bật dần).</summary>
        public void Restore() => _darkLeft = 0f;

        private void Collect()
        {
            if (_collected) return;
            _collected = true;
            foreach (var l in GetComponentsInChildren<Light>(true)) _lights.Add((l, l.intensity));
            _ambient = RenderSettings.ambientProbe;
            _reflection = RenderSettings.reflectionIntensity;
        }

        private void Update()
        {
            if (!_collected) { enabled = false; return; }
            var dt = Time.deltaTime;
            float target;
            if (_darkLeft > 0f)
            {
                _darkLeft -= dt;
                target = DarkLevel;
                _level = Mathf.MoveTowards(_level, target, (1f - DarkLevel) * dt / FadeOutSeconds);
            }
            else
            {
                target = 1f;
                _level = Mathf.MoveTowards(_level, target, (1f - DarkLevel) * dt / FadeInSeconds);
            }
            Apply(_level);
            if (_darkLeft <= 0f && _level >= 1f) enabled = false;
        }

        private void Apply(float k)
        {
            foreach (var (l, intensity) in _lights)
                if (l != null) l.intensity = intensity * k;
            RenderSettings.ambientProbe = _ambient * k;
            RenderSettings.reflectionIntensity = _reflection * k;
        }

        private void OnDestroy()
        {
            if (_collected) Apply(1f);
        }
    }
}
