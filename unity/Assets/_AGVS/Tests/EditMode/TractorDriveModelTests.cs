using AGVS.Vehicles;
using NUnit.Framework;

namespace AGVS.Tests
{
    public sealed class TractorDriveModelTests
    {
        private const float Dt = 0.02f;

        private static TractorDriveModel Ready(F4DGear gear = F4DGear.D)
        {
            var m = new TractorDriveModel();
            m.ToggleParkingBrake();
            m.TryShift(gear);
            return m;
        }

        private static void Run(TractorDriveModel m, float seconds, float throttle, float brake = 0f, float steer = 0f)
        {
            for (var t = 0f; t < seconds; t += Dt) m.Step(throttle, brake, steer, Dt);
        }

        [Test]
        public void Phanh_tay_dang_gai_thi_ga_khong_chay()
        {
            var m = new TractorDriveModel();
            m.TryShift(F4DGear.D);
            Run(m, 3f, 1f);
            Assert.That(m.SpeedKmh, Is.EqualTo(0f));
        }

        [Test]
        public void So_N_thi_ga_khong_chay()
        {
            var m = Ready(F4DGear.N);
            Run(m, 3f, 1f);
            Assert.That(m.SpeedKmh, Is.EqualTo(0f));
        }

        [TestCase(F4DGear.D, TractorDriveModel.MaxForwardKmh)]
        [TestCase(F4DGear.L, TractorDriveModel.MaxLowGearKmh)]
        [TestCase(F4DGear.R, TractorDriveModel.MaxReverseKmh)]
        public void Ga_het_co_khong_vuot_gioi_han_cua_so(F4DGear gear, float limit)
        {
            var m = Ready(gear);
            Run(m, 40f, 1f);
            Assert.That(m.SpeedKmh, Is.EqualTo(limit).Within(0.2f));
        }

        [Test]
        public void So_R_chay_lui()
        {
            var m = Ready(F4DGear.R);
            Run(m, 2f, 1f);
            Assert.That(m.Speed, Is.LessThan(0f));
        }

        [Test]
        public void Phanh_dung_duoc_xe_va_khong_chay_nguoc()
        {
            var m = Ready();
            Run(m, 10f, 1f);
            Run(m, 8f, 0f, 1f);
            Assert.That(m.Speed, Is.EqualTo(0f));
        }

        [Test]
        public void Nha_ga_xe_cham_dan()
        {
            var m = Ready();
            Run(m, 8f, 1f);
            var before = m.SpeedKmh;
            Run(m, 2f, 0f);
            Assert.That(m.SpeedKmh, Is.LessThan(before).And.GreaterThan(0f));
        }

        [Test]
        public void Xuong_so_L_khi_dang_nhanh_thi_giam_ve_gioi_han_so_L()
        {
            var m = Ready();
            Run(m, 30f, 1f);
            Assert.That(m.TryShift(F4DGear.L), Is.True);
            Run(m, 10f, 1f);
            Assert.That(m.SpeedKmh, Is.EqualTo(TractorDriveModel.MaxLowGearKmh).Within(0.5f));
        }

        [Test]
        public void Khong_doi_huong_khi_xe_con_chay()
        {
            var m = Ready();
            string reason = null;
            m.Rejected += r => reason = r;
            Run(m, 5f, 1f);
            Assert.That(m.TryShift(F4DGear.R), Is.False);
            Assert.That(reason, Is.Not.Null);
            Assert.That(m.Gear, Is.EqualTo(F4DGear.D));
        }

        [Test]
        public void Khong_gai_phanh_tay_khi_xe_chua_dung()
        {
            var m = Ready();
            Run(m, 5f, 1f);
            m.ToggleParkingBrake();
            Assert.That(m.ParkingBrake, Is.False);
        }

        [Test]
        public void Can_so_theo_thu_tu_R_N_D_L()
        {
            var m = new TractorDriveModel();
            m.ShiftDown();
            Assert.That(m.Gear, Is.EqualTo(F4DGear.R));
            m.ShiftUp();
            m.ShiftUp();
            m.ShiftUp();
            Assert.That(m.Gear, Is.EqualTo(F4DGear.L));
        }

        [Test]
        public void Lai_phai_xe_tien_quay_phai_xe_lui_quay_nguoc()
        {
            var m = Ready();
            Run(m, 5f, 1f, 0f, 1f);
            Assert.That(m.SteerAngle, Is.EqualTo(TractorDriveModel.MaxSteerDegrees));
            Assert.That(m.YawRateDegrees, Is.GreaterThan(0f));

            var r = Ready(F4DGear.R);
            Run(r, 5f, 1f, 0f, 1f);
            Assert.That(r.YawRateDegrees, Is.LessThan(0f));
        }

        [Test]
        public void So_D_nha_ga_xe_bo_nhe_qua_bien_mo()
        {
            var m = Ready();
            Run(m, 5f, 0f);
            Assert.That(m.SpeedKmh, Is.GreaterThan(0.2f).And.LessThan(6f));
        }

        [Test]
        public void Xe_dung_thi_khong_quay_than()
        {
            var m = Ready(F4DGear.N);
            Run(m, 2f, 0f, 0f, 1f);
            Assert.That(m.YawRateDegrees, Is.EqualTo(0f));
        }
    }
}
