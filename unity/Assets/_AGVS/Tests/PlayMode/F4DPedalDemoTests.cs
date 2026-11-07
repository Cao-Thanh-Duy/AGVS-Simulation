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
    /// "Xem hoạt động" — Bàn đạp ga & phanh F4D (LVS-ANIM-F4D-04): chạy demo "Phanh" (bàn đạp phanh) và "Ga" (bàn đạp ga)
    /// một lần mỗi cái, đủ bước, bàn đạp được đạp, bánh sau quay khi đạp ga; xong bàn đạp, bánh, đèn phanh về đúng trạng thái
    /// của cảnh. Lỗi trong Console làm test hỏng (Unity Test Framework).
    /// </summary>
    public class F4DPedalDemoTests
    {
        private static readonly string[] Lights = { "Light_RearUpper_L_Tail_01", "Light_RearLower_R_Tail_02" };

        [UnityTest]
        public IEnumerator Demo_phanh_va_ga_chay_du_buoc_va_tra_ve_nhu_cu()
        {
            SceneManager.LoadScene(SceneNames.F4DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);

            var player = Object.FindAnyObjectByType<PartDemoPlayer>();
            Assert.That(player, Is.Not.Null);
            var parts = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include);
            var brake = parts.First(p => p.Id == "ban_dap_phanh");
            var throttle = parts.First(p => p.Id == "ban_dap_ga");
            Assert.That(brake.Demos[0].Title, Is.EqualTo("Phanh"));
            Assert.That(throttle.Demos[0].Title, Is.EqualTo("Ga"));

            var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
            var brakePedal = all.First(t => t.name == "Interior_Pedal_01");
            var throttlePedal = all.First(t => t.name == "Interior_Pedal_02");
            var wheel = all.First(t => t.name == "Wheel_RL");
            var moving = new[] { brakePedal, throttlePedal, wheel };
            var rest = moving.ToDictionary(t => t, t => (t.localPosition, t.localRotation));
            var lamps = Lights.Select(n => all.First(t => t.name == n).GetComponent<Renderer>()).ToList();
            var hadBlock = lamps.ToDictionary(r => r, r => r.HasPropertyBlock());

            foreach (var (part, pedal) in new[] { (brake, brakePedal), (throttle, throttlePedal) })
            {
                var demo = part.Demos[0];
                var steps = new List<int>();
                var finished = false;
                var completed = false;
                float pedalMax = 0f, wheelMax = 0f;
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
                        pedalMax = Mathf.Max(pedalMax, Quaternion.Angle(pedal.localRotation, rest[pedal].localRotation));
                        wheelMax = Mathf.Max(wheelMax, Quaternion.Angle(wheel.localRotation, rest[wheel].localRotation));
                        yield return null;
                    }
                }
                finally
                {
                    Time.timeScale = 1f;
                    player.StepStarted -= onStep;
                    player.Finished -= onEnd;
                }

                Assert.That(finished && completed, Is.True, $"Demo {demo.Title} không chạy hết");
                Assert.That(steps, Is.EqualTo(Enumerable.Range(0, demo.Steps.Count).ToArray()), demo.Title);
                Assert.That(pedalMax, Is.GreaterThan(10f), $"{demo.Title}: bàn đạp phải được đạp");
                if (part == throttle) Assert.That(wheelMax, Is.GreaterThan(30f), "Ga: bánh sau phải quay");
                foreach (var t in moving)
                {
                    Assert.That(Vector3.Distance(t.localPosition, rest[t].localPosition), Is.LessThan(1e-4f), $"{t.name} chưa về vị trí gốc");
                    Assert.That(Quaternion.Angle(t.localRotation, rest[t].localRotation), Is.LessThan(0.05f), $"{t.name} chưa về hướng gốc");
                }
                foreach (var r in lamps)
                    Assert.That(r.HasPropertyBlock(), Is.EqualTo(hadBlock[r]), $"{demo.Title}: {r.name} chưa về trạng thái của cảnh");
            }
        }
    }
}
