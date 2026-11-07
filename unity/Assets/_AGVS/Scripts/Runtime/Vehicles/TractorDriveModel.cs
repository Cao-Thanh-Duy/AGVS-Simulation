using System;
using UnityEngine;

namespace AGVS.Vehicles
{
    /// <summary>
    /// Logic lái thuần của xe đầu kéo: lực kéo lấy từ <see cref="F4DPowertrain"/>, cộng lực cản, phanh rồi ra tốc độ; góc
    /// lái và tốc độ quay thân xe theo mô hình xe đạp (bicycle model). Không dùng Unity runtime để test EditMode;
    /// <see cref="TractorController"/> áp kết quả lên Rigidbody. Tốc độ tối đa 27 km/h, 3.700 kg theo tài liệu xe;
    /// tốc độ số L, số R, các hệ số phanh và lực cản là giá trị minh hoạ.
    /// </summary>
    public sealed class TractorDriveModel
    {
        public const float MaxForwardKmh = 27f;
        public const float MaxLowGearKmh = 12f;
        public const float MaxReverseKmh = 8f;
        public const float MaxSteerDegrees = 35f;
        /// <summary>Khoảng cách trục đo từ model F4D (Wheel_FL/RL), mét.</summary>
        public const float Wheelbase = 1.615f;
        private const float KmhPerMs = 3.6f;
        private const float StoppedMs = 0.15f;
        private const float Gravity = 9.81f;
        // Bàn phím chỉ có bật / tắt nên bàn đạp ga đi dần như chân người; bám đường cầu sau giới hạn lực kéo (minh hoạ)
        private const float PedalRise = 1.2f, PedalFall = 4f;
        private const float LitresPerKwh = 0.3f, TankLitres = 60f;
        private const float RearGrip = 0.7f * 0.55f;

        private float _pedal;

        /// <summary>Tổng khối lượng, kg: xe + tải kéo theo (dolly tăng ở phần nối dolly).</summary>
        public float Mass { get; set; } = 3700f;
        public float RollingResistance { get; set; } = 0.02f;
        public float BrakeDeceleration { get; set; } = 3.5f;
        public float ParkingBrakeDeceleration { get; set; } = 5f;
        public float SteerRateDegrees { get; set; } = 41.6f;

        public F4DPowertrain Powertrain { get; } = new();
        /// <summary>m/s, âm = lùi.</summary>
        public float Speed { get; private set; }
        /// <summary>Gia tốc dọc thân xe khung vừa rồi, m/s²; cho phuộc.</summary>
        public float Acceleration { get; private set; }
        /// <summary>Độ, dương = lái phải.</summary>
        public float SteerAngle { get; private set; }
        public F4DGear Gear { get; private set; } = F4DGear.N;
        public bool ParkingBrake { get; private set; } = true;
        public bool EngineRunning { get; set; } = true;
        /// <summary>Vòng tua khi máy chưa chạy (đề).</summary>
        public float CrankRpm { get; set; }

        public float SpeedKmh => Mathf.Abs(Speed) * KmhPerMs;
        public bool IsStopped => Mathf.Abs(Speed) < StoppedMs;
        /// <summary>Độ / giây, dương = quay phải (hướng xe tăng).</summary>
        public float YawRateDegrees => Speed / Wheelbase * Mathf.Tan(SteerAngle * Mathf.Deg2Rad) * Mathf.Rad2Deg;
        /// <summary>Gia tốc ngang, m/s², dương = xe đang cua phải.</summary>
        public float LateralAcceleration => Speed * YawRateDegrees * Mathf.Deg2Rad;

        public float OdometerKm { get; private set; }
        public float EngineHours { get; private set; }
        /// <summary>Mức nhiên liệu, %; tiêu hao minh hoạ theo công suất, chưa làm máy chết khi hết.</summary>
        public float FuelPercent { get; private set; } = 80f;

        /// <summary>Thao tác bị từ chối, kèm lý do hiện cho người lái.</summary>
        public event Action<string> Rejected;

        public void Step(float throttle, float brake, float steer, float dt)
        {
            if (dt <= 0f) return;
            SteerAngle = Mathf.MoveTowards(SteerAngle, Mathf.Clamp(steer, -1f, 1f) * MaxSteerDegrees, SteerRateDegrees * dt);
            brake = Mathf.Clamp01(brake);
            var before = Speed;

            throttle = Mathf.Clamp01(throttle);
            _pedal = Mathf.MoveTowards(_pedal, throttle, (throttle > _pedal ? PedalRise : PedalFall) * dt);

            if (EngineRunning) Powertrain.Step(_pedal, Gear, Mathf.Abs(Speed), dt);
            else Powertrain.StepStopped(CrankRpm, dt);

            var direction = Gear switch { F4DGear.R => -1f, F4DGear.N => 0f, _ => 1f };
            var limit = F4DPowertrain.MaxSpeedKmh(Gear) / KmhPerMs;
            var force = Mathf.Min(Powertrain.WheelForce, RearGrip * Mass * Gravity);
            if (force > 0f && direction != 0f && !ParkingBrake && Speed * direction < limit)
                Speed = Mathf.MoveTowards(Speed, direction * limit, force / Mass * dt);

            var resist = RollingResistance * Gravity + brake * BrakeDeceleration + (ParkingBrake ? ParkingBrakeDeceleration : 0f);
            if (force < 0f) resist -= force / Mass; // phanh động cơ
            // số thấp hơn tốc độ đang chạy (vd. D → L ở 20 km/h): động cơ ghìm xe về giới hạn của số
            if (direction != 0f && Speed * direction > limit) resist += BrakeDeceleration * 0.5f;
            Speed = Mathf.MoveTowards(Speed, 0f, resist * dt);
            Acceleration = (Speed - before) / dt;
            OdometerKm += Mathf.Abs(Speed) * dt / 1000f;
            if (EngineRunning)
            {
                EngineHours += dt / 3600f;
                FuelPercent = Mathf.Max(0f, FuelPercent - Mathf.Max(Powertrain.PowerKw, 2f) * LitresPerKwh / 3600f / TankLitres * 100f * dt);
            }
        }

        /// <summary>Lên / xuống một nấc trên cần số theo thứ tự R – N – D – L.</summary>
        public bool ShiftUp() => TryShift(Gear switch { F4DGear.R => F4DGear.N, F4DGear.N => F4DGear.D, _ => F4DGear.L });

        public bool ShiftDown() => TryShift(Gear switch { F4DGear.L => F4DGear.D, F4DGear.D => F4DGear.N, _ => F4DGear.R });

        /// <summary>M-095 §3.2: không đổi hướng khi xe còn chuyển động.</summary>
        public bool TryShift(F4DGear target)
        {
            if (target == Gear) return false;
            var reverses = target == F4DGear.R ? Speed > StoppedMs : target != F4DGear.N && Speed < -StoppedMs;
            if (reverses)
            {
                Rejected?.Invoke("Dừng hẳn xe trước khi đổi hướng.");
                return false;
            }
            Gear = target;
            return true;
        }

        public void ToggleParkingBrake()
        {
            if (!ParkingBrake && !IsStopped)
            {
                Rejected?.Invoke("Không gài phanh tay khi xe chưa dừng hẳn.");
                return;
            }
            ParkingBrake = !ParkingBrake;
        }

        /// <summary>Va chạm: xe dừng ngay.</summary>
        public void Stop() => Speed = 0f;
    }
}
