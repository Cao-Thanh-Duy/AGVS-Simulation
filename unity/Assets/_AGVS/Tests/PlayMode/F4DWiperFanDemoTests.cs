using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// "Xem hoạt động" F4D — LVS-ANIM-F4D-07 (#91): "Gạt mưa kính trước & sau" (4 bước), "Phun nước rửa kính" (3 bước),
    /// "Bật quạt mát cabin" (3 bước): chạy một lần, cần gạt quét ~90°, có tia nước, quạt quay, xong mọi thứ về như cũ.
    /// </summary>
    public class F4DWiperFanDemoTests
    {
        [UnityTest]
        public IEnumerator Demo_gat_mua_truoc_sau_quet_90_do_va_tra_ve_nhu_cu()
        {
            var run = new F4DDemoTestRunner();
            yield return run.Play("gat_mua", 4);

            Assert.That(run.Angle("Wiper_Front_Arm"), Is.InRange(85f, 91f), "gạt trước quét ~90°");
            Assert.That(run.Angle("Wiper_Rear_Motor"), Is.InRange(85f, 91f), "gạt sau quét ~90°");
            Assert.That(run.Angle("Dash_Switch_FrontWiper"), Is.InRange(10f, 13f), "công tắc 19 lật");
            Assert.That(run.Angle("Dash_Switch_RearWiper"), Is.InRange(10f, 13f), "công tắc 22 lật");
        }

        [UnityTest]
        public IEnumerator Demo_phun_nuoc_rua_kinh_co_tia_nuoc_va_tra_ve_nhu_cu()
        {
            var run = new F4DDemoTestRunner();
            yield return run.Play("cong_tac_gat_mua", 3);

            Assert.That(run.MaxVfx, Is.GreaterThanOrEqualTo(2), "hai tia nước");
            Assert.That(run.Angle("Wiper_Front_Arm"), Is.InRange(85f, 91f), "gạt trước quét ~90°");
            Assert.That(run.Angle("Dash_Switch_WasherSpray"), Is.InRange(10f, 13f), "công tắc 20 lật");
        }

        [UnityTest]
        public IEnumerator Demo_quat_cabin_quay_va_dung_lai_dung_huong_goc()
        {
            var run = new F4DDemoTestRunner();
            yield return run.Play("quat_cabin", 3);

            Assert.That(run.Angle("Equip_Fan_Blades"), Is.GreaterThan(90f), "cánh quạt quay");
            Assert.That(run.Angle("Dash_Switch_CabinFan"), Is.InRange(10f, 13f), "công tắc 21 lật");
        }
    }
}
