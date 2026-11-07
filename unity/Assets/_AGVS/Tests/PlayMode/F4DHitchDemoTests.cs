using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// "Xem hoạt động" F4D — LVS-ANIM-F4D-08 (#92, móc kéo): "Nối dolly vào móc sau" (5 bước: an toàn · nhấc chốt · khoen
    /// càng dolly trượt vào họng · hạ chốt + lắc kiểm tra · lưu ý an toàn) và "Nhấc – hạ chốt móc trước" (2 bước): chạy một
    /// lần, chốt nhấc 60 mm, tay gạt/vòng kéo lật, có bản mờ càng dolly, xong mọi thứ về như cũ, không còn hiệu ứng.
    /// </summary>
    public class F4DHitchDemoTests
    {
        [UnityTest]
        public IEnumerator Demo_noi_dolly_vao_moc_sau_chay_du_5_buoc_va_tra_ve_nhu_cu()
        {
            var run = new F4DDemoTestRunner();
            yield return run.Play("moc_keo_sau", 5);

            Assert.That(run.Move("Hitch_Rear_Pin"), Is.EqualTo(0.06f).Within(0.005f), "chốt nhấc 60 mm");
            Assert.That(run.Angle("Hitch_Rear_Handle"), Is.InRange(35f, 45f), "tay gạt lật ~40°");
            Assert.That(run.Emission("Dash_Gear_N"), Is.GreaterThan(0.5f), "đèn báo số N sáng");
            Assert.That(run.MaxVfx, Is.GreaterThan(0), "có bản mờ càng dolly");
        }

        [UnityTest]
        public IEnumerator Demo_moc_truoc_nhac_ha_chot_va_tra_ve_nhu_cu()
        {
            var run = new F4DDemoTestRunner();
            yield return run.Play("moc_keo_truoc", 2);

            Assert.That(run.Move("Hitch_Front_Pin"), Is.EqualTo(0.06f).Within(0.005f), "chốt nhấc 60 mm");
            Assert.That(run.Angle("Hitch_Front_Handle"), Is.InRange(30f, 40f), "vòng kéo lật ~35°");
        }
    }
}
