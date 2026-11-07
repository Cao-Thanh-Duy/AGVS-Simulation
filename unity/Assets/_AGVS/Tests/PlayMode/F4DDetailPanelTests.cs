using System.Collections;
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
    /// Bảng "Xem chi tiết" F4D: tab "Xem hoạt động" chỉ có khi bộ phận có demo, chuyển tab được; nút phóng to phủ kín
    /// màn hình rồi thu về đúng kích thước trước đó; kích thước ép không nhỏ hơn mức tối thiểu và không ra ngoài màn hình.
    /// Đặt biến môi trường AGVS_CAPTURE = thư mục → lưu ảnh bảng (dùng khi rà giao diện, không cần cho test).
    /// </summary>
    public class F4DDetailPanelTests
    {
        [UnityTest]
        public IEnumerator Bang_chi_tiet_co_tab_phong_to_va_thu_ve()
        {
            SceneManager.LoadScene(SceneNames.F4DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);

            var ui = Object.FindAnyObjectByType<ExploreUI>();
            Assert.That(ui, Is.Not.Null);
            ui.HideIntro();
            var parts = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include);
            var handBrake = parts.First(p => p.Id == "phanh_tay");
            var plain = parts.First(p => p.Demos == null || p.Demos.All(d => d == null || d.IsEmpty));

            var resize = ui.GetComponentInChildren<UiResizable>(true);
            Assert.That(resize, Is.Not.Null, "bảng chi tiết phải kéo giãn được");
            var panel = (RectTransform)resize.transform;
            var demoTab = panel.GetComponentsInChildren<Transform>(true).First(t => t.name == "Tab1").gameObject;
            var demoPage = panel.GetComponentsInChildren<Transform>(true).First(t => t.name == "DemoPage").gameObject;

            // bộ phận không có demo: chỉ tab Thông tin
            ui.SetDetailDemos(plain.Demos, false);
            ui.ShowDetail(plain.Info, null);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(ui.IsDetailOpen, Is.True);
            Assert.That(demoTab.activeSelf, Is.False);
            ui.SetDetailTab(1, false);
            Assert.That(demoPage.activeSelf, Is.False, "không có demo thì không sang tab Xem hoạt động");
            ui.HideDetail();
            yield return new WaitForSecondsRealtime(0.3f);

            // phanh tay: có tab Xem hoạt động, mở ra ở tab Thông tin
            ui.SetDetailDemos(handBrake.Demos, false);
            ui.ShowDetail(handBrake.Info, null);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(demoTab.activeSelf, Is.True);
            Assert.That(demoPage.activeSelf, Is.False);
            yield return Capture(ui, "detail_info");
            ui.SetDetailTab(1, false);
            Assert.That(demoPage.activeSelf, Is.True);
            yield return Capture(ui, "detail_demos");

            // phóng to kín màn hình rồi thu về đúng kích thước cũ. Batchmode: màn hình 640×480 (nhỏ hơn bảng mặc định) và
            // đổi kích thước khi chụp ảnh → để Canvas cập nhật rồi ép bảng vừa màn hình hẳn rồi mới đo
            yield return null;
            Canvas.ForceUpdateCanvases();
            var parentRt = (RectTransform)panel.parent;
            resize.ApplyBounds(parentRt.rect.center - resize.MinSize / 2f, parentRt.rect.center + resize.MinSize / 2f);
            var parent = ((RectTransform)panel.parent).rect.size;
            var before = panel.sizeDelta;
            resize.ToggleMaximize();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(resize.IsMaximized, Is.True, $"bảng {before} → {panel.sizeDelta}, màn hình {parent} → {((RectTransform)panel.parent).rect.size}");
            Assert.That(Vector2.Distance(panel.sizeDelta, parent), Is.LessThan(1f));
            yield return Capture(ui, "detail_max");
            resize.ToggleMaximize();
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(resize.IsMaximized, Is.False);
            Assert.That(Vector2.Distance(panel.sizeDelta, before), Is.LessThan(1f));

            // kéo nhỏ quá mức tối thiểu / lớn quá màn hình → bị ép lại
            resize.GetBounds(out var min, out var max);
            resize.ApplyBounds(min, min + new Vector2(100, 100));
            resize.Fit();
            Assert.That(panel.sizeDelta.x, Is.GreaterThanOrEqualTo(resize.MinSize.x - 0.5f));
            Assert.That(panel.sizeDelta.y, Is.GreaterThanOrEqualTo(resize.MinSize.y - 0.5f));
            resize.ApplyBounds(min, min + resize.MinSize);
            yield return null;
            yield return Capture(ui, "detail_small");
            resize.ApplyBounds(min - parent, max + parent);
            Assert.That(panel.sizeDelta.x, Is.LessThanOrEqualTo(parent.x + 0.5f));
            Assert.That(panel.sizeDelta.y, Is.LessThanOrEqualTo(parent.y + 0.5f));
            ui.HideDetail();
            yield return new WaitForSecondsRealtime(0.3f);

            // ổ khoá điện: dòng thông số dài (giá trị xuống dòng), 2 thẻ demo thẳng hàng 2 tab
            var key = parts.First(p => p.Id == "khoa_dien");
            ui.SetDetailDemos(key.Demos, false);
            ui.ShowDetail(key.Info, null);
            resize.ApplyBounds(parentRt.rect.center - new Vector2(530, 350), parentRt.rect.center + new Vector2(530, 350));
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Capture(ui, "detail_key_info");
            ui.SetDetailTab(1, false);
            yield return Capture(ui, "detail_key_demos");
            ui.HideDetail();
        }

        // ảnh bảng (canvas chuyển tạm sang Screen Space - Camera để vẽ vào RenderTexture), chỉ khi có AGVS_CAPTURE
        private static IEnumerator Capture(ExploreUI ui, string name)
        {
            var dir = System.Environment.GetEnvironmentVariable("AGVS_CAPTURE");
            if (string.IsNullOrEmpty(dir)) yield break;
            yield return new WaitForSecondsRealtime(0.4f);
            var canvas = ui.GetComponent<Canvas>();
            var rt = new RenderTexture(1920, 1080, 24);
            var cam = new GameObject("CaptureCam").AddComponent<Camera>();
            var main = Camera.main;
            if (main != null) cam.CopyFrom(main);
            cam.targetTexture = rt;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 0.5f;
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
