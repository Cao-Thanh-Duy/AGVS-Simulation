using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AGVS.Training
{
    /// <summary>
    /// Làm mờ cảnh 3D phía sau hộp thoại / màn Tạm dừng / bảng Xem chi tiết (Design System: "hộp thoại nổi trên cảnh đã làm
    /// mờ + scrim"). Gắn vào ảnh scrim: khi scrim hiện, một Volume toàn cục (Depth of Field Bokeh lấy nét sát ống kính → cả
    /// cảnh nhoè) tăng weight theo alpha của CanvasGroup scrim. Canvas UI là Screen Space Overlay nên chữ / panel không bị mờ.
    /// Panel thường trên cảnh KHÔNG dùng (Design System: trong nhưng không blur). Camera tắt hậu kỳ thì chỉ còn scrim tối.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiBackdropBlur : MonoBehaviour
    {
        // Bokeh: lấy nét 0,1 m, tiêu cự 300 mm, khẩu f/1 → vòng nhoè chạm trần của URP ở mọi khoảng cách trong xưởng.
        private const float FocusDistance = 0.1f, FocalLength = 300f, Aperture = 1f;

        private static readonly List<UiBackdropBlur> ActiveScrims = new();
        private static Volume _volume;

        [SerializeField, Tooltip("Nhóm quyết định độ mờ (alpha 0..1). Trống thì lấy CanvasGroup trên chính object.")]
        private CanvasGroup _group;

        /// <summary>Weight hiện tại của Volume làm mờ (0 = không mờ) — cho test.</summary>
        public static float Weight => _volume != null ? _volume.weight : 0f;

        private void OnEnable()
        {
            if (_group == null) _group = GetComponent<CanvasGroup>();
            if (!ActiveScrims.Contains(this)) ActiveScrims.Add(this);
        }

        private void OnDisable()
        {
            ActiveScrims.Remove(this);
            if (ActiveScrims.Count == 0 && _volume != null) _volume.weight = 0f;
        }

        private void LateUpdate()
        {
            // chỉ scrim đầu danh sách tính, lấy alpha lớn nhất của mọi scrim đang hiện
            if (!Application.isPlaying || ActiveScrims.Count == 0 || ActiveScrims[0] != this) return;
            var w = 0f;
            foreach (var s in ActiveScrims)
                w = Mathf.Max(w, s._group != null ? s._group.alpha : 1f);
            if (w > 0.001f) EnsureVolume();
            if (_volume != null) _volume.weight = w;
        }

        private static void EnsureVolume()
        {
            if (_volume != null) return;
            var go = new GameObject("[UiBackdropBlur]") { hideFlags = HideFlags.DontSave };
            DontDestroyOnLoad(go);
            _volume = go.AddComponent<Volume>();
            _volume.isGlobal = true;
            _volume.priority = 1000f; // trên Volume riêng của cảnh (VP_*)
            _volume.weight = 0f;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.hideFlags = HideFlags.DontSave;
            var dof = profile.Add<DepthOfField>(true);
            dof.mode.Override(DepthOfFieldMode.Bokeh);
            dof.focusDistance.Override(FocusDistance);
            dof.focalLength.Override(FocalLength);
            dof.aperture.Override(Aperture);
            _volume.sharedProfile = profile;
        }
    }
}
