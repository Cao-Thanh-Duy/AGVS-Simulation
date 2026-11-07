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
    /// "Xem hoạt động" — Phanh tay F4D (LVS-ANIM-F4D-03): chạy demo "Nhả phanh tay" và "Gài phanh tay" một lần mỗi cái, đủ
    /// bước, cần xoay tới ~30°, nút được ấn; xong cần, nút, bàn đạp và đèn phanh tay về đúng trạng thái của cảnh. Kiểm tra
    /// thêm demo liên quan: cần số có cả demo gài phanh tay. Lỗi trong Console làm test hỏng (Unity Test Framework).
    /// </summary>
    public class F4DHandBrakeDemoTests
    {
        [UnityTest]
        public IEnumerator Demo_nha_va_gai_phanh_tay_chay_du_buoc_va_tra_ve_nhu_cu()
        {
            SceneManager.LoadScene(SceneNames.F4DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);

            var player = Object.FindAnyObjectByType<PartDemoPlayer>();
            Assert.That(player, Is.Not.Null);
            var parts = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include);
            var part = parts.FirstOrDefault(p => p.Id == "phanh_tay");
            Assert.That(part, Is.Not.Null);
            Assert.That(part.Demos.Count, Is.GreaterThanOrEqualTo(2));
            Assert.That(part.Demos[0].Title, Is.EqualTo("Nhả phanh tay"));
            Assert.That(part.Demos[1].Title, Is.EqualTo("Gài phanh tay"));
            var gear = parts.First(p => p.Id == "can_so");
            Assert.That(gear.Demos.Any(d => d.Title == "Gài phanh tay"), Is.True, "Cần số tham gia demo gài phanh tay → phải có demo này");

            var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
            var lever = all.First(t => t.name == "Interior_HandBrake_Lever");
            var button = all.First(t => t.name == "Interior_HandBrake_Button");
            var pedal = all.First(t => t.name == "Interior_Pedal_01");
            var moving = new[] { lever, button, pedal };
            var rest = moving.ToDictionary(t => t, t => (t.localPosition, t.localRotation));
            var lamp = all.First(t => t.name == "Dash_Warn_ParkingBrake").GetComponent<Renderer>();
            var hadBlock = lamp.HasPropertyBlock();

            foreach (var demo in part.Demos.Take(2))
            {
                var steps = new List<int>();
                var finished = false;
                var completed = false;
                float leverMax = 0f, buttonPush = 0f;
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
                        // ấn nút: nút lệch khỏi vị trí "chỉ xoay theo cần" — đo bằng khoảng cách tới đầu cần đổi
                        buttonPush = Mathf.Max(buttonPush, Mathf.Abs(Vector3.Distance(button.position, lever.position) - Vector3.Distance(rest[button].localPosition, rest[lever].localPosition)));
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
                Assert.That(leverMax, Is.GreaterThan(25f), $"{demo.Title}: cần phanh tay phải xoay ~30°");
                Assert.That(buttonPush, Is.GreaterThan(0.004f), $"{demo.Title}: nút phải được ấn vào");
                foreach (var t in moving)
                {
                    Assert.That(Vector3.Distance(t.localPosition, rest[t].localPosition), Is.LessThan(1e-4f), $"{t.name} chưa về vị trí gốc");
                    Assert.That(Quaternion.Angle(t.localRotation, rest[t].localRotation), Is.LessThan(0.05f), $"{t.name} chưa về hướng gốc");
                }
                Assert.That(lamp.HasPropertyBlock(), Is.EqualTo(hadBlock), $"{demo.Title}: đèn phanh tay chưa về trạng thái của cảnh");
            }
        }
    }
}
