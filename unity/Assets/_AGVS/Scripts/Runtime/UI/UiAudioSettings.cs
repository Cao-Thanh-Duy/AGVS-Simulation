using UnityEngine;

namespace AGVS.UI
{
    /// <summary>Cài đặt theo máy; tắt tiếng UI vẫn giữ nguyên mức âm lượng đã chọn.</summary>
    public sealed class UiAudioSettings
    {
        public const string VolumeKey = "agvs.audio.ui", MuteKey = "agvs.audio.mute";
        public const float SilenceDb = -80f;
        private float _volume = 0.7f;
        public float Volume { get => _volume; set => _volume = float.IsNaN(value) ? 0f : Mathf.Clamp01(value); }
        public bool Muted { get; set; }
        public float Decibels => ToDecibels(Muted ? 0f : Volume);
        public static float ToDecibels(float linear) => linear <= 0f || float.IsNaN(linear)
            ? SilenceDb : Mathf.Clamp(20f * Mathf.Log10(Mathf.Clamp01(linear)), SilenceDb, 0f);
        public static UiAudioSettings Load() => new()
        { Volume = PlayerPrefs.GetFloat(VolumeKey, 0.7f), Muted = PlayerPrefs.GetInt(MuteKey, 0) != 0 };
        public void Save()
        {
            PlayerPrefs.SetFloat(VolumeKey, Volume);
            PlayerPrefs.SetInt(MuteKey, Muted ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
