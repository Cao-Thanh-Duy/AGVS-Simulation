using System.Linq;
using AGVS.Core;
using AGVS.Vehicles;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Nhập model bánh xẹp F4D (<c>F4D_FlatTyre.fbx</c>, script Blender <c>AGVS_Model_3D/Vehicle/F4D/02_Blender/build_flat_tyre.py</c>)
    /// và gắn <see cref="FlatTyre"/> vào 4 bánh của prefab F4D (mặc định không xẹp — kịch bản T-01 gài khi cần).
    /// Chạy lại được: chỉ cập nhật mesh + độ lún.
    /// </summary>
    public static class F4DFlatTyreBuilder
    {
        public const string FlatFbx = "Assets/_AGVS/Art/Models/Vehicles/F4D/Src/F4D_FlatTyre.fbx";
        public const string F4DPrefab = "Assets/_AGVS/Prefabs/Vehicles/F4D.prefab";
        private const string MaterialDir = "Assets/_AGVS/Art/Models/Vehicles/F4D/Material/";
        public static readonly string[] Wheels = { "Wheel_FL", "Wheel_FR", "Wheel_RL", "Wheel_RR" };

        [MenuItem("AGVS/Xe F4D/Gắn bánh xẹp (lốp xẹp) vào prefab F4D")]
        public static void Build()
        {
            ConfigureImport();
            var flatRoot = AssetDatabase.LoadAssetAtPath<GameObject>(FlatFbx);
            var root = PrefabUtility.LoadPrefabContents(F4DPrefab);
            try
            {
                var all = root.GetComponentsInChildren<Transform>(true);
                foreach (var name in Wheels)
                {
                    var wheel = all.First(t => t.name == name);
                    var flat = flatRoot.transform.Find(name + "_Flat");
                    // FBX bánh xẹp cùng gốc với F4D.fbx → độ lún = chênh lệch độ cao tâm bánh
                    var drop = wheel.localPosition.y - flat.localPosition.y;
                    var ft = wheel.GetComponent<FlatTyre>() ?? wheel.gameObject.AddComponent<FlatTyre>();
                    ft.Setup(flat.GetComponent<MeshFilter>().sharedMesh, drop);
                }
                PrefabUtility.SaveAsPrefabAsset(root, F4DPrefab);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
            AgvsLog.Info("F4D", "Đã gắn bánh xẹp vào 4 bánh của prefab F4D");
        }

        /// <summary>Import giống F4D.fbx (không bake trục — FBX đã quy đổi trục), material trỏ về material F4D có sẵn.</summary>
        private static void ConfigureImport()
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(FlatFbx);
            importer.importCameras = false;
            importer.importLights = false;
            importer.importAnimation = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.bakeAxisConversion = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            foreach (var m in new[] { "M_F4D_Tyre_Rubber", "M_F4D_Wheel_Rim", "M_F4D_Wheel_Hub" })
            {
                var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialDir + m + ".mat");
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), m), mat);
            }
            importer.SaveAndReimport();
        }
    }
}
