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
    /// Đèn nhận biết F4D chớp đúng nhịp (BeaconFlash: 4 × 0,08 s bật / 0,08 s tắt + nghỉ 0,36 s = 1 s) ở demo và Khám phá
    /// tự do, đèn trần tắt khi demo đèn chạy. Chạy với Time.captureFramerate = 50 (mỗi khung 0,02 s thời gian game) để đo
    /// nhịp chính xác. AGVS_CAPTURE = thư mục → lưu từng khung (beacon_demo_0000.png…, beacon_free_0000.png…) để ghép clip.
    /// </summary>
    public class F4DBeaconFlashTests
    {
        private const int Fps = 50;
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

        [UnityTest]
        public IEnumerator Demo_den_nhan_biet_chop_4_lan_moi_giay_va_tat_den_tran_5_giay()
        {
            SceneManager.LoadScene(SceneNames.F4DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);
            var ctrl = Object.FindAnyObjectByType<ExploreController>();
            var cam = Object.FindAnyObjectByType<FirstPersonController>().CameraPivot.GetComponentInChildren<Camera>();
            var lens = F4DVehicleState.Instance.GetComponentsInChildren<Renderer>(true).First(r => r.name == "Light_Beacon");
            ctrl.Begin(ExploreUI.ViewMode.Orbit);
            yield return new WaitForSecondsRealtime(1f);
            var part = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include).First(p => p.Id == "den_nhan_biet");

            Time.captureFramerate = Fps;
            try
            {
                ctrl.PlayDemo(part, 0);
                yield return null;
                var lit = new List<bool>();
                var room = new List<float>();
                var frame = 0;
                while (ctrl.IsDemoRunning && frame < 20 * Fps)
                {
                    lit.Add(Glow(lens) > 0.5f);
                    var rl = RoomLights.Find();
                    room.Add(rl != null ? rl.Level : 1f);
                    if (frame % 2 == 0) Shot(cam, $"beacon_demo_{frame / 2:0000}");
                    frame++;
                    yield return null;
                }
                Assert.That(ctrl.IsDemoRunning, Is.False, "demo chạy xong");
                AssertPattern(lit, "demo");
                Assert.That(room.Min(), Is.EqualTo(RoomLights.DarkLevel).Within(0.001f), "phòng còn ~20 % ánh sáng, không tối hẳn");
                var darkFrames = room.Count(l => l < RoomLights.DarkLevel + 0.001f);
                Assert.That(darkFrames / (float)Fps, Is.EqualTo(RoomLights.DarkSeconds).Within(0.15f), "đèn trần tắt ≈ 5 giây");
                // đèn trần bật lại dần sau khi hết 5 giây
                for (var i = 0; i < 2 * Fps; i++)
                {
                    if (i % 2 == 0 && i < Fps) Shot(cam, $"beacon_demo_{(frame + i) / 2:0000}");
                    yield return null;
                }
                Assert.That(RoomLights.Find().Level, Is.EqualTo(1f), "đèn trần sáng lại");
            }
            finally
            {
                Time.captureFramerate = 0;
            }
        }

        [UnityTest]
        public IEnumerator Kham_pha_tu_do_den_nhan_biet_chop_tai_cho_toi_khi_tat()
        {
            SceneManager.LoadScene(SceneNames.F4DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);
            var state = F4DVehicleState.Instance;
            var cam = Object.FindAnyObjectByType<FirstPersonController>().CameraPivot.GetComponentInChildren<Camera>();
            Object.FindAnyObjectByType<ExploreController>().Begin(ExploreUI.ViewMode.Free);
            yield return new WaitForSecondsRealtime(1.3f);
            var lens = state.GetComponentsInChildren<Renderer>(true).First(r => r.name == "Light_Beacon");
            var rotor = state.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "BeaconRotor");
            var rotorRest = rotor != null ? rotor.localRotation : Quaternion.identity;

            Time.captureFramerate = Fps;
            try
            {
                state.TurnKey();
                state.Electrics.ToggleBeacon();
                var lit = new List<bool>();
                for (var frame = 0; frame < 3 * Fps; frame++)
                {
                    yield return null;
                    lit.Add(state.BeaconGroup.Renderers.Any(F4DVehicleState.IsGlowing));
                    if (frame < 2 * Fps) ShotOutside(cam, state.transform, $"beacon_free_{frame:0000}");
                }
                AssertPattern(lit, "Khám phá tự do");
                if (rotor != null) Assert.That(Quaternion.Angle(rotor.localRotation, rotorRest), Is.LessThan(0.5f), "không xoay");
                state.Electrics.ToggleBeacon();
                yield return null;
                Assert.That(F4DVehicleState.IsGlowing(lens), Is.False, "tắt công tắc thì đèn tắt");
            }
            finally
            {
                Time.captureFramerate = 0;
                state.ResetState();
            }
        }

        // Mỗi giây (50 khung): 4 lần sáng × 4 khung, nghỉ dài 18 khung (0,36 s) — cho lệch 1 khung.
        private static void AssertPattern(List<bool> lit, string context)
        {
            var runs = new List<(bool on, int len)>();
            foreach (var l in lit)
                if (runs.Count > 0 && runs[^1].on == l) runs[^1] = (l, runs[^1].len + 1);
                else runs.Add((l, 1));
            var first = runs.FindIndex(r => r.on);
            Assert.That(first, Is.GreaterThanOrEqualTo(0), $"{context}: đèn không sáng");
            var body = runs.Skip(first).Take(runs.Count - first - 1).ToList(); // bỏ đoạn cuối (có thể bị cắt)
            var ons = body.Where(r => r.on).ToList();
            Assert.That(ons.Count, Is.GreaterThanOrEqualTo(8), $"{context}: quá ít lần chớp");
            Assert.That(ons.All(r => Mathf.Abs(r.len - BeaconFlash.OnSeconds * Fps) <= 1), Is.True,
                $"{context}: thời gian bật {string.Join(",", ons.Select(r => r.len))} khung");
            var offs = body.Where(r => !r.on).Select(r => r.len).ToList();
            var shortOff = offs.Where(l => l <= 6).ToList();
            var longOff = offs.Where(l => l > 6).ToList();
            Assert.That(shortOff.All(l => Mathf.Abs(l - BeaconFlash.OffSeconds * Fps) <= 1), Is.True, $"{context}: tắt ngắn {string.Join(",", shortOff)}");
            Assert.That(longOff.All(l => Mathf.Abs(l - (BeaconFlash.OffSeconds + BeaconFlash.PauseSeconds) * Fps) <= 1), Is.True,
                $"{context}: nghỉ dài {string.Join(",", longOff)}");
            Assert.That(shortOff.Count, Is.EqualTo(3 * longOff.Count).Within(3), $"{context}: 4 chớp mỗi chu kỳ");
        }

        private static float Glow(Renderer r)
        {
            var block = new MaterialPropertyBlock();
            r.GetPropertyBlock(block);
            return r.HasPropertyBlock() ? block.GetColor(EmissionId).maxColorComponent : 0f;
        }

        private static void Shot(Camera cam, string name)
        {
            if (string.IsNullOrEmpty(PlayModeCapture.CaptureDir)) return;
            Write(cam, name);
        }

        private static void ShotOutside(Camera cam, Transform vehicle, string name)
        {
            if (string.IsNullOrEmpty(PlayModeCapture.CaptureDir)) return;
            var t = cam.transform;
            var (lp, lr, fov) = (t.localPosition, t.localRotation, cam.fieldOfView);
            var pos = vehicle.TransformPoint(new Vector3(-3.2f, 3.0f, 3.4f));
            t.SetPositionAndRotation(pos, Quaternion.LookRotation(vehicle.TransformPoint(new Vector3(0f, 1.5f, 0f)) - pos));
            cam.fieldOfView = 50f;
            Write(cam, name);
            t.localPosition = lp;
            t.localRotation = lr;
            cam.fieldOfView = fov;
        }

        private static void Write(Camera cam, string name)
        {
            var rt = new RenderTexture(960, 540, 24);
            cam.targetTexture = rt;
            cam.aspect = 960f / 540f;
            cam.Render();
            cam.targetTexture = null;
            cam.ResetAspect();
            RenderTexture.active = rt;
            var tex = new Texture2D(960, 540, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            rt.Release();
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(PlayModeCapture.CaptureDir, name + ".png"), tex.EncodeToPNG());
            Object.Destroy(tex);
        }
    }
}
