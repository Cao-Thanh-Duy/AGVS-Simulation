using System.Collections.Generic;
using System.IO;
using System.Linq;
using AGVS.Core;
using AGVS.Training;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace AGVS.Editor
{
    /// <summary>
    /// Menu <b>AGVS ▸ Main Menu ▸ Dựng cảnh Main Menu</b>: dựng sẵn cảnh <c>Scenes/Core/MainMenu.unity</c> (S-01 + S-02).
    /// <list type="bullet">
    /// <item>Nền 3D nhà xưởng chép từ <c>F4D_Explore</c>, đặt cả 2 xe <b>BLISS-FOX F4D</b> và <b>BLISS-FOX F16D</b> kèm bóng đổ giả.</item>
    /// <item>Hierarchy đúng 6 nhóm gốc chuẩn (01 §4): <c>Environment · Vehicle · Interactables · Player · Systems · UI</c>.</item>
    /// <item>UI dựng sẵn vào cảnh (<see cref="MainMenuUI.Build"/>), lưu sprite tự vẽ thành asset PNG.</item>
    /// <item>Cập nhật <c>AppConfig.firstSceneName = MainMenu</c> và Build Settings: <c>Bootstrap (0) → MainMenu (1) → ...</c>.</item>
    /// </list>
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        public const string ScenePath = "Assets/_AGVS/Scenes/Core/MainMenu.unity";
        private const string TemplateScenePath = F4DExploreBuilder.ScenePath;
        private const string F4DPrefabPath = "Assets/_AGVS/Prefabs/Vehicles/F4D.prefab";
        private const string F16DFbxPath = "Assets/_AGVS/Art/Models/Vehicles/F16D/Src/F16D.fbx";
        private const string F4DOverviewPath = "Assets/_AGVS/ScriptableObjects/Training/F4D/PI_F4D_tong_quan.asset";
        private const string F16DOverviewPath = "Assets/_AGVS/ScriptableObjects/Training/F16D/PI_F16D_tong_quan.asset";
        private const string LogoPath = "Assets/_AGVS/Art/Textures/UI/T_AGVS_Logo_White.png";
        private const string LookProfilePath = "Assets/_AGVS/ScriptableObjects/Config/VP_MainMenu.asset";
        private const string VehicleShadowMat = "Assets/_AGVS/Art/Materials/Warehouse/moto/Shdw_Decal.mat";
        private const string WheelShadowMat = "Assets/_AGVS/Art/Materials/Warehouse/props/barrel/barrel_shdw.mat";
        private const string AppConfigPath = "Assets/_AGVS/ScriptableObjects/Config/AppConfig.asset";

        private static readonly Vector3 CenterPos = new(24f, 0f, 15f);
        private static readonly Vector3 F4DTargetPos = new(21.4f, 0f, 15.2f);
        private static readonly Vector3 F16DTargetPos = new(26.8f, 0f, 14.8f);

        [MenuItem("AGVS/Main Menu/Dựng cảnh Main Menu", priority = 10)]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Directory.CreateDirectory("Assets/_AGVS/Scenes/Core");
            // Nếu đang mở chính MainMenu.unity thì tạo cảnh tạm trước để DeleteAsset + CopyAsset + OpenScene nạp lại từ đĩa
            if (EditorSceneManager.GetActiveScene().path == ScenePath)
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
                AssetDatabase.DeleteAsset(ScenePath);

            if (!AssetDatabase.CopyAsset(TemplateScenePath, ScenePath))
            {
                AgvsLog.Error("Editor", $"Không chép được cảnh mẫu {TemplateScenePath} → {ScenePath}");
                return;
            }

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            StripTemplateObjects();
            var (f4d, f16d) = BuildBothVehicles();
            var cam = ConfigureMenuCamera();
            TuneLookVolume();
            var ui = BuildUI();
            BuildSystems(ui, cam, f4d, f16d);
            SortRootGroups();
            UpdateAppConfigAndBuildSettings();

            foreach (var c in Object.FindObjectsByType<Component>(FindObjectsInactive.Include))
                EditorUtility.SetDirty(c);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AgvsLog.Info("Editor", $"Đã dựng cảnh Main Menu tại {ScenePath} (F4D + F16D, MainMenuController, MainMenuUI).");
        }

        private static void StripTemplateObjects()
        {
            foreach (var groupName in new[] { "Vehicle", "Interactables", "Systems", "UI" })
            {
                var g = Group(groupName);
                for (var i = g.childCount - 1; i >= 0; i--)
                    Object.DestroyImmediate(g.GetChild(i).gameObject);
            }

            // Xoá cọc tiêu quanh 1 xe đơn lẻ ở giữa xưởng nếu vướng chỗ đặt 2 xe
            var props = FindDeep(Group("Environment"), "Props");
            if (props != null)
            {
                for (var i = props.childCount - 1; i >= 0; i--)
                {
                    var child = props.GetChild(i);
                    if (Vector3.Distance(new Vector3(child.position.x, 0f, child.position.z), CenterPos) < 9.5f)
                        Object.DestroyImmediate(child.gameObject);
                }
            }

            var look = FindDeep(Group("Environment"), "LookVolume");
            if (look != null) Object.DestroyImmediate(look.gameObject);
        }

        private static (Transform f4d, Transform f16d) BuildBothVehicles()
        {
            var vehicleGroup = Group("Vehicle");

            // 1. Xe F4D
            var f4dPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(F4DPrefabPath);
            Transform f4d = null;
            if (f4dPrefab != null)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(f4dPrefab, vehicleGroup);
                go.name = "F4D";
                PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
                foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true))
                    if (mb.GetType().Namespace == "AGVS.Training") Object.DestroyImmediate(mb);
                PlaceVehicleOnFloor(go.transform, F4DTargetPos, Quaternion.Euler(0f, 162f, 0f));
                f4d = go.transform;
            }

            // 2. Xe F16D
            var f16dAsset = AssetDatabase.LoadAssetAtPath<GameObject>(F16DFbxPath);
            Transform f16d = null;
            if (f16dAsset != null)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(f16dAsset, vehicleGroup);
                go.name = "F16D";
                PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
                PlaceVehicleOnFloor(go.transform, F16DTargetPos, Quaternion.Euler(0f, -158f, 0f));
                f16d = go.transform;
            }

            return (f4d, f16d);
        }

        private static void PlaceVehicleOnFloor(Transform t, Vector3 targetPos, Quaternion rot)
        {
            t.rotation = rot;
            t.position = targetPos;
            var renderers = t.GetComponentsInChildren<Renderer>().Where(r => r.gameObject.activeInHierarchy).ToList();
            if (renderers.Count == 0) return;
            var minY = renderers.Min(r => r.bounds.min.y);
            t.position = new Vector3(targetPos.x, targetPos.y - minY - 0.008f, targetPos.z);
        }

        private static void AddGroundShadow(Transform vehicle)
        {
            var renderers = vehicle.GetComponentsInChildren<Renderer>().Where(r => r.gameObject.activeInHierarchy).ToList();
            if (renderers.Count == 0) return;
            var b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);

            var shadowMat = AssetDatabase.LoadAssetAtPath<Material>(VehicleShadowMat);
            if (shadowMat != null)
            {
                var blob = GameObject.CreatePrimitive(PrimitiveType.Quad);
                blob.name = "ShadowDecal";
                Object.DestroyImmediate(blob.GetComponent<Collider>());
                blob.transform.SetParent(vehicle, true);
                blob.transform.SetPositionAndRotation(new Vector3(b.center.x, 0.015f, b.center.z), Quaternion.Euler(90f, vehicle.eulerAngles.y, 0f));
                blob.transform.localScale = new Vector3(b.size.x * 1.15f, b.size.z * 1.12f, 1f);
                var mr = blob.GetComponent<MeshRenderer>();
                mr.sharedMaterial = shadowMat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
            }

            var wheelMat = AssetDatabase.LoadAssetAtPath<Material>(WheelShadowMat);
            if (wheelMat != null)
            {
                foreach (var w in renderers.Where(r => r.name.StartsWith("Wheel")))
                {
                    var wb = w.bounds;
                    var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    q.name = "WheelShadow_" + w.name;
                    Object.DestroyImmediate(q.GetComponent<Collider>());
                    q.transform.SetParent(vehicle, true);
                    q.transform.SetPositionAndRotation(new Vector3(wb.center.x, 0.012f, wb.center.z), Quaternion.Euler(90f, 0f, 0f));
                    q.transform.localScale = new Vector3(wb.size.x * 2.1f, wb.size.z * 1.1f, 1f);
                    var qr = q.GetComponent<MeshRenderer>();
                    qr.sharedMaterial = wheelMat;
                    qr.shadowCastingMode = ShadowCastingMode.Off;
                }
            }
        }

        private static Camera ConfigureMenuCamera()
        {
            var player = Group("Player");
            foreach (var mb in player.GetComponentsInChildren<MonoBehaviour>(true))
                if (mb.GetType().Namespace == "AGVS.Training") Object.DestroyImmediate(mb);
            var cc = player.GetComponent<CharacterController>();
            if (cc != null) Object.DestroyImmediate(cc);

            var cam = player.GetComponentInChildren<Camera>(true);
            if (cam == null)
            {
                var go = new GameObject("MenuCamera", typeof(Camera), typeof(AudioListener));
                go.transform.SetParent(player, false);
                cam = go.GetComponent<Camera>();
            }
            cam.gameObject.name = "MenuCamera";
            cam.tag = "MainCamera";
            cam.fieldOfView = 52f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 250f;
            VehicleExploreBuilder.EnableUrpPostProcessing(cam);
            return cam;
        }

        private static void TuneLookVolume()
        {
            RenderSettings.ambientIntensity = 1.0f;
            RenderSettings.reflectionIntensity = 0.85f;

            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(LookProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, LookProfilePath);
            }
            if (!profile.TryGet<ColorAdjustments>(out var color))
            {
                color = profile.Add<ColorAdjustments>(false);
                color.name = nameof(ColorAdjustments);
                AssetDatabase.AddObjectToAsset(color, profile);
            }
            color.postExposure.Override(-0.22f);
            color.contrast.Override(18f);
            color.saturation.Override(8f);

            if (!profile.TryGet<Bloom>(out var bloom))
            {
                bloom = profile.Add<Bloom>(false);
                bloom.name = nameof(Bloom);
                AssetDatabase.AddObjectToAsset(bloom, profile);
            }
            bloom.threshold.Override(1.05f);
            bloom.intensity.Override(0.28f);

            if (!profile.TryGet<Vignette>(out var vignette))
            {
                vignette = profile.Add<Vignette>(false);
                vignette.name = nameof(Vignette);
                AssetDatabase.AddObjectToAsset(vignette, profile);
            }
            vignette.intensity.Override(0.32f);
            vignette.smoothness.Override(0.55f);
            vignette.color.Override(Color.black);
            EditorUtility.SetDirty(profile);

            var env = Group("Environment");
            var lighting = FindDeep(env, "Lighting") ?? env;
            var go = new GameObject("LookVolume");
            go.transform.SetParent(lighting, false);
            var vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 10f;
            vol.sharedProfile = profile;
        }

        private static MainMenuUI BuildUI()
        {
            var uiGroup = Group("UI");
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            es.transform.SetParent(uiGroup, false);

            var go = new GameObject("MainMenuUI", typeof(RectTransform));
            go.transform.SetParent(uiGroup, false);
            var ui = go.AddComponent<MainMenuUI>();

            VehicleExploreBuilder.ImportUiSprites();
            var fonts = UiFontAssetBuilder.Ensure();
            var icons = UiMouseSpriteAssetBuilder.Ensure();
            var logo = AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath);
            var f4dOverview = AssetDatabase.LoadAssetAtPath<PartInfo>(F4DOverviewPath);
            var f16dOverview = AssetDatabase.LoadAssetAtPath<PartInfo>(F16DOverviewPath);

            ui.SetAssets(fonts.regular, fonts.semibold, fonts.bold, icons, logo, f4dOverview, f16dOverview);
            ui.SetIconSet(UiIconSetBuilder.Ensure());
            UiSprites.Persist = VehicleExploreBuilder.PersistSprite;
            try
            {
                ui.Build();
                UiAudioBuilder.ConfigureMainMenu(ui);
            }
            finally
            {
                UiSprites.Persist = null;
            }
            return ui;
        }

        private static void BuildSystems(MainMenuUI ui, Camera cam, Transform f4d, Transform f16d)
        {
            var sysGroup = Group("Systems");
            var go = new GameObject("MainMenuSystem");
            go.transform.SetParent(sysGroup, false);
            var ctrl = go.AddComponent<MainMenuController>();
            ctrl.Setup(ui, cam, f4d, f16d, new Vector3(24f, 1.15f, 15f));
        }

        private static void SortRootGroups()
        {
            var order = new[] { "Environment", "Vehicle", "Interactables", "Player", "Systems", "UI" };
            var idx = 0;
            foreach (var name in order)
            {
                var g = Group(name);
                g.SetSiblingIndex(idx++);
            }
        }

        private static void UpdateAppConfigAndBuildSettings()
        {
            var cfg = AssetDatabase.LoadAssetAtPath<AppConfig>(AppConfigPath);
            if (cfg != null)
            {
                var so = new SerializedObject(cfg);
                var prop = so.FindProperty("firstSceneName");
                if (prop != null)
                {
                    prop.stringValue = SceneNames.MainMenu;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(cfg);
                }
            }

            // Build Settings: Bootstrap (0) → MainMenu (1) → các cảnh còn lại
            var current = EditorBuildSettings.scenes.ToList();
            var result = new List<EditorBuildSettingsScene>();
            var bootstrapPath = "Assets/_AGVS/Scenes/Core/Bootstrap.unity";
            result.Add(new EditorBuildSettingsScene(bootstrapPath, true));
            result.Add(new EditorBuildSettingsScene(ScenePath, true));
            foreach (var s in current)
            {
                if (s.path == bootstrapPath || s.path == ScenePath) continue;
                result.Add(s);
            }
            EditorBuildSettings.scenes = result.ToArray();
        }

        private static Transform Group(string name)
        {
            var go = SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == name);
            if (go == null) go = new GameObject(name);
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            go.transform.localScale = Vector3.one;
            return go.transform;
        }

        private static Transform FindDeep(Transform root, string name)
        {
            if (root == null) return null;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }
    }
}
