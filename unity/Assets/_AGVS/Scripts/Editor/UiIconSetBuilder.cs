using System.Collections.Generic;
using System.IO;
using AGVS.Training;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Bộ icon Design System AGVS (Art/Textures/UI/Icons/T_UI_Icon_*.png, 128 px nét trắng nền trong suốt): đặt import
    /// Sprite có mipmap (thu về 18–24 px vẫn mịn) và gom vào asset UiIcons.asset cho giao diện tham chiếu.
    /// </summary>
    public static class UiIconSetBuilder
    {
        public const string Folder = "Assets/_AGVS/Art/Textures/UI/Icons";
        public const string AssetPath = Folder + "/UiIcons.asset";

        [MenuItem("AGVS/UI/Cập nhật bộ icon Design System")]
        public static UiIconSet Ensure()
        {
            var sprites = new List<Sprite>();
            foreach (var file in Directory.GetFiles(Folder, UiIconSet.Prefix + "*.png"))
            {
                var path = file.Replace('\\', '/');
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                if (importer == null) continue;
                if (importer.textureType != TextureImporterType.Sprite || !importer.mipmapEnabled)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.alphaIsTransparency = true;
                    importer.mipmapEnabled = true;
                    importer.wrapMode = TextureWrapMode.Clamp;
                    importer.filterMode = FilterMode.Trilinear;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.maxTextureSize = 128;
                    importer.SaveAndReimport();
                }
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sprite != null) sprites.Add(sprite);
            }

            var set = AssetDatabase.LoadAssetAtPath<UiIconSet>(AssetPath);
            if (set == null)
            {
                set = ScriptableObject.CreateInstance<UiIconSet>();
                AssetDatabase.CreateAsset(set, AssetPath);
            }
            set.SetSprites(sprites);
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssetIfDirty(set);
            return set;
        }
    }
}
