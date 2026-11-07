using System.Collections;
using AGVS.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// "Xem hoạt động" F16D — gạt mưa / rửa kính / còi (LVS-ANIM-F16D-07, #107): 4 demo chạy hết, cần trụ lái / công tắc 24 cử
    /// động trước, cần gạt quét đúng cung, có tia nước / sóng âm, xong mọi thứ về như cũ.
    /// </summary>
    public class F16DWiperDemoTests
    {
        [UnityTest]
        public IEnumerator Gat_mua_truoc_rua_kinh_va_gat_sau()
        {
            yield return VehicleDemoTestRunner.LoadScene(SceneNames.F16DExplore);
            var front = new VehicleDemoTestRunner();
            yield return front.Play("gat_mua", 0, 5);
            Assert.That(front.Angle("Wiper L"), Is.InRange(78f, 81f), "cần gạt trái quét ~80°");
            Assert.That(front.Angle("Wiper R"), Is.InRange(78f, 81f), "cần gạt phải quét ~80°");
            Assert.That(front.Angle("Dash_ColumnLever_3"), Is.InRange(38f, 41f), "núm cần xoay 2 nấc");

            var washer = new VehicleDemoTestRunner();
            yield return washer.Play("gat_mua", 1, 2);
            Assert.That(washer.MaxVfx, Is.GreaterThanOrEqualTo(2), "2 tia nước");
            Assert.That(washer.Move("Dash_ColumnLever_3"), Is.EqualTo(0.006f).Within(0.001f), "đẩy cần rửa kính");

            var rear = new VehicleDemoTestRunner();
            yield return rear.Play("gat_mua", 2, 3);
            Assert.That(rear.Angle("Wiper_Rear_Arm"), Is.InRange(155f, 161f), "gạt kính sau quét ~160°");
            Assert.That(rear.Angle("Dash_Switch_RearWiper"), Is.InRange(10f, 14f), "công tắc 24 lật");
        }

        [UnityTest]
        public IEnumerator Coi_an_nut_dau_can_va_song_am_o_dau_xe()
        {
            yield return VehicleDemoTestRunner.LoadScene(SceneNames.F16DExplore);
            var run = new VehicleDemoTestRunner();
            yield return run.Play("cong_tac_truc_lai", 4, 2);
            Assert.That(run.Move("Dash_ColumnLever_3_Button"), Is.EqualTo(0.003f).Within(0.0005f), "nút còi ấn ~3 mm");
            Assert.That(run.MaxVfx, Is.GreaterThan(0), "sóng âm còi");
        }
    }
}
