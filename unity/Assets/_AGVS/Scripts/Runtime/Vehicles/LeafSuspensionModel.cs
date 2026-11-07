using UnityEngine;

namespace AGVS.Vehicles
{
    /// <summary>
    /// Phuộc nhíp lá (logic thuần): lò xo – giảm chấn cho độ chúi, độ nghiêng, độ nhún của phần thân treo. Gia tốc dọc
    /// làm chúi đầu (phanh) hoặc ngóc đầu (ga), gia tốc ngang làm nghiêng ra ngoài cua, mặt đường và động cơ làm thân rung.
    /// Xe F4D không có số đo nhíp nên tần số, độ cứng và biên độ đều là giá trị minh hoạ.
    /// </summary>
    public sealed class LeafSuspensionModel
    {
        private const float MaxPitch = 2.5f, MaxRoll = 3f, MaxHeave = 0.03f;
        private const float MaxStep = 0.01f;

        public float NaturalFrequencyHz { get; set; } = 1.6f;
        public float DampingRatio { get; set; } = 0.35f;
        /// <summary>Độ chúi tĩnh trên mỗi m/s² gia tốc dọc.</summary>
        public float PitchPerAccel { get; set; } = 0.45f;
        /// <summary>Độ nghiêng tĩnh trên mỗi m/s² gia tốc ngang.</summary>
        public float RollPerAccel { get; set; } = 0.9f;
        /// <summary>Biên độ mấp mô mặt đường, mét, ở 27 km/h.</summary>
        public float RoadAmplitude { get; set; } = 0.012f;

        /// <summary>Độ quanh trục ngang, dương = chúi đầu.</summary>
        public float Pitch { get; private set; }
        /// <summary>Độ quanh trục dọc, dương = nghiêng trái (cua phải).</summary>
        public float Roll { get; private set; }
        /// <summary>Mét, âm = thân xe hạ xuống.</summary>
        public float Heave { get; private set; }
        /// <summary>Rung động cơ, mét, cộng vào độ nhún để hiển thị.</summary>
        public float EngineShake { get; private set; }

        private float _pitchVel, _rollVel, _heaveVel, _travel;

        public void Step(float accel, float lateralAccel, float speed, float rpm, float dt)
        {
            _travel += Mathf.Abs(speed) * dt;
            var amount = Mathf.Clamp01(Mathf.Abs(speed) / 7.5f);
            var road = (Mathf.PerlinNoise(_travel * 0.9f, 3.7f) - 0.5f) * 2f * RoadAmplitude * amount;
            for (var left = dt; left > 0f; left -= MaxStep)
            {
                var h = Mathf.Min(left, MaxStep);
                Pitch = Spring(Pitch, ref _pitchVel, -accel * PitchPerAccel, h);
                Roll = Spring(Roll, ref _rollVel, lateralAccel * RollPerAccel, h);
                Heave = Spring(Heave, ref _heaveVel, road, h);
            }
            Pitch = Mathf.Clamp(Pitch, -MaxPitch, MaxPitch);
            Roll = Mathf.Clamp(Roll, -MaxRoll, MaxRoll);
            Heave = Mathf.Clamp(Heave, -MaxHeave, MaxHeave);
            // Diesel 4 kỳ 4 xy-lanh nổ 2 lần mỗi vòng; rung rõ nhất ở không tải, giảm khi tua cao
            EngineShake = rpm < 100f ? 0f : 0.0012f * Mathf.Clamp01(1200f / rpm) * Mathf.Sin(_phase += rpm / 60f * 2f * Mathf.PI * 2f * dt);
        }

        private float _phase;

        /// <summary>Va chạm: thân xe giật về trước theo tốc độ lúc va.</summary>
        public void Kick(float speedMs) => _pitchVel += Mathf.Clamp(speedMs * 6f, -40f, 40f);

        private float Spring(float x, ref float v, float target, float h)
        {
            var w = 2f * Mathf.PI * NaturalFrequencyHz;
            v += (w * w * (target - x) - 2f * DampingRatio * w * v) * h;
            return x + v * h;
        }
    }
}
