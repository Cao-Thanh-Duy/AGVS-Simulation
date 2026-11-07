using AGVS.Vehicles;
using NUnit.Framework;

namespace AGVS.Tests
{
    public sealed class F4DPowertrainTests
    {
        private const float Dt = 0.02f;

        private static F4DPowertrain Settled(float throttle, F4DGear gear, float speed)
        {
            var p = new F4DPowertrain();
            for (var t = 0f; t < 4f; t += Dt) p.Step(throttle, gear, speed, Dt);
            return p;
        }

        [Test]
        public void Duong_cong_mo_men_khop_cong_suat_43_kW_o_2500_vong()
        {
            var kw = F4DPowertrain.MaxTorqueAt(F4DPowertrain.RatedRpm) * F4DPowertrain.RatedRpm * 2f * UnityEngine.Mathf.PI / 60f / 1000f;
            Assert.That(kw, Is.EqualTo(43f).Within(0.5f));
        }

        [Test]
        public void Bo_dieu_toc_cat_mo_men_o_vong_tua_toi_da()
        {
            Assert.That(F4DPowertrain.MaxTorqueAt(F4DPowertrain.MaxRpm), Is.EqualTo(0f));
        }

        [Test]
        public void Nha_ga_giu_vong_tua_khong_tai()
        {
            Assert.That(Settled(0f, F4DGear.N, 0f).Rpm, Is.EqualTo(F4DPowertrain.IdleRpm).Within(1f));
        }

        [Test]
        public void So_N_rua_ga_len_toi_vong_tua_toi_da_khong_co_luc_keo()
        {
            var p = Settled(1f, F4DGear.N, 0f);
            Assert.That(p.Rpm, Is.EqualTo(F4DPowertrain.MaxRpm).Within(1f));
            Assert.That(p.WheelForce, Is.EqualTo(0f));
        }

        [Test]
        public void Xe_dung_ga_het_co_vong_tua_dung_o_stall_va_bien_mo_khuech_dai()
        {
            var p = Settled(1f, F4DGear.D, 0f);
            Assert.That(p.Rpm, Is.EqualTo(F4DPowertrain.StallRpm).Within(1f));
            Assert.That(p.TorqueRatio, Is.EqualTo(F4DPowertrain.StallTorqueRatio).Within(0.01f));
        }

        [Test]
        public void So_thap_luc_keo_lon_hon_so_cao_cung_vong_tua()
        {
            var low = Settled(1f, F4DGear.L, 0f);
            var high = Settled(1f, F4DGear.D, 0f);
            Assert.That(low.Rpm, Is.EqualTo(high.Rpm).Within(1f));
            Assert.That(low.WheelForce / high.WheelForce,
                Is.EqualTo(F4DPowertrain.GearRatio(F4DGear.L) / F4DPowertrain.GearRatio(F4DGear.D)).Within(0.01f));
        }

        [Test]
        public void So_L_luc_keo_khi_dung_gan_25_kN_cua_xe()
        {
            Assert.That(Settled(1f, F4DGear.L, 0f).WheelForce, Is.EqualTo(25000f).Within(4000f));
        }

        [Test]
        public void Cung_toc_do_so_thap_vong_tua_cao_hon_so_cao()
        {
            const float speed = 3f;
            Assert.That(Settled(0.5f, F4DGear.L, speed).Rpm, Is.GreaterThan(Settled(0.5f, F4DGear.D, speed).Rpm));
        }

        [Test]
        public void Nha_ga_khi_dang_chay_co_phanh_dong_co()
        {
            Assert.That(Settled(0f, F4DGear.D, 6f).WheelForce, Is.LessThan(0f));
        }

        [Test]
        public void Tat_may_vong_tua_ve_0()
        {
            var p = Settled(0f, F4DGear.N, 0f);
            for (var t = 0f; t < 2f; t += Dt) p.StepStopped(0f, Dt);
            Assert.That(p.Rpm, Is.EqualTo(0f));
            Assert.That(p.WheelForce, Is.EqualTo(0f));
        }
    }

    public sealed class LeafSuspensionModelTests
    {
        private const float Dt = 0.02f;

        private static LeafSuspensionModel Run(float accel, float lateral, float speed = 0f, float seconds = 4f)
        {
            var s = new LeafSuspensionModel();
            for (var t = 0f; t < seconds; t += Dt) s.Step(accel, lateral, speed, 0f, Dt);
            return s;
        }

        [Test]
        public void Phanh_chui_dau_ga_ngoc_dau()
        {
            Assert.That(Run(-3f, 0f).Pitch, Is.GreaterThan(0.5f));
            Assert.That(Run(2f, 0f).Pitch, Is.LessThan(-0.5f));
        }

        [Test]
        public void Cua_phai_than_nghieng_ra_ngoai()
        {
            Assert.That(Run(0f, 2f).Roll, Is.GreaterThan(0.5f));
            Assert.That(Run(0f, -2f).Roll, Is.LessThan(-0.5f));
        }

        [Test]
        public void Dung_yen_khong_nhun_phanh_xong_tro_ve_can_bang()
        {
            var s = Run(-3f, 0f, 0f, 1f);
            for (var t = 0f; t < 5f; t += Dt) s.Step(0f, 0f, 0f, 0f, Dt);
            Assert.That(s.Pitch, Is.EqualTo(0f).Within(0.02f));
            Assert.That(s.Heave, Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void Xe_chay_co_nhun_theo_mat_duong_trong_gioi_han()
        {
            var s = new LeafSuspensionModel();
            var peak = 0f;
            for (var t = 0f; t < 20f; t += Dt)
            {
                s.Step(0f, 0f, 7.5f, 0f, Dt);
                peak = UnityEngine.Mathf.Max(peak, UnityEngine.Mathf.Abs(s.Heave));
            }
            Assert.That(peak, Is.GreaterThan(0.001f).And.LessThanOrEqualTo(0.03f));
        }
    }
}
