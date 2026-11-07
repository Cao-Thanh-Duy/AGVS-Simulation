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
    /// Độ sáng đèn F4D đồng nhất (F4DLampLook): chạy mọi demo có đèn (đèn pha, xi-nhan, khẩn nguy, đèn nhận biết, phanh, chọn
    /// số / đèn lùi) và hệ điện ở Khám phá tự do, đo phát sáng thật trên từng bóng mỗi khung hình. Kính đèn ngoài xe: phát sáng
    /// × alpha kính phải bằng mức chuẩn (đèn phanh: mức phanh); gương đèn xoay: bằng mức chuẩn; đèn báo đồng hồ: phát sáng /
    /// màu gốc = mức đồng hồ. AGVS_CAPTURE = thư mục → lưu ảnh lúc nhiều đèn sáng nhất của mỗi demo (nghiệm thu bằng mắt).
    /// </summary>
    public class F4DLampBrightnessTests
    {
        private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseId = Shader.PropertyToID("_BaseColor");
        private const float Tolerance = 0.03f;

        private static readonly (string part, string title, string shot)[] LightDemos =
        {
            ("den_truoc", "đèn pha", "lamp_01_demo_den_pha"),
            ("can_xi_nhan", "xi-nhan", "lamp_02_demo_xi_nhan"),
            ("cong_tac_den", "khẩn nguy", "lamp_03_demo_khan_nguy"),
            ("den_nhan_biet", "nhận biết", "lamp_04_demo_den_xoay"),
            ("ban_dap_phanh", "Phanh", "lamp_05_demo_phanh"),
            ("can_so", "Chọn số", "lamp_06_demo_den_lui"),
        };

        [UnityTest]
        public IEnumerator Moi_demo_den_F4D_sang_cung_muc_chuan()
        {
            SceneManager.LoadScene(SceneNames.F4DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);
            var ctrl = Object.FindAnyObjectByType<ExploreController>();
            var ui = Object.FindAnyObjectByType<ExploreUI>();
            var cam = Object.FindAnyObjectByType<FirstPersonController>().CameraPivot.GetComponentInChildren<Camera>();
            var vehicle = F4DVehicleState.Instance.transform;
            var lamps = Lamps(vehicle);
            var parts = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include);
            ctrl.Begin(ExploreUI.ViewMode.Orbit);
            yield return new WaitForSecondsRealtime(1f);

            foreach (var (partId, title, shot) in LightDemos)
            {
                var part = parts.First(p => p.Id == partId);
                var demo = part.Demos.FirstOrDefault(d => d != null && d.Title.IndexOf(title, System.StringComparison.OrdinalIgnoreCase) >= 0);
                Assert.That(demo, Is.Not.Null, $"{partId}: không có demo '{title}'");
                ctrl.PlayDemo(part, part.Demos.ToList().IndexOf(demo));
                yield return null;
                Assert.That(ctrl.IsDemoRunning, Is.True, $"{demo.Title}: không chạy");
                var best = 0;
                var lit = new HashSet<string>();
                var until = Time.realtimeSinceStartup + 60f;
                while (ctrl.IsDemoRunning && Time.realtimeSinceStartup < until)
                {
                    var glowing = Check(lamps, demo.Title, partId == "ban_dap_phanh", lit);
                    if (glowing > best)
                    {
                        best = glowing;
                        yield return PlayModeCapture.Capture(cam, ui, shot);
                    }
                    yield return null;
                }
                Assert.That(ctrl.IsDemoRunning, Is.False, $"{demo.Title}: không chạy xong");
                Assert.That(lit, Is.Not.Empty, $"{demo.Title}: không có đèn nào sáng");
                yield return new WaitForSecondsRealtime(0.8f);
            }
        }

        [UnityTest]
        public IEnumerator Kham_pha_tu_do_den_sang_cung_muc_voi_demo()
        {
            SceneManager.LoadScene(SceneNames.F4DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);
            var state = F4DVehicleState.Instance;
            var cam = Object.FindAnyObjectByType<FirstPersonController>().CameraPivot.GetComponentInChildren<Camera>();
            Object.FindAnyObjectByType<ExploreController>().Begin(ExploreUI.ViewMode.Free);
            yield return new WaitForSecondsRealtime(1.3f);
            var lamps = Lamps(state.transform);

            state.TurnKey();
            state.Electrics.ToggleHazard();
            state.Electrics.CycleLights();
            state.Electrics.CycleLights();
            state.Electrics.ToggleBeacon();
            var lit = new HashSet<string>();
            var shot = false;
            for (var t = 0f; t < 1.5f; t += Time.unscaledDeltaTime)
            {
                Check(lamps, "Khám phá tự do", false, lit);
                if (!shot && state.Electrics.BlinkOn)
                {
                    shot = true;
                    yield return PlayModeCapture.CaptureOutside(cam, state.transform, new Vector3(-2.8f, 2.6f, 4.4f), new Vector3(0f, 0.9f, 0.6f), "lamp_07_kham_pha_truoc");
                    yield return PlayModeCapture.CaptureOutside(cam, state.transform, new Vector3(2.4f, 1.8f, -4.6f), new Vector3(0f, 0.9f, -0.9f), "lamp_08_kham_pha_sau");
                }
                yield return null;
            }
            Assert.That(lit.Count(n => n.StartsWith("Light_")), Is.GreaterThanOrEqualTo(10), string.Join(", ", lit));
            Assert.That(lit.Any(n => n.StartsWith("Dash_")), Is.True);
            state.ResetState();
        }

        private static List<Renderer> Lamps(Transform vehicle) => vehicle.GetComponentsInChildren<Renderer>(true)
            .Where(r => (r.name.StartsWith("Light_") && r.sharedMaterial != null && r.sharedMaterial.name.StartsWith("M_F4D_Light_")) ||
                        r.name.StartsWith("Dash_Warn_") || r.name.StartsWith("Dash_Turn_") || r.name.StartsWith("Dash_Lamp_") ||
                        r.name.StartsWith("Dash_Gear_") || r.name.StartsWith("Dash_Icon_0"))
            .ToList();

        /// <summary>Đo mọi bóng đang sáng, báo lỗi nếu lệch mức chuẩn; trả về số bóng ngoài xe đang sáng.</summary>
        private static int Check(List<Renderer> lamps, string context, bool brakeDemo, HashSet<string> lit)
        {
            var block = new MaterialPropertyBlock();
            var exterior = 0;
            foreach (var r in lamps)
            {
                var mat = r.sharedMaterial;
                r.GetPropertyBlock(block);
                var emission = r.HasPropertyBlock() && !block.isEmpty ? block.GetColor(EmissionId) : mat.GetColor(EmissionId);
                var level = emission.maxColorComponent;
                if (level < 0.05f) continue;
                lit.Add(r.name);
                if (r.name.StartsWith("Dash_"))
                {
                    var baseColor = block.HasColor(BaseId) ? block.GetColor(BaseId) : mat.GetColor(BaseId);
                    Assert.That(level / baseColor.maxColorComponent, Is.EqualTo(F4DLampLook.Dash).Within(F4DLampLook.Dash * Tolerance),
                        $"{context}: đèn báo {r.name} lệch mức chuẩn");
                    continue;
                }
                exterior++;
                var transparent = mat.GetFloat("_Surface") > 0.5f;
                var seen = level * (transparent ? mat.GetColor(BaseId).a : 1f);
                var isTail = r.name.Contains("_Tail_");
                var ok = Mathf.Abs(seen - F4DLampLook.Exterior) <= F4DLampLook.Exterior * Tolerance ||
                         (brakeDemo && isTail && Mathf.Abs(seen - F4DLampLook.Brake) <= F4DLampLook.Brake * Tolerance);
                Assert.That(ok, Is.True, $"{context}: {r.name} sáng {seen:0.00} (chuẩn {F4DLampLook.Exterior}{(brakeDemo && isTail ? $" / phanh {F4DLampLook.Brake}" : "")})");
            }
            return exterior;
        }
    }
}
