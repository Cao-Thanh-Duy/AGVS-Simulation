using System.Linq;
using AGVS.Core;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Menu AGVS ▸ Tìm hiểu xe F16D: gắn tính năng tìm hiểu cấu tạo xe vào cảnh F16D_Explore (cảnh do nhóm tự bố trí).
    /// Phần dựng nằm ở <see cref="VehicleExploreBuilder"/>; file này chỉ chứa thông số riêng của F16D.
    /// </summary>
    public static class F16DExploreBuilder
    {
        public const string ScenePath = "Assets/_AGVS/Scenes/Training/F16D_Explore.unity";

        internal static readonly VehicleExploreSpec Spec = new()
        {
            Code = "F16D",
            ScenePath = ScenePath,
            LookProfilePath = "Assets/_AGVS/ScriptableObjects/Config/VP_F16D_Explore.asset",
            Overview = F16DExploreCatalog.Overview,
            Entries = F16DExploreCatalog.Entries,
            VehicleLocalCenter = new Vector3(0f, 1.0f, 0f),
            OrbitLocalCenter = new Vector3(0f, 1.05f, 0f),
            OrbitDistance = 8.5f,
            // mắt người lái khi ngồi: trên mặt đệm ghế (~0,82 m) cộng ~0,74 m, ngay trước tựa lưng
            SeatEyeLocal = new Vector3(-0.63f, 1.56f, 1.50f),
            // ngoài cửa trái (phía người lái), cách thân xe ~0,9 m, quay mặt vào xe
            SeatExitLocal = new Vector3(-2.05f, 0.05f, 1.85f),
            SeatExitYaw = 90f,
            // chéo trước phải xe, cách ~7 m (thấy toàn xe)
            PlayerStartLocal = new Vector3(4.2f, 0.05f, 6.4f),
            PlayerLookLocal = new Vector3(0f, 0f, 0.6f),
            CabinInterior = new Bounds(new Vector3(0f, 1.3f, 1.78f), new Vector3(1.85f, 1.4f, 1.05f)),
            UiTitle = "BLISS-FOX F16D",
            UiSubtitle = "Xe kéo đẩy tàu bay dùng cần kéo đẩy",
            // chữ trên biển chép từ cảnh F4D còn ghi F4D
            BoardTextMatch = "F4D",
            BoardText = "<b>XE KÉO ĐẨY F16D</b>\n<size=80>Thông số chung</size>\n\n<size=70><color=#CF8047>[E] Đọc thông tin</color></size>",
            StripLegacyInteraction = false,
            PrepareVehicle = AttachBatteryIsolator,
            // 2 cửa cabin bản lề sau: vào / ra ghế lái có hoạt cảnh đi tới cửa gần nhất + mở cửa
            AddDoors = F16DCabinDoors.Apply,
        };

        // Công tắc cắt mát (LVS-ANIM-F16D-01): "Battery Isolatcor Main/Base" trong F16D.fbx có trục local Z dọc xe (không vuông
        // góc mặt công tắc), mesh lưu tỉ lệ 0,0171. .blend gốc của xe không có trên máy → script Blender
        // AGVS_Model_3D/Vehicle/F16D/02_Blender/build_battery_isolator.py xuất FBX riêng (gốc trùng gốc F16D, tên mới, pivot ở
        // trục xoay, +Z ra ngoài) — cách làm như đèn số L của F4D (05 §5). Không xuất lại F16D.fbx.
        public const string BatteryIsolatorFbx = "Assets/_AGVS/Art/Models/Vehicles/F16D/Src/F16D_BatteryIsolator.fbx";
        private static readonly (string name, string old, string material)[] IsolatorParts =
        {
            ("Body_BatteryIsolator_Knob", "Battery Isolatcor Main", "M_F16D_Steel"),
            ("Body_BatteryIsolator_Base", "Battery Isolatcor Base", "M_F16D_Plastic_Black"),
        };

        /// <summary>Gắn tay xoay + đế mới vào gốc xe trong cảnh (xoá bản cũ trước), ẩn 2 object cũ cùng chỗ của F16D.fbx.</summary>
        private static void AttachBatteryIsolator(Transform vehicle)
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(BatteryIsolatorFbx);
            if (importer == null)
            {
                AgvsLog.Warn("Editor", $"Thiếu {BatteryIsolatorFbx} — demo khởi động F16D sẽ không xoay được công tắc cắt mát");
                return;
            }
            const string matFolder = "Assets/_AGVS/Art/Models/Vehicles/F16D/Material/";
            if (importer.bakeAxisConversion || importer.importAnimation || importer.materialImportMode != ModelImporterMaterialImportMode.ImportViaMaterialDescription)
            {
                importer.importCameras = false;
                importer.importLights = false;
                importer.importAnimation = false;
                importer.animationType = ModelImporterAnimationType.None;
                importer.bakeAxisConversion = false; // như F16D.fbx
                importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
                foreach (var (_, _, material) in IsolatorParts)
                    importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), material),
                        AssetDatabase.LoadAssetAtPath<Material>(matFolder + material + ".mat"));
                importer.SaveAndReimport();
            }

            var src = AssetDatabase.LoadAssetAtPath<GameObject>(BatteryIsolatorFbx).transform;
            var all = vehicle.GetComponentsInChildren<Transform>(true);
            foreach (var (name, old, material) in IsolatorParts)
            {
                foreach (var prev in all.Where(t => t != null && t.name == name).ToArray())
                    Object.DestroyImmediate(prev.gameObject);
                var piece = src.Find(name);
                var go = new GameObject(name);
                go.transform.SetParent(vehicle, false);
                // gốc FBX riêng trùng gốc F16D (rotation 0) nên local dưới gốc FBX = local dưới gốc xe
                go.transform.localPosition = piece.localPosition;
                go.transform.localRotation = piece.localRotation;
                go.transform.localScale = piece.localScale;
                go.AddComponent<MeshFilter>().sharedMesh = piece.GetComponent<MeshFilter>().sharedMesh;
                go.AddComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(matFolder + material + ".mat");
                var oldPiece = all.FirstOrDefault(t => t != null && t.name == old);
                if (oldPiece != null)
                {
                    oldPiece.gameObject.SetActive(false);
                    go.transform.SetSiblingIndex(oldPiece.GetSiblingIndex() + 1);
                }
            }
        }

        [MenuItem("AGVS/Tìm hiểu xe F16D/Gắn tính năng tìm hiểu xe vào cảnh", priority = 21)]
        public static void Build() => VehicleExploreBuilder.Build(Spec, false);

        [MenuItem("AGVS/Tìm hiểu xe F16D/Nạp lại nội dung bộ phận từ danh mục (ghi đè)", priority = 22)]
        public static void BuildOverwrite()
        {
            if (VehicleExploreBuilder.ConfirmOverwrite(Spec)) VehicleExploreBuilder.Build(Spec, true);
        }
    }
}
