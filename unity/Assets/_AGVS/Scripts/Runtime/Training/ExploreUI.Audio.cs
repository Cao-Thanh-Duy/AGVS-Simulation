using AGVS.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AGVS.Training
{
    public sealed partial class ExploreUI
    {
        [SerializeField, HideInInspector] private Slider _uiVolume;
        [SerializeField, HideInInspector] private TMP_Text _uiVolumeValue, _uiMuteValue;
        [SerializeField, HideInInspector] private UiHoverFx _uiMute;
        private UiAudio _uiAudio;

        public void BuildAudioSettings()
        {
            if (_pauseSettings == null) return;
            if (_uiVolume != null) return;
            // Giữ menu DS v8; âm thanh nằm trong trang Cài đặt cùng camera.
            var panel = (RectTransform)_pauseSettings.transform;
            panel.sizeDelta = new Vector2(640, 520);
            var cap = UiFactory.Caption(panel, "Cài đặt âm thanh");
            cap.rectTransform.Place(new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -242), new Vector2(584, 24));
            cap.alignment = TextAlignmentOptions.Center;
            var label = UiFactory.Label(panel, "UiAudioLabel", "Âm thanh giao diện", 15, UiFactory.TextPrimary);
            label.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(28, -280), new Vector2(240, 28));
            _uiVolumeValue = UiFactory.Label(panel, "UiAudioValue", "70 %", 15, UiFactory.Accent, UiFactory.Semibold, TextAnchor.MiddleRight);
            _uiVolumeValue.rectTransform.Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-28, -276), new Vector2(80, 28));
            var track = UiFactory.Image(panel, "UiVolume", UiSprites.Rounded(3), UiFactory.GlassLight);
            track.rectTransform.Place(new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -322), new Vector2(584, 16));
            track.raycastTarget = true;
            var fill = UiFactory.Image(track.transform, "Fill", UiSprites.Rounded(3), UiFactory.Accent);
            fill.rectTransform.Stretch();
            var handle = UiFactory.Image(track.transform, "Handle", UiSprites.Circle(), Color.white);
            handle.rectTransform.sizeDelta = new Vector2(22, 6);
            handle.raycastTarget = true;
            _uiVolume = track.gameObject.AddComponent<Slider>();
            _uiVolume.targetGraphic = handle; _uiVolume.fillRect = fill.rectTransform; _uiVolume.handleRect = handle.rectTransform;
            _uiVolume.minValue = 0; _uiVolume.maxValue = 100; _uiVolume.wholeNumbers = true;
            _uiVolume.SetValueWithoutNotify(70);
            _uiMute = UiFactory.Button(panel, "UiMute", "Tắt tiếng: Tắt", UiFactory.GlassLight, UiFactory.AccentSoft, UiFactory.TextPrimary);
            _uiMute.GetComponent<RectTransform>().Place(new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -362), new Vector2(584, 42));
            _uiMuteValue = _uiMute.GetComponentInChildren<TMP_Text>();
        }

        /// <summary>Builder gọi trong UiSprites.Persist để tham chiếu sprite được lưu cùng cảnh.</summary>
        public void PrepareAudioSprites()
        {
            if (_uiVolume == null) return;
            _uiVolume.GetComponent<Image>().sprite = UiSprites.Rounded(3);
            _uiVolume.fillRect.GetComponent<Image>().sprite = UiSprites.Rounded(3);
            _uiVolume.handleRect.GetComponent<Image>().sprite = UiSprites.Circle();
            _uiVolume.handleRect.sizeDelta = new Vector2(22, 6); // Slider kéo giãn chiều cao theo track 16 px → tổng 22 px.
            _uiMute.GetComponent<Image>().sprite = UiSprites.Leaf(UiFactory.LeafRadius, UiFactory.LeafSmallRadius);
        }

        /// <summary>Builder và cảnh cũ dùng chung cấu hình nút có cue riêng, không cần dựng lại UI.</summary>
        public void PrepareAudioControls()
        {
            foreach (var button in new[] { _invertButton, _zoomMinus, _zoomPlus, _uiMute })
                if (button != null) button.PlayClickSound = false;
            if (_demoSpeedNotches != null)
                foreach (var button in _demoSpeedNotches) if (button != null) button.PlayClickSound = false;
        }

        private void WireAudioSettings()
        {
            _uiAudio = GetComponent<UiAudio>();
            if (_uiVolume == null || _uiAudio == null) return;
            RefreshAudioSettings();
            _uiMute.PlayClickSound = false;
            _uiVolume.onValueChanged.AddListener(value =>
            {
                if (Mathf.Approximately(_uiAudio.Settings.Volume, value / 100f)) return;
                _uiAudio.Settings.Volume = value / 100f;
                SaveAudioSettings();
                UiAudio.Play(UiSound.Click);
            });
            _uiMute.Clicked += () =>
            {
                _uiAudio.Settings.Muted = !_uiAudio.Settings.Muted;
                SaveAudioSettings();
                // Bật mute im ngay; bỏ mute xác nhận bằng Click như các thao tác khác.
                UiAudio.Play(UiSound.Click);
            };
        }
        private void SaveAudioSettings()
        {
            _uiAudio.Settings.Save(); _uiAudio.ApplySettings(); RefreshAudioSettings();
        }
        private void RefreshAudioSettings()
        {
            var s = _uiAudio.Settings;
            _uiVolume.SetValueWithoutNotify(Mathf.RoundToInt(s.Volume * 100f));
            _uiVolumeValue.text = $"{Mathf.RoundToInt(s.Volume * 100f)} %";
            _uiMuteValue.text = s.Muted ? "Tắt tiếng: Bật" : "Tắt tiếng: Tắt";
            _uiMute.SetSelected(s.Muted);
        }
    }
}
