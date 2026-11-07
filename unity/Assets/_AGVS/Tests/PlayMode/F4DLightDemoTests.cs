using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// "Xem hoạt động" F4D — LVS-ANIM-F4D-06 (#90, hệ thống đèn): 4 demo (đèn pha 17, cần xi-nhan, khẩn nguy 18, đèn nhận
    /// biết 16) chạy một lần: đủ bước, công tắc/cần cử động, đèn thật sự sáng / nháy, đèn xoay có quay và có vệt sáng,
    /// xong thì mọi object + phát sáng về như cũ. Lỗi trong Console làm test hỏng.
    /// </summary>
    public class F4DLightDemoTests
    {
        [UnityTest]
        public IEnumerator Demo_den_pha_bat_den_hau_den_pha_den_bao_roi_tat()
        {
            var run = new F4DDemoTestRunner();
            yield return run.Play("den_truoc", 4);

            Assert.That(run.Angle("Dash_Switch_WorkingLamp"), Is.InRange(10f, 14f), "công tắc 17 lật ~12°");
            Assert.That(run.Emission("Light_Head_L"), Is.GreaterThan(1f), "đèn pha trái sáng");
            Assert.That(run.Emission("Light_RearLower_L_Tail_01"), Is.GreaterThan(1f), "đèn hậu sáng");
            Assert.That(run.Emission("Dash_Lamp_Position"), Is.GreaterThan(0.5f), "đèn báo kích thước (5) sáng");
            Assert.That(run.Emission("Dash_Lamp_HighBeam"), Is.GreaterThan(0.5f), "đèn báo pha (9) sáng");
            Assert.That(run.MaxVfx, Is.EqualTo(2), "hai vệt đèn pha chiếu sàn");
        }

        [UnityTest]
        public IEnumerator Demo_can_xi_nhan_nhay_trai_roi_phai_va_can_ve_giua()
        {
            var run = new F4DDemoTestRunner();
            yield return run.Play("can_xi_nhan", 4);

            Assert.That(run.Angle("Interior_Stalk_01"), Is.InRange(8f, 12f), "cần gạt ~10°");
            Assert.That(run.Emission("Light_FrontTurn_L_Lens_01"), Is.GreaterThan(1f), "xi-nhan trái nháy");
            Assert.That(run.Emission("Light_RearUpper_R_Turn"), Is.GreaterThan(1f), "xi-nhan phải nháy");
            Assert.That(run.Emission("Dash_Turn_L"), Is.GreaterThan(0.5f), "đèn báo xi-nhan trái nháy");
        }

        [UnityTest]
        public IEnumerator Demo_khan_nguy_moi_xi_nhan_nhay_cung_nhip()
        {
            var run = new F4DDemoTestRunner();
            yield return run.Play("cong_tac_den", 3);

            Assert.That(run.Angle("Dash_Switch_EmergencyFlasher"), Is.InRange(10f, 14f), "công tắc 18 lật");
            foreach (var n in new[] { "Light_FrontTurn_L_Lens_01", "Light_FrontTurn_R_Lens_01", "Light_RearLower_L_Turn", "Light_RearLower_R_Turn", "Dash_Turn_L", "Dash_Turn_R" })
                Assert.That(run.Emission(n), Is.GreaterThan(0.5f), $"{n} nháy");
        }

        [UnityTest]
        public IEnumerator Demo_den_nhan_biet_chop_tai_cho_va_tat_den_tran()
        {
            var run = new F4DDemoTestRunner();
            yield return run.Play("den_nhan_biet", 3);

            Assert.That(run.Angle("Light_Beacon_Reflector"), Is.LessThan(0.5f), "đèn nhận biết chớp tại chỗ, không xoay");
            Assert.That(run.Emission("Light_Beacon_Reflector"), Is.GreaterThan(1f), "đèn nhận biết sáng vàng");
            Assert.That(run.MaxVfx, Is.EqualTo(0), "không còn vệt sáng quét");
            Assert.That(run.MinRoomLevel, Is.EqualTo(AGVS.Training.RoomLights.DarkLevel).Within(0.001f), "đèn trần hạ còn ~20 % khi đèn xe sáng");
        }
    }
}
