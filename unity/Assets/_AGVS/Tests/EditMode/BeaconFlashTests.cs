using AGVS.Training;
using NUnit.Framework;

namespace AGVS.Tests
{
    public class BeaconFlashTests
    {
        [Test]
        public void Chu_ky_tron_1_giay_gom_4_chop_va_nghi_dai()
        {
            Assert.That(BeaconFlash.Period, Is.EqualTo(1f).Within(1e-5f));
            var on = 0;
            var edges = 0;
            var last = false;
            const int samples = 10000;
            for (var i = 0; i < samples; i++)
            {
                var lit = BeaconFlash.IsOn(i / (float)samples);
                if (lit) on++;
                if (lit && !last) edges++;
                last = lit;
            }
            Assert.That(edges, Is.EqualTo(4), "4 lần chớp mỗi giây");
            Assert.That(on / (float)samples, Is.EqualTo(0.32f).Within(0.002f), "4 × 0,08 s sáng");
        }

        [Test]
        public void Bat_dau_bang_nhip_bat_va_nghi_dai_o_cuoi_chu_ky()
        {
            Assert.That(BeaconFlash.IsOn(0f), Is.True);
            Assert.That(BeaconFlash.IsOn(0.1f), Is.False, "tắt 0,08–0,16 s");
            Assert.That(BeaconFlash.IsOn(0.5f), Is.True, "chớp thứ 4 bắt đầu 0,48 s");
            for (var t = 0.65f; t < 0.99f; t += 0.02f)
                Assert.That(BeaconFlash.IsOn(t), Is.False, $"nghỉ dài ở {t:0.00} s");
            Assert.That(BeaconFlash.IsOn(1.01f), Is.True, "vòng sau lặp lại");
        }

        [Test]
        public void He_dien_chop_theo_nhip_khi_bat_den_nhan_biet()
        {
            var e = new F4DElectrics();
            e.TurnKey();
            e.ToggleBeacon();
            Assert.That(e.BeaconLit, Is.True);
            e.Tick(0.1f);
            Assert.That(e.BeaconLit, Is.False);
            e.Tick(0.6f);
            Assert.That(e.BeaconLit, Is.False, "đang nghỉ dài (0,70 s)");
            e.Tick(0.32f);
            Assert.That(e.BeaconLit, Is.True, "vòng thứ hai (1,02 s)");
            e.ToggleBeacon();
            e.Tick(0.01f);
            e.ToggleBeacon();
            Assert.That(e.BeaconLit, Is.True, "bật lại bắt đầu bằng nhịp sáng");
        }
    }
}
