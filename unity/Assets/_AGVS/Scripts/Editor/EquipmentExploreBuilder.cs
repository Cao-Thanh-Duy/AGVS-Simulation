using System.Collections.Generic;
using System.Linq;
using AGVS.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AGVS.Editor
{
    /// <summary>
    /// Menu AGVS ▸ Tìm hiểu thiết bị: cảnh tìm hiểu thiết bị kết nối (cần kéo đẩy, dolly) — UC Learn Vehicle Structure,
    /// phần "Khám phá thiết bị bên ngoài". Dùng lại toàn bộ hệ thống tìm hiểu xe (<see cref="VehicleExploreBuilder"/>),
    /// khác xe ở chỗ không có cabin/ghế lái. Mỗi lần chạy:
    /// <list type="number">
    /// <item>Nhập model (FBX xuất từ AGVS_Model_3D/Equipment): material URP Lit M_&lt;Thiết bị&gt;_* remap theo tên, prefab
    /// Prefab Variant ở Prefabs/Equipment.</item>
    /// <item>Cảnh chưa có → chép nhà xưởng từ F4D_Explore; thay xe trong nhóm Vehicle bằng prefab thiết bị (giữ chỗ đặt
    /// của xe cũ).</item>
    /// <item>Gắn tính năng tìm hiểu (bộ phận, UI, camera 360°) bằng VehicleExploreBuilder.</item>
    /// </list>
    /// Chưa có chuyển động bộ phận (task LVS-INT-01); pivot cử động đã đặt sẵn trong model.
    /// </summary>
    public static class EquipmentExploreBuilder
    {
        public const string TowbarScenePath = "Assets/_AGVS/Scenes/Training/Towbar_Explore.unity";
        public const string DollyScenePath = "Assets/_AGVS/Scenes/Training/Dolly_Explore.unity";
        private const string TemplateScenePath = F4DExploreBuilder.ScenePath;
        private const string PrefabFolder = "Assets/_AGVS/Prefabs/Equipment";

        /// <summary>Model + material của một thiết bị. Màu khớp script Blender build_*.py (xem 05 §1).</summary>
        private sealed class ModelSpec
        {
            public string Code;
            public string FbxPath => $"Assets/_AGVS/Art/Models/Equipment/{Code}/Src/{Code}.fbx";
            public string MaterialFolder => $"Assets/_AGVS/Art/Models/Equipment/{Code}/Material";
            public string PrefabPath => $"{PrefabFolder}/{Code}.prefab";
            public (string name, Color color, float smooth, float metal)[] Materials;
            /// <summary>
            /// true: FBX xuất theo trục mặc định của Blender (gốc mang phép đổi trục) → Unity nướng vào mesh (Towbar).
            /// false: FBX đã quy đổi trục sẵn trong dữ liệu như F4D.fbx (Dolly, Container_LD3 — script LVS-EQ-02); bật lên
            /// thì model bị quay 180° (càng kéo về −Z).
            /// </summary>
            public bool BakeAxisConversion = true;
        }

        private static readonly ModelSpec TowbarModel = new()
        {
            Code = "Towbar",
            Materials = new[]
            {
                ("M_Towbar_Paint_Green", new Color(0.70f, 0.97f, 0f), 0.75f, 0f),
                ("M_Towbar_Steel", new Color(0.78f, 0.79f, 0.80f), 0.6f, 0.9f),
                ("M_Towbar_Steel_Dark", new Color(0.33f, 0.34f, 0.35f), 0.45f, 0.8f),
                ("M_Towbar_Tyre", new Color(0.03f, 0.03f, 0.03f), 0.25f, 0f),
                ("M_Towbar_Rim", new Color(0.9f, 0.89f, 0.86f), 0.7f, 0.6f),
                ("M_Towbar_Hub", new Color(0.05f, 0.05f, 0.05f), 0.4f, 0.5f),
                ("M_Towbar_ShearPin_Red", new Color(0.85f, 0.06f, 0.04f), 0.6f, 0f),
                ("M_Towbar_Hose_Rubber", new Color(0.02f, 0.02f, 0.02f), 0.3f, 0f),
                ("M_Towbar_Label_Yellow", new Color(0.95f, 0.75f, 0.05f), 0.5f, 0f),
            },
        };

        private static readonly ModelSpec DollyModel = new()
        {
            Code = "Dolly",
            BakeAxisConversion = false,
            Materials = new[]
            {
                ("M_Dolly_Paint_Blue", new Color(0.08f, 0.22f, 0.55f), 0.55f, 0f),
                ("M_Dolly_Steel_Galv", new Color(0.62f, 0.64f, 0.66f), 0.55f, 0.9f),
                ("M_Dolly_Roller", new Color(0.75f, 0.76f, 0.78f), 0.7f, 0.9f),
                ("M_Dolly_TreadPlate", new Color(0.45f, 0.46f, 0.48f), 0.45f, 0.9f),
                ("M_Dolly_Paint_Yellow", new Color(0.95f, 0.72f, 0.03f), 0.55f, 0f),
                ("M_Dolly_Paint_Red", new Color(0.8f, 0.06f, 0.04f), 0.55f, 0f),
                ("M_Dolly_Tyre", new Color(0.03f, 0.03f, 0.03f), 0.2f, 0f),
                ("M_Dolly_Rim", new Color(0.85f, 0.85f, 0.85f), 0.65f, 0.8f),
                ("M_Dolly_Steel_Dark", new Color(0.12f, 0.12f, 0.13f), 0.5f, 0.8f),
            },
        };

        /// <summary>Container LD3 (AKE) mức chi tiết thấp, minh hoạ chốt + con lăn; prop riêng, chưa đặt vào cảnh.</summary>
        private static readonly ModelSpec ContainerModel = new()
        {
            Code = "Container_LD3",
            BakeAxisConversion = false,
            Materials = new[]
            {
                ("M_ContainerLD3_Aluminum", new Color(0.74f, 0.75f, 0.77f), 0.65f, 0.9f),
                ("M_ContainerLD3_Base", new Color(0.42f, 0.43f, 0.45f), 0.55f, 0.8f),
                ("M_ContainerLD3_Curtain", new Color(0.06f, 0.09f, 0.14f), 0.15f, 0f),
            },
        };

        internal static readonly VehicleExploreSpec TowbarSpec = new()
        {
            Code = "Towbar",
            ScenePath = TowbarScenePath,
            LookProfilePath = "Assets/_AGVS/ScriptableObjects/Config/VP_Towbar_Explore.asset",
            Overview = TowbarExploreCatalog.Overview,
            Entries = TowbarExploreCatalog.Entries,
            // gốc Towbar = tâm vòng móc kéo (cao 0,55 m); cần dài 5,27 m chạy về −Z, đất ở y = −0,55
            VehicleLocalCenter = new Vector3(0f, -0.1f, -2.63f),
            OrbitLocalCenter = new Vector3(0f, -0.2f, -2.63f),
            OrbitDistance = 5.2f,
            HasCabin = false,
            Noun = "cần kéo đẩy",
            // chéo phía vòng móc, cách ~4 m — thấy cả cần
            PlayerStartLocal = new Vector3(2.6f, -0.5f, 0.6f),
            PlayerLookLocal = new Vector3(0f, -0.55f, -2.4f),
            UiTitle = "HYDRO TOWA320S20RH1",
            UiSubtitle = "Cần kéo đẩy tàu bay A318 – A321",
            BoardTextMatch = "Thông số chung",
            BoardText = "<b>CẦN KÉO ĐẨY</b>\n<size=80>Thông số chung</size>\n\n<size=70><color=#CF8047>[E] Đọc thông tin</color></size>",
            StripLegacyInteraction = false,
        };

        internal static readonly VehicleExploreSpec DollySpec = new()
        {
            Code = "Dolly",
            ScenePath = DollyScenePath,
            LookProfilePath = "Assets/_AGVS/ScriptableObjects/Config/VP_Dolly_Explore.asset",
            Overview = DollyExploreCatalog.Overview,
            Entries = DollyExploreCatalog.Entries,
            // gốc Dolly = tâm khoen càng kéo (cao 0,29 m); tâm dolly ở z = −1,95, đất ở y = −0,29, sàn cao 0,508 m
            VehicleLocalCenter = new Vector3(0f, 0.06f, -1.75f),
            OrbitLocalCenter = new Vector3(0f, 0.06f, -1.70f),
            OrbitDistance = 4.6f,
            HasCabin = false,
            Noun = "dolly",
            PlayerStartLocal = new Vector3(2.4f, -0.24f, 1.25f),
            PlayerLookLocal = new Vector3(0f, -0.29f, -1.75f),
            UiTitle = "DOLLY 5 FEET",
            UiSubtitle = "Dolly hành lý — kéo bằng xe đầu kéo F4D",
            BoardTextMatch = "Thông số chung",
            BoardText = "<b>DOLLY HÀNH LÝ 5 FEET</b>\n<size=80>Thông số chung</size>\n\n<size=70><color=#CF8047>[E] Đọc thông tin</color></size>",
            StripLegacyInteraction = false,
        };

        /// <summary>
        /// Chỗ đặt thiết bị theo gốc xe cũ của cảnh mẫu (F4D: mặt đất giữa hai trục, đầu xe +Z). Cần kéo: gốc là tâm vòng
        /// móc (cao 0,55 m) → dời lên 0,55 m và ra trước nửa chiều dài để cần nằm giữa vùng cọc tiêu. Dolly: gốc là tâm khoen
        /// (cao 0,29 m, trước tâm dolly 1,95 m).
        /// </summary>
        private static readonly Dictionary<string, Vector3> PlaceOffset = new()
        {
            ["Towbar"] = new Vector3(0f, 0.55f, 2.63f),
            ["Dolly"] = new Vector3(0f, 0.29f, 1.65f),
        };

        /// <summary>
        /// Gốc dolly bản cs:20 nằm ở mặt đất giữa hai trục; bản LVS-EQ-02 dời về tâm khoen càng kéo. Cảnh đã đặt dolly theo
        /// gốc cũ (gốc sát mặt đất) → dời gốc lên/về trước một lần để dolly đứng nguyên chỗ cũ.
        /// </summary>
        private static readonly Vector3 DollyOldToNewRoot = new(0f, 0.29f, 1.95f);

        [MenuItem("AGVS/Tìm hiểu thiết bị/Cần kéo đẩy: dựng cảnh + gắn tính năng tìm hiểu", priority = 31)]
        public static void BuildTowbar() => Build(TowbarModel, TowbarSpec, false);

        [MenuItem("AGVS/Tìm hiểu thiết bị/Dolly: dựng cảnh + gắn tính năng tìm hiểu", priority = 32)]
        public static void BuildDolly()
        {
            ImportModel(ContainerModel);
            Build(DollyModel, DollySpec, false);
        }

        [MenuItem("AGVS/Tìm hiểu thiết bị/Nạp lại nội dung bộ phận cần kéo đẩy (ghi đè)", priority = 43)]
        public static void BuildTowbarOverwrite()
        {
            if (VehicleExploreBuilder.ConfirmOverwrite(TowbarSpec)) Build(TowbarModel, TowbarSpec, true);
        }

        [MenuItem("AGVS/Tìm hiểu thiết bị/Nạp lại nội dung bộ phận dolly (ghi đè)", priority = 44)]
        public static void BuildDollyOverwrite()
        {
            if (VehicleExploreBuilder.ConfirmOverwrite(DollySpec)) BuildDollyOverwriteNoPrompt();
        }

        /// <summary>Như menu "Nạp lại nội dung bộ phận dolly (ghi đè)" nhưng không hỏi (dòng lệnh -executeMethod).</summary>
        public static void BuildDollyOverwriteNoPrompt()
        {
            ImportModel(ContainerModel);
            Build(DollyModel, DollySpec, true);
        }

        /// <summary>Dựng cả hai cảnh (dùng cho dòng lệnh: -executeMethod AGVS.Editor.EquipmentExploreBuilder.BuildAll).</summary>
        public static void BuildAll()
        {
            BuildTowbar();
            BuildDolly();
        }

        private static void Build(ModelSpec model, VehicleExploreSpec spec, bool overwriteContent)
        {
            var prefab = ImportModel(model);
            if (prefab == null) return;
            if (!PrepareScene(spec, prefab)) return;
            VehicleExploreBuilder.Build(spec, overwriteContent);
        }

        // ------------------------------------------------------------------ model
        private static GameObject ImportModel(ModelSpec model)
        {
            var importer = AssetImporter.GetAtPath(model.FbxPath) as ModelImporter;
            if (importer == null)
            {
                AgvsLog.Error("Editor", $"Không thấy model {model.FbxPath} (xuất từ AGVS_Model_3D/Equipment/{model.Code}/01_Export)");
                return null;
            }
            EnsureFolder(model.MaterialFolder);
            var changed = importer.materialImportMode != ModelImporterMaterialImportMode.ImportViaMaterialDescription
                          || importer.importCameras || importer.importLights || importer.importAnimation
                          || importer.bakeAxisConversion != model.BakeAxisConversion;
            // Blender xuất KHÔNG "Apply Transform" (bake_space_transform làm object cháu bị xoay 90° trong Unity). Towbar: Unity
            // tự nướng phép đổi trục vào mesh; Dolly/Container: trục đã quy đổi sẵn trong FBX (như F4D) → không nướng.
            // Cả hai cách: mọi object rotation 0, trục local = trục Unity (pivot xoay dùng được ngay)
            importer.bakeAxisConversion = model.BakeAxisConversion;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importAnimation = false;
            importer.useFileScale = true;
            foreach (var (name, color, smooth, metal) in model.Materials)
            {
                var mat = EnsureMaterial($"{model.MaterialFolder}/{name}.mat", color, smooth, metal);
                var id = new AssetImporter.SourceAssetIdentifier(typeof(Material), name);
                if (importer.GetExternalObjectMap().TryGetValue(id, out var cur) && cur == mat) continue;
                importer.AddRemap(id, mat);
                changed = true;
            }
            if (changed) importer.SaveAndReimport();

            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(model.FbxPath);
            EnsureFolder(PrefabFolder);
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(model.PrefabPath);
            if (existing != null) return existing;
            // prefab trước, cảnh sau (01 §6): Prefab Variant của FBX, không thêm gì — collider bộ phận do builder gắn trong cảnh
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
            var prefab = PrefabUtility.SaveAsPrefabAsset(inst, model.PrefabPath);
            Object.DestroyImmediate(inst);
            AgvsLog.Info("Editor", $"Tạo prefab {model.PrefabPath}");
            return prefab;
        }

        private static Material EnsureMaterial(string path, Color color, float smoothness, float metallic)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }

        // ------------------------------------------------------------------ cảnh
        /// <summary>
        /// Cảnh chưa có → chép cảnh F4D_Explore (nhà xưởng, người chơi, biển thông tin). Trong nhóm Vehicle: bỏ mọi xe
        /// khác, đặt prefab thiết bị (tên = Code) theo chỗ xe cũ; đã có thiết bị thì giữ nguyên vị trí nhóm đã chỉnh tay.
        /// </summary>
        private static bool PrepareScene(VehicleExploreSpec spec, GameObject prefab)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(spec.ScenePath) == null)
            {
                if (!AssetDatabase.CopyAsset(TemplateScenePath, spec.ScenePath))
                {
                    AgvsLog.Error("Editor", $"Không chép được {TemplateScenePath} → {spec.ScenePath}");
                    return false;
                }
                AgvsLog.Info("Editor", $"Tạo cảnh {spec.ScenePath} từ nhà xưởng {TemplateScenePath}");
            }
            if (SceneManager.GetActiveScene().path != spec.ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
                EditorSceneManager.OpenScene(spec.ScenePath, OpenSceneMode.Single);
            }

            var group = SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == "Vehicle");
            if (group == null) group = new GameObject("Vehicle");
            var current = group.transform.Find(spec.Code);
            Pose place;
            if (current != null)
            {
                place = new Pose(current.position, current.rotation);
                if (spec.Code == "Dolly" && current.position.y < 0.15f)
                {
                    place.position += current.rotation * DollyOldToNewRoot;
                    AgvsLog.Info("Editor", "Dolly: dời gốc từ mặt đất (bản cũ) lên tâm khoen càng kéo, giữ nguyên chỗ đứng");
                }
            }
            else
            {
                // chỗ xe cũ của cảnh mẫu (xe đầu tiên trong nhóm), không có thì giữa xưởng
                var old = group.transform.childCount > 0 ? group.transform.GetChild(0) : null;
                var basePose = old != null ? new Pose(old.position, old.rotation) : new Pose(Vector3.zero, Quaternion.identity);
                place = new Pose(basePose.position + basePose.rotation * PlaceOffset[spec.Code], basePose.rotation);
            }
            for (var i = group.transform.childCount - 1; i >= 0; i--) Object.DestroyImmediate(group.transform.GetChild(i).gameObject);

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, group.transform);
            inst.name = spec.Code;
            inst.transform.SetPositionAndRotation(place.position, place.rotation);
            return true;
        }
    }
}
