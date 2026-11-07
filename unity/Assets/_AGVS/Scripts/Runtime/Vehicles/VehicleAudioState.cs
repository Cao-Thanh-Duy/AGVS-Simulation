using UnityEngine;

namespace AGVS.Vehicles
{
    public enum VehicleEnginePhase { Off, Cranking, Running }

    /// <summary>Đầu vào chung; adapter của xe/scene chuyển logic lái thành dữ liệu này.</summary>
    public readonly struct VehicleAudioState
    {
        public readonly VehicleEnginePhase Engine;
        public readonly float Rpm, Load, SpeedKmh;
        public readonly bool Reverse, Fan, InDrive;
        public VehicleAudioState(VehicleEnginePhase engine, float rpm, float load = 0f, bool reverse = false, bool fan = false,
            float speedKmh = 0f, bool inDrive = false)
        {
            Engine = engine; Rpm = rpm; Load = load; Reverse = reverse; Fan = fan;
            SpeedKmh = speedKmh; InDrive = inDrive;
        }
    }

    /// <summary>Cao độ máy theo tốc độ chung cho mọi số; không thay vòng tua hay âm lượng.</summary>
    public readonly struct VehicleEngineVoice
    {
        public readonly float Pitch;
        private VehicleEngineVoice(float pitch) { Pitch = pitch; }
        private static float Finite(float value, float fallback = 0f) =>
            float.IsNaN(value) || float.IsInfinity(value) ? fallback : value;

        public static VehicleEngineVoice Calculate(VehicleAudioState state, VehicleSoundSet sounds, float referenceRpm)
        {
            var reference = Mathf.Max(1f, Finite(referenceRpm, 830f));
            var pitch = Mathf.Clamp(Finite(state.Rpm, reference) / reference, .8f, sounds.MaxEnginePitch);
            if (sounds.PitchFollowsSpeed && state.InDrive)
            {
                // Một thang duy nhất: 0 km/h = tiếng idle, 28 km/h = tiếng máy cao nhất.
                // R ở 8 km/h chỉ tới mức ~3,6/10 dù RPM vật lý đang cao; không chia theo giới hạn số.
                var speed = Mathf.Clamp01(Mathf.Abs(Finite(state.SpeedKmh)) / Mathf.Max(1f, sounds.SpeedReferenceKmh));
                var idlePitch = Mathf.Clamp(sounds.IdleReferenceRpm / reference, .8f, sounds.MaxEnginePitch);
                pitch = Mathf.Lerp(idlePitch, sounds.MaxEnginePitch, speed);
            }
            return new(pitch);
        }
    }

    /// <summary>Trọng số có tổng bằng 1, không nhân thêm cả ba lớp máy khi đổi trạng thái.</summary>
    public readonly struct VehicleEngineMix
    {
        public readonly float Idle, Forward, Reverse;
        public VehicleEngineMix(float idle, float forward, float reverse)
        { Idle = idle; Forward = forward; Reverse = reverse; }

        public static VehicleEngineMix Calculate(VehicleAudioState state, float idleRpm)
        {
            if (state.Engine != VehicleEnginePhase.Running) return new(0, 0, 0);
            if (state.Reverse) return new(0, 0, 1);
            var rpm = float.IsNaN(state.Rpm) ? 0f : state.Rpm;
            var rev = Mathf.Clamp01((rpm - Mathf.Max(1f, idleRpm)) / Mathf.Max(1f, idleRpm));
            var load = float.IsNaN(state.Load) ? 0f : Mathf.Clamp01(state.Load);
            var forward = Mathf.Clamp01(Mathf.Max(rev, load) * 1.5f);
            return new(1f - forward, forward, 0);
        }
    }
}
