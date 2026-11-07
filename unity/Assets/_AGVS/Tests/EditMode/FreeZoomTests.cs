using AGVS.Training;
using NUnit.Framework;

namespace AGVS.Tests
{
    /// <summary>Phóng to ở Khám phá tự do: ×1 mặc định, ×4 tối đa, bước 0,5, FOV giữ tỉ lệ ảnh.</summary>
    public class FreeZoomTests
    {
        [Test]
        public void Mac_dinh_x1_va_kep_trong_x1_x4()
        {
            var z = new FreeZoom();
            Assert.That(z.Level, Is.EqualTo(1f));
            Assert.That(z.Step(-1f), Is.False, "không nhỏ hơn ×1");
            for (var i = 0; i < 20; i++) z.Step(1f);
            Assert.That(z.Level, Is.EqualTo(4f));
            Assert.That(z.Step(3f), Is.False, "không lớn hơn ×4");
            z.Step(-1f);
            Assert.That(z.Level, Is.EqualTo(3.5f));
            z.Reset();
            Assert.That(z.Level, Is.EqualTo(1f));
        }

        [Test]
        public void FOV_theo_muc_phong_to()
        {
            Assert.That(FreeZoom.Fov(62f, 1f), Is.EqualTo(62f).Within(0.001f));
            // tan(fov/2) chia đúng cho mức phóng to → kích thước vật trên màn hình gấp đúng ×4
            var fov4 = FreeZoom.Fov(62f, 4f);
            Assert.That(UnityEngine.Mathf.Tan(31f * UnityEngine.Mathf.Deg2Rad) / UnityEngine.Mathf.Tan(fov4 * 0.5f * UnityEngine.Mathf.Deg2Rad), Is.EqualTo(4f).Within(0.001f));
            Assert.That(FreeZoom.Fov(62f, 10f), Is.EqualTo(fov4).Within(0.001f), "quá ×4 bị kẹp");
        }

        [Test]
        public void So_nac_con_lan_va_nhan()
        {
            Assert.That(FreeZoom.Notches(0f), Is.EqualTo(0f));
            Assert.That(FreeZoom.Notches(120f), Is.EqualTo(1f));
            Assert.That(FreeZoom.Notches(-15f), Is.EqualTo(-1f), "bàn di chuột: ít nhất 1 nấc");
            Assert.That(FreeZoom.Notches(1200f), Is.EqualTo(3f));
            Assert.That(FreeZoom.Label(1f), Is.EqualTo("×1"));
            Assert.That(FreeZoom.Label(2.5f), Is.EqualTo("×2,5"));
        }
    }
}
