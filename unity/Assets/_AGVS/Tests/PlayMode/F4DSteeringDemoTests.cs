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
    /// "Xem hoạt động" — Đánh lái F4D: chạy demo một lần trong cảnh tìm hiểu xe F4D, đủ 4 bước, vô-lăng + hai bánh trước
    /// thực sự cử động, xong thì về đúng tư thế gốc. Lỗi trong Console làm test hỏng (Unity Test Framework).
    /// </summary>
    public class F4DSteeringDemoTests
    {
        [UnityTest]
        public IEnumerator Demo_danh_lai_chay_du_buoc_va_tra_ve_nhu_cu()
        {
            SceneManager.LoadScene(SceneNames.F4DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);

            var player = Object.FindAnyObjectByType<PartDemoPlayer>();
            Assert.That(player, Is.Not.Null, "Cảnh F4D chưa có PartDemoPlayer — chạy lại AGVS ▸ Tìm hiểu xe F4D ▸ Gắn tính năng");
            var part = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include).FirstOrDefault(p => p.Id == "vo_lang");
            Assert.That(part, Is.Not.Null);
            Assert.That(part.HasDemo, Is.True, "Vô-lăng chưa có demo Đánh lái");
            Assert.That(part.Demo.Steps.Count, Is.EqualTo(4));

            var targets = part.Demo.AllActions().Select(a => a.Target).Distinct().ToList();
            Assert.That(targets.Select(t => t != null ? t.name : "null"), Is.EquivalentTo(new[] { "Interior_SteeringWheel", "Wheel_FL", "Wheel_FR" }));
            var rest = targets.ToDictionary(t => t, t => (t.localPosition, t.localRotation));

            var steps = new List<int>();
            var finished = false;
            var completed = false;
            player.StepStarted += i => steps.Add(i);
            player.Finished += c => { finished = true; completed = c; };
            var maxAngle = new Dictionary<Transform, float>();

            Time.timeScale = 3f; // chạy nhanh cho đỡ chờ — demo theo thời gian có tỉ lệ
            try
            {
                player.Play(part);
                var timeout = Time.realtimeSinceStartup + part.Demo.TotalDuration / 3f + 6f;
                while (!finished && Time.realtimeSinceStartup < timeout)
                {
                    foreach (var t in targets)
                    {
                        var a = Quaternion.Angle(t.localRotation, rest[t].localRotation);
                        maxAngle[t] = Mathf.Max(maxAngle.TryGetValue(t, out var m) ? m : 0f, a);
                    }
                    yield return null;
                }
            }
            finally { Time.timeScale = 1f; }

            Assert.That(finished, Is.True, "Demo không kết thúc");
            Assert.That(completed, Is.True);
            Assert.That(steps, Is.EqualTo(new[] { 0, 1, 2, 3 }));
            Assert.That(player.IsPlaying, Is.False);
            // bánh trước xoay tới ~30–35°, vô-lăng quay (Quaternion.Angle của 1 vòng = 0 nên chỉ kiểm tra có quay)
            Assert.That(maxAngle[targets.First(t => t.name == "Wheel_FL")], Is.InRange(25f, 40f));
            Assert.That(maxAngle[targets.First(t => t.name == "Wheel_FR")], Is.InRange(25f, 40f));
            Assert.That(maxAngle[targets.First(t => t.name == "Interior_SteeringWheel")], Is.GreaterThan(90f));
            foreach (var t in targets)
            {
                Assert.That(Vector3.Distance(t.localPosition, rest[t].localPosition), Is.LessThan(1e-4f), $"{t.name} chưa về vị trí gốc");
                Assert.That(Quaternion.Angle(t.localRotation, rest[t].localRotation), Is.LessThan(0.05f), $"{t.name} chưa về hướng gốc");
            }
        }
    }
}
