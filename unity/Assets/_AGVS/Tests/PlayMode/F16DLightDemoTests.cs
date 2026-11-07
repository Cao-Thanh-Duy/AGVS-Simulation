using System.Collections;
using AGVS.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// "Xem hoạt động" F16D — hệ thống đèn (LVS-ANIM-F16D-06, #106): mỗi demo chạy một lần trong cảnh F16D_Explore, đủ bước,
    /// công tắc / cần thật sự cử động trước, đèn chấp hành sáng / nháy, có chùm sáng / chữ EDM, xong mọi thứ về như cũ.
    /// </summary>
    public class F16DLightDemoTests
    {
        private static IEnumerator Run(VehicleDemoTestRunner run, string part, int index, int steps)
        {
            yield return VehicleDemoTestRunner.LoadScene(SceneNames.F16DExplore);
            yield return run.Play(part, index, steps);
        }

        [UnityTest]
        public IEnumerator Den_dung_do_va_den_cot_cong_tac_11()
        {
            var run = new VehicleDemoTestRunner();
            yield return Run(run, "den_truoc", 0, 5);
            Assert.That(run.Angle("Dash_Switch_LowBeam"), Is.InRange(20f, 26f), "công tắc 11 qua 2 nấc");
            Assert.That(run.Emission("Light_Front_L"), Is.GreaterThan(0.5f), "đèn trước trái sáng");
            Assert.That(run.Emission("Light_Rear_R_Tail"), Is.GreaterThan(0.3f), "đèn hậu phải sáng");
            Assert.That(run.MaxVfx, Is.GreaterThanOrEqualTo(2), "chùm sáng đèn cốt + chữ EDM");
        }

        [UnityTest]
        public IEnumerator Den_pha_cong_tac_14_va_nhay_pha_bang_can()
        {
            var run = new VehicleDemoTestRunner();
            yield return Run(run, "den_truoc", 1, 4);
            Assert.That(run.Angle("Dash_Switch_Headlight"), Is.InRange(10f, 14f));
            Assert.That(run.Angle("Dash_ColumnLevers"), Is.InRange(6f, 10f), "kéo cần nháy pha ~8°");
            Assert.That(run.Emission("Light_Front_R"), Is.GreaterThan(1f));
        }

        [UnityTest]
        public IEnumerator Xi_nhan_trai_phai_bang_can_tren_tru_lai()
        {
            var run = new VehicleDemoTestRunner();
            yield return Run(run, "cong_tac_truc_lai", 0, 5);
            Assert.That(run.Angle("Dash_ColumnLevers"), Is.InRange(8f, 12f), "gạt cần ~10°");
            Assert.That(run.Emission("Light_Front_L_Turn"), Is.GreaterThan(0.5f), "xi-nhan trái nháy");
            Assert.That(run.Emission("Light_Rear_R_Turn"), Is.GreaterThan(0.5f), "xi-nhan phải nháy");
        }

        [UnityTest]
        public IEnumerator Den_khan_nguy_cong_tac_12()
        {
            var run = new VehicleDemoTestRunner();
            yield return Run(run, "cong_tac_den", 2, 3);
            Assert.That(run.Angle("Dash_Switch_Hazard"), Is.InRange(10f, 14f));
            foreach (var n in new[] { "Light_Front_L_Turn", "Light_Front_R_Turn", "Light_Rear_L_Turn", "Light_Rear_R_Turn" })
                Assert.That(run.Emission(n), Is.GreaterThan(0.5f), $"{n} nháy");
        }

        [UnityTest]
        public IEnumerator Den_nhan_biet_cong_tac_13_guong_quay()
        {
            var run = new VehicleDemoTestRunner();
            yield return Run(run, "den_nhan_biet", 0, 3);
            Assert.That(run.Angle("Light_Beacon_Reflector"), Is.GreaterThan(90f), "gương trong chóa quay");
            Assert.That(run.Emission("TopFront Light.003"), Is.GreaterThan(0.5f), "chóa sáng cam");
            Assert.That(run.MaxVfx, Is.GreaterThan(0), "vệt sáng quét");
        }

        [UnityTest]
        public IEnumerator Den_lam_viec_15_va_den_chieu_chot_keo_16()
        {
            var run = new VehicleDemoTestRunner();
            yield return Run(run, "den_lam_viec", 0, 5);
            Assert.That(run.Angle("Dash_Switch_HitchLight"), Is.InRange(10f, 14f), "công tắc 16 (mới) lật");
            foreach (var n in new[] { "Small Circle Light Middle.001", "Small Circle Light Front.001", "Small Circle Light Back.001" })
                Assert.That(run.Emission(n), Is.GreaterThan(0.5f), $"{n} sáng");
            Assert.That(run.MaxVfx, Is.GreaterThan(0));
        }

        [UnityTest]
        public IEnumerator Den_chong_mu_sau_cong_tac_23()
        {
            var run = new VehicleDemoTestRunner();
            yield return Run(run, "den_hau", 0, 3);
            Assert.That(run.Angle("Dash_Switch_RearFog"), Is.InRange(10f, 14f), "công tắc 23 (mới) lật");
            Assert.That(run.Emission("Light_Rear_Fog"), Is.GreaterThan(1f), "đèn chống mù sau sáng mạnh");
        }
    }
}
