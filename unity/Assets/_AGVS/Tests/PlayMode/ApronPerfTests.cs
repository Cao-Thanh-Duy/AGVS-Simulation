using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;
using AGVS.Scenarios.Apron;
using NUnit.Framework;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// Đo hiệu năng sân đỗ TSN (MAP-07): nạp Apron_TSN, 3 góc camera × 3 mức chất lượng, ghi draw call / SetPass / tam giác /
    /// thời gian khung hình vào <c>AGVS_Material/Map_TSN/Perf_Report_Auto.md</c>. Số đo là trong Editor trên máy chạy test — KHÔNG
    /// thay cho đo trên máy cấu hình thấp nhất của nhóm (báo cáo ghi rõ CPU / GPU). Chỉ kiểm tra cứng: draw call ≤ 1.500 và nạp ≤ 10 s.
    /// </summary>
    public sealed class ApronPerfTests
    {
        private const int WarmFrames = 30;
        private const int MeasureFrames = 90;

        private static readonly (string name, Vector3 pos, Vector3 euler, bool night)[] Views =
        {
            ("Lái trên đường công vụ, nhìn nhà ga, đêm", new Vector3(300f, 2.2f, 245f), new Vector3(3f, 0f, 0f), true),
            ("Bãi GSE nhìn về chỗ cắt X1, ngày", new Vector3(60f, 4f, 125f), new Vector3(6f, 0f, 0f), false),
            ("Toàn cảnh từ trên cao, ngày", new Vector3(250f, 160f, 60f), new Vector3(45f, 0f, 0f), false),
        };

        [UnityTest]
        public IEnumerator Do_hieu_nang_san_do_TSN_ghi_bao_cao()
        {
            var sw = Stopwatch.StartNew();
            yield return SceneManager.LoadSceneAsync("Apron_TSN", LoadSceneMode.Single);
            for (var i = 0; i < 5; i++) yield return null; // cảnh con nạp cộng dồn trong Awake của ApronSceneSet
            var loadSeconds = sw.Elapsed.TotalSeconds;
            Assert.That(loadSeconds, Is.LessThanOrEqualTo(10.0), "nạp cảnh > 10 s");

            var cam = Camera.main;
            Assert.That(cam, Is.Not.Null, "cảnh thiếu camera chính");
            var fly = cam.GetComponent<ApronFlyCamera>();
            if (fly != null) fly.enabled = false;
            var lighting = Object.FindFirstObjectByType<ApronLighting>();
            Assert.That(lighting, Is.Not.Null);

            var sb = new StringBuilder();
            sb.AppendLine("# Số đo tự động sân đỗ TSN (ApronPerfTests)");
            sb.AppendLine();
            sb.AppendLine($"- Máy: CPU `{SystemInfo.processorType}` ({SystemInfo.processorCount} luồng), GPU `{SystemInfo.graphicsDeviceName}` ({SystemInfo.graphicsMemorySize} MB), RAM {SystemInfo.systemMemorySize} MB");
            sb.AppendLine($"- Chạy trong Unity Editor, độ phân giải cửa sổ Game {Screen.width}×{Screen.height}; **không phải máy cấu hình thấp nhất của nhóm**");
            sb.AppendLine($"- Nạp cảnh: {loadSeconds:0.0} s; bộ nhớ Unity đã cấp {Profiler.GetTotalAllocatedMemoryLong() / 1048576f:0} MB");
            sb.AppendLine();
            sb.AppendLine("| Góc camera | Mức | Draw call | SetPass | Tam giác (nghìn) | Khung hình, trung vị (ms) | FPS |");
            sb.AppendLine("|---|---|---|---|---|---|---|");

            var maxDraw = 0.0;
            foreach (var view in Views)
            foreach (var level in new[] { ApronQualityLevel.High, ApronQualityLevel.Medium, ApronQualityLevel.Low })
            {
                ApronQuality.Apply(level, false);
                lighting.SetTimeOfDay(view.night ? ApronLighting.TimeOfDayMode.Night : ApronLighting.TimeOfDayMode.Day, true);
                cam.transform.SetPositionAndRotation(view.pos, Quaternion.Euler(view.euler));
                using var draw = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
                using var setpass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
                using var tris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
                for (var i = 0; i < WarmFrames; i++) yield return null;
                double dSum = 0, sSum = 0, tSum = 0;
                var times = new System.Collections.Generic.List<double>();
                for (var i = 0; i < MeasureFrames; i++)
                {
                    yield return null;
                    dSum += draw.LastValue;
                    sSum += setpass.LastValue;
                    tSum += tris.LastValue;
                    times.Add(Time.unscaledDeltaTime * 1000.0);
                }
                var d = dSum / MeasureFrames;
                times.Sort();
                var frame = times[times.Count / 2]; // trung vị: bỏ khung giật do Editor
                maxDraw = System.Math.Max(maxDraw, d);
                sb.AppendLine($"| {view.name} | {level} | {d:0} | {sSum / MeasureFrames:0} | {tSum / MeasureFrames / 1000.0:0} | {frame:0.0} | {1000.0 / System.Math.Max(0.01, frame):0} |");
            }

            ApronQuality.Apply(ApronQualityLevel.High, false);
            var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../AGVS_Material/Map_TSN"));
            if (Directory.Exists(dir)) File.WriteAllText(Path.Combine(dir, "Perf_Report_Auto.md"), sb.ToString());
            UnityEngine.Debug.Log(sb.ToString());
            Assert.That(maxDraw, Is.LessThanOrEqualTo(1500.0), "draw call vượt 1.500");
        }
    }
}
