using System.Collections;
using AGVS.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// "Xem hoạt động" F16D — khoang động cơ DEUTZ TCD2011 (LVS-ANIM-F16D-11, #111):
    /// chạy hết 6 bước (mở khoá + cửa thăm hông + nắp trên → rò rỉ → rút/cắm que thăm nhớt 2 lần → nước làm mát/dầu thuỷ lực/dầu hộp số →
    /// dây đai/lọc gió/ắc-quy → đóng cửa & khoá), xong mọi bộ phận và phát sáng trả về như cũ.
    /// </summary>
    public class F16DEngineBayDemoTests
    {
        [UnityTest]
        public IEnumerator Kiem_tra_khoang_dong_co_dau_ca_chay_du_6_buoc_va_ve_nhu_cu()
        {
            yield return VehicleDemoTestRunner.LoadScene(SceneNames.F16DExplore);

            var run = new VehicleDemoTestRunner();
            // Nhịp ấn/nhả dây đai chỉ 0,2 s: chạy tốc độ thường để phép đo theo frame không bỏ lỡ đỉnh ở 4×.
            yield return run.Play("khoang_dong_co", 0, 6, speed: 1f);

            Assert.That(run.Angle("Body_SideDoor_Lock_R"), Is.InRange(85f, 92f), "khoá cửa hông xoay ~90°");
            Assert.That(run.Angle("Side Door R"), Is.InRange(70f, 78f), "cửa thăm hông phải mở ~75°");
            Assert.That(run.Angle("Middle Trapdoor Front"), Is.InRange(50f, 58f), "nắp trên mở ~55°");
            Assert.That(run.Move("Engine_Dipstick"), Is.EqualTo(0.22f).Within(0.015f), "que thăm nhớt rút ~22 cm");
            Assert.That(run.Move("Engine_Belt"), Is.EqualTo(0.012f).Within(0.003f), "dây đai ấn võng ~1,2 cm");
            Assert.That(run.Emission("Engine_Block"), Is.GreaterThan(0.1f), "khối máy nháy kiểm tra rò rỉ");
            Assert.That(run.Emission("Engine_CoolantReservoir"), Is.GreaterThan(0.1f), "bình nước làm mát sáng");
            Assert.That(run.Emission("Engine_HydraulicTank"), Is.GreaterThan(0.1f), "thùng dầu thuỷ lực sáng");
            Assert.That(run.Emission("Engine_TransmissionDipstick"), Is.GreaterThan(0.1f), "thước thăm dầu hộp số sáng");
            Assert.That(run.Emission("Engine_AirFilter"), Is.GreaterThan(0.1f), "lọc gió sáng");
            Assert.That(run.Emission("Engine_Battery_1"), Is.GreaterThan(0.1f), "ắc-quy sáng");
        }
    }
}
