using AGVS.Training;
using AGVS.Vehicles;
using NUnit.Framework;

namespace AGVS.Tests
{
    /// <summary>Hệ điện F4D ở Khám phá tự do: kiểm tra đèn khi bật khoá, đèn xông, khởi động, xi-nhan 1,5 Hz, tắt khoá.</summary>
    public class F4DElectricsTests
    {
        private static readonly DashLamp[] Warnings =
        {
            DashLamp.CoolantTemp, DashLamp.OilPressure, DashLamp.Battery, DashLamp.FuelLow, DashLamp.WaterInFuel, DashLamp.AirFilter,
        };

        [Test]
        public void Khoa_OFF_thi_moi_den_tat()
        {
            var e = new F4DElectrics();
            e.ToggleHazard();
            e.ToggleBeacon();
            e.CycleLights();
            e.Tick(0.1f);
            foreach (DashLamp lamp in System.Enum.GetValues(typeof(DashLamp))) Assert.That(e.IsOn(lamp), Is.False, lamp.ToString());
            Assert.That(e.BeaconOn || e.TailLightsOn || e.LeftIndicatorOn || e.RightIndicatorOn, Is.False);
        }

        [Test]
        public void Bat_khoa_ON_thi_kiem_tra_den_va_den_xong_tu_tat()
        {
            var e = new F4DElectrics();
            Assert.That(e.TurnKey(), Is.EqualTo(KeyTurnResult.SwitchedOn));
            foreach (var lamp in Warnings) Assert.That(e.IsOn(lamp), Is.True, lamp.ToString());
            Assert.That(e.IsOn(DashLamp.ParkingBrake), Is.True);
            Assert.That(e.IsOn(DashLamp.GlowPlug), Is.True);
            Assert.That(e.IsOn(DashLamp.Gear), Is.True);

            e.Tick(F4DElectrics.GlowSeconds - 0.5f);
            Assert.That(e.IsOn(DashLamp.GlowPlug), Is.True);
            Assert.That(e.TurnKey(), Is.EqualTo(KeyTurnResult.WaitGlowPlug), "đèn xông còn sáng thì không đề");
            e.Tick(1f);
            Assert.That(e.IsOn(DashLamp.GlowPlug), Is.False);
            Assert.That(e.EngineRunning, Is.False);
        }

        [Test]
        public void Khoi_dong_xong_chi_con_den_phanh_tay_va_den_so()
        {
            var e = new F4DElectrics();
            e.TurnKey();
            e.Tick(F4DElectrics.GlowSeconds + 0.1f);
            Assert.That(e.TurnKey(), Is.EqualTo(KeyTurnResult.Cranking));
            Assert.That(e.Key, Is.EqualTo(KeyPosition.Start));
            e.Tick(F4DElectrics.CrankSeconds + 0.05f);
            Assert.That(e.EngineRunning, Is.True);
            Assert.That(e.Key, Is.EqualTo(KeyPosition.On), "thả tay chìa tự về ON");
            foreach (var lamp in Warnings) Assert.That(e.IsOn(lamp), Is.False, lamp.ToString());
            Assert.That(e.IsOn(DashLamp.ParkingBrake), Is.True);
            Assert.That(e.IsOn(DashLamp.Gear), Is.True);
            e.ParkingBrake = false;
            Assert.That(e.IsOn(DashLamp.ParkingBrake), Is.False);

            Assert.That(e.TurnKey(), Is.EqualTo(KeyTurnResult.SwitchedOff));
            Assert.That(e.EngineRunning, Is.False);
            Assert.That(e.IsOn(DashLamp.Gear), Is.False);
        }

        [Test]
        public void Xi_nhan_nhay_1_5_Hz_bat_dau_bang_nhip_sang()
        {
            var e = new F4DElectrics();
            e.TurnKey();
            e.ToggleTurnLeft();
            Assert.That(e.LeftIndicatorOn, Is.True);
            Assert.That(e.RightIndicatorOn, Is.False);
            var edges = 0;
            var last = e.LeftIndicatorOn;
            // 2 giây = 3 chu kỳ = 6 lần đổi nhịp
            for (var i = 0; i < 200; i++)
            {
                e.Tick(0.01f);
                if (e.LeftIndicatorOn != last) { edges++; last = e.LeftIndicatorOn; }
            }
            Assert.That(edges, Is.InRange(5, 7));

            e.ToggleTurnRight();
            Assert.That(e.TurnLeft, Is.False, "bật xi-nhan phải thì tắt bên trái");
            Assert.That(e.RightIndicatorOn, Is.True);
        }

        [Test]
        public void Khan_nguy_nhay_ca_hai_ben_cung_nhip()
        {
            var e = new F4DElectrics();
            e.TurnKey();
            e.ToggleHazard();
            for (var i = 0; i < 50; i++)
            {
                e.Tick(0.013f);
                Assert.That(e.LeftIndicatorOn, Is.EqualTo(e.RightIndicatorOn));
                Assert.That(e.IsOn(DashLamp.TurnLeft), Is.EqualTo(e.LeftIndicatorOn));
            }
        }

        [Test]
        public void Den_va_den_xoay_theo_cong_tac()
        {
            var e = new F4DElectrics();
            e.TurnKey();
            e.CycleLights();
            Assert.That(e.TailLightsOn && e.IsOn(DashLamp.Position), Is.True);
            Assert.That(e.HeadlightsOn, Is.False);
            e.CycleLights();
            Assert.That(e.HeadlightsOn && e.IsOn(DashLamp.LowBeam), Is.True);
            e.CycleLights();
            Assert.That(e.Lights, Is.EqualTo(HeadlightMode.Off));
            e.ToggleBeacon();
            Assert.That(e.BeaconOn, Is.True);
            e.SwitchOff();
            Assert.That(e.BeaconOn, Is.False, "tắt khoá thì đèn xoay tắt");
            Assert.That(e.Beacon, Is.True, "công tắc vẫn giữ vị trí");
        }
    }
}
