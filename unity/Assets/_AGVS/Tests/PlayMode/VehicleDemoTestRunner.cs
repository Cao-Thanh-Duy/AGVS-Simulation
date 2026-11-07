using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AGVS.Training;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AGVS.Tests
{
    /// <summary>
    /// Chạy một "Xem hoạt động" (theo bộ phận + thứ tự demo) trong cảnh tìm hiểu xe và đo: thứ tự bước, biên độ cử động lớn
    /// nhất của từng object, độ sáng phát ra lớn nhất (emission qua MaterialPropertyBlock), số hiệu ứng tối đa; cuối cùng
    /// kiểm tra mọi object về đúng transform gốc, emission về như trước, không còn hiệu ứng / chữ trên màn hình.
    /// Dùng chung mọi xe (truyền tên cảnh). Lỗi trong Console làm test hỏng (Unity Test Framework).
    /// </summary>
    internal sealed class VehicleDemoTestRunner
    {
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        public readonly List<int> Steps = new();
        public bool Finished, Completed;
        public readonly Dictionary<string, float> MaxAngle = new(), MaxMove = new(), MaxEmission = new();
        public int MaxVfx;
        public PartDemo Demo;

        public float Angle(string name) => MaxAngle.TryGetValue(name, out var v) ? v : 0f;
        public float Move(string name) => MaxMove.TryGetValue(name, out var v) ? v : 0f;
        public float Emission(string name) => MaxEmission.TryGetValue(name, out var v) ? v : 0f;

        public static int CountSpawned() => Object.FindObjectsByType<Transform>()
            .Count(t => t.name.StartsWith("[DemoVfx]") || t.name.StartsWith("[DemoReadout]"));

        internal static float EmissionOf(Renderer r)
        {
            if (!r.HasPropertyBlock()) return 0f;
            var b = new MaterialPropertyBlock();
            r.GetPropertyBlock(b);
            return b.GetColor(EmissionId).maxColorComponent;
        }

        public static IEnumerator LoadScene(string scene)
        {
            SceneManager.LoadScene(scene);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);
        }

        /// <summary>Chạy demo thứ <paramref name="demoIndex"/> của bộ phận <paramref name="partId"/> (cảnh đã nạp).</summary>
        public IEnumerator Play(string partId, int demoIndex, int expectedSteps = 0, float speed = 4f)
        {
            var player = Object.FindAnyObjectByType<PartDemoPlayer>();
            Assert.That(player, Is.Not.Null, "Cảnh chưa có PartDemoPlayer — chạy lại menu gắn tính năng tìm hiểu xe");
            var part = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include).FirstOrDefault(p => p.Id == partId);
            Assert.That(part, Is.Not.Null, partId);
            Demo = part.GetDemo(demoIndex);
            Assert.That(Demo, Is.Not.Null, $"{partId}: không có demo #{demoIndex}");
            if (expectedSteps > 0) Assert.That(Demo.Steps.Count, Is.EqualTo(expectedSteps), $"{partId}: số bước \"{Demo.Title}\"");
            foreach (var a in Demo.AllActions()) Assert.That(a.Target, Is.Not.Null, $"{Demo.Title}: thiếu object {a.TargetName}");

            var moving = Demo.AllActions().Where(a => a.Kind is MotionKind.Rotate or MotionKind.Translate or MotionKind.Spin or MotionKind.Shake)
                .Select(a => a.Target).Distinct().ToList();
            var lit = Demo.AllActions().Where(a => a.Kind == MotionKind.Emission).Select(a => a.Target).Distinct().ToList();
            var rest = moving.ToDictionary(t => t, t => (t.localPosition, t.localRotation));
            var litRenderers = lit.ToDictionary(t => t, t => t.GetComponentsInChildren<Renderer>());
            var before = litRenderers.SelectMany(kv => kv.Value).Distinct().ToDictionary(r => r, EmissionOf);
            var spawnedBefore = CountSpawned();

            void OnStep(int i) => Steps.Add(i);
            void OnFinish(bool c) { Finished = true; Completed = c; }
            player.StepStarted += OnStep;
            player.Finished += OnFinish;
            Time.timeScale = speed;
            try
            {
                player.Play(part, Demo);
                var timeout = Time.realtimeSinceStartup + Demo.TotalDuration / speed + 6f;
                while (!Finished && Time.realtimeSinceStartup < timeout)
                {
                    foreach (var t in moving)
                    {
                        MaxAngle[t.name] = Mathf.Max(Angle(t.name), Quaternion.Angle(t.localRotation, rest[t].localRotation));
                        MaxMove[t.name] = Mathf.Max(Move(t.name), Vector3.Distance(t.localPosition, rest[t].localPosition));
                    }
                    foreach (var kv in litRenderers)
                    foreach (var r in kv.Value)
                        MaxEmission[kv.Key.name] = Mathf.Max(Emission(kv.Key.name), EmissionOf(r));
                    MaxVfx = Mathf.Max(MaxVfx, CountSpawned() - spawnedBefore);
                    yield return null;
                }
            }
            finally
            {
                Time.timeScale = 1f;
                player.StepStarted -= OnStep;
                player.Finished -= OnFinish;
            }

            Assert.That(Finished && Completed, Is.True, $"\"{Demo.Title}\" không chạy hết");
            Assert.That(Steps, Is.EqualTo(Enumerable.Range(0, Demo.Steps.Count).ToArray()), $"\"{Demo.Title}\": thứ tự bước");
            Assert.That(player.IsPlaying, Is.False);
            foreach (var t in moving)
            {
                Assert.That(Vector3.Distance(t.localPosition, rest[t].localPosition), Is.LessThan(1e-4f), $"{t.name} chưa về vị trí gốc");
                Assert.That(Quaternion.Angle(t.localRotation, rest[t].localRotation), Is.LessThan(0.05f), $"{t.name} chưa về hướng gốc");
            }
            foreach (var kv in before)
                Assert.That(EmissionOf(kv.Key), Is.EqualTo(kv.Value).Within(1e-3f), $"{kv.Key.name} chưa tắt phát sáng như cũ");
            Assert.That(CountSpawned(), Is.EqualTo(spawnedBefore), $"\"{Demo.Title}\": hiệu ứng / chữ màn hình chưa gỡ");
        }
    }
}
