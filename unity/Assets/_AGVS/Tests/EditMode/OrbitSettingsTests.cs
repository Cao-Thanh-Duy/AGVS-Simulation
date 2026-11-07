using AGVS.Training;
using NUnit.Framework;

namespace AGVS.Tests
{
    public class OrbitSettingsTests
    {
        [Test]
        public void Mac_dinh_khong_dao_truc_X_va_zoom_2x()
        {
            var s = new OrbitSettings();
            Assert.That(s.InvertX, Is.False);
            Assert.That(s.YawSign, Is.EqualTo(1f));
            Assert.That(s.ZoomSpeed, Is.EqualTo(OrbitSettings.DefaultZoomSpeed));
        }

        [Test]
        public void Dao_truc_X_thi_doi_dau_goc_quay_ngang()
        {
            var s = new OrbitSettings { InvertX = true };
            Assert.That(s.YawSign, Is.EqualTo(-1f));
        }

        [Test]
        public void Toc_do_zoom_nhan_so_nac_con_lan()
        {
            var s = new OrbitSettings { ZoomSpeed = 3f };
            Assert.That(s.ScaleZoomSteps(1f), Is.EqualTo(3f));
            Assert.That(s.ScaleZoomSteps(-2f), Is.EqualTo(-6f));
        }

        [Test]
        public void Tang_giam_tung_nac_va_khong_vuot_gioi_han()
        {
            var s = new OrbitSettings { ZoomSpeed = OrbitSettings.MaxZoomSpeed };
            s.StepZoom(1);
            Assert.That(s.ZoomSpeed, Is.EqualTo(OrbitSettings.MaxZoomSpeed));
            s.ZoomSpeed = OrbitSettings.MinZoomSpeed;
            s.StepZoom(-1);
            Assert.That(s.ZoomSpeed, Is.EqualTo(OrbitSettings.MinZoomSpeed));
            s.StepZoom(1);
            Assert.That(s.ZoomSpeed, Is.EqualTo(OrbitSettings.MinZoomSpeed + OrbitSettings.ZoomStep));
        }

        [Test]
        public void Gia_tri_le_duoc_lam_tron_ve_nac_gan_nhat()
        {
            var s = new OrbitSettings { ZoomSpeed = 1.3f };
            Assert.That(s.ZoomSpeed, Is.EqualTo(1.5f));
        }
    }
}
