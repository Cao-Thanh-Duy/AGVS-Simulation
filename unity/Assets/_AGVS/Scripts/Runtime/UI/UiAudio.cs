using System.Collections.Generic;
using UnityEngine;

namespace AGVS.UI
{
    /// <summary>Âm 2D theo cảnh; nguồn chính dùng chung và nguồn pitch độc lập, vẫn phát khi tạm dừng.</summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-100)]
    public sealed class UiAudio : MonoBehaviour
    {
        [Tooltip("Bộ âm thanh dùng chung cho menu, HUD và các cảnh tìm hiểu")]
        [SerializeField] private UiSoundSet _soundSet;
        private static UiAudio _current;
        private readonly Dictionary<UiSound, AudioClip> _lastClip = new();
        private readonly UiSoundPlaybackPolicy _policy = new();
        private AudioSource _source;
        // Pitch thuộc AudioSource nên cue có dao động cần nguồn riêng để giữ nguyên âm đang phát.
        private readonly List<AudioSource> _pitchSources = new();
        private const int MaxPitchSources = 32;
        public UiAudioSettings Settings { get; private set; }
        public UiSoundSet SoundSet => _soundSet;
        public int PlayedCount { get; private set; }
        public UiSound LastPlayed { get; private set; }
        public AudioClip LastClip { get; private set; }
        public void Configure(UiSoundSet set)
        {
            _soundSet = set;
            if (_source != null) _source.outputAudioMixerGroup = set != null ? set.UiGroup : null;
            foreach (var source in _pitchSources) source.outputAudioMixerGroup = set != null ? set.UiGroup : null;
        }
        private void Awake()
        {
            _current = this;
            Settings = UiAudioSettings.Load();
            _source = CreateSource();
        }
        private AudioSource CreateSource()
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false; source.spatialBlend = 0f;
            source.ignoreListenerPause = true; source.priority = 32;
            source.outputAudioMixerGroup = _soundSet != null ? _soundSet.UiGroup : null;
            return source;
        }
        private AudioSource GetSource(float pitchVariation)
        {
            if (pitchVariation <= 0f) return _source;
            foreach (var source in _pitchSources) if (!source.isPlaying) return source;
            // Quá tải chỉ bỏ cue mới; không ngắt clip đang chạy hoặc giữ hàng đợi phát trễ.
            if (_pitchSources.Count >= MaxPitchSources) return null;
            var created = CreateSource(); _pitchSources.Add(created); return created;
        }
        private void StopSources()
        {
            if (_source != null) _source.Stop();
            foreach (var source in _pitchSources) source.Stop();
        }
        private void Start() => ApplySettings();
        public void ApplySettings()
        {
            if (Settings.Muted || Settings.Volume <= 0f)
            {
                _policy.ClearPending();
                StopSources();
            }
            if (_soundSet != null && _soundSet.Mixer != null) _soundSet.Mixer.SetFloat("UIVolume", Settings.Decibels);
        }
        public static void Play(UiSound sound)
        {
            if (_current == null || !_current.isActiveAndEnabled || _current.Settings.Muted || _current.Settings.Volume <= 0f) return;
            _current._policy.Queue(sound, Time.unscaledTimeAsDouble);
        }
        public static int Priority(UiSound sound) => UiSoundPlaybackPolicy.Priority(sound);
        private void LateUpdate()
        {
            if (!_policy.TryTake(out var sound)) return;
            if (_soundSet == null || Settings.Muted || Settings.Volume <= 0f) return;
            var cue = _soundSet.Find(sound);
            if (cue == null || cue.Clips == null || cue.Clips.Length == 0) return;
            _lastClip.TryGetValue(sound, out var previous);
            var clip = cue.SelectClip(previous);
            if (clip == null) return;
            var source = GetSource(cue.PitchVariation);
            if (source == null) return;
            source.pitch = 1f + Random.Range(-cue.PitchVariation, cue.PitchVariation);
            // PlayOneShot giữ các clip trước chạy tới hết; không Stop khi có thao tác mới.
            source.PlayOneShot(clip, cue.Volume);
            _lastClip[sound] = clip;
            _policy.MarkPlayed(sound, Time.unscaledTimeAsDouble);
            LastClip = clip; LastPlayed = sound; PlayedCount++;
        }
        private void OnDisable()
        {
            _policy.ClearPending();
            StopSources();
            if (_current == this) _current = null;
        }
        private void OnEnable() => _current = this;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => _current = null;
    }
}
