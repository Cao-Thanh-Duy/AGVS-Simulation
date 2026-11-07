using System.Collections;
using System.Linq;
using AGVS.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// "Xem hoạt động" F16D — móc kéo + nối cần kéo đẩy (LVS-ANIM-F16D-08, #108): demo nối cần kéo vào móc sau / trước (6 bước)
    /// và demo rút – cắm chốt (2 bước) chạy hết, chốt nhấc 0,26 m, có bản mờ cần kéo; bản mờ đặt vòng móc đúng trục chốt.
    /// </summary>
    public class F16DHitchDemoTests
    {
        [UnityTest]
        public IEnumerator Noi_can_keo_vao_moc_sau_chay_du_6_buoc_va_tra_ve_nhu_cu()
        {
            var run = new VehicleDemoTestRunner();
            yield return VehicleDemoTestRunner.LoadScene(SceneNames.F16DExplore);
            yield return run.Play("moc_keo_sau", 0, 6);
            Assert.That(run.Move("Rear Tow Hook Lock"), Is.EqualTo(0.26f).Within(0.01f), "chốt nhấc 0,26 m");
            Assert.That(run.Angle("Dash_Switch_HitchLight"), Is.InRange(10f, 14f), "bật đèn chốt kéo");
            Assert.That(run.MaxVfx, Is.GreaterThanOrEqualTo(1), "bản mờ cần kéo / chùm đèn chốt kéo");
        }

        [UnityTest]
        public IEnumerator Noi_can_keo_vao_moc_truoc_va_rut_cam_chot_hai_moc()
        {
            yield return VehicleDemoTestRunner.LoadScene(SceneNames.F16DExplore);
            var front = new VehicleDemoTestRunner();
            yield return front.Play("moc_keo_truoc", 0, 6);
            Assert.That(front.Move("Front Tow Hook Lock"), Is.EqualTo(0.26f).Within(0.01f));
            foreach (var (part, pin) in new[] { ("moc_keo_truoc", "Front Tow Hook Lock"), ("moc_keo_sau", "Rear Tow Hook Lock") })
            {
                var run = new VehicleDemoTestRunner();
                yield return run.Play(part, 1, 2);
                Assert.That(run.Move(pin), Is.EqualTo(0.26f).Within(0.01f), $"{pin} rút – cắm");
            }
        }

        [UnityTest]
        public IEnumerator Ban_mo_can_keo_dat_vong_moc_dung_truc_chot_sau()
        {
            yield return VehicleDemoTestRunner.LoadScene(SceneNames.F16DExplore);
            var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
            var pin = all.First(t => t.name == "Rear Tow Hook Lock").GetComponent<Renderer>().bounds;
            var player = Object.FindAnyObjectByType<AGVS.Training.PartDemoPlayer>();
            var part = Object.FindObjectsByType<AGVS.Training.VehiclePart>(FindObjectsInactive.Include).First(p => p.Id == "moc_keo_sau");

            // chạy tới bước 5 (cắm chốt, bản mờ đã vào chỗ) rồi đo vòng móc
            Time.timeScale = 4f;
            player.Play(part, part.GetDemo(0));
            var until = Time.realtimeSinceStartup + 20f;
            while (player.StepIndex < 4 && Time.realtimeSinceStartup < until) yield return null;
            yield return new WaitForSeconds(1.0f);
            // gốc bản mờ "Ghost" = gốc prefab Towbar = tâm vòng móc (Agent-Rules 05 §5)
            var eye = Object.FindObjectsByType<Transform>()
                .First(t => t.name == "Ghost" && t.parent != null && t.parent.name.Contains("TowbarGhost_Rear_Engaged")).position;
            player.Stop();
            Time.timeScale = 1f;
            yield return new WaitForSecondsRealtime(1.2f);

            Assert.That(new Vector2(eye.x - pin.center.x, eye.z - pin.center.z).magnitude, Is.LessThan(0.03f), "vòng móc đúng trục chốt");
            Assert.That(eye.y, Is.InRange(0.519f, 0.61f), "vòng móc nằm trong họng trên của móc");
        }
    }
}
