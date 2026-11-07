using System.Collections.Generic;
using System.IO;
using System.Linq;
using AGVS.Core;
using AGVS.Training;
using AGVS.Vehicles;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace AGVS.Editor
{
    /// <summary>
    /// Menu AGVS ▸ Dựng cảnh tìm hiểu xe F4D: dựng lại toàn bộ cảnh F4D_Explore (nhà xưởng bằng asset kho hàng,
    /// xe F4D đã gắn tương tác cho từng bộ phận, người chơi góc nhìn thứ nhất, UI).
    /// Dữ liệu PartInfo chỉ được TẠO khi chưa có — chạy lại không ghi đè nội dung giảng viên đã điền.
    /// </summary>
    public static class F4DTrainingSceneBuilder
    {
        public const string ScenePath = "Assets/_AGVS/Scenes/Training/F4D_Explore.unity";
        public const string DataDir = "Assets/_AGVS/ScriptableObjects/Training/F4D";
        private const string EnvDir = "Assets/_AGVS/Prefabs/Environment/Warehouse";
        private const string F4DPrefab = "Assets/_AGVS/Prefabs/Vehicles/F4D.prefab";
        private const string SkyboxMat = "Assets/_AGVS/Art/Textures/HDRI/hdri_01_Mat.mat";
        private const string VolumeProfile = "Assets/Settings/Global Volume Profile.asset";
        private const string BoardMat = "Assets/_AGVS/Art/Materials/Training/M_InfoBoard.mat";
        private const string VehicleShadowMat = "Assets/_AGVS/Art/Materials/Warehouse/moto/Shdw_Decal.mat";
        private const string WheelShadowMat = "Assets/_AGVS/Art/Materials/Warehouse/props/barrel/barrel_shdw.mat";
        private const string FloorMat = "Assets/_AGVS/Art/Materials/Warehouse/floor/smoothed_cast_concrete_type_01.mat";
        private static readonly HashSet<string> FloorPlaceholderMats = new() { "Lit", "floor_type_A_01", "floor_Type_B_C_D" };

        // Nhà xưởng 3×3 ô sàn 16×10 m = 48×30 m, tường cao 9,17 m tính từ mặt sàn (pivot tường ở đỉnh).
        // Bộ asset còn có đế wall_type_A_sub_01 cao 1,31 m: đó là móng NẰM DƯỚI mặt sàn (đáy cổng, ổ điện, công tắc
        // của tường đều tính từ mép trên của đế) → không đặt đế; tường bắt đầu ngay ở y = 0.
        private const float HallX = 48f, HallZ = 30f, WallH = 9.17f;
        // Kệ lớn cao 8,73 m vượt đáy giàn trần (7,52 m) → thu đều 0,83 (cao 7,25 m).
        private const float ShelfLargeScale = 0.83f;
        // Thùng phuy của bộ asset cao 1,02 m; phuy 200 L thật cao 0,88 m.
        private const float BarrelScale = 0.88f / 1.02f;
        private static readonly Vector3 VehicleCenter = new(24f, 0f, 15f);

        private sealed class PartDef
        {
            public string Id, Title, Category, Locked;
            public string[] Specs;
            public PartDef(string id, string title, string category, string[] specs = null, string locked = null)
            {
                Id = id; Title = title; Category = category; Specs = specs ?? new string[0]; Locked = locked;
            }
        }

        private static readonly PartDef[] Parts =
        {
            new("tong_quan", "Tổng quan xe F4D", "Tổng quan", new[] { "Hãng sản xuất", "Model", "Loại xe", "Chiều dài", "Chiều rộng", "Chiều cao", "Khối lượng bản thân", "Lực kéo tối đa", "Động cơ", "Công suất", "Tốc độ tối đa", "Nhiên liệu" }),
            new("than_xe", "Thân xe & khung gầm", "Ngoại thất"),
            new("cabin", "Cabin & kính", "Ngoại thất"),
            new("capo", "Nắp capo / khoang động cơ", "Ngoại thất"),
            new("banh_xe", "Bánh xe & lốp", "Ngoại thất", new[] { "Cỡ lốp", "Áp suất lốp" }),
            new("guong", "Gương chiếu hậu", "Ngoại thất"),
            new("bien_so", "Biển số", "Ngoại thất"),
            new("gat_mua", "Gạt mưa", "Ngoại thất"),
            new("den_truoc", "Cụm đèn trước", "Đèn"),
            new("den_sau", "Cụm đèn sau", "Đèn"),
            new("den_xoay", "Đèn xoay cảnh báo", "Đèn"),
            new("moc_keo_truoc", "Chốt kéo phía trước", "Kéo", new[] { "Tải kéo tối đa" }),
            new("moc_keo_sau", "Chốt kéo phía sau", "Kéo", new[] { "Tải kéo tối đa" }),
            new("binh_cuu_hoa", "Bình chữa cháy", "An toàn"),
            new("ghe_lai", "Ghế lái", "Cabin"),
            new("vo_lang", "Vô lăng", "Điều khiển"),
            new("bang_dong_ho", "Bảng đồng hồ & đèn báo", "Điều khiển"),
            new("can_so", "Cần số", "Điều khiển", null, "Chế độ tìm hiểu xe: không được vào số."),
            new("phanh_tay", "Phanh tay", "Điều khiển", null, "Phanh tay luôn được kéo trong bài tìm hiểu xe."),
            new("ban_dap", "Bàn đạp ga / phanh", "Điều khiển", null, "Chế độ tìm hiểu xe: không được đạp ga khi động cơ chưa được phép khởi động."),
            new("chia_khoa", "Ổ khoá & chìa khoá", "Điều khiển", null, "Bình điện đã bật. Chế độ tìm hiểu xe: không được khởi động động cơ."),
        };

        [MenuItem("AGVS/Dựng cảnh tìm hiểu xe F4D", priority = 20)]
        public static void BuildMenu() => AgvsLog.Info("Editor", Build(true));

        public static string Build(bool askToSaveCurrent)
        {
            if (askToSaveCurrent && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return "Huỷ: cảnh hiện tại chưa lưu.";
            var data = EnsurePartData();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildEnvironment();
            var (vehicle, report) = BuildVehicle(data);
            BuildInfoBoard(data["tong_quan"]);
            BuildPlayer();
            new GameObject("TrainingUI").AddComponent<TrainingUI>();

            EnsureFolder(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            return $"Đã dựng {ScenePath}. {report}";
        }

        // ---------------------------------------------------------------- dữ liệu

        private static Dictionary<string, PartInfo> EnsurePartData()
        {
            EnsureFolder(DataDir);
            var map = new Dictionary<string, PartInfo>();
            foreach (var p in Parts)
            {
                var path = $"{DataDir}/PI_{p.Id}.asset";
                var info = AssetDatabase.LoadAssetAtPath<PartInfo>(path);
                if (info == null)
                {
                    info = ScriptableObject.CreateInstance<PartInfo>();
                    info.InitPlaceholder(p.Id, p.Title, p.Category, string.Empty, p.Specs.Select(s => new PartInfo.Spec(s)), string.Empty);
                    AssetDatabase.CreateAsset(info, path);
                }
                map[p.Id] = info;
            }
            AssetDatabase.SaveAssets();
            return map;
        }

        // ---------------------------------------------------------------- môi trường

        private static void BuildEnvironment()
        {
            RenderSettings.skybox = AssetDatabase.LoadAssetAtPath<Material>(SkyboxMat);
            RenderSettings.ambientMode = AmbientMode.Skybox;
            RenderSettings.ambientIntensity = 1.34f;

            var env = new GameObject("Environment").transform;
            var structure = new GameObject("Structure").transform; structure.SetParent(env);
            var props = new GameObject("Props").transform; props.SetParent(env);
            var lighting = new GameObject("Lighting").transform; lighting.SetParent(env);

            for (var i = 0; i < 3; i++)
            for (var j = 0; j < 3; j++)
            {
                Place("Structure/floor_TYPE_A_01", structure, new Vector3(16f * (i + 1), 0f, 10f * (j + 1)), 0f);
                Place((i + j) % 2 == 0 ? "Structure/ceiling_GRP_type_01" : "Structure/ceiling_GRP_type_02", structure, new Vector3(16f * (i + 1), WallH, 10f * (j + 1)), 0f);
            }

            // Mặt sàn trong FBX chỉ có material nhúng màu xanh lá (bản gốc cũng vậy) → thay bằng bê tông của bộ asset.
            var concrete = AssetDatabase.LoadAssetAtPath<Material>(FloorMat);
            foreach (var r in structure.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                // decal_floor_00 phủ toàn ô sàn bằng material giữ chỗ xanh lá thuần → ẩn.
                if (mats.Any(m => m != null && m.name == "decal_mats")) { r.enabled = false; continue; }
                for (var m = 0; m < mats.Length; m++)
                    if (mats[m] != null && FloorPlaceholderMats.Contains(mats[m].name)) mats[m] = concrete;
                r.sharedMaterials = mats;
            }

            // Tường: chỉ dùng module dài 6 m.
            string[] west = { "wall_plain_GRP", "wall_chargers_GRP", "wall_plain_Type_B_GRP", "wall_chargers_simple_GRP", "wall_plain_GRP" };
            string[] east = { "wall_plain_GRP", "wall_plain_Type_B_GRP", "wall_chargers_GRP", "wall_plain_GRP", "wall_plain_GRP" };
            string[] north = { "wall_plain_GRP", "wall_plain_Type_B_GRP", "wall_plain_GRP", "wall_chargers_GRP", "wall_chargers_simple_GRP", "wall_plain_GRP", "wall_plain_Type_B_GRP", "wall_plain_GRP" };
            string[] south = { "wall_plain_GRP", "wall_plain_GRP", "wall_plain_Type_B_GRP", "wall_gate_GRP", "wall_plain_GRP", "wall_plain_Type_B_GRP", "wall_plain_GRP", "wall_plain_GRP" };
            for (var k = 0; k < west.Length; k++) WallSegment(west[k], structure, new Vector3(0f, 0f, 6f * (k + 1)), 0f);
            for (var k = 0; k < east.Length; k++) WallSegment(east[k], structure, new Vector3(HallX, 0f, 6f * k), 180f);
            for (var k = 0; k < north.Length; k++) WallSegment(north[k], structure, new Vector3(6f * (k + 1), 0f, HallZ), 90f);
            for (var k = 0; k < south.Length; k++) WallSegment(south[k], structure, new Vector3(6f * k, 0f, 0f), -90f);
            foreach (var c in new[] { new Vector3(0, 0, 0), new Vector3(HallX + 1.21f, 0, 0), new Vector3(0, 0, HallZ + 1.21f), new Vector3(HallX + 1.21f, 0, HallZ + 1.21f) })
                Place("Structure/corner", structure, c + Vector3.up * WallH, 0f);

            // Va chạm: sàn + 4 tường (asset gốc không có collider)
            AddBox(structure, "FloorCollider", new Vector3(HallX / 2, -0.5f, HallZ / 2), new Vector3(HallX + 4, 1f, HallZ + 4));
            AddBox(structure, "WallCollider_W", new Vector3(-0.5f, 5f, HallZ / 2), new Vector3(1f, 10f, HallZ));
            AddBox(structure, "WallCollider_E", new Vector3(HallX + 0.5f, 5f, HallZ / 2), new Vector3(1f, 10f, HallZ));
            AddBox(structure, "WallCollider_N", new Vector3(HallX / 2, 5f, HallZ + 0.5f), new Vector3(HallX, 10f, 1f));
            AddBox(structure, "WallCollider_S", new Vector3(HallX / 2, 5f, -0.5f), new Vector3(HallX, 10f, 1f));

            // Đồ đạc dọc tường
            PlaceSolid("Storage/shelfLarge", props, new Vector3(9f, 0f, 27.4f), 0f, ShelfLargeScale);
            PlaceSolid("Storage/shelfLarge", props, new Vector3(23f, 0f, 27.4f), 0f, ShelfLargeScale);
            PlaceSolid("Storage/shelf_forklift", props, new Vector3(38f, 0f, 28.2f), 0f);
            for (var k = 0; k < 4; k++) PlaceSolid("Props/pallet_boxes", props, new Vector3(46.3f, 0f, 3f + 1.8f * k), 0f);
            PlaceSolid("Props/large_container", props, new Vector3(46f, 0f, 12f), 0f);
            PlaceSolid("Props/large_container", props, new Vector3(46f, 0f, 14.2f), 0f);
            for (var k = 0; k < 5; k++) PlaceSolid("Props/barrel", props, new Vector3(46.6f - (k % 2) * 1.1f, 0f, 17f + 1.05f * k), 0f, BarrelScale);
            PlaceSolid("Props/plastic_container", props, new Vector3(46.4f, 0f, 24f), 0f);
            PlaceSolid("Props/pallet_box_pack", props, new Vector3(3f, 0f, 4f), 0f);
            PlaceSolid("Props/pallet", props, new Vector3(2.4f, 0f, 9f), 0f);
            PlaceSolid("Props/box_large", props, new Vector3(2.4f, 0.15f, 9f), 15f);
            PlaceSolid("Props/coneBucket", props, new Vector3(2.5f, 0f, 22f), 0f);
            PlaceSolid("Barriers/barrier", props, new Vector3(31f, 0f, 3.5f), 0f);
            PlaceSolid("Barriers/barrier", props, new Vector3(15f, 0f, 3.5f), 0f);

            // Vùng an toàn quanh xe: cọc tiêu mỗi ~3 m
            const float x0 = 17.5f, x1 = 30.5f, z0 = 6.5f, z1 = 24f;
            for (var x = x0; x <= x1 + 0.01f; x += 3.25f) { Place("Props/coneLight", props, new Vector3(x, 0, z0), 0f); Place("Props/coneLight", props, new Vector3(x, 0, z1), 0f); }
            for (var z = z0 + 3.5f; z < z1 - 0.5f; z += 3.5f) { Place("Props/coneLight", props, new Vector3(x0, 0, z), 0f); Place("Props/coneLight", props, new Vector3(x1, 0, z), 0f); }
            for (var k = 0; k < 6; k++) Place("Barriers/walkway_Fence", props, new Vector3(11.5f, 0f, 6f + 3.25f * k), 0f);

            // Ánh sáng: đèn trần của prefab là Baked → chuyển Realtime (cảnh không bake lightmap), tắt bóng cho nhẹ.
            foreach (var l in env.GetComponentsInChildren<Light>(true))
            {
                l.lightmapBakeType = LightmapBakeType.Realtime;
                l.shadows = LightShadows.None;
            }
            var sun = new GameObject("Directional Light").AddComponent<Light>();
            sun.transform.SetParent(lighting);
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            // Trần và tường không đổ bóng → nắng (đèn chính) chiếu được vào xưởng, xe và đồ đạc có bóng dưới chân.
            foreach (var r in structure.GetComponentsInChildren<Renderer>(true))
                r.shadowCastingMode = ShadowCastingMode.Off;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(55f, -35f, 0f);
            // Đèn rọi phía trên xe có đổ bóng để xe "chạm đất" (đèn trần đã tắt bóng cho nhẹ).
            var key = new GameObject("VehicleKeyLight").AddComponent<Light>();
            key.transform.SetParent(lighting);
            key.transform.SetPositionAndRotation(VehicleCenter + new Vector3(-3f, 8.6f, -3f), Quaternion.Euler(80f, 25f, 0f));
            key.type = LightType.Spot;
            key.spotAngle = 120f;
            key.range = 20f;
            key.intensity = 60f;
            key.shadows = LightShadows.Soft;
            key.lightmapBakeType = LightmapBakeType.Realtime;

            var vol = new GameObject("Global Volume").AddComponent<Volume>();
            vol.transform.SetParent(lighting);
            vol.isGlobal = true;
            vol.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfile);
        }

        private static void WallSegment(string wall, Transform parent, Vector3 pivot, float yaw) =>
            Place("Structure/" + wall, parent, pivot + Vector3.up * WallH, yaw);

        private static GameObject Place(string prefab, Transform parent, Vector3 pos, float yaw)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>($"{EnvDir}/{prefab}.prefab");
            if (asset == null) { AgvsLog.Warn("Editor", $"Thiếu prefab {prefab}"); return null; }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, parent);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            return go;
        }

        /// <summary>Đặt prefab và thêm BoxCollider theo khối bao để người chơi không đi xuyên.</summary>
        private static void PlaceSolid(string prefab, Transform parent, Vector3 pos, float yaw, float scale = 1f)
        {
            var go = Place(prefab, parent, pos, yaw);
            if (go == null) return;
            go.transform.localScale = Vector3.one * scale;
            var rs = go.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToList();
            if (rs.Count == 0) return;
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            var box = go.AddComponent<BoxCollider>();
            box.center = go.transform.InverseTransformPoint(b.center);
            // InverseTransformVector bỏ cả xoay lẫn scale → kích thước collider ở hệ cục bộ đúng khi vật bị thu nhỏ
            box.size = go.transform.InverseTransformVector(b.size);
            box.size = new Vector3(Mathf.Abs(box.size.x), Mathf.Abs(box.size.y), Mathf.Abs(box.size.z));
        }

        private static void AddBox(Transform parent, string name, Vector3 center, Vector3 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = center;
            go.AddComponent<BoxCollider>().size = size;
        }

        // ---------------------------------------------------------------- xe F4D

        private static (GameObject, string) BuildVehicle(Dictionary<string, PartInfo> data)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(F4DPrefab);
            var root = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            root.name = "F4D";
            // Mở gói để thêm collider/tương tác vào từng mesh mà không sửa prefab dùng chung.
            PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
            var t = root.transform;

            // FBX (Art/Models/Vehicles/F4D/Src) đơn vị mét, Y lên, đầu xe +Z, trái xe −X, gốc ở mặt đất giữa hai trục.
            // Căn xe: đầu xe quay về phía cổng (−Z), bánh chạm sàn, tâm xe ở giữa xưởng.
            var renderers = root.GetComponentsInChildren<Renderer>().Where(r => r.gameObject.activeInHierarchy).ToList();
            var wheelBottom = renderers.Where(r => r.name.StartsWith("Wheel_")).Min(r => r.bounds.min.y);
            var core = renderers[0].bounds; foreach (var r in renderers) core.Encapsulate(r.bounds);
            var localCenter = t.InverseTransformPoint(core.center);
            t.rotation = Quaternion.Euler(0f, 180f, 0f);
            var offset = t.rotation * new Vector3(localCenter.x, 0f, localCenter.z);
            t.position = new Vector3(VehicleCenter.x - offset.x, -wheelBottom - 0.01f, VehicleCenter.z - offset.z); // lún 1 cm: lốp chịu tải

            // Bóng giả dưới gầm xe (shader của bộ asset kho không nhận bóng realtime → dùng decal như các prop gốc).
            var shadowMat = AssetDatabase.LoadAssetAtPath<Material>(VehicleShadowMat);
            if (shadowMat)
            {
                var blob = GameObject.CreatePrimitive(PrimitiveType.Quad);
                blob.name = "ShadowDecal";
                Object.DestroyImmediate(blob.GetComponent<Collider>());
                blob.transform.SetParent(t, true);
                blob.transform.SetPositionAndRotation(new Vector3(VehicleCenter.x, 0.015f, VehicleCenter.z), Quaternion.Euler(90f, 0f, 0f));
                blob.transform.localScale = new Vector3(core.size.x * 1.2f, core.size.z * 1.12f, 1f);
                var br = blob.GetComponent<MeshRenderer>();
                br.sharedMaterial = shadowMat;
                br.shadowCastingMode = ShadowCastingMode.Off;
            }
            // Bóng tiếp xúc đậm dưới từng bánh để xe không trông như lơ lửng.
            var wheelShadow = AssetDatabase.LoadAssetAtPath<Material>(WheelShadowMat);
            if (wheelShadow)
                foreach (var wheel in renderers.Where(r => r.name.StartsWith("Wheel_")))
                {
                    var wb = wheel.bounds;
                    var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    q.name = "WheelShadow_" + wheel.name;
                    Object.DestroyImmediate(q.GetComponent<Collider>());
                    q.transform.SetParent(t, true);
                    q.transform.SetPositionAndRotation(new Vector3(wb.center.x, 0.012f, wb.center.z), Quaternion.Euler(90f, 0f, 0f));
                    q.transform.localScale = new Vector3(wb.size.x * 2.2f, wb.size.z * 1.1f, 1f);
                    var qr = q.GetComponent<MeshRenderer>();
                    qr.sharedMaterial = wheelShadow;
                    qr.shadowCastingMode = ShadowCastingMode.Off;
                }

            var state = root.AddComponent<F4DVehicleState>();
            var counts = new Dictionary<string, int>();
            Transform seatAnchor = null, exitPoint = null;
            var seat = FindDeep(t, "Interior_Seat_L");   // ghế lái (xe lái bên trái)
            if (seat)
            {
                var sb = LocalBounds(seat.GetComponent<Renderer>(), t);
                seatAnchor = new GameObject("SeatAnchor").transform;
                seatAnchor.SetParent(t, false);
                // Mắt người lái ngồi: cao hơn đáy ghế ~0,78 m (≈1,6 m so với sàn, nhìn qua giữa kính chắn gió),
                // ngay trên đệm ghế (trục +Z cục bộ là đầu xe).
                seatAnchor.localPosition = new Vector3(sb.center.x, sb.min.y + 0.78f, sb.min.z + sb.size.z * 0.5f);
                seatAnchor.localRotation = Quaternion.identity;
            }
            var handleL = FindDeep(t, "Body_Cabin_GrabHandle_L");
            if (handleL)
            {
                var hb = LocalBounds(handleL.GetComponent<Renderer>(), t);
                exitPoint = new GameObject("ExitPoint").transform;
                exitPoint.SetParent(t, false);
                // Đứng ngoài cửa trái 1 m (trái xe là −X cục bộ; capsule người chơi bán kính 0,35 m), mặt nhìn vào xe.
                exitPoint.localPosition = new Vector3(hb.center.x - 1.0f, t.InverseTransformPoint(new Vector3(0, 0, 0)).y, hb.center.z);
                exitPoint.localRotation = Quaternion.Euler(0f, 90f, 0f);
            }

            foreach (var r in renderers)
            {
                var mf = r.GetComponent<MeshFilter>();
                var n = r.name.ToLowerInvariant();
                var lb = LocalBounds(r, t);
                var mats = string.Join(",", r.sharedMaterials.Where(m => m).Select(m => m.name.ToLowerInvariant()));
                if (mf && mf.sharedMesh && !n.StartsWith("glass_")) r.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;

                if (n.StartsWith("body_cabin_grabhandle_"))
                {
                    r.gameObject.AddComponent<CabinEntryInteractable>().Setup(seatAnchor, exitPoint);
                    Count(counts, "cua_cabin");
                    continue;
                }
                if (n.StartsWith("interior_seat_"))
                {
                    // Ghế: xem thông tin; ra khỏi xe bằng F hoặc tay nắm cửa
                    AddPart(r, data["ghe_lai"], false, null); Count(counts, "ghe_lai");
                    continue;
                }

                var id = Classify(n);
                var def = Parts.First(p => p.Id == id);
                if (id == "bang_dong_ho") r.gameObject.AddComponent<DashboardInteractable>().Setup(data[id], true);
                else AddPart(r, data[id], def.Locked != null || id == "vo_lang" || id == "bang_dong_ho", def.Locked);
                Count(counts, id);

                // Nhóm đèn: chỉ bóng/kính đèn (material M_F4D_Light_*), không gồm vỏ và giá đèn
                if (mats.Contains("m_f4d_light_"))
                {
                    var left = lb.center.x < localCenter.x;
                    if (n == "light_beacon") state.BeaconGroup.Renderers.Add(r);
                    else if (mats.Contains("light_orange")) (left ? state.IndicatorLeftGroup : state.IndicatorRightGroup).Renderers.Add(r);
                    else if (mats.Contains("light_red")) state.TailGroup.Renderers.Add(r);
                    else if (n.StartsWith("light_head_")) state.HeadlightGroup.Renderers.Add(r);
                }
                // Đèn báo trên đồng hồ (icon 3D có màu riêng); không gồm vạch số, kim, màn LCD
                if (id == "bang_dong_ho" && (n.StartsWith("dash_warn_") || n.StartsWith("dash_lamp_") || n.StartsWith("dash_icon_") ||
                                             n.StartsWith("dash_turn_") || n.StartsWith("dash_gear_")))
                    state.DashboardGroup.Renderers.Add(r);
            }

            var mirrors = SetupMirrors(renderers);

            // Nguồn sáng thật
            foreach (var r in state.HeadlightGroup.Renderers)
            {
                var l = NewLight(r.transform, "Headlight", LightType.Spot, new Color(1f, 0.95f, 0.85f), 40f, 30f);
                l.spotAngle = 55f;
                l.transform.rotation = t.rotation;
                state.HeadlightGroup.Lights.Add(l);
            }
            var beaconSrc = state.BeaconGroup.Renderers.FirstOrDefault();
            if (beaconSrc)
            {
                var rotor = new GameObject("BeaconRotor").transform;
                rotor.SetParent(t, false);
                rotor.position = beaconSrc.bounds.center;
                var l = NewLight(rotor, "BeaconLight", LightType.Spot, new Color(1f, 0.55f, 0.1f), 30f, 20f);
                l.spotAngle = 45f;
                l.transform.localRotation = Quaternion.Euler(10f, 0f, 0f);
                state.BeaconGroup.Lights.Add(l);
                state.SetBeaconRotor(rotor);
            }
            foreach (var group in new[] { state.IndicatorLeftGroup, state.IndicatorRightGroup })
            {
                var first = group.Renderers.FirstOrDefault();
                if (first) group.Lights.Add(NewLight(first.transform, "IndicatorLight", LightType.Point, new Color(1f, 0.55f, 0.1f), 3f, 3f));
            }
            EditorUtility.SetDirty(state);

            var report = string.Join(", ", counts.OrderBy(k => k.Key).Select(k => $"{k.Key}:{k.Value}"));
            return (root, $"Xe F4D: {renderers.Count} mesh — {report}. Ghế lái: {(seatAnchor ? "có" : "THIẾU")}. Gương phản chiếu: {mirrors}. Đèn: pha {state.HeadlightGroup.Renderers.Count}, xi nhan T{state.IndicatorLeftGroup.Renderers.Count}/P{state.IndicatorRightGroup.Renderers.Count}, hậu {state.TailGroup.Renderers.Count}, xoay {state.BeaconGroup.Renderers.Count}, đồng hồ {state.DashboardGroup.Renderers.Count}.");
        }

        /// <summary>Gán bộ phận theo tên object của FBX F4D (quy tắc tên: Nhóm_BộPhận[_Bên][_Số], xem F4D_rename_map.csv).</summary>
        private static string Classify(string n)
        {
            if (n.StartsWith("equip_fireextinguisher")) return "binh_cuu_hoa";
            if (n.StartsWith("light_beacon")) return "den_xoay";
            if (n.StartsWith("light_head_") || n.StartsWith("light_frontturn_")) return "den_truoc";
            if (n.StartsWith("light_")) return "den_sau";
            if (n.StartsWith("wheel_")) return "banh_xe";
            if (n.StartsWith("hitch_front_")) return "moc_keo_truoc";
            if (n.StartsWith("hitch_rear_")) return "moc_keo_sau";
            if (n.StartsWith("decal_plate_")) return "bien_so";
            if (n.StartsWith("wiper_")) return "gat_mua";
            // Body_Cabin_Fixture_* là giá gương trong cabin (bản cũ: pCube3/pCube5/pCylinder3)
            if (n.StartsWith("mirror_") || n.StartsWith("body_cabin_fixture_")) return "guong";
            if (n.StartsWith("body_hood") || n.StartsWith("decal_hood_") || n.StartsWith("decal_side_agvs")) return "capo";
            if (n.StartsWith("interior_steering") || n.StartsWith("interior_stalk_")) return "vo_lang";
            if (n.StartsWith("interior_gearlever")) return "can_so";
            if (n.StartsWith("interior_handbrake")) return "phanh_tay";
            if (n.StartsWith("interior_pedal_")) return "ban_dap";
            if (n == "interior_key" || n == "interior_ignition") return "chia_khoa";
            if (n.StartsWith("dash_")) return "bang_dong_ho";
            if (n.StartsWith("glass_") || n.StartsWith("body_cabin") || n.StartsWith("body_windshield") || n.StartsWith("body_rearwindow") ||
                n.StartsWith("body_frontwiper_cover") || n.StartsWith("body_rearwiper_cover") || n.StartsWith("decal_windshield_") || n.StartsWith("equip_fan")) return "cabin";
            return "than_xe";
        }

        /// <summary>
        /// Gắn <see cref="PlanarMirror"/> cho mesh có mặt gương (material M_F4D_Mirror, dùng shader AGVS/PlanarMirror).
        /// Mặt phẳng gương = trọng tâm và pháp tuyến (theo chiều mặt tam giác) của submesh gương, tính ở Editor
        /// vì mesh FBX không bật Read/Write. Gương chiếu hậu trong cabin có kính hai mặt → chỉ lấy các mặt quay về
        /// phía sau xe (−Z cục bộ, về phía người lái); mọi gương của F4D đều quay về phía sau.
        /// </summary>
        private static int SetupMirrors(IEnumerable<Renderer> renderers)
        {
            var count = 0;
            foreach (var r in renderers)
            {
                var index = System.Array.FindIndex(r.sharedMaterials, m => m != null && m.name == "M_F4D_Mirror");
                var mf = r.GetComponent<MeshFilter>();
                if (index < 0 || mf == null || mf.sharedMesh == null) continue;
                var v = mf.sharedMesh.vertices;
                var tri = mf.sharedMesh.GetTriangles(index);
                Vector3 normal = Vector3.zero, centre = Vector3.zero;
                var area = 0f;
                for (var i = 0; i < tri.Length; i += 3)
                {
                    var cross = Vector3.Cross(v[tri[i + 1]] - v[tri[i]], v[tri[i + 2]] - v[tri[i]]);
                    if (cross.z >= 0f) continue;
                    normal += cross;
                    centre += (v[tri[i]] + v[tri[i + 1]] + v[tri[i + 2]]) / 3f * cross.magnitude;
                    area += cross.magnitude;
                }
                if (area <= 0f) continue;
                r.gameObject.AddComponent<PlanarMirror>().Setup(index, centre / area, normal.normalized);
                count++;
            }
            return count;
        }

        /// <summary>Tìm theo tên ở mọi cấp con (FBX mới có nhóm Body/Interior/Dashboard…, Transform.Find chỉ xét con trực tiếp).</summary>
        private static Transform FindDeep(Transform root, string name) =>
            root.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == name);

        private static void AddPart(Renderer r, PartInfo info, bool cabinOnly, string lockedMessage)
        {
            if (lockedMessage != null)
            {
                var locked = r.gameObject.AddComponent<LockedControlInteractable>();
                locked.Setup(info, true);
                locked.SetMessage(lockedMessage);
            }
            else r.gameObject.AddComponent<PartInfoInteractable>().Setup(info, cabinOnly);
        }

        private static Light NewLight(Transform parent, string name, LightType type, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = parent.GetComponent<Renderer>() ? parent.GetComponent<Renderer>().bounds.center : parent.position;
            var l = go.AddComponent<Light>();
            l.type = type;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
            l.shadows = LightShadows.None;
            l.lightmapBakeType = LightmapBakeType.Realtime;
            l.enabled = false;
            return l;
        }

        private static Bounds LocalBounds(Renderer r, Transform space)
        {
            var b = r.bounds;
            var c = space.InverseTransformPoint(b.center);
            var s = space.InverseTransformVector(b.size);
            return new Bounds(c, new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z)));
        }

        private static void Count(Dictionary<string, int> d, string k) => d[k] = d.TryGetValue(k, out var v) ? v + 1 : 1;

        // ---------------------------------------------------------------- biển thông tin, người chơi

        private static void BuildInfoBoard(PartInfo overview)
        {
            var board = new GameObject("InfoBoard_TongQuan");
            board.transform.SetPositionAndRotation(new Vector3(18.5f, 0f, 4.2f), Quaternion.Euler(0f, 200f, 0f));
            var mat = AssetDatabase.LoadAssetAtPath<Material>(BoardMat);
            if (mat == null)
            {
                EnsureFolder(Path.GetDirectoryName(BoardMat));
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.08f, 0.09f, 0.1f) };
                AssetDatabase.CreateAsset(mat, BoardMat);
            }
            var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
            post.name = "Post"; post.transform.SetParent(board.transform, false);
            post.transform.localPosition = new Vector3(0, 0.7f, 0.05f); post.transform.localScale = new Vector3(0.12f, 1.4f, 0.12f);
            post.GetComponent<Renderer>().sharedMaterial = mat;
            var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "Panel"; panel.transform.SetParent(board.transform, false);
            panel.transform.localPosition = new Vector3(0, 1.65f, 0); panel.transform.localScale = new Vector3(1.8f, 1.1f, 0.06f);
            panel.GetComponent<Renderer>().sharedMaterial = mat;
            panel.AddComponent<InfoBoardInteractable>().Setup(overview, false);

            var canvasGo = new GameObject("Text", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(board.transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var rt = (RectTransform)canvasGo.transform;
            rt.sizeDelta = new Vector2(1700, 1000);
            rt.localScale = Vector3.one * 0.001f;
            rt.localPosition = new Vector3(0, 1.65f, -0.035f);
            var text = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            text.transform.SetParent(rt, false);
            ((RectTransform)text.transform).anchorMin = Vector2.zero;
            ((RectTransform)text.transform).anchorMax = Vector2.one;
            ((RectTransform)text.transform).sizeDelta = Vector2.zero;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 120;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = AGVS.UI.UiTheme.Foreground;
            text.supportRichText = true;
            text.text = $"<b>XE ĐẦU KÉO F4D</b>\n<size=80>Thông số chung</size>\n\n<size=70><color=#{ColorUtility.ToHtmlStringRGB(AGVS.UI.UiTheme.Accent)}>[E] Đọc thông tin</color></size>";
        }

        private static void BuildPlayer()
        {
            var player = new GameObject("Player");
            player.transform.SetPositionAndRotation(new Vector3(VehicleCenter.x, 0.05f, 3.5f), Quaternion.identity);
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = 0.35f; cc.center = new Vector3(0, 0.9f, 0); cc.stepOffset = 0.4f;
            var pivot = new GameObject("CameraPivot").transform;
            pivot.SetParent(player.transform, false);
            pivot.localPosition = new Vector3(0, 1.65f, 0);
            var cam = pivot.gameObject.AddComponent<Camera>();
            cam.fieldOfView = 70f; cam.nearClipPlane = 0.05f; cam.farClipPlane = 500f;
            pivot.gameObject.tag = "MainCamera";
            pivot.gameObject.AddComponent<AudioListener>();
            player.AddComponent<FirstPersonController>().Setup(pivot);
            player.AddComponent<PlayerInteractor>().Setup(cam);
        }

        // ---------------------------------------------------------------- tiện ích

        private static void AddToBuildSettings(string path)
        {
            var scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.Any(s => s.path == path)) return;
            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static void EnsureFolder(string path)
        {
            path = path.Replace('\\', '/');
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
