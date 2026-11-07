using System;
using UnityEngine;
using UnityEngine.Audio;

namespace AGVS.UI
{
    // Giữ các ID đã lưu; ID của cue đã gỡ để trống, không đánh lại số.
    public enum UiSound
    {
        Hover = 0, Click = 1, CardOpen = 3, CardClose = 4, ModeSelect = 7,
        Complete = 12, DemoEnd = 15, ToastInfo = 16,
        ToastWarning = 17, Error = 18, Transition = 19
    }

    public enum UiClipPlayback { Random = 0, Fixed = 1 }

    [CreateAssetMenu(menuName = "AGVS/UI/Bộ âm thanh giao diện")]
    public sealed class UiSoundSet : ScriptableObject
    {
        [Serializable]
        public sealed class Cue
        {
            [SerializeField] private UiSound _event;
            [SerializeField] private AudioClip[] _clips;
            [Tooltip("Ngẫu nhiên trong danh sách hoặc chỉ phát một âm đã chọn")]
            [SerializeField] private UiClipPlayback _playback;
            [SerializeField] private AudioClip _fixedClip;
            public UiClipPlayback Playback => _playback;
            public AudioClip FixedClip => _fixedClip;
            [SerializeField, Range(0f, 1f)] private float _volume = 0.35f;
            [SerializeField, Range(0f, 0.03f)] private float _pitchVariation;
            public UiSound Event => _event;
            public AudioClip[] Clips => _clips;
            public float Volume => _volume;
            public float PitchVariation => _pitchVariation;
            public void SetPlayback(UiClipPlayback playback, AudioClip fixedClip = null)
            { _playback = playback; _fixedClip = fixedClip; }

            public void UpdateClips(AudioClip[] clips) => _clips = clips;

            /// <summary>Âm cố định dùng tham chiếu, không dùng chỉ số. Âm bị gỡ thì dùng âm hợp lệ đầu tiên.</summary>
            public AudioClip SelectClip(AudioClip previous)
            {
                if (_clips == null) return null;
                AudioClip first = null;
                var candidates = 0;
                foreach (var clip in _clips)
                {
                    if (clip == null) continue;
                    if (first == null) first = clip;
                    if (_playback == UiClipPlayback.Fixed && clip == _fixedClip) return clip;
                    if (clip != previous) candidates++;
                }
                if (_playback == UiClipPlayback.Fixed || candidates == 0) return first;
                var choice = UnityEngine.Random.Range(0, candidates);
                foreach (var clip in _clips)
                    if (clip != null && clip != previous && choice-- == 0) return clip;
                return first;
            }

            public Cue(UiSound sound, AudioClip[] clips, float volume, float pitchVariation)
            { _event = sound; _clips = clips; _volume = volume; _pitchVariation = pitchVariation; }
        }

        [Tooltip("Mixer chung; âm giao diện chỉ đi qua nhóm UI")]
        [SerializeField] private AudioMixer _mixer;
        [SerializeField] private AudioMixerGroup _uiGroup;
        [SerializeField] private Cue[] _cues = Array.Empty<Cue>();
        public AudioMixer Mixer => _mixer;
        public AudioMixerGroup UiGroup => _uiGroup;
        public Cue[] Cues => _cues;
        public Cue Find(UiSound sound) => Array.Find(_cues, cue => cue.Event == sound);
        public void Configure(AudioMixer mixer, AudioMixerGroup group, Cue[] cues)
        { _mixer = mixer; _uiGroup = group; _cues = cues; }
    }
}
