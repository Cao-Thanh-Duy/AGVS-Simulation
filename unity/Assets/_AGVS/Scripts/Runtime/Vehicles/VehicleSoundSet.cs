using UnityEngine;
using UnityEngine.Audio;

namespace AGVS.Vehicles
{
    public enum VehicleSound { Horn, SwitchOn, SwitchOff, IgnitionOn, IgnitionStart, IgnitionOff, DoorOpen, DoorClose }

    /// <summary>Bank âm của một loại xe; dùng chung asset giữa các scene, không giữ trạng thái runtime.</summary>
    [CreateAssetMenu(menuName = "AGVS/Âm thanh/Bộ âm xe", fileName = "VS_Vehicle")]
    public sealed class VehicleSoundSet : ScriptableObject
    {
        [SerializeField] private AudioMixerGroup _output;
        [Header("Động cơ: đề một lần → các vòng lặp → tắt một lần")]
        [SerializeField] private AudioClip _engineStart, _idleLoop, _forwardLoop, _reverseLoop, _engineStop;
        [Tooltip("Vòng tua tham chiếu để căn cao độ; là thông số nghe thử, không xác nhận vòng tua bản thu.")]
        [SerializeField, Min(1)] private float _idleReferenceRpm = 830f, _forwardReferenceRpm = 830f, _reverseReferenceRpm = 830f;
        [SerializeField, Range(0, 2)] private float _engineGain = 1f;
        [SerializeField, Range(.02f, 1f)] private float _crossfadeSeconds = .18f;
        [SerializeField, Range(1, 3.5f)] private float _maxEnginePitch = 3.1f;
        [Header("Cao độ máy tăng dần theo tốc độ — cùng thang cho mọi số")]
        [Tooltip("Bật cho F4D: đổi cao độ của âm gốc theo tốc độ thực khi ở D/L/R; không giảm volume theo tốc độ.")]
        [SerializeField] private bool _pitchFollowsSpeed;
        [Tooltip("Mốc cao độ lớn nhất trên thang chung. 0 = idle; 28 km/h = mức 10, kể cả số lùi.")]
        [SerializeField, Min(1)] private float _speedReferenceKmh = 28f;
        [Header("Nguồn độc lập: bíp giữ nhịp/cao độ khi RPM đổi")]
        [SerializeField] private AudioClip _reverseBeep, _horn, _fanLoop;
        [SerializeField, Range(0, 2)] private float _beepGain = 1f, _hornGain = 1f, _fanGain = .5f;
        [Header("Thao tác cơ khí — không dùng bank UI")]
        [SerializeField] private AudioClip _switchOn, _switchOff, _ignitionOn, _ignitionStart, _ignitionOff, _doorOpen, _doorClose;
        [SerializeField, Range(0, 2)] private float _interactionGain = .8f;
        [Header("Khoảng nghe 3D (mét)")]
        [SerializeField, Min(.1f)] private float _minDistance = 3f;
        [SerializeField, Min(1)] private float _maxDistance = 80f;

        public AudioMixerGroup Output => _output;
        public AudioClip EngineStart => _engineStart;
        public AudioClip IdleLoop => _idleLoop;
        public AudioClip ForwardLoop => _forwardLoop;
        public AudioClip ReverseLoop => _reverseLoop;
        public AudioClip EngineStop => _engineStop;
        public AudioClip ReverseBeep => _reverseBeep;
        public AudioClip Horn => _horn;
        public AudioClip FanLoop => _fanLoop;
        public AudioClip SwitchOn => _switchOn;
        public AudioClip SwitchOff => _switchOff;
        public AudioClip IgnitionOn => _ignitionOn;
        public AudioClip IgnitionStart => _ignitionStart;
        public AudioClip IgnitionOff => _ignitionOff;
        public AudioClip DoorOpen => _doorOpen;
        public AudioClip DoorClose => _doorClose;
        public float IdleReferenceRpm => _idleReferenceRpm;
        public float ForwardReferenceRpm => _forwardReferenceRpm;
        public float ReverseReferenceRpm => _reverseReferenceRpm;
        public float EngineGain => _engineGain;
        public float CrossfadeSeconds => _crossfadeSeconds;
        public float MaxEnginePitch => _maxEnginePitch;
        public float SpeedReferenceKmh => _speedReferenceKmh;
        public bool PitchFollowsSpeed => _pitchFollowsSpeed;
        public float BeepGain => _beepGain;
        public float HornGain => _hornGain;
        public float FanGain => _fanGain;
        public float InteractionGain => _interactionGain;
        public float MinDistance => _minDistance;
        public float MaxDistance => _maxDistance;

        public AudioClip Clip(VehicleSound sound) => sound switch
        {
            VehicleSound.Horn => Horn, VehicleSound.SwitchOn => SwitchOn, VehicleSound.SwitchOff => SwitchOff,
            VehicleSound.IgnitionOn => IgnitionOn, VehicleSound.IgnitionStart => IgnitionStart,
            VehicleSound.IgnitionOff => IgnitionOff, VehicleSound.DoorOpen => DoorOpen, VehicleSound.DoorClose => DoorClose,
            _ => null,
        };
    }
}
