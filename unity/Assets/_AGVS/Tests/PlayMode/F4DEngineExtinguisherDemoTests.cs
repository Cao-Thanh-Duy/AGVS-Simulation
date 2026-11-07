using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// "Xem hoạt động" F4D — LVS-ANIM-F4D-09 (Kiểm tra khoang động cơ hằng ngày, #93) và LVS-ANIM-F4D-10 (Dùng bình cứu
    /// hoả, #94): chạy demo một lần trong cảnh tìm hiểu xe F4D, đủ bước theo thứ tự, bộ phận thật sự cử động, xong thì mọi
    /// object về đúng tư thế gốc và không còn hiệu ứng. Lỗi trong Console làm test hỏng (Unity Test Framework).
    /// </summary>
    public class F4DEngineExtinguisherDemoTests
    {
        [UnityTest]
        public IEnumerator Demo_kiem_tra_khoang_dong_co_chay_du_6_buoc_va_tra_ve_nhu_cu()
        {
            var run = new F4DDemoTestRunner();
            yield return run.Play("khoang_dong_co", 6);

            Assert.That(run.Angle("Body_Hood"), Is.InRange(35f, 45f), "nắp máy mở ~40°");
            Assert.That(run.Angle("Body_Hood_Strut_L"), Is.InRange(30f, 37f), "ty chống trái xoay ~33,6°");
            Assert.That(run.Move("Body_Hood_Strut_R_Rod"), Is.EqualTo(0.259f).Within(0.01f), "cần ty chống phải duỗi 0,26 m");
            Assert.That(run.Move("Engine_Dipstick"), Is.EqualTo(0.30f).Within(0.02f), "que thăm rút 30 cm");
            Assert.That(run.Move("Engine_Belt"), Is.GreaterThan(0.008f), "dây cua-roa bị ấn võng");
            Assert.That(run.Emission("Engine_CoolantReservoir"), Is.GreaterThan(0.1f), "bình nước làm mát nháy");
        }

        [UnityTest]
        public IEnumerator Demo_dung_binh_cuu_hoa_chay_du_5_buoc_va_tra_ve_nhu_cu()
        {
            var run = new F4DDemoTestRunner();
            yield return run.Play("binh_cuu_hoa", 5);

            Assert.That(run.Move("Equip_FireExtinguisher"), Is.EqualTo(0.22f).Within(0.02f), "bình tháo khỏi giá");
            Assert.That(run.Move("Equip_FireExtinguisher_Pin"), Is.EqualTo(0.07f).Within(0.01f), "chốt rút ra");
            Assert.That(run.Angle("Equip_FireExtinguisher_Hose"), Is.InRange(55f, 65f), "vòi hướng ra ~60°");
            Assert.That(run.Angle("Equip_FireExtinguisher_Handle"), Is.InRange(15f, 25f), "cò bóp ~20°");
            Assert.That(run.MaxVfx, Is.GreaterThan(0), "bột phun (VFX) có xuất hiện");
        }
    }
}
