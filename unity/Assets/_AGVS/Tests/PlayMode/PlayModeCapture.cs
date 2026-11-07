using System.Collections;
using AGVS.Training;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>Lưu ảnh khi có biến môi trường AGVS_CAPTURE = thư mục (rà giao diện / nghiệm thu, không cần cho test).</summary>
    internal static class PlayModeCapture
    {
        internal static string CaptureDir => System.Environment.GetEnvironmentVariable("AGVS_CAPTURE");

        // Ảnh chụp bằng chính camera người chơi (giữ hậu kỳ: bloom làm đèn sáng rõ), UI vẽ riêng bằng camera thứ hai chỉ lớp
        // UI vào RenderTexture nền trong suốt (canvas Screen Space - Camera cách 1 m — đặt sát camera chính thì chữ TMP SDF
        // không hiện, vật trong cabin che UI) rồi ghép lên ảnh cảnh. Chỉ khi có AGVS_CAPTURE.
        internal static IEnumerator Capture(Camera cam, ExploreUI ui, string name)
        {
            if (string.IsNullOrEmpty(CaptureDir)) yield break;
            var canvas = ui.GetComponent<Canvas>();
            var uiRt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
            var uiCam = new GameObject("CaptureUiCam").AddComponent<Camera>();
            uiCam.enabled = false;
            uiCam.cullingMask = 1 << 5;
            uiCam.clearFlags = CameraClearFlags.SolidColor;
            uiCam.backgroundColor = Color.clear;
            uiCam.targetTexture = uiRt;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = uiCam;
            canvas.planeDistance = 1f;
            yield return null; // batchmode: WaitForEndOfFrame không chạy; để chữ TMP dựng lại theo canvas mới
            Canvas.ForceUpdateCanvases();
            uiCam.Render();
            var overlay = Read(uiRt);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            Object.Destroy(uiCam.gameObject);
            uiRt.Release();
            Save(cam, new RenderTexture(1920, 1080, 24), name, overlay);
        }

        // ảnh ngoài xe: tạm dời camera người chơi ra chỗ chụp rồi trả về
        internal static IEnumerator CaptureOutside(Camera cam, Transform vehicle, Vector3 localPos, Vector3 localTarget, string name)
        {
            if (string.IsNullOrEmpty(CaptureDir)) yield break;
            var t = cam.transform;
            var (lp, lr, fov) = (t.localPosition, t.localRotation, cam.fieldOfView);
            var pos = vehicle.TransformPoint(localPos);
            t.SetPositionAndRotation(pos, Quaternion.LookRotation(vehicle.TransformPoint(localTarget) - pos));
            cam.fieldOfView = 50f;
            Save(cam, new RenderTexture(1920, 1080, 24), name);
            t.localPosition = lp;
            t.localRotation = lr;
            cam.fieldOfView = fov;
        }

        internal static Color[] Read(RenderTexture rt)
        {
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            var px = tex.GetPixels();
            Object.Destroy(tex);
            return px;
        }

        internal static void Save(Camera cam, RenderTexture rt, string name, Color[] overlay = null)
        {
            cam.targetTexture = rt;
            cam.aspect = 1920f / 1080f;
            cam.Render();
            cam.targetTexture = null;
            cam.ResetAspect();
            var px = Read(rt);
            rt.Release();
            if (overlay != null)
                for (var i = 0; i < px.Length; i++)
                {
                    // nền trong suốt: màu UI đã nhân alpha, alpha ghi ra ≈ a² (blend SrcAlpha / OneMinusSrcAlpha cả kênh alpha)
                    var o = overlay[i];
                    var a = Mathf.Sqrt(Mathf.Clamp01(o.a));
                    px[i] = new Color(o.r + px[i].r * (1f - a), o.g + px[i].g * (1f - a), o.b + px[i].b * (1f - a), 1f);
                }
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.SetPixels(px);
            tex.Apply();
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(CaptureDir, name + ".png"), tex.EncodeToPNG());
            Object.Destroy(tex);
        }
    }
}