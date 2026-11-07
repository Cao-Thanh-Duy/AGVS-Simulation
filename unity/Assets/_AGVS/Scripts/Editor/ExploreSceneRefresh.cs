using AGVS.Training;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Menu AGVS ▸ Tìm hiểu xe ▸ Cập nhật UI, vệt sáng đèn, cửa cabin (F4D + F16D): cập nhật 2 cảnh tìm hiểu xe theo code mới
    /// mà KHÔNG chạy lại builder (không đụng bộ phận, PartInfo, demo): dựng lại UI dựng sẵn, gắn vệt sáng vào prefab đèn
    /// pha / cốt của demo, gắn lại cửa cabin F16D. Chạy lại bao nhiêu lần cũng được.
    /// </summary>
    public static class ExploreSceneRefresh
    {
        private const string F4DScene = "Assets/_AGVS/Scenes/Training/F4D_Explore.unity";

        [MenuItem("AGVS/Tìm hiểu xe/Cập nhật UI, vệt sáng đèn, cửa cabin (F4D + F16D)", priority = 40)]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            UpgradeBeamPrefabs();
            foreach (var path in new[] { F4DScene, F16DExploreBuilder.ScenePath })
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var ui = Object.FindAnyObjectByType<ExploreUI>(FindObjectsInactive.Include);
                if (ui != null) VehicleExploreBuilder.RebuildUI(ui);
                if (path == F16DExploreBuilder.ScenePath) RefreshDoors();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AGVS.Core.AgvsLog.Info("Editor", $"Đã cập nhật {path}");
            }
        }

        /// <summary>Prefab Spot của demo đèn pha F4D, đèn cốt / pha F16D: thêm LightBeamCone nếu chưa có.</summary>
        public static void UpgradeBeamPrefabs()
        {
            F4DDemoAssets.HeadlightBeam();
            foreach (var lamp in new[] { "Light_Front_L", "Light_Front_R" })
            {
                F16DDemoAssets.LowBeam(lamp);
                F16DDemoAssets.HighBeam(lamp);
            }
            AssetDatabase.SaveAssets();
        }

        private static void RefreshDoors()
        {
            GameObject vehicle = null;
            foreach (var root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
            {
                var t = root.name == "F16D" ? root.transform : root.transform.Find("F16D");
                if (t != null) { vehicle = t.gameObject; break; }
            }
            var explore = vehicle != null ? vehicle.transform.Find("[Explore]") : null;
            if (explore == null)
            {
                AGVS.Core.AgvsLog.Warn("Editor", "F16D: chưa có [Explore] — chạy AGVS ▸ Tìm hiểu xe F16D ▸ Gắn tính năng tìm hiểu xe vào cảnh");
                return;
            }
            var old = explore.Find("CabinDoors");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            F16DCabinDoors.Apply(vehicle.transform, explore);
        }
    }
}
