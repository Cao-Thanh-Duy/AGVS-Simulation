using System.IO;
using AGVS.Core;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Nhập FBX sân bay Vietjet: tạo material URP, prefab nguồn <c>Vietjet_Airport_Scene</c> để <see cref="ApronAirportModels"/> lấy tàu bay, nhà ga, ống lồng.
    /// Menu: <c>AGVS/Map/Nhập lại model sân bay Vietjet</c>.
    /// </summary>
    public static class VietjetAirportPreviewBuilder
    {
        public const string FbxPath = "Assets/_AGVS/Art/Models/Vietjet_Airport/Vietjet_Airport_Scene.fbx";
        public const string TexFolder = "Assets/_AGVS/Art/Models/Vietjet_Airport/Textures";
        public const string MatFolder = "Assets/_AGVS/Art/Models/Vietjet_Airport/Materials";
        public const string PrefabPath = "Assets/_AGVS/Prefabs/Environment/Vietjet_Airport_Scene.prefab";

        private readonly struct MatDef
        {
            public readonly string Name;
            public readonly Color Color;
            public readonly float Metallic;
            public readonly float Smoothness;
            public readonly string TextureFile;
            public readonly bool AlphaClip;

            public MatDef(string name, Color color, float metallic = 0f, float smoothness = 0.5f, string tex = null, bool alphaClip = false)
            {
                Name = name;
                Color = color;
                Metallic = metallic;
                Smoothness = smoothness;
                TextureFile = tex;
                AlphaClip = alphaClip;
            }
        }

        private static readonly MatDef[] MaterialDefs =
        {
            // Nose Landing Gear (45-part high-detail assembly)
            new("Mat_NoseGear_Strut_WhiteGray",  new Color(0.82f, 0.84f, 0.86f), 0.25f, 0.68f),
            new("Mat_NoseGear_Chrome_Steel",     new Color(0.88f, 0.90f, 0.93f), 0.90f, 0.84f),
            new("Mat_NoseGear_TowFitting_Yellow",new Color(0.95f, 0.72f, 0.02f), 0.20f, 0.65f),
            new("Mat_NoseGear_TowPin_Red",       new Color(0.88f, 0.12f, 0.08f), 0.35f, 0.70f),
            new("Mat_NoseGear_Hydraulic_Hose",   new Color(0.10f, 0.11f, 0.12f), 0.05f, 0.32f),
            new("Mat_NoseGear_Tire_Rubber",      new Color(0.08f, 0.085f, 0.09f), 0.00f, 0.20f),
            new("Mat_NoseGear_Wheel_Rim",        new Color(0.78f, 0.80f, 0.83f), 0.65f, 0.72f),
            new("Mat_NoseGear_TaxiLight_Lens",   new Color(0.98f, 0.98f, 1.00f), 0.10f, 0.90f),

            // Vietjet Aircraft Livery & Body
            new("Engine_Star.003",               Color.white, 0.0f, 0.55f, "Engine_Star_3bee2b0112b07771_base_color.png.001.png"),
            new("Enjoy_Flying.003",              Color.white, 0.0f, 0.55f, "Enjoy_Flying_526dd100bfe973b1_base_color.png.001.png"),
            new("Rear_titles.003",               Color.white, 0.0f, 0.55f, "Rear_titles_714764d4a6830759_base_color.png.001.png"),
            new("Vietjet_Titles.003",            Color.white, 0.0f, 0.55f, "Vietjet_Titles_5df74e3849d849a5_base_color.png.001.png"),
            new("Vietnam_Flag.003",              Color.white, 0.0f, 0.55f, "Vietnam_Flag_c73b7ee3447e4c99_base_color.png.001.png"),
            new("_12.003",                       Color.white, 0.0f, 0.55f, "_12_df1f3aeb7973feb6_base_color.png.001.png"),
            new("_13.003",                       Color.white, 0.0f, 0.55f, "_13_4df9430526b37b38_base_color.png.001.png"),
            new("_2.003",                        Color.white, 0.0f, 0.55f, "_2_a8a833d1e0cb0a40_base_color.png.001.png"),
            new("Vietjet_Red.003",               new Color(0.92f, 0.06f, 0.05f), 0.05f, 0.65f),
            new("Vietjet_Dark_Orange.003",       new Color(0.95f, 0.22f, 0.03f), 0.05f, 0.65f),
            new("Vietjet_Light_Orange.003",      new Color(1.00f, 0.36f, 0.04f), 0.05f, 0.65f),
            new("Vietjet_Yellow.003",            new Color(0.99f, 0.88f, 0.05f), 0.05f, 0.65f),
            new("_128_White.003",                new Color(0.96f, 0.96f, 0.97f), 0.05f, 0.65f),
            new("_131_Silver.003",               new Color(0.65f, 0.67f, 0.70f), 0.70f, 0.70f),
            new("_132_LightGray.003",            new Color(0.55f, 0.57f, 0.59f), 0.15f, 0.55f),
            new("_135_DarkGray.003",             new Color(0.18f, 0.19f, 0.21f), 0.20f, 0.50f),
            new("_136_Charcoal.003",             new Color(0.08f, 0.08f, 0.09f), 0.10f, 0.40f),
            new("_16.003",                       new Color(0.90f, 0.05f, 0.05f), 0.05f, 0.60f),
            new("_23.003",                       new Color(0.96f, 0.96f, 0.96f), 0.05f, 0.60f),
            new("_4.003",                        new Color(0.06f, 0.06f, 0.08f), 0.10f, 0.45f),
            new("_Black_.003",                   new Color(0.07f, 0.07f, 0.08f), 0.00f, 0.22f),
            new("_DarkGray_1.003",               new Color(0.22f, 0.23f, 0.25f), 0.30f, 0.50f),
            new("_Gainsboro_.003",               new Color(0.76f, 0.78f, 0.80f), 0.50f, 0.65f),
            new("_LightGray_.003",               new Color(0.52f, 0.54f, 0.56f), 0.15f, 0.55f),
            new("_Silver_.003",                  new Color(0.68f, 0.70f, 0.73f), 0.75f, 0.72f),
            new("_Translucent_Glass_Gray_2.003", new Color(0.10f, 0.12f, 0.15f), 0.20f, 0.88f),
            new("default.003",                   new Color(0.60f, 0.60f, 0.62f), 0.10f, 0.50f),

            // Apron Ground, Markings & Fence
            new("Mat_Apron_Concrete",            new Color(0.42f, 0.43f, 0.44f), 0.00f, 0.18f),
            new("Mat_Marking_Yellow_LeadIn",     new Color(0.92f, 0.65f, 0.04f), 0.00f, 0.35f),
            new("Mat_Marking_Red_Border",        new Color(0.82f, 0.08f, 0.06f), 0.00f, 0.35f),
            new("Mat_Marking_Red_SafetyZone",    new Color(0.84f, 0.10f, 0.08f), 0.00f, 0.35f),
            new("Mat_Marking_White",             new Color(0.95f, 0.95f, 0.95f), 0.00f, 0.35f),
            new("Mat_Marking_TurnCircle_White",  new Color(0.95f, 0.95f, 0.95f), 0.00f, 0.35f),
            new("Mat_Marking_Arrow_Sign",        Color.white, 0.00f, 0.35f, "z7413475386120_d7d879ed83fd7e74c052608b46ab372a.jpg"),
            new("Mat_Fence_WireMesh",            Color.white, 0.20f, 0.45f, "—Pngtree—metal fence on transparent background_7509669.png", true),
            new("Mat_Fence_TopRail_Metal",       new Color(0.22f, 0.24f, 0.26f), 0.60f, 0.50f),

            // Terminal Building, Gate Towers & Jetways
            new("Mat_Terminal_CurtainWall_Glass",Color.white, 0.25f, 0.75f, "Nhà ga.jpg"),
            new("Mat_Terminal_MainWall_White",   new Color(0.85f, 0.88f, 0.86f), 0.10f, 0.45f, "Nhà ga.jpg"),
            new("Mat_Terminal_Roof_Silver",      new Color(0.74f, 0.76f, 0.78f), 0.65f, 0.60f),
            new("Mat_Terminal_Skylight_BlueGlass",new Color(0.28f, 0.48f, 0.65f), 0.30f, 0.85f),
            new("Mat_Terminal_EastConcourse_Wall",new Color(0.72f, 0.73f, 0.74f), 0.05f, 0.45f),
            new("Mat_Terminal_Sign_Red",         new Color(0.88f, 0.10f, 0.08f), 0.10f, 0.60f),
            new("Mat_GateHouse_Wall_Light",      new Color(0.82f, 0.82f, 0.80f), 0.05f, 0.45f),
            new("Mat_GateHouse_Trim_Gray",       new Color(0.32f, 0.26f, 0.20f), 0.10f, 0.45f),
            new("Mat_GateHouse_Window_Dark",     new Color(0.18f, 0.22f, 0.26f), 0.30f, 0.80f),
            new("Mat_GateHouse_Roof_Dark",       new Color(0.48f, 0.52f, 0.38f), 0.10f, 0.40f),
            new("Mat_GateTower_Corridor_Wall",   new Color(0.72f, 0.74f, 0.75f), 0.15f, 0.50f),
            new("Mat_GateTower_Pillar_Upper",    new Color(0.82f, 0.83f, 0.84f), 0.15f, 0.50f),
            new("Mat_GateTower_Pillar_Base",     new Color(0.28f, 0.29f, 0.30f), 0.10f, 0.40f),
            new("Mat_GateTower_Stair_Steel",     new Color(0.15f, 0.16f, 0.18f), 0.60f, 0.45f),
            new("Mat_GateTower_Handrail_Metal",  new Color(0.50f, 0.52f, 0.54f), 0.70f, 0.60f),
            new("Mat_GateTower_SafetyCage_White",new Color(0.22f, 0.24f, 0.26f), 0.40f, 0.50f),
            new("Mat_GateTower_StairTreads_Dark",new Color(0.38f, 0.35f, 0.26f), 0.10f, 0.40f),
            new("Glass",                         new Color(0.12f, 0.42f, 0.40f), 0.25f, 0.85f),
            new("Roof",                          new Color(0.30f, 0.32f, 0.34f), 0.15f, 0.45f),
            new("Side way",                      new Color(0.36f, 0.38f, 0.40f), 0.10f, 0.45f),
            new("Jetway.001",                    new Color(0.25f, 0.26f, 0.28f), 0.50f, 0.45f),
            new("kinh.001",                      new Color(0.18f, 0.42f, 0.68f), 0.30f, 0.85f),
            new("whit.001",                      new Color(0.86f, 0.87f, 0.88f), 0.20f, 0.55f),
            new("xam.003",                       new Color(0.50f, 0.52f, 0.54f), 0.40f, 0.55f),
            new("red.001",                       new Color(0.82f, 0.15f, 0.12f), 0.20f, 0.55f),
            new("black.001",                     new Color(0.10f, 0.10f, 0.11f), 0.20f, 0.35f),
            new("aiStandardSurface1.001",        new Color(0.82f, 0.83f, 0.85f), 0.35f, 0.55f),
            new("standardSurface1.001",          new Color(0.76f, 0.68f, 0.66f), 0.30f, 0.50f),
            new("standardSurface1.002",          new Color(0.55f, 0.50f, 0.34f), 0.10f, 0.45f),
        };

        [MenuItem("AGVS/Map/Nhập lại model sân bay Vietjet", priority = 15)]
        public static void Build()
        {
            AssetDatabase.Refresh();
            if (ImportAndCreatePrefab() != null) AgvsLog.Info("Map", $"Đã tạo {PrefabPath}");
        }

        private static GameObject ImportAndCreatePrefab()
        {
            var importer = AssetImporter.GetAtPath(FbxPath) as ModelImporter;
            if (importer == null)
            {
                AgvsLog.Error("Map", $"Không tìm thấy FBX tại {FbxPath}");
                return null;
            }

            EnsureFolder(MatFolder);
            EnsureFolder("Assets/_AGVS/Prefabs/Environment");

            bool changed = false;
            if (importer.importCameras || importer.importLights || importer.importAnimation)
            {
                importer.importCameras = false;
                importer.importLights = false;
                importer.importAnimation = false;
                changed = true;
            }
            if (importer.materialImportMode != ModelImporterMaterialImportMode.ImportViaMaterialDescription)
            {
                importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
                changed = true;
            }

            var shader = Shader.Find("Universal Render Pipeline/Lit");
            foreach (var def in MaterialDefs)
            {
                string safeMatName = def.Name.Replace('.', '_').Replace(' ', '_');
                string matPath = $"{MatFolder}/{safeMatName}.mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat == null)
                {
                    mat = new Material(shader);
                    AssetDatabase.CreateAsset(mat, matPath);
                }
                mat.SetColor("_BaseColor", def.Color);
                mat.SetFloat("_Metallic", def.Metallic);
                mat.SetFloat("_Smoothness", def.Smoothness);

                if (!string.IsNullOrEmpty(def.TextureFile))
                {
                    var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexFolder}/{def.TextureFile}");
                    if (tex != null)
                    {
                        mat.SetTexture("_BaseMap", tex);
                    }
                }
                if (def.AlphaClip)
                {
                    mat.SetFloat("_AlphaClip", 1f);
                    mat.SetFloat("_Cutoff", 0.35f);
                    mat.EnableKeyword("_ALPHATEST_ON");
                }
                EditorUtility.SetDirty(mat);

                var id = new AssetImporter.SourceAssetIdentifier(typeof(Material), def.Name);
                if (!importer.GetExternalObjectMap().TryGetValue(id, out var cur) || cur != mat)
                {
                    importer.AddRemap(id, mat);
                    changed = true;
                }
            }

            AssetDatabase.SaveAssets();
            if (changed) importer.SaveAndReimport();

            var fbxAsset = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
            if (fbxAsset == null) return null;

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(fbxAsset);
            var prefab = PrefabUtility.SaveAsPrefabAsset(inst, PrefabPath);
            Object.DestroyImmediate(inst);
            return prefab;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
