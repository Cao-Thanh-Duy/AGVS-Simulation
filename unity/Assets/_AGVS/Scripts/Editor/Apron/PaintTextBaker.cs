using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Bake chữ sơn mặt đất (STOP, A320, số stand, tốc độ…) thành texture mặt nạ trắng trên đen bằng font Be Vietnam Pro
    /// Bold (SIL OFL) — vẽ TextMeshPro qua camera trực giao trong Editor rồi lưu PNG <c>Art/Textures/Apron/Paint/T_Paint_*</c>.
    /// Đã có file thì dùng lại (tỉ lệ chữ suy từ kích thước ảnh); xoá file để bake lại khi đổi font.
    /// </summary>
    internal static class PaintTextBaker
    {
        private const string Dir = "Assets/_AGVS/Art/Textures/Apron/Paint";
        private const int Height = 256;
        private const int BakeLayer = 31;

        public static (Texture2D tex, float aspect) Bake(string text)
        {
            var path = $"{Dir}/T_Paint_{ApronMarkings.Safe(text)}.png";
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex != null) return (tex, (float)tex.width / tex.height);

            Directory.CreateDirectory(Dir);
            var root = new GameObject("[PaintTextBake]") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                root.transform.position = new Vector3(0f, -10000f, 0f);
                var textGo = new GameObject("Text", typeof(TextMeshPro)) { layer = BakeLayer, hideFlags = HideFlags.HideAndDontSave };
                textGo.transform.SetParent(root.transform, false);
                var tmp = textGo.GetComponent<TextMeshPro>();
                tmp.font = UiFontAssetBuilder.Ensure().bold;
                tmp.text = text;
                tmp.fontSize = 10f;
                tmp.color = Color.white;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.textWrappingMode = TextWrappingModes.NoWrap;
                tmp.characterSpacing = 4f;
                tmp.ForceMeshUpdate();
                var bounds = tmp.textBounds;
                var size = new Vector2(Mathf.Max(bounds.size.x, 0.1f), Mathf.Max(bounds.size.y, 0.1f));
                // lề 8 % để mép chữ không chạm mép ảnh (vết mòn + lọc mipmap)
                var halfH = size.y * 0.54f;
                var aspect = size.x / size.y;
                var width = Mathf.Max(64, Mathf.CeilToInt(Height * aspect / 4f) * 4);

                var camGo = new GameObject("Cam", typeof(Camera)) { hideFlags = HideFlags.HideAndDontSave };
                camGo.transform.SetParent(root.transform, false);
                camGo.transform.position = textGo.transform.position + bounds.center - Vector3.forward * 10f;
                var cam = camGo.GetComponent<Camera>();
                cam.orthographic = true;
                cam.orthographicSize = halfH;
                cam.aspect = (float)width / Height;
                cam.cullingMask = 1 << BakeLayer;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
                cam.nearClipPlane = 0.1f;
                cam.farClipPlane = 50f;

                var rt = RenderTexture.GetTemporary(width, Height, 24, RenderTextureFormat.ARGB32);
                cam.targetTexture = rt;
                cam.Render();
                cam.targetTexture = null;
                var prev = RenderTexture.active;
                RenderTexture.active = rt;
                var img = new Texture2D(width, Height, TextureFormat.RGB24, false);
                img.ReadPixels(new Rect(0, 0, width, Height), 0, 0);
                img.Apply();
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);
                File.WriteAllBytes(path, img.EncodeToPNG());
                Object.DestroyImmediate(img);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Default;
            imp.sRGBTexture = false;
            imp.alphaSource = TextureImporterAlphaSource.None;
            imp.mipmapEnabled = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.maxTextureSize = 1024;
            imp.textureCompression = TextureImporterCompression.CompressedHQ;
            imp.anisoLevel = 8;
            imp.SaveAndReimport();
            tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            return (tex, (float)tex.width / tex.height);
        }
    }
}
