using System.Collections.Generic;

namespace AGVS.UI
{
    /// <summary>Gom cue theo thao tác và hạn nhịp bằng thời gian thực; tách khỏi AudioSource để test chính xác.</summary>
    public sealed class UiSoundPlaybackPolicy
    {
        private readonly Dictionary<UiSound, double> _lastPlayed = new();
        private UiSound _pending;
        private int _priority = -1;

        public static double Cooldown(UiSound sound) => sound == UiSound.Hover ? .06 : .04;
        public static int Priority(UiSound sound) => sound switch
        {
            UiSound.Hover => 0, UiSound.Click => 1, UiSound.CardOpen or UiSound.CardClose => 2,
            UiSound.ToastInfo => 3,
            UiSound.Complete or UiSound.Error or UiSound.ToastWarning => 8, _ => 6,
        };

        public bool Queue(UiSound sound, double now)
        {
            if (_lastPlayed.TryGetValue(sound, out var previous) && now - previous + 1e-9 < Cooldown(sound)) return false;
            var priority = Priority(sound);
            if (priority < _priority) return false;
            _pending = sound; _priority = priority;
            return true;
        }

        public bool TryTake(out UiSound sound)
        {
            sound = _pending;
            if (_priority < 0) return false;
            _priority = -1;
            return true;
        }

        // Chỉ tính cooldown khi clip đã thực sự được gửi tới AudioSource.
        public void MarkPlayed(UiSound sound, double now) => _lastPlayed[sound] = now;
        public void ClearPending() => _priority = -1;
    }
}
