using System.IO;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Vật liệu mặt đất sân đỗ (MAP-02): đặt import texture đúng quy ước 05 §4 và tạo / cập nhật material
    /// <c>Art/Materials/Apron/M_Apron_*</c> dùng shader <c>AGVS/ApronSurface</c>. Chỉ đặt giá trị khi material mới tạo —
    /// chỉnh tay trên material (độ bẩn, cỡ tấm…) được giữ khi dựng lại.
    /// </summary>
    internal static class ApronSurfaceMaterials
    {
        private const string TexDir = "Assets/_AGVS/Art/Textures/Apron";
        private const string MatDir = "Assets/_AGVS/Art/Materials/Apron";
        private const string ShaderName = "AGVS/ApronSurface";

        public enum Surface
        {
            Concrete,
            GsePark,
            Baggage,
            Asphalt,
            Taxiway,
            Runway,
            Grass,
        }

        public static Material Get(Surface s)
        {
            ImportTextures();
            var path = $"{MatDir}/M_Apron_{s}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            Directory.CreateDirectory(MatDir);
            m = new Material(Shader.Find(ShaderName)) { name = $"M_Apron_{s}", enableInstancing = true };
            Configure(m, s);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        [MenuItem("AGVS/Map/Đặt lại vật liệu mặt đất về mặc định")]
        public static void ResetAll()
        {
            foreach (Surface s in System.Enum.GetValues(typeof(Surface)))
            {
                var m = Get(s);
                Configure(m, s);
                EditorUtility.SetDirty(m);
            }
            AssetDatabase.SaveAssets();
        }

        /// <summary>Giá trị mặc định cho từng loại mặt đất (cỡ texture thật: bê tông / nhựa 1 ô ≈ 3–4 m, cỏ ≈ 2 m).</summary>
        private static void Configure(Material m, Surface s)
        {
            var set = s switch
            {
                Surface.Asphalt => "Asphalt",
                Surface.Taxiway or Surface.Runway => "Taxiway",
                Surface.Grass => "Grass",
                _ => "Concrete",
            };
            m.SetTexture("_BaseMap", Tex(set, "BaseColor"));
            m.SetTexture("_NormalMap", Tex(set, "Normal"));
            m.SetTexture("_RoughMap", Tex(set, "Rough"));
            var ao = Tex(set, "AO");
            if (ao != null) m.SetTexture("_AOMap", ao);
            m.SetTexture("_DirtMap", Tex("ConcreteDirt", "BaseColor"));

            m.SetFloat("_Tiling", set == "Grass" ? 0.5f : set == "Concrete" ? 0.25f : 0.3f);
            m.SetFloat("_NormalStrength", set == "Grass" ? 1f : set == "Concrete" ? 0.35f : 0.8f); // bê tông nổi mạnh trông như mặt nước khi nhìn thấp
            m.SetFloat("_RoughnessScale", set == "Grass" ? 1.6f : 1f); // cỏ gần như không bóng
            m.SetFloat("_AntiTile", 0.55f);
            m.SetFloat("_MacroScale", set == "Grass" ? 60f : 35f);
            m.SetFloat("_MacroStrength", set == "Grass" ? 0.45f : 0.35f);
            m.SetFloat("_DirtTiling", 0.15f);
            m.SetFloat("_DirtScale", 18f);
            m.SetFloat("_DirtAmount", s switch
            {
                Surface.Concrete => 0.45f,
                Surface.GsePark => 0.42f, // bãi thiết bị đỗ nhiều xe → bẩn dầu hơn
                Surface.Baggage => 0.45f,
                Surface.Asphalt => 0.2f,
                Surface.Grass => 0f,
                _ => 0.15f,
            });
            var joints = set == "Concrete";
            m.SetFloat("_Joints", joints ? 1f : 0f);
            if (joints) m.EnableKeyword("_JOINTS");
            else m.DisableKeyword("_JOINTS");
            m.SetVector("_SlabSize", new Vector4(5f, 5f, 0f, 0f));
            m.SetFloat("_JointWidth", 0.025f);
            m.SetFloat("_JointDarkness", 0.4f);
            m.SetColor("_Tint", s switch
            {
                Surface.GsePark => new Color(0.72f, 0.72f, 0.7f),
                Surface.Baggage => new Color(0.76f, 0.75f, 0.73f),
                Surface.Runway => new Color(0.82f, 0.82f, 0.84f),
                Surface.Concrete => new Color(0.8f, 0.79f, 0.76f), // ảnh gốc Concrete034 sáng gần trắng, bê tông sân đỗ ngả xám
                _ => Color.white,
            });
            m.SetFloat("_WetDarken", set == "Grass" ? 0.25f : 0.45f);
            m.SetFloat("_PuddleScale", 6f);
            m.SetFloat("_PuddleReceptive", set == "Grass" ? 0.25f : 1f);
        }

        private static Texture2D Tex(string set, string role) => AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/T_Apron_{set}_{role}.jpg");

        /// <summary>Import theo 05 §4: màu sRGB, normal là Normal map, nhám / AO tuyến tính; tối đa 2048, nén chất lượng cao.</summary>
        public static void ImportTextures()
        {
            foreach (var path in Directory.GetFiles(TexDir, "T_Apron_*.jpg"))
            {
                var p = path.Replace('\\', '/');
                var imp = (TextureImporter)AssetImporter.GetAtPath(p);
                if (imp == null) continue;
                var normal = p.EndsWith("_Normal.jpg");
                var color = p.EndsWith("_BaseColor.jpg");
                var want = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                if (imp.textureType == want && imp.maxTextureSize == 2048 && imp.sRGBTexture == color && imp.mipmapEnabled
                    && imp.textureCompression == TextureImporterCompression.CompressedHQ) continue;
                imp.textureType = want;
                imp.sRGBTexture = color;
                imp.mipmapEnabled = true;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.anisoLevel = 8; // nhìn mặt đường ở góc rất xiên từ cabin
                imp.maxTextureSize = 2048;
                imp.textureCompression = TextureImporterCompression.CompressedHQ;
                imp.SaveAndReimport();
            }
        }
    }
}
