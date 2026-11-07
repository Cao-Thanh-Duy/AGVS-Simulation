using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AGVS.Core;
using AGVS.Training;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// "Xem hoạt động" — Cần số F4D (LVS-ANIM-F4D-02): chạy demo "Chọn số" một lần, đủ bước, cần số đi tới nấc L / R, bàn đạp
    /// phanh được nhấn, có đèn báo số L; xong cần, bàn đạp, đèn báo số và đèn lùi về đúng trạng thái của cảnh.
    /// Lỗi trong Console làm test hỏng (Unity Test Framework).
    /// </summary>
    public class F4DGearDemoTests
    {
        private static readonly string[] Lights =
        {
            "Dash_Gear_L", "Dash_Gear_D", "Dash_Gear_N", "Dash_Gear_R",
            "Light_RearUpper_L_Reverse", "Light_RearUpper_R_Reverse", "Light_RearLower_L_Reverse", "Light_RearLower_R_Reverse",
        };

        [UnityTest]
        public IEnumerator Demo_chon_so_chay_du_buoc_va_tra_ve_nhu_cu()
        {
            SceneManager.LoadScene(SceneNames.F4DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);

            var player = Object.FindAnyObjectByType<PartDemoPlayer>();
            Assert.That(player, Is.Not.Null);
            var part = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include).FirstOrDefault(p => p.Id == "can_so");
            Assert.That(part, Is.Not.Null);
            // demo của chính cần số đứng đầu; sau đó là demo liên quan (khởi động, tắt máy, gài phanh tay)
            var demo = part.Demos[0];
            Assert.That(demo.Title, Is.EqualTo("Chọn số"));
            Assert.That(demo.Steps.Count, Is.EqualTo(7));

            var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
            var lever = all.First(t => t.name == "Interior_GearLever");
            var pedal = all.First(t => t.name == "Interior_Pedal_01");
            var rest = new[] { lever, pedal }.ToDictionary(t => t, t => (t.localPosition, t.localRotation));
            var lamps = Lights.Select(n => all.FirstOrDefault(t => t.name == n)).ToList();
            Assert.That(lamps, Has.None.Null, "Thiếu đèn báo số (L/D/N/R) hoặc đèn lùi");
            var renderers = lamps.Select(t => t.GetComponent<Renderer>()).ToList();
            var hadBlock = renderers.ToDictionary(r => r, r => r.HasPropertyBlock());

            var steps = new List<int>();
            var finished = false;
            var completed = false;
            float leverMax = 0f, pedalMax = 0f;
            System.Action<int> onStep = i => steps.Add(i);
            System.Action<bool> onEnd = c => { finished = true; completed = c; };
            player.StepStarted += onStep;
            player.Finished += onEnd;
            Time.timeScale = 4f;
            try
            {
                player.Play(part, demo);
                var timeout = Time.realtimeSinceStartup + demo.TotalDuration / 4f + 6f;
                while (!finished && Time.realtimeSinceStartup < timeout)
                {
                    leverMax = Mathf.Max(leverMax, Quaternion.Angle(lever.localRotation, rest[lever].localRotation));
                    pedalMax = Mathf.Max(pedalMax, Quaternion.Angle(pedal.localRotation, rest[pedal].localRotation));
                    yield return null;
                }
            }
            finally
            {
                Time.timeScale = 1f;
                player.StepStarted -= onStep;
                player.Finished -= onEnd;
            }

            Assert.That(finished && completed, Is.True, "Demo Chọn số không chạy hết");
            Assert.That(steps, Is.EqualTo(Enumerable.Range(0, demo.Steps.Count).ToArray()));
            Assert.That(leverMax, Is.GreaterThan(15f), "Cần số phải đi tới nấc L / R (±17°)");
            Assert.That(pedalMax, Is.GreaterThan(8f), "Bàn đạp phanh phải được nhấn");
            foreach (var t in rest.Keys)
            {
                Assert.That(Vector3.Distance(t.localPosition, rest[t].localPosition), Is.LessThan(1e-4f), $"{t.name} chưa về vị trí gốc");
                Assert.That(Quaternion.Angle(t.localRotation, rest[t].localRotation), Is.LessThan(0.05f), $"{t.name} chưa về hướng gốc");
            }
            foreach (var r in renderers)
                Assert.That(r.HasPropertyBlock(), Is.EqualTo(hadBlock[r]), $"{r.name}: đèn chưa về trạng thái của cảnh");
        }
    }
}
