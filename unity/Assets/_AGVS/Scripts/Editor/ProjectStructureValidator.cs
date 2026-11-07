using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Menu AGVS ▸ Kiểm tra cấu trúc dự án: báo asset đặt sai chỗ theo AGENTS.md §4 trước khi check-in.
    /// Chỉ báo, không tự di chuyển file.
    /// </summary>
    public static class ProjectStructureValidator
    {
        // Thư mục gốc được phép trong Assets/ (còn lại là đặt sai chỗ)
        private static readonly HashSet<string> AllowedRoots = new()
        {
            "Assets/_AGVS", "Assets/ThirdParty", "Assets/Settings", "Assets/Plugins", "Assets/StreamingAssets",
            "Assets/TextMesh Pro", // TMP Essential Resources: Unity nhập vào đây, bị ignore trong UVC
        };

        // File gốc Unity/package tự tạo, được phép nằm ngay trong Assets/
        private static readonly HashSet<string> AllowedRootFiles = new()
        {
            "Assets/InputSystem_Actions.inputactions",
        };

        [MenuItem("AGVS/Kiểm tra cấu trúc dự án", priority = 0)]
        public static void Validate()
        {
            var problems = new List<string>();

            foreach (var path in AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/")))
            {
                var root = string.Join("/", path.Split('/').Take(2));
                if (AllowedRoots.Contains(root) || AllowedRootFiles.Contains(path)) continue;
                if (AssetDatabase.IsValidFolder(path) && path.Count(c => c == '/') > 1) continue;
                problems.Add($"Ngoài khu vực cho phép: {path} → chuyển vào Assets/_AGVS/… hoặc Assets/ThirdParty/");
            }

            foreach (var guid in AssetDatabase.FindAssets("t:Script", new[] { "Assets/_AGVS/Scripts" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.Contains("/Scripts/Runtime/") || path.Contains("/Scripts/Editor/")) continue;
                problems.Add($"Script phải nằm trong Scripts/Runtime/<Module> hoặc Scripts/Editor: {path}");
            }

            if (EditorSettings.serializationMode != SerializationMode.ForceText)
                problems.Add("Project Settings ▸ Editor ▸ Asset Serialization phải là Force Text (để merge được).");

            var scenes = EditorBuildSettings.scenes;
            if (scenes.Length == 0 || !scenes[0].path.EndsWith("/Bootstrap.unity"))
                problems.Add("Build Settings: cảnh đầu tiên (index 0) phải là Scenes/Core/Bootstrap.unity.");

            if (problems.Count == 0)
            {
                Debug.Log("[AGVS/Editor] Cấu trúc dự án hợp lệ ✔");
                return;
            }

            foreach (var p in problems) Debug.LogWarning("[AGVS/Editor] " + p);
            Debug.LogWarning($"[AGVS/Editor] {problems.Count} vấn đề cấu trúc — sửa trước khi check-in.");
        }
    }
}
