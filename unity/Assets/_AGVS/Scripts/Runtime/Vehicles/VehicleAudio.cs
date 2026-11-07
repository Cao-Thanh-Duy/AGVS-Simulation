using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Vehicles
{
    /// <summary>
    /// Bộ phát 3D theo xe. Không biết tên scene, phím bấm hay loại controller; chỉ nhận state/cue từ adapter.
    /// Không DontDestroyOnLoad, không sửa bank, không dùng nguồn của UiAudio.
    /// </summary>
    [DisallowMultipleComponent, DefaultExecutionOrder(200)]
    public sealed class VehicleAudio : MonoBehaviour
    {
        [SerializeField] private VehicleSoundSet _sounds;
        private readonly List<AudioSource> _sources = new();
        private readonly List<AudioSource> _pausedSources = new();
        private readonly List<AudioSource> _loops = new();
        private readonly List<float> _loopGains = new(), _loopTargets = new(), _loopRpm = new();
        private readonly int[] _slot = new int[3];
        private AudioSource _intro, _stop, _beep, _horn, _fan, _effects, _door;
        private VehicleAudioState _state;
        private bool _initialized, _hasIntro, _scheduled, _paused, _resync;
        private double _introEnd, _loopAt, _pauseAt, _introAt;
        private float _gain;

        public VehicleSoundSet SoundSet => _sounds;
        public VehicleAudioState State => _state;
        public bool Paused => _paused;
        public int StartCount { get; private set; }
        public int StopCount { get; private set; }
        public int CueCount { get; private set; }
        public VehicleSound LastCue { get; private set; }

        public void Configure(VehicleSoundSet sounds)
        {
            if (_sounds == sounds) return;
            _sounds = sounds;
            if (!Application.isPlaying) return;
            StopAll();
            foreach (var source in _sources) if (source != null) Destroy(source);
            _sources.Clear(); _loops.Clear(); _loopGains.Clear(); _loopTargets.Clear(); _loopRpm.Clear();
            CreateSources(); _resync = true;
        }

        private void Awake() { _gain = VehicleAudioSettings.Gain; CreateSources(); }
        private void OnEnable()
        {
            VehicleAudioSettings.Changed += SettingsChanged;
            _initialized = false; _paused = false; _gain = VehicleAudioSettings.Gain;
        }
        private void OnDisable()
        {
            VehicleAudioSettings.Changed -= SettingsChanged;
            StopAll(); _initialized = false; _paused = false;
        }

        private AudioSource Source(AudioClip clip = null, bool loop = false)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false; source.loop = loop; source.clip = clip;
            source.spatialBlend = 1f; source.dopplerLevel = 0f; source.pitch = 1f;
            source.minDistance = Mathf.Max(.1f, _sounds.MinDistance);
            source.maxDistance = Mathf.Max(source.minDistance + .1f, _sounds.MaxDistance);
            source.rolloffMode = AudioRolloffMode.Logarithmic;
            source.outputAudioMixerGroup = _sounds.Output;
            source.volume = 0f;
            _sources.Add(source);
            return source;
        }

        private void CreateSources()
        {
            if (_sounds == null || _sources.Count != 0) return;
            var clips = new[] { _sounds.IdleLoop, _sounds.ForwardLoop ?? _sounds.IdleLoop, _sounds.ReverseLoop ?? _sounds.IdleLoop };
            var rpm = new[] { _sounds.IdleReferenceRpm, _sounds.ForwardReferenceRpm, _sounds.ReverseReferenceRpm };
            for (var i = 0; i < clips.Length; i++)
            {
                // F4D dùng một bản thu liên tục và đổi pitch theo RPM, không chồng ba bản sao cùng pha.
                var found = -1;
                for (var j = 0; j < _loops.Count; j++) if (_loops[j].clip == clips[i]) { found = j; break; }
                if (found < 0)
                {
                    found = _loops.Count; _loops.Add(Source(clips[i], true));
                    _loopGains.Add(0f); _loopTargets.Add(0f); _loopRpm.Add(Mathf.Max(1, rpm[i]));
                }
                _slot[i] = found;
            }
            _intro = Source(_sounds.EngineStart); _stop = Source(_sounds.EngineStop);
            _beep = Source(_sounds.ReverseBeep, true); _horn = Source();
            _fan = Source(_sounds.FanLoop, true); _effects = Source(); _door = Source();
        }

        public void SetState(VehicleAudioState state)
        {
            var previous = _state.Engine; _state = state;
            if (_sounds == null || !isActiveAndEnabled) return;
            CreateSources();
            if (!_initialized)
            {
                _initialized = true;
                // Scene bắt đầu với máy đang chạy: vào idle, không tự phát lại thao tác đề.
                if (state.Engine == VehicleEnginePhase.Running) _resync = true;
                else if (state.Engine == VehicleEnginePhase.Cranking && CanPlay) BeginStart();
                return;
            }
            if (previous == state.Engine) return;
            if (!CanPlay) { StopAll(); _resync = true; return; }
            if (state.Engine == VehicleEnginePhase.Cranking ||
                (state.Engine == VehicleEnginePhase.Running && previous == VehicleEnginePhase.Off)) BeginStart();
            if (state.Engine == VehicleEnginePhase.Off)
            {
                _intro.Stop(); _hasIntro = false; _beep.Stop();
                if (previous != VehicleEnginePhase.Running || AudioSettings.dspTime < _loopAt) StopLoops();
                // Nhả chìa sớm khi đang đề không được phát tiếng tắt của máy đã nổ.
                if (previous == VehicleEnginePhase.Running && _stop.clip != null)
                { _stop.volume = _gain * _sounds.EngineGain; _stop.Play(); StopCount++; }
            }
        }

        private bool CanPlay => _sounds != null && _gain > 0f && Time.timeScale > 0f && !_paused && isActiveAndEnabled;

        private void BeginStart()
        {
            StopLoops(); _intro.Stop(); _stop.Stop(); _hasIntro = _intro.clip != null;
            if (!_hasIntro) return;
            _intro.volume = _gain * _sounds.EngineGain;
            _introAt = AudioSettings.dspTime + .03;
            _introEnd = _introAt + _intro.clip.length;
            _intro.PlayScheduled(_introAt); StartCount++;
        }

        private void ScheduleLoops()
        {
            if (_scheduled || _state.Engine != VehicleEnginePhase.Running) return;
            _loopAt = System.Math.Max(AudioSettings.dspTime + .03, _hasIntro ? _introEnd : 0);
            foreach (var source in _loops) if (source.clip != null) source.PlayScheduled(_loopAt);
            _scheduled = true;
        }

        private void StopLoops()
        {
            foreach (var source in _loops) source.Stop();
            _scheduled = false;
            for (var i = 0; i < _loopGains.Count; i++) _loopGains[i] = 0f;
        }

        private void StopAll()
        {
            foreach (var source in _sources) if (source != null) source.Stop();
            _pausedSources.Clear(); _hasIntro = _scheduled = false;
            for (var i = 0; i < _loopGains.Count; i++) _loopGains[i] = 0f;
        }

        public void ResetPlayback()
        {
            StopAll(); _initialized = false; _resync = false;
            _state = new VehicleAudioState(VehicleEnginePhase.Off, 0);
        }

        private void SettingsChanged()
        {
            var wasSilent = _gain <= 0f;
            _gain = VehicleAudioSettings.Gain;
            if (_gain <= 0f) StopAll();
            else if (wasSilent) _resync = true; // không phát bù đề/còi/công tắc đã bị mute
            ApplyVolumes();
        }

        private void SetPaused(bool paused)
        {
            if (_paused == paused) return;
            _paused = paused;
            if (paused)
            {
                _pauseAt = AudioSettings.dspTime;
                // Huỷ lịch chưa bắt đầu; lịch mới được tính theo thời gian còn lại của tiếng đề sau resume.
                if (_scheduled && _pauseAt < _loopAt) StopLoops();
                foreach (var source in _sources)
                    if (source.isPlaying) { source.Pause(); _pausedSources.Add(source); }
            }
            else
            {
                var now = AudioSettings.dspTime;
                if (_hasIntro) _introEnd += now - _pauseAt;
                foreach (var source in _pausedSources) if (source != null) source.UnPause();
                _pausedSources.Clear();
                // Pause có thể xảy ra trước cả buffer đầu tiên của tiếng đề.
                if (_hasIntro && _pauseAt < _introAt)
                { _intro.Stop(); _introAt = now + .03; _introEnd = _introAt + _intro.clip.length; _intro.PlayScheduled(_introAt); }
            }
        }

        private void LateUpdate()
        {
            if (_sounds == null || !_initialized) return;
            SetPaused(Time.timeScale <= 0f);
            if (!CanPlay) return;
            if (_resync) { _resync = false; if (_state.Engine == VehicleEnginePhase.Running) ScheduleLoops(); }
            if (_state.Engine == VehicleEnginePhase.Running) ScheduleLoops();
            if (_hasIntro && AudioSettings.dspTime >= _introEnd) _hasIntro = false;

            var mix = VehicleEngineMix.Calculate(_state, _sounds.IdleReferenceRpm);
            for (var i = 0; i < _loopTargets.Count; i++) _loopTargets[i] = 0;
            _loopTargets[_slot[0]] += mix.Idle;
            _loopTargets[_slot[1]] += mix.Forward;
            _loopTargets[_slot[2]] += mix.Reverse;
            var beforeLoop = _scheduled && AudioSettings.dspTime < _loopAt;
            for (var i = 0; i < _loops.Count; i++)
            {
                var step = Time.unscaledDeltaTime / Mathf.Max(.02f, _sounds.CrossfadeSeconds);
                _loopGains[i] = beforeLoop ? _loopTargets[i] : Mathf.MoveTowards(_loopGains[i], _loopTargets[i], step);
                // Giữ đúng tốc độ của đoạn đề; bíp và còi luôn ở nguồn pitch = 1 riêng.
                var pitch = VehicleEngineVoice.Calculate(_state, _sounds, _loopRpm[i]).Pitch;
                _loops[i].pitch = beforeLoop ? 1f : Mathf.Lerp(_loops[i].pitch, pitch, 1f - Mathf.Exp(-Time.unscaledDeltaTime / .22f));
            }
            if (_scheduled && _state.Engine == VehicleEnginePhase.Off && _loopGains.TrueForAll(g => g <= 0f)) StopLoops();
            Loop(_beep, _state.Engine == VehicleEnginePhase.Running && _state.Reverse);
            Loop(_fan, _state.Fan);
            ApplyVolumes();
        }

        private static void Loop(AudioSource source, bool active)
        {
            if (active && source.clip != null) { if (!source.isPlaying) source.Play(); }
            else if (source.isPlaying) source.Stop();
        }
        private void ApplyVolumes()
        {
            if (_intro == null) return;
            _intro.volume = _stop.volume = _gain * _sounds.EngineGain;
            for (var i = 0; i < _loops.Count; i++) _loops[i].volume = _gain * _sounds.EngineGain * _loopGains[i];
            _beep.volume = _gain * _sounds.BeepGain; _horn.volume = _gain * _sounds.HornGain;
            _fan.volume = _gain * _sounds.FanGain; _effects.volume = _gain * _sounds.InteractionGain;
            _door.volume = _gain * _sounds.InteractionGain;
        }

        /// <returns>false khi bị mute/pause, thiếu clip hoặc còi cũ chưa kết thúc.</returns>
        public bool Play(VehicleSound sound)
        {
            if (!CanPlay) return false;
            var clip = _sounds.Clip(sound);
            if (clip == null) return false;
            CreateSources(); ApplyVolumes();
            var door = sound == VehicleSound.DoorOpen || sound == VehicleSound.DoorClose;
            var source = sound == VehicleSound.Horn ? _horn : door ? _door : _effects;
            if (sound == VehicleSound.Horn && source.isPlaying) return false;
            if (door) source.Stop(); // thao tác lên/xuống mới thay chu kỳ cửa cũ, không chồng hai tiếng cửa
            source.PlayOneShot(clip); LastCue = sound; CueCount++;
            return true;
        }
    }
}
