using System.IO;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Các trang màn hình SPICER (hai chữ số 7 đoạn đỏ, 512 × 374) cho demo chuyển số F16D: F1…F4 (4 số tiến) và r1…r3
    /// (3 số lùi). Hình học đoạn đo theo trang sẵn có <c>T_F16D_Screen_Spicer_N</c> (cùng bố cục, nền, màu đoạn sáng / tắt) nên
    /// ghép liền với các trang khác. Chữ "F" = số tiến (forward), "r" = số lùi (reverse) — dạng chữ 7 đoạn quen thuộc.
    /// Tạo một lần, có file rồi thì bỏ qua (xoá file để vẽ lại).
    /// </summary>
    internal static class F16DSpicerPages
    {
        private const string Folder = "Assets/_AGVS/Art/Models/Vehicles/F16D/Texture/";
        private const int W = 512, H = 374;
        private static readonly Color32 Back = new(40, 5, 5, 255), Off = new(80, 20, 22, 255), On = new(255, 45, 36, 255);

        // đoạn: a trên, b phải-trên, c phải-dưới, d dưới, e trái-dưới, f trái-trên, g giữa (bit 0..6)
        private const int A = 1, B = 2, C = 4, D = 8, E = 16, F = 32, G = 64;

        private static int Mask(char ch) => ch switch
        {
            'F' => A | E | F | G,
            'r' => E | G,
            '1' => B | C,
            '2' => A | B | G | E | D,
            '3' => A | B | G | C | D,
            '4' => F | G | B | C,
            _ => 0,
        };

        public static string PageName(string code) => $"T_F16D_Screen_Spicer_{code}";

        public static void Ensure()
        {
            foreach (var code in new[] { "F1", "F2", "F3", "F4", "r1", "r2", "r3" })
            {
                var path = $"{Folder}{PageName(code)}.png";
                if (File.Exists(path)) continue;
                File.WriteAllBytes(path, Draw(code[0], code[1]).EncodeToPNG());
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                var imp = (TextureImporter)AssetImporter.GetAtPath(path);
                var src = AssetImporter.GetAtPath(Folder + "T_F16D_Screen_Spicer_N.png") as TextureImporter;
                if (imp != null && src != null)
                {
                    imp.sRGBTexture = src.sRGBTexture;
                    imp.mipmapEnabled = src.mipmapEnabled;
                    imp.wrapMode = src.wrapMode;
                    imp.filterMode = src.filterMode;
                    imp.alphaSource = TextureImporterAlphaSource.None;
                    imp.SaveAndReimport();
                }
            }
        }

        private static Texture2D Draw(char left, char right)
        {
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var px = new Color32[W * H];
            for (var i = 0; i < px.Length; i++) px[i] = Back;
            Digit(px, 70, Mask(left));
            Digit(px, 282, Mask(right));
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }

        // x0 = mép trái chữ số (trang gốc: trái 70, phải 282); thanh ngang cao 26, thanh dọc rộng 26
        private static void Digit(Color32[] px, int x0, int mask)
        {
            // toạ độ ảnh gốc tính từ trên xuống → đổi sang từ dưới lên của texture
            void Bar(int x, int yTop, int w, int h, bool lit) => Fill(px, x, H - yTop - h, w, h, lit ? On : Off);
            Bar(x0 + 26, 52, 110, 26, (mask & A) != 0);
            Bar(x0 + 26, 173, 110, 26, (mask & G) != 0);
            Bar(x0 + 26, 297, 110, 26, (mask & D) != 0);
            Bar(x0 + 135, 78, 26, 96, (mask & B) != 0);
            Bar(x0 + 135, 200, 26, 98, (mask & C) != 0);
            Bar(x0, 78, 26, 96, (mask & F) != 0);
            Bar(x0, 200, 26, 98, (mask & E) != 0);
        }

        private static void Fill(Color32[] px, int x, int y, int w, int h, Color32 c)
        {
            // đầu thanh bo tròn nhẹ: cắt 4 góc
            for (var j = 0; j < h; j++)
            for (var i = 0; i < w; i++)
            {
                var dx = Mathf.Min(i, w - 1 - i);
                var dy = Mathf.Min(j, h - 1 - j);
                if (dx < 6 && dy < 6 && dx + dy < 5) continue;
                var xx = x + i;
                var yy = y + j;
                if (xx < 0 || xx >= W || yy < 0 || yy >= H) continue;
                px[yy * W + xx] = c;
            }
        }
    }
}
