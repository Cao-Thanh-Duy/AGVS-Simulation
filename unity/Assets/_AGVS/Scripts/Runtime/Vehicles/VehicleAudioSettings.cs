using System;
using UnityEngine;

namespace AGVS.Vehicles
{
    /// <summary>Cài đặt âm xe theo máy, áp dụng ngay cho mọi xe/scene; không ghi vào bank dùng chung.</summary>
    public static class VehicleAudioSettings
    {
        public const string VolumeKey = "agvs.audio.vehicle", MuteKey = "agvs.audio.vehicle.mute";
        public static event Action Changed;
        public static float Volume => Sanitize(PlayerPrefs.GetFloat(VolumeKey, .7f));
        public static bool Muted => PlayerPrefs.GetInt(MuteKey, 0) != 0;
        public static float Gain => Muted ? 0f : Volume;
        public static float Sanitize(float value) => float.IsNaN(value) ? 0f : Mathf.Clamp01(value);

        public static void SetVolume(float volume)
        {
            volume = Sanitize(volume);
            if (Mathf.Approximately(volume, Volume)) return;
            PlayerPrefs.SetFloat(VolumeKey, volume); SaveAndNotify();
        }
        public static void SetMuted(bool muted)
        {
            if (muted == Muted) return;
            PlayerPrefs.SetInt(MuteKey, muted ? 1 : 0); SaveAndNotify();
        }
        private static void SaveAndNotify() { PlayerPrefs.Save(); NotifyChanged(); }
        // Dùng khi khôi phục prefs trong test hoặc nạp cài đặt từ nguồn khác.
        public static void NotifyChanged() => Changed?.Invoke();
    }
}
