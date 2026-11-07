using System.Linq;
using AGVS.Core;
using AGVS.Scenarios.Apron;
using AGVS.Training;
using AGVS.Vehicles;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace AGVS.Editor
{
    /// <summary>
    /// Menu AGVS ▸ Lái xe ▸ Dựng cảnh lái thử F4D: tạo prefab xe lái được rồi dựng cảnh <c>Apron_F4D_Drive</c> (chép từ
    /// <c>Apron_TSN</c>, thay camera bay bằng camera lái). Cảnh dành cho dev kiểm tra lái, SRS không có chế độ lái tự do;
    /// kịch bản sau này dùng lại prefab, camera và HUD.
    /// </summary>
    public static class DriveSceneBuilder
    {
        private const string SourceScene = "Assets/_AGVS/Scenes/Apron/TSN/Apron_TSN.unity";
        private const string ScenePath = "Assets/_AGVS/Scenes/Apron/Drive/Apron_F4D_Drive.unity";
        private const string SourcePrefab = "Assets/_AGVS/Prefabs/Vehicles/F4D.prefab";
        private const string DrivePrefab = "Assets/_AGVS/Prefabs/Vehicles/F4D_Drive.prefab";
        private const string ActionsPath = "Assets/InputSystem_Actions.inputactions";
        private const string LayoutPath = "Assets/_AGVS/ScriptableObjects/Config/Apron/AL_TSN_T1.asset";
        private const string SpawnId = "SP-SVC-W";
        // Tâm mặt gương lấy từ F4D_Explore (F4DTrainingSceneBuilder.SetupMirrors): mesh FBX không bật Read/Write nên không tính lại được.
        // Vector cuối là hướng người lái cần thấy trong gương, toạ độ xe: gương hông gần song song thân xe để thấy đoàn dolly phía sau,
        // gương trong chúc xuống để nhìn qua kính sau, dưới mô-tơ gạt mưa (kính cao 1,09–1,79 m, mô-tơ từ 1,58 m).
        private static readonly (string name, int material, Vector3 point, Vector3 look)[] Mirrors =
        {
            ("Mirror_Interior_Glass", 0, new Vector3(0f, -0.005224f, -0.003028f), new Vector3(0f, -0.18f, -1f)),
            ("Mirror_R", 1, new Vector3(0.208869f, 0.298414f, -0.028303f), new Vector3(0.04f, -0.05f, -1f)),
            ("Mirror_L", 1, new Vector3(-0.202257f, 0.285093f, -0.026712f), new Vector3(-0.04f, -0.05f, -1f)),
        };
        // Mặt phẳng gương đã chỉnh lệch mesh nên vỏ gương nhô qua mặt phẳng: cắt thêm về phía người nhìn để ảnh không dính vỏ.
        private const float MirrorClip = -0.06f;
        private const string KeyTextMaterialPath = "Assets/_AGVS/Art/Materials/Training/M_TMP_KeyHint.mat";

        /// <summary>Material chữ có bóng mềm cho bảng phím không nền; lưu asset vì material tạo lúc dựng không lưu vào cảnh được.</summary>
        private static Material KeyTextMaterial(TMPro.TMP_FontAsset font)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(KeyTextMaterialPath);
            if (material == null)
            {
                material = new Material(font.material);
                AssetDatabase.CreateAsset(material, KeyTextMaterialPath);
            }
            material.EnableKeyword("UNDERLAY_ON");
            material.SetColor("_UnderlayColor", new Color(0f, 0f, 0f, 0.9f));
            material.SetFloat("_UnderlayOffsetX", 0.35f);
            material.SetFloat("_UnderlayOffsetY", -0.35f);
            material.SetFloat("_UnderlayDilate", 0.45f);
            material.SetFloat("_UnderlaySoftness", 0.4f);
            EditorUtility.SetDirty(material);
            return material;
        }
        private static readonly Vector3 EyeLocal = new(-0.34f, 1.59f, -0.75f);

        [MenuItem("AGVS/Lái xe/Dựng cảnh lái thử F4D")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var prefab = BuildPrefab();
            System.IO.Directory.CreateDirectory("Assets/_AGVS/Scenes/Apron/Drive");
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null && !AssetDatabase.CopyAsset(SourceScene, ScenePath))
            {
                Debug.LogError("Không chép được " + SourceScene);
                return;
            }
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            foreach (var old in scene.GetRootGameObjects().Where(g => g.name is "Vehicle" or "UI" or "Player" or "Systems")) Object.DestroyImmediate(old);

            var vehicle = PlaceVehicle(prefab);
            var cam = EnsureCamera(vehicle);
            var hud = BuildUi(vehicle);
            BuildDashLcd(vehicle);
            BuildSession(vehicle, cam, hud);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            VehicleExploreBuilder.AddToBuildSettings(ScenePath);
            AgvsLog.Info("Drive", $"Đã dựng {ScenePath}: xe tại {vehicle.transform.position}, camera {cam.name}");
        }

        // Thứ tự khớp DriveHud.Build; ảnh sinh bằng _tools/hud_dash/make_dash.js
        private static readonly string[] LampNames =
            { "seatbelt", "coolant", "oil", "battery", "glow", "parking", "lowbeam", "highbeam", "fuel", "parkbrake", "engine", "brake", "turn" };

        private static Sprite DashSprite(string name, int maxSize)
        {
            var path = $"Assets/_AGVS/Art/Textures/UI/Dash/T_UI_Dash_{name}.png";
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = maxSize;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static GameObject BuildPrefab()
        {
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(SourcePrefab);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(source);
            Transform Find(string name) => go.GetComponentsInChildren<Transform>(true).First(t => t.name == name);
            var layer = LayerMask.NameToLayer("Vehicle");
            if (layer >= 0) go.layer = layer;
            var body = go.GetComponent<Rigidbody>();
            if (body == null) body = go.AddComponent<Rigidbody>();
            body.mass = 3000f;
            var box = go.GetComponent<BoxCollider>();
            if (box == null) box = go.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, 1.05f, 0f);
            box.size = new Vector3(1.5f, 1.8f, 2.84f);
            F4DExploreBuilder.AttachGearL(go.transform);
            foreach (var (name, index, point, look) in Mirrors)
            {
                var mirror = Find(name);
                // Gương thật được người lái chỉnh góc: pháp tuyến ảo là phân giác giữa hướng về mắt và hướng cần thấy phía sau xe.
                // Không xoay mesh vì cả vỏ gương và tay đỡ nằm chung một mesh; ảnh phản chiếu chỉ cần mặt phẳng này.
                var world = go.transform.InverseTransformPoint(mirror.TransformPoint(point));
                var aimed = ((EyeLocal - world).normalized + look.normalized).normalized;
                var normal = mirror.InverseTransformDirection(go.transform.TransformDirection(aimed));
                if (mirror.GetComponent<PlanarMirror>() == null) mirror.gameObject.AddComponent<PlanarMirror>().Setup(index, point, normal, MirrorClip);
            }
            var controller = go.GetComponent<TractorController>();
            if (controller == null) controller = go.AddComponent<TractorController>();
            controller.Setup(AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath),
                Find("Wheel_FL"), Find("Wheel_FR"), Find("Wheel_RL"), Find("Wheel_RR"), Find("Interior_SteeringWheel"));
            VehicleAudioBuilder.ConfigureF4D(go);
            var saved = PrefabUtility.SaveAsPrefabAsset(go, DrivePrefab);
            Object.DestroyImmediate(go);
            return saved;
        }

        private static GameObject PlaceVehicle(GameObject prefab)
        {
            var layout = AssetDatabase.LoadAssetAtPath<ApronLayout>(LayoutPath);
            var spawn = layout.points.First(p => p.id == SpawnId);
            var group = new GameObject("Vehicle");
            var vehicle = (GameObject)PrefabUtility.InstantiatePrefab(prefab, group.transform);
            vehicle.transform.SetPositionAndRotation(new Vector3(spawn.position.x, 0f, spawn.position.y), Quaternion.Euler(0f, spawn.headingDeg, 0f));
            return vehicle;
        }

        private static Camera EnsureCamera(GameObject vehicle)
        {
            var fly = Object.FindAnyObjectByType<ApronFlyCamera>(FindObjectsInactive.Include);
            var drive = Object.FindAnyObjectByType<DriveCamera>(FindObjectsInactive.Include);
            var go = fly != null ? fly.gameObject : drive.gameObject;
            if (fly != null) Object.DestroyImmediate(fly);
            go.name = "DriveCamera";
            if (drive == null) drive = go.AddComponent<DriveCamera>();
            drive.Setup(vehicle.transform, AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath), EyeLocal);
            go.transform.position = vehicle.transform.TransformPoint(new Vector3(0f, 3.2f, -7.5f));
            go.transform.LookAt(vehicle.transform.position + Vector3.up * 1.2f);
            return go.GetComponent<Camera>();
        }

        private static DriveHud BuildUi(GameObject vehicle)
        {
            var group = new GameObject("UI");
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule)).transform.SetParent(group.transform, false);
            var go = new GameObject("DriveHud", typeof(RectTransform));
            go.transform.SetParent(group.transform, false);
            var hud = go.AddComponent<DriveHud>();
            VehicleExploreBuilder.ImportUiSprites();
            var fonts = UiFontAssetBuilder.Ensure();
            hud.SetAssets(fonts.regular, fonts.semibold, fonts.bold, vehicle.GetComponent<TractorController>(), DashSprite("Shell", 2048),
                LampNames.Select(n => DashSprite(n, 128)).ToArray(), KeyTextMaterial(fonts.semibold));
            UiSprites.Persist = VehicleExploreBuilder.PersistSprite;
            try
            {
                hud.Build();
                VehicleAudioBuilder.ConfigureDriveUi(hud);
                go.GetComponent<DriveMap>().SetActions(AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath));
            }
            finally { UiSprites.Persist = null; }
            return hud;
        }

        // Tâm và pháp tuyến màn LCD đo trên F4D.fbx (Dash_LCD_Screen)
        private static readonly Vector3 LcdCenter = new(0.002f, 1.163f, -0.218f), LcdFace = new Vector3(-0.102f, 0.682f, -0.724f).normalized;

        private static void BuildDashLcd(GameObject vehicle)
        {
            var dash = vehicle.GetComponentsInChildren<Transform>(true).First(t => t.name == "Dashboard");
            var go = new GameObject("DashLcdView", typeof(RectTransform));
            go.transform.SetParent(dash, false);
            go.AddComponent<DashLcdView>().Build(vehicle.GetComponent<TractorController>(), UiFontAssetBuilder.Ensure().bold, LcdCenter, LcdFace);
        }

        private static void BuildSession(GameObject vehicle, Camera cam, DriveHud hud)
        {
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath);
            // Sân đỗ không có collider mặt đất; người đi bộ cần sàn, xe khoá trục Y nên không chạm
            var ground = new GameObject("Ground", typeof(BoxCollider));
            var box = ground.GetComponent<BoxCollider>();
            box.center = new Vector3(250f, -0.5f, 200f);
            box.size = new Vector3(4000f, 1f, 4000f);
            var groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer >= 0) ground.layer = groundLayer;

            var player = new GameObject("Player", typeof(CharacterController), typeof(FirstPersonController));
            var character = player.GetComponent<CharacterController>();
            character.height = 1.8f;
            character.radius = 0.3f;
            character.center = Vector3.up * 0.9f;
            var walker = player.GetComponent<FirstPersonController>();
            walker.Setup(cam.transform);
            walker.Configure(1.8f, 3.6f, 1.65f, false);

            var systems = new GameObject("Systems");
            ground.transform.SetParent(systems.transform, false);
            var view = systems.AddComponent<F4DCabinView>();
            view.Setup(vehicle.transform);
            systems.AddComponent<DriveSession>().Setup(vehicle.GetComponent<TractorController>(), cam.GetComponent<DriveCamera>(), walker, hud, view, actions);
        }
    }
}
