using AGVS.Core;
using AGVS.Scenarios;
using AGVS.Training;
using AGVS.Vehicles;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace AGVS.Editor
{
    /// <summary>
    /// Dựng cảnh học quy trình T-02 (<c>Scenes/Apron/Learn/Apron_T02.unity</c>). Sân đỗ (#8) chưa có nên lần đầu chép nhà
    /// xưởng + xe F4D từ <c>F4D_Explore</c>; chạy lại thì chỉ dựng lại phần học (Systems, UI, vùng bấm). Gỡ tính năng
    /// tìm hiểu xe ([Explore], ExploreSystem, ExploreUI, biển thông tin) và <c>F4DVehicleState</c> (bật sẵn đèn báo —
    /// ở bài học đèn do <see cref="F4DCabinView"/> điều khiển theo trạng thái cabin).
    /// </summary>
    internal static class LearnT02SceneBuilder
    {
        private const string ScenePath = "Assets/_AGVS/Scenes/Apron/Learn/Apron_T02.unity";
        private const string SourceScene = "Assets/_AGVS/Scenes/Training/F4D_Explore.unity";
        private const string ScenarioAsset = "Assets/_AGVS/ScriptableObjects/Scenarios/SC_T02.asset";
        private const string LogoPath = "Assets/_AGVS/Art/Textures/UI/T_AGVS_Logo_White_NoTagline.png";

        private static readonly (CabinControlKind kind, string name, string part)[] Controls =
        {
            (CabinControlKind.GearLever, "Cần số", F4DEngineStartLesson.GearLever),
            (CabinControlKind.ParkingBrake, "Phanh tay", F4DEngineStartLesson.HandBrake),
            (CabinControlKind.MainSwitch, "Công tắc nguồn chính", F4DEngineStartLesson.MainSwitch),
            (CabinControlKind.Key, "Chìa khoá", F4DEngineStartLesson.Key),
        };

        [MenuItem("AGVS/Học quy trình/Dựng cảnh T-02 Khởi động động cơ F4D")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            {
                System.IO.Directory.CreateDirectory("Assets/_AGVS/Scenes/Apron/Learn");
                if (!AssetDatabase.CopyAsset(SourceScene, ScenePath)) { Debug.LogError("Không chép được " + SourceScene); return; }
            }
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var vehicle = GameObject.Find("Vehicle/F4D");
            if (vehicle == null) { Debug.LogError("Không thấy Vehicle/F4D trong " + ScenePath); return; }
            Strip(vehicle);

            var cam = EnsureCamera();
            var controlsRoot = AddControls(vehicle.transform);
            var system = Group("Systems");
            var sys = new GameObject("LearnSystem");
            sys.transform.SetParent(system, false);
            var view = sys.AddComponent<F4DCabinView>();
            view.Setup(vehicle.transform);
            var highlighter = sys.AddComponent<PartHighlighter>();
            highlighter.Setup(VehicleExploreBuilder.EnsureHighlightMaterial());
            highlighter.SetupDemo(VehicleExploreBuilder.EnsureDimMaterial());
            var ui = BuildUI();
            var controller = sys.AddComponent<LearnController>();
            controller.Setup(view, ui, highlighter, cam);

            EnsureScenarioAsset();
            foreach (var c in Object.FindObjectsByType<Component>(FindObjectsInactive.Include)) EditorUtility.SetDirty(c);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            VehicleExploreBuilder.AddToBuildSettings(ScenePath);
            AgvsLog.Info("Learn", $"Đã dựng {ScenePath}: {controlsRoot.childCount} vùng bấm, LearnSystem, LearnUI");
        }

        private static void Strip(GameObject vehicle)
        {
            var explore = vehicle.transform.Find("[Explore]");
            if (explore != null) Object.DestroyImmediate(explore.gameObject);
            var learn = vehicle.transform.Find("[Learn]");
            if (learn != null) Object.DestroyImmediate(learn.gameObject);
            var state = vehicle.GetComponent<F4DVehicleState>();
            if (state != null) Object.DestroyImmediate(state);
            foreach (var groupName in new[] { "Systems", "UI", "Interactables" })
            {
                var g = GameObject.Find(groupName);
                if (g == null) continue;
                for (var i = g.transform.childCount - 1; i >= 0; i--) Object.DestroyImmediate(g.transform.GetChild(i).gameObject);
            }
        }

        private static Transform Group(string name)
        {
            var g = GameObject.Find(name);
            if (g == null) g = new GameObject(name);
            return g.transform;
        }

        /// <summary>Dùng lại camera của cảnh gốc (đã bật hậu kỳ); người học không đi lại nên bỏ mọi script điều khiển.</summary>
        private static Camera EnsureCamera()
        {
            var player = Group("Player");
            var cam = player.GetComponentInChildren<Camera>(true);
            if (cam == null)
            {
                var go = new GameObject("LearnCamera", typeof(Camera), typeof(AudioListener));
                go.transform.SetParent(player, false);
                cam = go.GetComponent<Camera>();
            }
            cam.gameObject.name = "LearnCamera";
            // FirstPersonController của cảnh tìm hiểu xe nằm trên chính object Player và cũng ghi đè camera
            foreach (var mb in player.GetComponentsInChildren<MonoBehaviour>(true))
                if (mb.GetType().Namespace == "AGVS.Training") Object.DestroyImmediate(mb);
            cam.fieldOfView = 62f;
            cam.nearClipPlane = 0.03f;
            cam.tag = "MainCamera";
            VehicleExploreBuilder.EnableUrpPostProcessing(cam);
            return cam;
        }

        /// <summary>Hộp bấm bao quanh từng bộ điều khiển (nới 1,5 cm cho dễ nhắm), không đi theo chuyển động của bộ phận.</summary>
        private static Transform AddControls(Transform vehicle)
        {
            var root = new GameObject("[Learn]").transform;
            root.SetParent(vehicle, false);
            var controls = new GameObject("Controls").transform;
            controls.SetParent(root, false);
            foreach (var (kind, display, part) in Controls)
            {
                var t = FindDeep(vehicle, part);
                if (t == null) { Debug.LogWarning("Thiếu bộ phận " + part); continue; }
                var bounds = new Bounds();
                var first = true;
                foreach (var r in t.GetComponentsInChildren<Renderer>())
                {
                    if (first) { bounds = r.bounds; first = false; }
                    else bounds.Encapsulate(r.bounds);
                }
                var go = new GameObject("Control_" + part);
                go.transform.SetParent(controls, false);
                go.transform.position = bounds.center;
                go.transform.rotation = vehicle.rotation;
                var box = go.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = Abs(vehicle.InverseTransformVector(bounds.size)) + Vector3.one * 0.03f;
                go.AddComponent<CabinControl>().Setup(kind, display, part);
            }
            return controls;
        }

        private static Vector3 Abs(Vector3 v) => new(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

        private static Transform FindDeep(Transform root, string name)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }

        private static LearnUI BuildUI()
        {
            var group = Group("UI");
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            es.transform.SetParent(group, false);
            var go = new GameObject("LearnUI", typeof(RectTransform));
            go.transform.SetParent(group, false);
            var ui = go.AddComponent<LearnUI>();
            VehicleExploreBuilder.ImportUiSprites();
            var fonts = UiFontAssetBuilder.Ensure();
            ui.SetAssets(fonts.regular, fonts.semibold, fonts.bold, UiMouseSpriteAssetBuilder.Ensure(), AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath));
            UiSprites.Persist = VehicleExploreBuilder.PersistSprite;
            try { ui.Build($"{F4DEngineStartLesson.ScenarioCode} · {F4DEngineStartLesson.Title} · F4D"); }
            finally { UiSprites.Persist = null; }
            return ui;
        }

        private static void EnsureScenarioAsset()
        {
            var def = AssetDatabase.LoadAssetAtPath<ScenarioDefinition>(ScenarioAsset);
            if (def == null)
            {
                System.IO.Directory.CreateDirectory("Assets/_AGVS/ScriptableObjects/Scenarios");
                def = ScriptableObject.CreateInstance<ScenarioDefinition>();
                AssetDatabase.CreateAsset(def, ScenarioAsset);
            }
            def.Configure(F4DEngineStartLesson.ScenarioCode, F4DEngineStartLesson.Title, VehicleKind.BaggageTractor, SceneNames.ApronT02,
                "M-095 §3.1 (tr. 3-1 – 3-2)",
                "Gear N và phanh tay gài, bật nguồn chính, chìa ¼ vòng sang ON, chờ đèn xông tắt, đề START không quá 30 giây " +
                "(nghỉ 20 giây trước khi đề lại); đọc đèn báo và đồng hồ, quyết định xe có vận hành được không.");
            EditorUtility.SetDirty(def);
            AssetDatabase.SaveAssets();
        }
    }
}
