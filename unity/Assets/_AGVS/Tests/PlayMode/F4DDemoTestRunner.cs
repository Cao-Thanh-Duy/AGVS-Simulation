using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AGVS.Core;
using AGVS.Training;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AGVS.Tests
{
    /// <summary>
    /// Chạy một "Xem hoạt động" của F4D một lần trong cảnh tìm hiểu xe và đo: thứ tự bước, biên độ cử động lớn nhất của
    /// từng object, độ sáng phát ra lớn nhất (emission qua MaterialPropertyBlock), số hiệu ứng tối đa; cuối cùng kiểm tra
    /// mọi object về đúng transform gốc, emission về như trước, không còn hiệu ứng. Dùng chung cho các test demo F4D.
    /// </summary>
    internal sealed class F4DDemoTestRunner
    {
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        public readonly List<int> Steps = new();
        public bool Finished, Completed;
        public readonly Dictionary<string, float> MaxAngle = new(), MaxMove = new(), MaxEmission = new();
        public int MaxVfx;
        /// <summary>Mức sáng thấp nhất của đèn nhà xưởng trong lúc chạy demo (RoomLights; 1 = không tắt).</summary>
        public float MinRoomLevel = 1f;
        public PartDemo Demo;

        public float Angle(string name) => MaxAngle.TryGetValue(name, out var v) ? v : 0f;
        public float Move(string name) => MaxMove.TryGetValue(name, out var v) ? v : 0f;
        public float Emission(string name) => MaxEmission.TryGetValue(name, out var v) ? v : 0f;

        public static int CountVfx() =>
            Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Count(t => t.name.StartsWith("[DemoVfx]"));

        internal static float EmissionOf(Renderer r)
        {
            if (!r.HasPropertyBlock()) return 0f;
            var b = new MaterialPropertyBlock();
            r.GetPropertyBlock(b);
            var c = b.GetColor(EmissionId);
            return c.maxColorComponent;
        }

        public IEnumerator Play(string partId, int expectedSteps, float speed = 3f, bool loadScene = true)
        {
            if (loadScene)
            {
                SceneManager.LoadScene(SceneNames.F4DExplore);
                yield return null;
                yield return new WaitForSecondsRealtime(0.5f);
            }

            var player = Object.FindAnyObjectByType<PartDemoPlayer>();
            Assert.That(player, Is.Not.Null, "Cảnh F4D chưa có PartDemoPlayer — chạy lại AGVS ▸ Tìm hiểu xe F4D ▸ Gắn tính năng");
            var part = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include).FirstOrDefault(p => p.Id == partId);
            Assert.That(part, Is.Not.Null, partId);
            Assert.That(part.HasDemo, Is.True, $"{partId} chưa có demo");
            Demo = part.Demo;
            if (expectedSteps > 0) Assert.That(Demo.Steps.Count, Is.EqualTo(expectedSteps));
            foreach (var a in Demo.AllActions()) Assert.That(a.Target, Is.Not.Null, $"demo thiếu object {a.TargetName}");

            var moving = Demo.AllActions().Where(a => a.Kind is MotionKind.Rotate or MotionKind.Translate or MotionKind.Spin)
                .Select(a => a.Target).Distinct().ToList();
            var lit = Demo.AllActions().Where(a => a.Kind == MotionKind.Emission).Select(a => a.Target).Distinct().ToList();
            var rest = moving.ToDictionary(t => t, t => (t.localPosition, t.localRotation));
            var litRenderers = lit.ToDictionary(t => t, t => t.GetComponentsInChildren<Renderer>());
            var emissionBefore = litRenderers.SelectMany(kv => kv.Value).Distinct().ToDictionary(r => r, EmissionOf);

            void OnStep(int i) => Steps.Add(i);
            void OnFinish(bool c) { Finished = true; Completed = c; }
            player.StepStarted += OnStep;
            player.Finished += OnFinish;
            Time.timeScale = speed;
            try
            {
                player.Play(part);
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
                    MaxVfx = Mathf.Max(MaxVfx, CountVfx());
                    var room = AGVS.Training.RoomLights.Find();
                    if (room != null) MinRoomLevel = Mathf.Min(MinRoomLevel, room.Level);
                    yield return null;
                }
            }
            finally
            {
                Time.timeScale = 1f;
                player.StepStarted -= OnStep;
                player.Finished -= OnFinish;
            }

            Assert.That(Finished, Is.True, $"{partId}: demo không kết thúc");
            Assert.That(Completed, Is.True);
            Assert.That(Steps, Is.EqualTo(Enumerable.Range(0, Demo.Steps.Count).ToArray()), $"{partId}: thứ tự bước");
            Assert.That(player.IsPlaying, Is.False);
            foreach (var t in moving)
            {
                Assert.That(Vector3.Distance(t.localPosition, rest[t].localPosition), Is.LessThan(1e-4f), $"{t.name} chưa về vị trí gốc");
                Assert.That(Quaternion.Angle(t.localRotation, rest[t].localRotation), Is.LessThan(0.05f), $"{t.name} chưa về hướng gốc");
            }
            foreach (var kv in emissionBefore)
                Assert.That(EmissionOf(kv.Key), Is.EqualTo(kv.Value).Within(1e-3f), $"{kv.Key.name} chưa tắt phát sáng như cũ");
            Assert.That(CountVfx(), Is.EqualTo(0), $"{partId}: hiệu ứng chưa gỡ");
        }
    }
}
