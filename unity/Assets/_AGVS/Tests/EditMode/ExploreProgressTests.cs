using System;
using AGVS.Training;
using NUnit.Framework;

namespace AGVS.Tests
{
    public class ExploreProgressTests
    {
        private static ExploreProgress ThreeParts()
        {
            var p = new ExploreProgress();
            p.Register("banh_xe", PartZone.Exterior);
            p.Register("cabin", PartZone.Exterior);
            p.Register("vo_lang", PartZone.Cabin);
            return p;
        }

        [Test]
        public void Mo_the_lan_dau_thi_tinh_kham_pha_va_bao_su_kien_mot_lan()
        {
            var p = ThreeParts();
            var events = 0;
            p.Discovered += _ => events++;

            Assert.That(p.MarkDiscovered("banh_xe"), Is.True);
            Assert.That(p.MarkDiscovered("banh_xe"), Is.False, "mở lại thẻ không tính thêm");

            Assert.That(p.DiscoveredCount, Is.EqualTo(1));
            Assert.That(events, Is.EqualTo(1));
            Assert.That(p.IsDiscovered("banh_xe"), Is.True);
        }

        [Test]
        public void Dem_rieng_ngoai_that_va_cabin()
        {
            var p = ThreeParts();
            p.MarkDiscovered("vo_lang");

            Assert.That(p.TotalIn(PartZone.Exterior), Is.EqualTo(2));
            Assert.That(p.TotalIn(PartZone.Cabin), Is.EqualTo(1));
            Assert.That(p.DiscoveredIn(PartZone.Cabin), Is.EqualTo(1));
            Assert.That(p.DiscoveredIn(PartZone.Exterior), Is.EqualTo(0));
        }

        [Test]
        public void Bo_phan_chua_khai_bao_bi_bo_qua()
        {
            var p = ThreeParts();

            Assert.That(p.MarkDiscovered("khong_co"), Is.False);
            Assert.That(p.MarkDiscovered(null), Is.False);
            Assert.That(p.DiscoveredCount, Is.EqualTo(0));
        }

        [Test]
        public void Kham_pha_het_thi_hoan_thanh_va_ti_le_bang_1()
        {
            var p = ThreeParts();
            Assert.That(p.Fraction, Is.EqualTo(0f));
            Assert.That(p.IsComplete, Is.False);

            p.MarkDiscovered("banh_xe");
            p.MarkDiscovered("cabin");
            Assert.That(p.Fraction, Is.EqualTo(2f / 3f).Within(1e-5f));
            p.MarkDiscovered("vo_lang");

            Assert.That(p.IsComplete, Is.True);
            Assert.That(p.Fraction, Is.EqualTo(1f));
        }

        [Test]
        public void Danh_sach_rong_khong_bao_hoan_thanh()
        {
            var p = new ExploreProgress();

            Assert.That(p.IsComplete, Is.False);
            Assert.That(p.Fraction, Is.EqualTo(0f));
        }

        [Test]
        public void Khai_bao_khong_co_id_bao_loi()
        {
            var p = new ExploreProgress();

            Assert.Throws<ArgumentException>(() => p.Register("", PartZone.Exterior));
        }

        [Test]
        public void Ham_easing_bat_dau_tu_0_va_ket_thuc_o_1([Values] UiTween.Ease ease)
        {
            Assert.That(UiTween.Evaluate(ease, 0f), Is.EqualTo(0f).Within(1e-4f));
            Assert.That(UiTween.Evaluate(ease, 1f), Is.EqualTo(1f).Within(1e-4f));
        }
    }
}
