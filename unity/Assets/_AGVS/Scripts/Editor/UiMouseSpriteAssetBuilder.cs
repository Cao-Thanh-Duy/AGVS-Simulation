using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore;

namespace AGVS.Editor
{
    /// <summary>
    /// TMP Sprite Asset chứa 4 icon chuột (T_UI_Mouse_Atlas: trái, phải, con lăn, rê) để chèn icon ngay trong dòng chữ
    /// hướng dẫn: <c>&lt;sprite name="mouse_left"&gt;</c> (xem <see cref="AGVS.Training.ExploreUI"/>). Chạy lại không tạo
    /// trùng; bảng glyph dựng lại mỗi lần (atlas cố định 4 ô 256 px).
    /// </summary>
    public static class UiMouseSpriteAssetBuilder
    {
        public const string AtlasPath = "Assets/_AGVS/Art/Textures/UI/T_UI_Mouse_Atlas.png";
        public const string AssetPath = "Assets/_AGVS/Art/Textures/UI/TMP_MouseIcons.asset";
        private const int Cell = 256;
        private static readonly string[] Names = { "mouse_left", "mouse_right", "mouse_wheel", "mouse_move" };

        public static TMP_SpriteAsset Ensure()
        {
            var importer = AssetImporter.GetAtPath(AtlasPath) as TextureImporter;
            if (importer == null) return null;
            if (importer.textureType != TextureImporterType.Default || importer.mipmapEnabled || !importer.alphaIsTransparency)
            {
                importer.textureType = TextureImporterType.Default;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(AtlasPath);

            var asset = AssetDatabase.LoadAssetAtPath<TMP_SpriteAsset>(AssetPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
                AssetDatabase.CreateAsset(asset, AssetPath);
            }
            asset.spriteSheet = atlas;
            asset.hashCode = TMP_TextUtilities.GetSimpleHashCode(asset.name);
            // m_Version trống → TMP coi là định dạng cũ và "nâng cấp" từ spriteInfoList (rỗng) lúc nạp, xoá mất bảng glyph
            var so = new SerializedObject(asset);
            so.FindProperty("m_Version").stringValue = "1.1.0";
            so.ApplyModifiedPropertiesWithoutUndo();

            var glyphs = asset.spriteGlyphTable;
            var chars = asset.spriteCharacterTable;
            glyphs.Clear();
            chars.Clear();
            for (var i = 0; i < Names.Length; i++)
            {
                // faceInfo.pointSize = 0 → TMP co icon theo đường ascent của font rồi nhân scale 1,7 (icon có lề + vạch
                // "nhấn" nên phải to hơn chữ mới đọc được); hạ ~25 % xuống dưới chân chữ để icon cân giữa dòng
                var metrics = new GlyphMetrics(Cell, Cell, 0f, Cell * 0.75f, Cell);
                var glyph = new TMP_SpriteGlyph((uint)i, metrics, new GlyphRect(i * Cell, 0, Cell, Cell), 1.7f, 0);
                glyphs.Add(glyph);
                chars.Add(new TMP_SpriteCharacter(0xFFFE, asset, glyph) { name = Names[i] });
            }

            if (asset.material == null)
            {
                var mat = new Material(Shader.Find("TextMeshPro/Sprite")) { name = "TMP_MouseIcons Material" };
                AssetDatabase.AddObjectToAsset(mat, asset);
                asset.material = mat;
            }
            asset.material.SetTexture(ShaderUtilities.ID_MainTex, atlas);
            asset.UpdateLookupTables();
            EditorUtility.SetDirty(asset.material);
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            return asset;
        }
    }
}
