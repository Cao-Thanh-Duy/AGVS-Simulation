using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AGVS.Scenarios.Apron
{
    public enum ApronQualityLevel
    {
        Low,
        Medium,
        High,
    }

    /// <summary>
    /// Mức chất lượng đồ hoạ của sân đỗ (MAP-07), màn Cài đặt S-08 (#30) gọi <see cref="Apply"/>. Mỗi mức đổi: số cascade và
    /// khoảng cách bóng, hệ số LOD, tầm nhìn xa, mật độ đồ vật (<see cref="ApronDensityGroup"/>). Lưu PlayerPrefs.
    /// </summary>
    public static class ApronQuality
    {
        private const string Key = "agvs.apron.quality";

        public readonly struct Preset
        {
            public readonly int cascades;
            public readonly float shadowDistance;
            public readonly float lodBias;
            public readonly float farClip;
            public readonly float density;

            public Preset(int cascades, float shadowDistance, float lodBias, float farClip, float density)
            {
                this.cascades = cascades;
                this.shadowDistance = shadowDistance;
                this.lodBias = lodBias;
                this.farClip = farClip;
                this.density = density;
            }
        }

        public static Preset PresetOf(ApronQualityLevel level) => level switch
        {
            ApronQualityLevel.Low => new Preset(1, 60f, 0.6f, 1800f, 0.4f),
            ApronQualityLevel.Medium => new Preset(2, 120f, 1f, 3000f, 0.75f),
            _ => new Preset(3, 220f, 1.5f, 4000f, 1f),
        };

        public static ApronQualityLevel Saved
        {
            get
            {
                try { return (ApronQualityLevel)Mathf.Clamp(PlayerPrefs.GetInt(Key, (int)ApronQualityLevel.High), 0, 2); }
                catch { return ApronQualityLevel.High; }
            }
        }

        public static void Apply(ApronQualityLevel level, bool save = true)
        {
            var p = PresetOf(level);
            QualitySettings.lodBias = p.lodBias;
            QualitySettings.shadowDistance = p.shadowDistance;
            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                urp.shadowCascadeCount = p.cascades;
                urp.shadowDistance = p.shadowDistance;
            }
            var cam = Camera.main;
            if (cam != null) cam.farClipPlane = p.farClip;
            foreach (var g in Object.FindObjectsByType<ApronDensityGroup>(FindObjectsInactive.Include)) g.Apply(p.density);
            if (!save) return;
            try { PlayerPrefs.SetInt(Key, (int)level); } catch { /* không lưu được thì thôi */ }
        }
    }

    /// <summary>Nhóm đồ vật có thể thưa bớt theo mức chất lượng: bật <c>density</c> × số con (con đầu danh sách giữ lại, ổn định giữa các lần).</summary>
    public sealed class ApronDensityGroup : MonoBehaviour
    {
        public void Apply(float density)
        {
            var n = transform.childCount;
            var keep = Mathf.CeilToInt(n * Mathf.Clamp01(density));
            // lấy cách nhau đều thay vì n con đầu để không trống cả một vùng của sân
            for (var i = 0; i < n; i++)
            {
                var visible = keep >= n || (i * keep) / n != ((i + 1) * keep) / n;
                transform.GetChild(i).gameObject.SetActive(visible);
            }
        }
    }
}
