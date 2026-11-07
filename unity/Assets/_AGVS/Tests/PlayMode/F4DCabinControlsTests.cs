using System.Collections;
using System.Linq;
using AGVS.Core;
using AGVS.Training;
using AGVS.Vehicles;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// Khám phá tự do F4D, ngồi ghế lái: chìa khoá nhìn thấy được (không bị vô-lăng che), bật khoá → đèn báo sáng, đèn xông
    /// tự tắt, khởi động → chỉ còn đèn phanh tay + số, xi-nhan nháy (mesh + Light), phóng to ×1 / ×4 bằng FOV.
    /// Đặt biến môi trường AGVS_CAPTURE = thư mục → lưu ảnh từ camera ghế lái (kèm UI) + ảnh ngoài xe.
    /// </summary>
    public class F4DCabinControlsTests
    {
        [UnityTest]
        public IEnumerator Ngoi_ghe_lai_chia_khoa_den_bao_xi_nhan_va_phong_to()
        {
            SceneManager.LoadScene(SceneNames.F4DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);

            var ctrl = Object.FindAnyObjectByType<ExploreController>();
            var player = Object.FindAnyObjectByType<FirstPersonController>();
            var ui = Object.FindAnyObjectByType<ExploreUI>();
            var state = F4DVehicleState.Instance;
            Assert.That(ctrl != null && player != null && ui != null && state != null);
            var cam = player.CameraPivot.GetComponentInChildren<Camera>();

            ctrl.Begin(ExploreUI.ViewMode.Free);
            yield return new WaitForSecondsRealtime(1.3f);
            Assert.That(ctrl.Mode, Is.EqualTo(ExploreUI.ViewMode.Free));
            Assert.That(ctrl.FreeZoomLevel, Is.EqualTo(1f), "vào cảnh ×1");
            // màn chọn chế độ dùng FOV của camera 360°; vào Khám phá tự do thì về FOV đi bộ (×1)
            var walkFov = cam.fieldOfView;
            Assert.That(walkFov, Is.GreaterThan(55f));
            ctrl.SitDown();
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.That(ctrl.IsSeated, Is.True);

            var vehicle = state.transform;
            Renderer Find(string n) => vehicle.GetComponentsInChildren<Renderer>(true).First(r => r.name == n);
            var lamps = new[] { "Dash_Warn_CoolantTemp", "Dash_Warn_OilPressure", "Dash_Warn_Battery", "Dash_Warn_ParkingBrake",
                "Dash_Warn_FuelEmpty", "Dash_Warn_WaterInFuel", "Dash_Warn_AirFilter" }.Select(Find).ToArray();
            var glow = Find("Dash_Icon_01");
            var park = Find("Dash_Warn_ParkingBrake");
            var gearN = Find("Dash_Gear_N");

            // vào cảnh: chìa OFF, mọi đèn tắt
            Assert.That(state.Electrics.Key, Is.EqualTo(KeyPosition.Off));
            Assert.That(lamps.Any(F4DVehicleState.IsGlowing), Is.False);

            // chìa khoá nhìn thấy từ mắt người lái: tia từ camera tới tâm chìa trúng ổ khoá / chìa trước (không trúng vô-lăng)
            var key = Find("Interior_Key");
            player.LookAt(key.bounds.center);
            yield return null;
            var from = cam.transform.position;
            var hits = Physics.RaycastAll(from, (key.bounds.center - from).normalized, Vector3.Distance(from, key.bounds.center) + 0.05f)
                .Where(h => h.collider.GetComponentInParent<CharacterController>() == null).OrderBy(h => h.distance).ToArray();
            Assert.That(hits.Length, Is.GreaterThan(0));
            var first = hits[0].collider.GetComponentInParent<VehiclePart>();
            Assert.That(first != null ? first.Id : hits[0].collider.name, Is.EqualTo("khoa_dien"), "vô-lăng / táp-lô không được che chìa khoá");
            yield return PlayModeCapture.Capture(cam, ui, "f4d_01_key_visible");

            // K: ON → kiểm tra đèn
            Assert.That(state.TurnKey(), Is.EqualTo(KeyTurnResult.SwitchedOn));
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.That(lamps.All(F4DVehicleState.IsGlowing), Is.True, "đủ 7 đèn cảnh báo khi bật khoá");
            Assert.That(F4DVehicleState.IsGlowing(glow), Is.True, "đèn xông sáng");
            Assert.That(F4DVehicleState.IsGlowing(gearN), Is.True, "đèn số N");
            player.LookAt(gearN.bounds.center);
            ctrl.SetFreeZoom(2f);
            yield return new WaitForSecondsRealtime(0.6f);
            yield return PlayModeCapture.Capture(cam, ui, "f4d_02_key_on_lamp_check_x2");
            Assert.That(state.TurnKey(), Is.EqualTo(KeyTurnResult.WaitGlowPlug), "đèn xông còn sáng thì chưa đề");

            // chờ đèn xông tắt rồi đề
            yield return new WaitForSecondsRealtime(F4DElectrics.GlowSeconds);
            Assert.That(F4DVehicleState.IsGlowing(glow), Is.False, "đèn xông tự tắt");
            Assert.That(state.TurnKey(), Is.EqualTo(KeyTurnResult.Cranking));
            yield return new WaitForSecondsRealtime(F4DElectrics.CrankSeconds + 0.4f);
            Assert.That(state.EngineRunning, Is.True);
            Assert.That(lamps.Where(r => r != park).Any(F4DVehicleState.IsGlowing), Is.False, "máy nổ: đèn cảnh báo tắt");
            Assert.That(F4DVehicleState.IsGlowing(park), Is.True, "phanh tay gài: đèn còn sáng");
            Assert.That(F4DVehicleState.IsGlowing(gearN), Is.True);
            yield return PlayModeCapture.Capture(cam, ui, "f4d_03_engine_running_x2");

            // xi-nhan trái: mesh + Light nháy, đèn báo trên đồng hồ theo
            state.Electrics.ToggleTurnLeft();
            var leftMesh = state.IndicatorLeftGroup.Renderers.First(r => r != null);
            var leftLight = state.IndicatorLeftGroup.Lights.First(l => l != null);
            var turnLamp = Find("Dash_Turn_L");
            int on = 0, off = 0;
            var shot = false;
            // đồng hồ thực, đủ cả nhịp sáng lẫn tắt (khung hình đầu sau lần chụp ảnh trước có thể dài ~1 s)
            yield return null;
            for (var until = Time.realtimeSinceStartup + 3f; Time.realtimeSinceStartup < until && (on < 4 || off < 2 || !shot && !string.IsNullOrEmpty(PlayModeCapture.CaptureDir));)
            {
                if (F4DVehicleState.IsGlowing(leftMesh)) { on++; Assert.That(leftLight.enabled, Is.True); Assert.That(F4DVehicleState.IsGlowing(turnLamp), Is.True); }
                else off++;
                if (on >= 3 && !shot && F4DVehicleState.IsGlowing(leftMesh)) { shot = true; yield return PlayModeCapture.Capture(cam, ui, "f4d_04_blinker_left_dash"); }
                yield return null;
            }
            Assert.That(on > 0 && off > 0, Is.True, $"xi-nhan phải nháy (sáng {on} / tắt {off} khung hình)");
            Assert.That(state.IndicatorRightGroup.Renderers.Any(F4DVehicleState.IsGlowing), Is.False);

            // ảnh ngoài xe: khẩn nguy + đèn cốt + đèn xoay
            state.Electrics.ToggleHazard();
            state.Electrics.CycleLights();
            state.Electrics.CycleLights();
            state.Electrics.ToggleBeacon();
            yield return WaitBlinkOn(state);
            yield return PlayModeCapture.CaptureOutside(cam, vehicle, new Vector3(-2.8f, 2.6f, 4.4f), new Vector3(0f, 0.9f, 0.6f), "f4d_05_outside_front_hazard_lowbeam_beacon");
            yield return WaitBlinkOn(state);
            yield return PlayModeCapture.CaptureOutside(cam, vehicle, new Vector3(2.4f, 1.8f, -4.6f), new Vector3(0f, 0.9f, -0.9f), "f4d_06_outside_rear_hazard_tail_beacon");
            Assert.That(state.IndicatorRightGroup.Lights.Any(l => l != null), Is.True);

            // phóng to ×1 / ×4 bằng FOV
            player.LookAt(gearN.bounds.center);
            ctrl.SetFreeZoom(1f);
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.That(cam.fieldOfView, Is.EqualTo(walkFov).Within(0.1f));
            yield return PlayModeCapture.Capture(cam, ui, "f4d_07_zoom_x1");
            ctrl.SetFreeZoom(4f);
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.That(ctrl.FreeZoomLevel, Is.EqualTo(4f));
            Assert.That(cam.fieldOfView, Is.EqualTo(FreeZoom.Fov(walkFov, 4f)).Within(0.1f));
            yield return PlayModeCapture.Capture(cam, ui, "f4d_08_zoom_x4");
            ctrl.SetFreeZoom(9f);
            Assert.That(ctrl.FreeZoomLevel, Is.EqualTo(4f), "kẹp ×4");

            // chìa về OFF: tắt máy, mọi đèn tắt
            Assert.That(state.TurnKey(), Is.EqualTo(KeyTurnResult.SwitchedOff));
            yield return null;
            Assert.That(lamps.Any(F4DVehicleState.IsGlowing) || F4DVehicleState.IsGlowing(gearN) || state.IndicatorLeftGroup.Renderers.Any(F4DVehicleState.IsGlowing)
                        || state.BeaconGroup.Renderers.Any(F4DVehicleState.IsGlowing) || state.HeadlightGroup.Renderers.Any(F4DVehicleState.IsGlowing), Is.False);
            state.ResetState();
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        private static IEnumerator WaitBlinkOn(F4DVehicleState state)
        {
            var t = 0f;
            while (!state.Electrics.BlinkOn && t < 1f) { t += Time.unscaledDeltaTime; yield return null; }
            yield return null;
        }

    }
}
