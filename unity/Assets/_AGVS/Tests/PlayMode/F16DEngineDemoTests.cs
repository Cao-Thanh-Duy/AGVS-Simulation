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
    /// "Xem hoạt động" F16D — nguồn điện & khởi động (LVS-ANIM-F16D-01): chạy "Đầu ca — khởi động động cơ" và "Cuối ca — tắt
    /// máy" một lần mỗi cái: đủ bước, chìa khoá + tay xoay cắt mát cử động, màn EDM / SPICER đổi trang rồi về đúng trạng thái
    /// của cảnh, không còn chữ số vòng tua. Tay xoay mới (FBX riêng) thay object cũ, trục +Z ra ngoài hông phải. Lỗi trong
    /// Console làm test hỏng. Đặt AGVS_CAPTURE = thư mục → lưu ảnh bảng chi tiết + vài khung hình demo (rà giao diện).
    /// </summary>
    public class F16DEngineDemoTests
    {
        private const string Key = "Dash_KeySwitch_Key", Knob = "Body_BatteryIsolator_Knob";
        private static readonly string[] Screens = { "Dash_EDM_Screen", "Dash_Spicer_Display", "Dash_Spicer_LED_D", "Dash_Spicer_LED_F" };
        // ảnh khung hình: (demo, bước, giây sau khi vào bước)
        private static readonly (int demo, int step, float at, string name)[] Shots =
        {
            (0, 0, 1.6f, "f16d_demo_start_1_cat_mat"), (0, 2, 2.2f, "f16d_demo_start_3_on_edm"), (0, 3, 1.4f, "f16d_demo_start_4_start"),
            (1, 1, 1.8f, "f16d_demo_stop_2_off"),
        };

        [UnityTest]
        public IEnumerator Demo_dau_ca_va_cuoi_ca_chay_du_buoc_va_tra_ve_nhu_cu()
        {
            SceneManager.LoadScene(SceneNames.F16DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);

            var capture = !string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("AGVS_CAPTURE"));
            var ui = Object.FindAnyObjectByType<ExploreUI>();
            var player = Object.FindAnyObjectByType<PartDemoPlayer>();
            Assert.That(ui, Is.Not.Null);
            Assert.That(player, Is.Not.Null);
            ui.HideIntro();
            var parts = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include);
            var key = parts.First(p => p.Id == "khoa_dien");
            Assert.That(key.Demos.Count, Is.EqualTo(2), "Khoá điện: Đầu ca + Cuối ca");
            Assert.That(key.Demos[0].Steps.Count, Is.EqualTo(6));
            Assert.That(key.Demos[1].Steps.Count, Is.EqualTo(3));
            foreach (var id in new[] { "cat_mat", "man_hinh_edm", "man_hinh_spicer", "phanh_tay", "can_so" })
                Assert.That(parts.First(p => p.Id == id).Demos.Select(d => d.Title), Does.Contain(key.Demos[0].Title), $"{id} phải có demo khởi động");

            var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
            var vehicle = all.First(t => t.name == "F16D");
            var knob = all.First(t => t.name == Knob);
            Assert.That(all.First(t => t.name == "Battery Isolatcor Main").gameObject.activeInHierarchy, Is.False, "tay xoay cũ phải ẩn");
            Assert.That(Vector3.Angle(knob.forward, vehicle.right), Is.LessThan(1f), "trục Z tay xoay phải vuông góc mặt công tắc (ra ngoài hông phải)");

            var vehicleRest = vehicle.localPosition;
            var targets = new[] { all.First(t => t.name == Key), knob };
            var rest = targets.ToDictionary(t => t, t => (t.localPosition, t.localRotation));
            var screens = Screens.Select(n => all.First(t => t.name == n).GetComponent<Renderer>()).ToList();
            var hadBlock = screens.ToDictionary(r => r, r => r.HasPropertyBlock());

            // bảng chi tiết khoá điện: tab Thông tin + tab Xem hoạt động
            if (capture)
            {
                ui.SetDetailDemos(key.Demos, false);
                ui.ShowDetail(key.Info, null);
                yield return new WaitForSecondsRealtime(0.6f);
                yield return Capture(ui, null, Vector3.zero, Vector3.zero, "f16d_detail_info");
                ui.SetDetailTab(1, false);
                yield return Capture(ui, null, Vector3.zero, Vector3.zero, "f16d_detail_demos");
                ui.HideDetail();
                yield return new WaitForSecondsRealtime(0.4f);
            }

            for (var di = 0; di < key.Demos.Count; di++)
            {
                var demo = key.Demos[di];
                var steps = new List<int>();
                var finished = false;
                var completed = false;
                var maxAngle = targets.ToDictionary(t => t, _ => 0f);
                var pageChanged = false;
                System.Action<int> onStep = i => { steps.Add(i); ui.SetDemoStep(i, demo.Steps.Count, demo.Steps[i], demo.Source); };
                System.Action<bool> onEnd = c => { finished = true; completed = c; };
                player.StepStarted += onStep;
                player.Finished += onEnd;
                var speed = capture ? 1f : 4f;
                Time.timeScale = speed;
                var shots = Shots.Where(s => s.demo == di).ToList();
                try
                {
                    ui.ShowDemo(demo, Color.yellow, Color.cyan);
                    player.Play(key, demo);
                    var timeout = Time.realtimeSinceStartup + demo.TotalDuration / speed + 8f;
                    while (!finished && Time.realtimeSinceStartup < timeout)
                    {
                        foreach (var t in targets) maxAngle[t] = Mathf.Max(maxAngle[t], Quaternion.Angle(t.localRotation, rest[t].localRotation));
                        var mpb = new MaterialPropertyBlock();
                        screens[0].GetPropertyBlock(mpb);
                        if (mpb.GetTexture("_BaseMap") != null) pageChanged = true;
                        var shot = shots.FirstOrDefault(s => s.step == player.StepIndex && player.StepElapsed >= s.at);
                        if (shot.name != null)
                        {
                            shots.Remove(shot);
                            var camStep = demo.Steps.Take(shot.step + 1).Last(s => s.HasCamera);
                            player.SetPaused(true);
                            yield return Capture(ui, vehicle, camStep.CameraPosition, camStep.CameraTarget, shot.name);
                            if (shot.name.Contains("_on_") || shot.name.Contains("_start"))
                            {
                                // cận cảnh ổ khoá: kiểm tra chìa nằm đúng vạch in ON / START
                                var sw = targets[0].parent;
                                var eye = vehicle.InverseTransformPoint(sw.position + sw.forward * 0.12f + sw.up * 0.01f);
                                yield return Capture(ui, vehicle, eye, vehicle.InverseTransformPoint(sw.position), shot.name + "_key");
                            }
                            player.SetPaused(false);
                        }
                        yield return null;
                    }
                }
                finally
                {
                    Time.timeScale = 1f;
                    player.StepStarted -= onStep;
                    player.Finished -= onEnd;
                    ui.HideDemo();
                }

                Assert.That(finished && completed, Is.True, $"Demo {demo.Title} không chạy hết");
                Assert.That(steps, Is.EqualTo(Enumerable.Range(0, demo.Steps.Count).ToArray()), demo.Title);
                // chìa trong model nghiêng 14° về phía OFF: OFF cách tư thế model 21°, START 46°
                Assert.That(maxAngle[targets[0]], Is.GreaterThan(di == 0 ? 40f : 15f), $"{demo.Title}: chìa khoá phải xoay");
                Assert.That(maxAngle[targets[1]], Is.GreaterThan(80f), $"{demo.Title}: tay xoay cắt mát phải xoay ~90°");
                Assert.That(pageChanged, Is.True, $"{demo.Title}: màn EDM phải đổi trang");
                foreach (var t in targets)
                {
                    Assert.That(Vector3.Distance(t.localPosition, rest[t].localPosition), Is.LessThan(1e-4f), $"{t.name} chưa về vị trí gốc");
                    Assert.That(Quaternion.Angle(t.localRotation, rest[t].localRotation), Is.LessThan(0.05f), $"{t.name} chưa về hướng gốc");
                }
                foreach (var r in screens)
                    Assert.That(r.HasPropertyBlock(), Is.EqualTo(hadBlock[r]), $"{r.name}: màn hình / đèn chưa về trạng thái của cảnh");
                Assert.That(Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Any(t => t.name == "[DemoReadout]"), Is.False, "Chữ vòng tua chưa xoá");
                Assert.That(Vector3.Distance(vehicle.localPosition, vehicleRest), Is.LessThan(1e-4f), "thân xe phải hết rung, về chỗ cũ");
            }
        }

        /// <summary>
        /// Ảnh (chỉ khi có AGVS_CAPTURE): camera đặt ở góc của bước (local xe) hoặc camera chính; canvas chuyển tạm sang Screen Space
        /// - Camera để vẽ cả UI vào RenderTexture.
        /// </summary>
        private static IEnumerator Capture(ExploreUI ui, Transform vehicle, Vector3 localPos, Vector3 localTarget, string name)
        {
            var dir = System.Environment.GetEnvironmentVariable("AGVS_CAPTURE");
            if (string.IsNullOrEmpty(dir)) yield break;
            yield return new WaitForSecondsRealtime(0.3f);
            var canvas = ui.GetComponent<Canvas>();
            var rt = new RenderTexture(1920, 1080, 24);
            var cam = new GameObject("CaptureCam").AddComponent<Camera>();
            var main = Camera.main;
            if (main != null) cam.CopyFrom(main);
            if (vehicle != null)
            {
                var pos = vehicle.TransformPoint(localPos);
                cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(vehicle.TransformPoint(localTarget) - pos));
                cam.fieldOfView = 55f;
                cam.nearClipPlane = 0.02f;
            }
            cam.targetTexture = rt;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 0.3f; // gần hơn thì chữ TMP bị cắt khỏi ảnh
            Canvas.ForceUpdateCanvases();
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir, name + ".png"), tex.EncodeToPNG());
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            Object.Destroy(cam.gameObject);
            Object.Destroy(tex);
            rt.Release();
        }
    }
}
