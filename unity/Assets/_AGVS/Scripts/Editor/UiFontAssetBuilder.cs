using System.Text;
using AGVS.Core;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace AGVS.Editor
{
    /// <summary>
    /// Menu AGVS ▸ UI ▸ Tạo font TMP tiếng Việt: tạo TMP Font Asset (SDF) cho Be Vietnam Pro Regular / SemiBold / Bold
    /// (Art/Fonts/BeVietnamPro, giấy phép SIL OFL — kèm OFL.txt) và nạp sẵn đủ bộ ký tự tiếng Việt vào atlas, để chữ có
    /// dấu không phải sinh lúc chạy. Đặt Regular làm font mặc định của TMP Settings. Chạy lại không tạo trùng.
    /// </summary>
    public static class UiFontAssetBuilder
    {
        public const string Folder = "Assets/_AGVS/Art/Fonts/BeVietnamPro";
        private static readonly string[] Weights = { "Regular", "SemiBold", "Bold" };
        private const string FallbackPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset";

        [MenuItem("AGVS/UI/Tạo font TMP tiếng Việt (Be Vietnam Pro)", priority = 40)]
        public static void BuildMenu() => Ensure(true);

        /// <summary>Trả về (Regular, SemiBold, Bold); tạo nếu chưa có.</summary>
        public static (TMP_FontAsset regular, TMP_FontAsset semibold, TMP_FontAsset bold) Ensure(bool log = false)
        {
            var assets = new TMP_FontAsset[Weights.Length];
            // Be Vietnam Pro thiếu ký hiệu toán / mũi tên (≤ ≥ ≈ →) có trong nội dung bộ phận → dự phòng bằng
            // LiberationSans của TMP Essentials (bộ WGL4)
            var fallback = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FallbackPath);
            for (var i = 0; i < Weights.Length; i++)
            {
                assets[i] = EnsureOne(Weights[i], log);
                if (assets[i] == null || fallback == null) continue;
                assets[i].fallbackFontAssetTable ??= new System.Collections.Generic.List<TMP_FontAsset>();
                if (assets[i].fallbackFontAssetTable.Contains(fallback)) continue;
                assets[i].fallbackFontAssetTable.Add(fallback);
                EditorUtility.SetDirty(assets[i]);
            }
            var settings = Resources.Load<TMP_Settings>("TMP Settings");
            if (settings != null && assets[0] != null && TMP_Settings.defaultFontAsset != assets[0])
            {
                TMP_Settings.defaultFontAsset = assets[0];
                EditorUtility.SetDirty(settings);
            }
            AssetDatabase.SaveAssets();
            return (assets[0], assets[1], assets[2]);
        }

        private static TMP_FontAsset EnsureOne(string weight, bool log)
        {
            var path = $"{Folder}/BeVietnamPro-{weight} SDF.asset";
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (existing != null) return existing;

            var font = AssetDatabase.LoadAssetAtPath<Font>($"{Folder}/BeVietnamPro-{weight}.ttf");
            if (font == null)
            {
                AgvsLog.Error("Editor", $"Thiếu file font {Folder}/BeVietnamPro-{weight}.ttf");
                return null;
            }
            // 72 pt, đệm 7 px, atlas 2048: nét chữ sắc ở cỡ 11–40 px; tạo Dynamic để nạp bộ ký tự, nạp xong khoá Static
            var fa = TMP_FontAsset.CreateFontAsset(font, 72, 7, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic, true);
            fa.name = $"BeVietnamPro-{weight} SDF";
            AssetDatabase.CreateAsset(fa, path);
            fa.atlasTexture.name = fa.name + " Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTexture, fa);
            fa.material.name = fa.name + " Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);

            fa.TryAddCharacters(Charset(), out var missing);
            // Nạp xong thì khoá Static: để Dynamic, Unity tự thêm/xoá glyph (và xoá dữ liệu động khi build) → file
            // .asset 8 MB đổi trên mỗi máy, gây xung đột UVC. Ký tự ngoài bộ này đã có font dự phòng LiberationSans.
            fa.atlasPopulationMode = AtlasPopulationMode.Static;
            var so = new SerializedObject(fa);
            so.FindProperty("m_ClearDynamicDataOnBuild").boolValue = false; // không có property public
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(fa);
            AssetDatabase.SaveAssets();
            if (log || !string.IsNullOrEmpty(missing))
                AgvsLog.Info("Editor", $"Tạo {path}; ký tự không có trong font: \"{missing}\"");
            return fa;
        }

        /// <summary>ASCII + Latin-1 + toàn bộ chữ tiếng Việt (Ă Đ Ĩ Ũ Ơ Ư và khối U+1EA0–1EF9) + dấu câu hay dùng.</summary>
        private static string Charset()
        {
            var sb = new StringBuilder();
            for (var c = 0x20; c <= 0x7E; c++) sb.Append((char)c);
            for (var c = 0xA0; c <= 0xFF; c++) sb.Append((char)c);
            sb.Append("ĂăĐđĨĩŨũƠơƯư");
            for (var c = 0x1EA0; c <= 0x1EF9; c++) sb.Append((char)c);
            sb.Append("–—‘’“”•…→←↑↓·×°");
            return sb.ToString();
        }
    }
}
