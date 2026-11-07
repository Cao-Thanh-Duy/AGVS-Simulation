using UnityEngine;

namespace AGVS.Vehicles
{
    /// <summary>
    /// Cụm động lực F4D (logic thuần): động cơ diesel Cummins QSF 2.8 → biến mô → hộp số tự động OKAMURA → cầu sau.
    /// Có từ tài liệu xe: 43 kW @ 2.500 v/ph, số D / L / R / N, 27 km/h, lực kéo 25 kN. Đường cong mô-men, hệ số biến mô,
    /// tỉ số truyền và nhiệt độ là giá trị minh hoạ, chọn sao cho khớp các số trên.
    /// Số thấp (L) tỉ số lớn: cùng vòng tua cho lực kéo lớn, tốc độ nhỏ. Số cao (D) ngược lại.
    /// </summary>
    public sealed class F4DPowertrain
    {
        public const float IdleRpm = 800f, RatedRpm = 2500f, MaxRpm = 2700f, StallRpm = 2100f;
        public const float WheelRadius = 0.3f;
        public const float StallTorqueRatio = 2.2f;
        private const float Efficiency = 0.85f;
        private const float CouplingSpeedRatio = 0.85f;
        // Động cơ ở khoảng 2.650 v/ph lúc đó, còn đủ mô-men thắng lực cản lăn
        private const float TopTurbineRpm = 2400f;
        private const float CreepThrottle = 0.12f;
        private const float EngineBrakeTorque = 30f;
        private const float RpmRise = 2200f, RpmFall = 1600f;
        private const float RpmPerRadS = 60f / (2f * Mathf.PI);
        private const float AmbientC = 30f;
        private static readonly float[,] TorqueCurve =
        {
            { 0f, 0f }, { 800f, 130f }, { 1200f, 170f }, { 1600f, 195f }, { 2000f, 190f }, { 2500f, 164f }, { 2700f, 0f },
        };

        public float Rpm { get; private set; }
        /// <summary>Mô-men tại trục khuỷu, N·m.</summary>
        public float EngineTorque { get; private set; }
        /// <summary>Hệ số khuếch đại của biến mô: 2,2 khi xe đứng, 1 khi khớp.</summary>
        public float TorqueRatio { get; private set; } = 1f;
        /// <summary>Lực kéo ở bánh sau, N; âm = phanh động cơ.</summary>
        public float WheelForce { get; private set; }
        public float PowerKw => EngineTorque * Rpm / RpmPerRadS / 1000f;
        /// <summary>Phần mô-men đang dùng so với mô-men tối đa tại vòng tua hiện tại, 0–1.</summary>
        public float Load { get; private set; }
        public float CoolantC { get; private set; } = AmbientC;
        public float TransmissionOilC { get; private set; } = AmbientC;

        /// <summary>Mô-men tối đa theo vòng tua, nội suy bảng; trên 2.700 v/ph bộ điều tốc cắt nhiên liệu.</summary>
        public static float MaxTorqueAt(float rpm)
        {
            if (rpm >= MaxRpm) return 0f;
            for (var i = 1; i < TorqueCurve.GetLength(0); i++)
            {
                if (rpm > TorqueCurve[i, 0]) continue;
                var t = Mathf.InverseLerp(TorqueCurve[i - 1, 0], TorqueCurve[i, 0], rpm);
                return Mathf.Lerp(TorqueCurve[i - 1, 1], TorqueCurve[i, 1], t);
            }
            return 0f;
        }

        /// <summary>Tốc độ tối đa theo số, km/h: D 27 theo tài liệu xe, L và R minh hoạ.</summary>
        public static float MaxSpeedKmh(F4DGear gear) => gear switch
        {
            F4DGear.D => TractorDriveModel.MaxForwardKmh,
            F4DGear.L => TractorDriveModel.MaxLowGearKmh,
            F4DGear.R => TractorDriveModel.MaxReverseKmh,
            _ => 0f,
        };

        /// <summary>Tỉ số truyền tổng từ tua-bin tới bánh: chọn để đạt tốc độ tối đa của số khi tua-bin quay 2.400 v/ph.</summary>
        public static float GearRatio(F4DGear gear)
        {
            var kmh = MaxSpeedKmh(gear);
            return kmh <= 0f ? 0f : TopTurbineRpm / RpmPerRadS * WheelRadius / (kmh / 3.6f);
        }

        /// <summary>Máy không chạy: vòng tua lấy từ logic đề (0 hoặc tốc độ quay khi đề).</summary>
        public void StepStopped(float crankRpm, float dt)
        {
            Rpm = Mathf.MoveTowards(Rpm, crankRpm, RpmFall * 2f * dt);
            EngineTorque = WheelForce = Load = 0f;
            TorqueRatio = 1f;
            Cool(dt, 0f);
        }

        /// <param name="wheelSpeed">Tốc độ xe tuyệt đối, m/s.</param>
        public void Step(float throttle, F4DGear gear, float wheelSpeed, float dt)
        {
            throttle = Mathf.Clamp01(throttle);
            var ratio = GearRatio(gear);
            var turbineRpm = wheelSpeed / WheelRadius * ratio * RpmPerRadS;
            // Biến mô: xe đứng thì động cơ quay tới vòng tua stall; xe chạy thì động cơ bám tua-bin và trượt chút ít.
            // Số N không có tải nên ga đẩy vòng tua lên thẳng bộ điều tốc.
            var target = ratio > 0f
                ? Mathf.Max(IdleRpm + throttle * (StallRpm - IdleRpm), turbineRpm / 0.96f + throttle * 150f)
                : IdleRpm + throttle * (MaxRpm - IdleRpm);
            target = Mathf.Min(target, ratio > 0f ? MaxRpm + 300f : MaxRpm);
            Rpm = Mathf.MoveTowards(Mathf.Max(Rpm, 0f), target, (target > Rpm ? RpmRise : RpmFall) * dt);

            var speedRatio = Rpm > 1f ? Mathf.Clamp01(turbineRpm / Rpm) : 0f;
            TorqueRatio = Mathf.Lerp(StallTorqueRatio, 1f, speedRatio / CouplingSpeedRatio);
            var demand = Mathf.Max(throttle, ratio > 0f ? CreepThrottle : 0f); // số D / L / R nhả ga xe vẫn bò nhẹ qua biến mô
            EngineTorque = MaxTorqueAt(Rpm) * demand;
            Load = ratio > 0f || throttle > 0f ? demand : 0f;
            if (ratio <= 0f) EngineTorque *= 0.15f; // số N: chỉ thắng ma sát trong máy
            WheelForce = EngineTorque * TorqueRatio * ratio * Efficiency / WheelRadius;
            if (throttle <= 0f && speedRatio > 0.9f)
                WheelForce = -EngineBrakeTorque * (Rpm / RatedRpm) * ratio * Efficiency / WheelRadius;
            Cool(dt, Load, 1f - speedRatio);
        }

        private void Cool(float dt, float load, float slip = 0f)
        {
            // Hằng số thời gian ~90 giây để thấy kim nhiệt độ lên trong một buổi tập ngắn (minh hoạ)
            var running = Rpm > IdleRpm * 0.5f;
            var coolant = running ? Mathf.Max(85f, 85f + 12f * load - 6f) : AmbientC;
            var oil = running ? 70f + 35f * load * slip : AmbientC;
            var k = 1f - Mathf.Exp(-dt / 90f);
            CoolantC += (coolant - CoolantC) * k;
            TransmissionOilC += (oil - TransmissionOilC) * k;
        }
    }
}
