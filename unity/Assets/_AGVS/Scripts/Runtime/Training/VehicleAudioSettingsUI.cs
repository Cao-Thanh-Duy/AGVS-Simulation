using AGVS.UI;
using AGVS.Vehicles;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>Control âm xe dùng lại cho menu/HUD bất kỳ; dựng trong Editor, runtime chỉ nối sự kiện và đồng bộ.</summary>
    [DisallowMultipleComponent]
    public sealed class VehicleAudioSettingsUI : MonoBehaviour
    {
        [SerializeField] private Slider _volume;
        [SerializeField] private TMP_Text _value, _muteValue;
        [SerializeField] private UiHoverFx _mute;

        public void Build(float width = 420f)
        {
            if (_volume != null) return;
            var label = UiFactory.Label(transform, "VehicleAudioLabel", "Âm thanh xe", 16, UiFactory.TextPrimary);
            label.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, new Vector2(width - 90, 28));
            _value = UiFactory.Label(transform, "VehicleAudioValue", "70 %", 16, UiFactory.Accent, UiFactory.Semibold, TextAnchor.MiddleRight);
            _value.rectTransform.Place(Vector2.one, Vector2.one, Vector2.zero, new Vector2(80, 28));
            var track = UiFactory.Image(transform, "VehicleVolume", UiSprites.Rounded(3), UiFactory.GlassLight);
            track.rectTransform.Place(new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -47), new Vector2(width, 16));
            track.raycastTarget = true;
            var fill = UiFactory.Image(track.transform, "Fill", UiSprites.Rounded(3), UiFactory.Accent);
            fill.rectTransform.Stretch();
            var handle = UiFactory.Image(track.transform, "Handle", UiSprites.Circle(), Color.white);
            handle.rectTransform.sizeDelta = new Vector2(22, 6); handle.raycastTarget = true;
            _volume = track.gameObject.AddComponent<Slider>();
            _volume.targetGraphic = handle; _volume.fillRect = fill.rectTransform; _volume.handleRect = handle.rectTransform;
            _volume.minValue = 0; _volume.maxValue = 100; _volume.wholeNumbers = true;
            _volume.SetValueWithoutNotify(70);
            _mute = UiFactory.Button(transform, "VehicleMute", "Tắt tiếng xe: Tắt", UiFactory.GlassLight,
                UiFactory.AccentSoft, UiFactory.TextPrimary, playClickSound: false);
            _mute.GetComponent<RectTransform>().Place(new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -88), new Vector2(width, 38));
            _muteValue = _mute.GetComponentInChildren<TMP_Text>();
        }
        private void Awake()
        {
            if (_volume == null || _mute == null) return;
            _volume.onValueChanged.AddListener(ChangeVolume);
            _mute.PlayClickSound = false; _mute.Clicked += ChangeMute;
        }
        private void OnEnable() { VehicleAudioSettings.Changed += Refresh; Refresh(); }
        private void OnDisable() => VehicleAudioSettings.Changed -= Refresh;
        private void OnDestroy()
        {
            if (_volume != null) _volume.onValueChanged.RemoveListener(ChangeVolume);
            if (_mute != null) _mute.Clicked -= ChangeMute;
        }
        private void ChangeVolume(float percent)
        {
            if (Mathf.Approximately(VehicleAudioSettings.Volume, percent / 100f)) return;
            VehicleAudioSettings.SetVolume(percent / 100f); UiAudio.Play(UiSound.Click);
        }
        private void ChangeMute()
        {
            VehicleAudioSettings.SetMuted(!VehicleAudioSettings.Muted); UiAudio.Play(UiSound.Click);
        }
        private void Refresh()
        {
            if (_volume == null || _mute == null) return;
            _volume.SetValueWithoutNotify(Mathf.RoundToInt(VehicleAudioSettings.Volume * 100f));
            _value.text = $"{Mathf.RoundToInt(VehicleAudioSettings.Volume * 100f)} %";
            _muteValue.text = VehicleAudioSettings.Muted ? "Tắt tiếng xe: Bật" : "Tắt tiếng xe: Tắt";
            _mute.SetSelected(VehicleAudioSettings.Muted);
        }
    }
}
