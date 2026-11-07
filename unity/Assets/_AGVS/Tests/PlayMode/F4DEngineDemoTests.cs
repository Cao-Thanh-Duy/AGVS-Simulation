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
    /// "Xem hoạt động" — Nguồn điện & khởi động F4D (LVS-ANIM-F4D-01): chạy demo "Khởi động động cơ" và "Tắt máy" một lần
    /// mỗi cái, đủ bước, chìa / núm nguồn / kim thực sự cử động, đèn và màn hình về đúng trạng thái của cảnh, không còn chữ
    /// số trên màn LCD. Lỗi trong Console làm test hỏng (Unity Test Framework).
    /// </summary>
    public class F4DEngineDemoTests
    {
        private static readonly string[] Moving = { "Interior_Key", "Dash_MainSwitch", "Dash_TempGauge_Needle", "Dash_FuelGauge_Needle" };

        [UnityTest]
        public IEnumerator Demo_khoi_dong_va_tat_may_chay_du_buoc_va_tra_ve_nhu_cu()
        {
            SceneManager.LoadScene(SceneNames.F4DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);

            var player = Object.FindAnyObjectByType<PartDemoPlayer>();
            Assert.That(player, Is.Not.Null);
            var part = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include).FirstOrDefault(p => p.Id == "khoa_dien");
            Assert.That(part, Is.Not.Null);
            Assert.That(part.Demos.Count, Is.GreaterThanOrEqualTo(2), "Ổ khoá điện phải có 2 demo: Khởi động động cơ + Tắt máy (sau đó có thể có demo liên quan)");
            Assert.That(part.Demos[0].Steps.Count, Is.EqualTo(9));

            var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
            var targets = Moving.Select(n => all.First(t => t.name == n)).ToList();
            var rest = targets.ToDictionary(t => t, t => (t.localPosition, t.localRotation));
            var lamps = all.Where(t => t.name.StartsWith("Dash_Warn_") || t.name == "Dash_LCD_Screen").Select(t => t.GetComponent<Renderer>()).ToList();
            var hadBlock = lamps.ToDictionary(r => r, r => r.HasPropertyBlock());

            foreach (var demo in part.Demos.Take(2))
            {
                var steps = new List<int>();
                var finished = false;
                var completed = false;
                var maxAngle = targets.ToDictionary(t => t, _ => 0f);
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
                        foreach (var t in targets) maxAngle[t] = Mathf.Max(maxAngle[t], Quaternion.Angle(t.localRotation, rest[t].localRotation));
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
                Assert.That(maxAngle[targets[0]], Is.GreaterThan(80f), $"{demo.Title}: chìa khoá phải xoay tới ON");
                Assert.That(maxAngle[targets[1]], Is.GreaterThan(80f), $"{demo.Title}: núm nguồn phải xoay ¼ vòng");
                Assert.That(maxAngle[targets[2]], Is.GreaterThan(60f), $"{demo.Title}: kim nhiệt độ dầu phải về vạch lạnh");
                Assert.That(maxAngle[targets[3]], Is.GreaterThan(60f), $"{demo.Title}: kim nhiên liệu phải về vạch cạn");
                foreach (var t in targets)
                {
                    Assert.That(Vector3.Distance(t.localPosition, rest[t].localPosition), Is.LessThan(1e-4f), $"{t.name} chưa về vị trí gốc");
                    Assert.That(Quaternion.Angle(t.localRotation, rest[t].localRotation), Is.LessThan(0.05f), $"{t.name} chưa về hướng gốc");
                }
                foreach (var r in lamps)
                    Assert.That(r.HasPropertyBlock(), Is.EqualTo(hadBlock[r]), $"{r.name}: đèn / màn hình chưa về trạng thái của cảnh");
                Assert.That(Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Any(t => t.name == "[DemoReadout]"), Is.False, "Chữ số trên màn LCD chưa xoá");
            }
        }
    }
}
