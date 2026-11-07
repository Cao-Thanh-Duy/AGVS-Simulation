using System.Linq;
using AGVS.Core;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Menu AGVS ▸ Tìm hiểu xe F4D: gắn tính năng tìm hiểu cấu tạo xe (giống F16D) vào cảnh F4D_Explore đã dựng bằng
    /// <see cref="F4DTrainingSceneBuilder"/>. Gỡ TrainingUI + tương tác cũ trên xe, giữ nhà xưởng, F4DVehicleState
    /// (đèn báo đồng hồ), gương phản chiếu. Dựng lại cảnh bằng F4DTrainingSceneBuilder thì phải chạy lại menu này.
    /// </summary>
    public static class F4DExploreBuilder
    {
        public const string ScenePath = "Assets/_AGVS/Scenes/Training/F4D_Explore.unity";

        internal static readonly VehicleExploreSpec Spec = new()
        {
            Code = "F4D",
            ScenePath = ScenePath,
            LookProfilePath = "Assets/_AGVS/ScriptableObjects/Config/VP_F4D_Explore.asset",
            Overview = F4DExploreCatalog.Overview,
            Entries = F4DExploreCatalog.Entries,
            // xe rộng 1,44 m, cao cabin 2,0 m, dài 2,84 m; gốc ở mặt đất giữa hai trục, đầu xe +Z, lái bên trái
            VehicleLocalCenter = new Vector3(0f, 0.9f, 0f),
            OrbitLocalCenter = new Vector3(0f, 0.95f, 0f),
            OrbitDistance = 5.5f,
            // ghế lái Interior_Seat_L: đáy 0,815 m → mắt = đáy ghế + 0,78 m (như F4DTrainingSceneBuilder), trước tựa lưng
            SeatEyeLocal = new Vector3(-0.34f, 1.59f, -0.75f),
            // ngoài phía trái cabin (tay nắm trái ở x −0,63), cách thân ~0,85 m, quay mặt vào xe
            SeatExitLocal = new Vector3(-1.5f, 0.05f, -0.35f),
            SeatExitYaw = 90f,
            // chéo trước phải xe, cách ~5,5 m (thấy toàn xe)
            PlayerStartLocal = new Vector3(3.2f, 0.05f, 4.6f),
            PlayerLookLocal = new Vector3(0f, 0f, 0.3f),
            // khoang người lái: trong vỏ Body_Cabin (x ±0,7; sàn ghế ~0,9 m tới nóc 2,0 m; kính sau −1,0 → kính trước 0)
            CabinInterior = new Bounds(new Vector3(0f, 1.45f, -0.5f), new Vector3(1.36f, 1.1f, 1.0f)),
            UiTitle = "BLISS-FOX F4D",
            UiSubtitle = "Xe đầu kéo hành lý",
            BoardTextMatch = "F4D",
            BoardText = "<b>XE ĐẦU KÉO F4D</b>\n<size=80>Thông số chung</size>\n\n<size=70><color=#CF8047>[E] Đọc thông tin</color></size>",
            StripLegacyInteraction = true,
            PrepareVehicle = v =>
            {
                AttachGearL(v);
                MoveIgnition(v);
            },
        };

        // Ổ khoá + chìa (Interior_Ignition, Interior_Key): trong F4D.fbx nằm sau vành phải vô-lăng khi nhìn từ mắt người lái
        // (ghế lái, SeatEyeLocal) → dời sang trái (−X) 7 cm để lọt vào khoảng hở giữa vành và moay-ơ vô-lăng. Đo bằng ảnh
        // chụp từ mắt người lái: −5 cm còn sát mép trong vành, −7 cm thấy rõ cả chìa. Vẫn nằm trên mặt táp-lô đỏ, không chạm
        // ốp trụ lái (mép phải ốp ở x −0,29). Không sửa FBX (.blend gốc không có trên máy) — khi làm lại .blend thì dời trong đó.
        private static readonly Vector3 IgnitionOffset = new(-0.07f, 0f, 0f);
        private const string VehicleFbx = "Assets/_AGVS/Art/Models/Vehicles/F4D/Src/F4D.fbx";

        /// <summary>Đặt ổ khoá + chìa = vị trí trong FBX + IgnitionOffset (chạy lại builder không dời chồng).</summary>
        private static void MoveIgnition(Transform vehicle)
        {
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(VehicleFbx);
            if (fbx == null) return;
            foreach (var name in new[] { "Interior_Ignition", "Interior_Key" })
            {
                var src = fbx.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);
                var dst = vehicle.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);
                if (src == null || dst == null)
                {
                    AgvsLog.Warn("Editor", $"Không thấy {name} trong F4D — không dời ổ khoá");
                    continue;
                }
                dst.localPosition = src.localPosition + IgnitionOffset;
            }
        }

        // Đèn báo số L (LVS-ANIM-F4D-02): bảng đồng hồ trong F4D.fbx chỉ có D/N/R; chữ L dựng bằng script Blender
        // AGVS_Model_3D/Vehicle/F4D/02_Blender/build_dash_gear_l.py ra FBX riêng (gốc trùng gốc F4D) — không xuất lại F4D.fbx
        // vì .blend gốc của xe không có trên máy (giống cách làm bánh xẹp).
        public const string GearLFbx = "Assets/_AGVS/Art/Models/Vehicles/F4D/Src/F4D_DashGearL.fbx";
        private const string GearLName = "Dash_Gear_L";
        private const string GearLMaterial = "Assets/_AGVS/Art/Models/Vehicles/F4D/Material/M_F4D_Dash_Indicator_Green.mat";

        /// <summary>Gắn Dash_Gear_L vào F4D/Dashboard trong cảnh (xoá bản cũ trước), cùng vị trí như trong FBX riêng.</summary>
        internal static void AttachGearL(Transform vehicle)
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(GearLFbx);
            if (importer == null)
            {
                AgvsLog.Warn("Editor", $"Thiếu {GearLFbx} — demo Chọn số sẽ không có đèn báo số L");
                return;
            }
            var mat = AssetDatabase.LoadAssetAtPath<Material>(GearLMaterial);
            if (importer.bakeAxisConversion || importer.importAnimation || importer.materialImportMode != ModelImporterMaterialImportMode.ImportViaMaterialDescription)
            {
                importer.importCameras = false;
                importer.importLights = false;
                importer.importAnimation = false;
                importer.animationType = ModelImporterAnimationType.None;
                importer.bakeAxisConversion = false; // FBX đã quy đổi trục như F4D.fbx
                importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), mat.name), mat);
                importer.SaveAndReimport();
            }

            var dashboard = vehicle.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Dashboard") ?? vehicle;
            foreach (var old in dashboard.GetComponentsInChildren<Transform>(true).Where(t => t.name == GearLName).ToArray())
                Object.DestroyImmediate(old.gameObject);

            var src = AssetDatabase.LoadAssetAtPath<GameObject>(GearLFbx).transform.Find(GearLName);
            var go = new GameObject(GearLName);
            go.transform.SetParent(dashboard, false);
            // Dashboard nằm ở gốc xe (rotation 0) nên vị trí dưới gốc FBX riêng = vị trí dưới Dashboard
            go.transform.localPosition = src.localPosition;
            go.AddComponent<MeshFilter>().sharedMesh = src.GetComponent<MeshFilter>().sharedMesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            go.transform.SetSiblingIndex(dashboard.Find("Dash_Gear_D")?.GetSiblingIndex() ?? 0);
        }

        [MenuItem("AGVS/Tìm hiểu xe F4D/Gắn tính năng tìm hiểu xe vào cảnh", priority = 23)]
        public static void Build() => VehicleExploreBuilder.Build(Spec, false);

        [MenuItem("AGVS/Tìm hiểu xe F4D/Nạp lại nội dung bộ phận từ danh mục (ghi đè)", priority = 24)]
        public static void BuildOverwrite()
        {
            if (VehicleExploreBuilder.ConfirmOverwrite(Spec)) VehicleExploreBuilder.Build(Spec, true);
        }
    }
}
