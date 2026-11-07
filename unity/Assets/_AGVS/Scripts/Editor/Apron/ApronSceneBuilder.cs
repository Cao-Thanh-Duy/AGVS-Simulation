using System.Collections.Generic;
using System.IO;
using AGVS.Core;
using AGVS.Scenarios.Apron;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Dựng sân đỗ TSN từ asset bố cục <see cref="ApronLayout"/> (MAP-01): cảnh chính + 3 cảnh con
    /// <c>Apron_TSN_Logic</c> (vùng / điểm / tuyến + <see cref="ApronMap"/>), <c>Apron_TSN_Ground</c> (mặt bằng khối thô),
    /// <c>Apron_TSN_Buildings</c> (tàu bay, nhà ga, ống lồng: <see cref="ApronAirportModels"/>). Chạy lại là sinh lại hoàn toàn phần do builder
    /// quản lý (gốc <c>[Generated]</c>); đồ người khác đặt thêm ngoài gốc đó được giữ nguyên.
    /// </summary>
    internal static class ApronSceneBuilder
    {
        public const string LayoutPath = "Assets/_AGVS/ScriptableObjects/Config/Apron/AL_TSN_T1.asset";
        private const string SceneDir = "Assets/_AGVS/Scenes/Apron/TSN", PartsDir = SceneDir + "/Parts";
        private static string ScenePath(string name) => name == Main ? $"{SceneDir}/{name}.unity" : $"{PartsDir}/{name}.unity";
        private const string MeshDir = "Assets/_AGVS/Art/Models/Apron/Generated";
        private const string MatDir = "Assets/_AGVS/Art/Materials/Apron/Blockout";
        private const string Generated = "[Generated]";
        private const float TerminalApronDepth = 20f;

        public const string Main = "Apron_TSN", Logic = "Apron_TSN_Logic", Ground = "Apron_TSN_Ground", Buildings = "Apron_TSN_Buildings",
            Lighting = "Apron_TSN_Lighting", Props = "Apron_TSN_Props", Scenery = "Apron_TSN_Scenery";

        public static readonly string[] Layers = { "Ground", "Aircraft", "Vehicle", "Person", "Obstacle", "Building", "Zone" };

        [MenuItem("AGVS/Map/Dựng sân đỗ TSN (từ asset bố cục)")]
        public static void BuildMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
        }

        [MenuItem("AGVS/Map/Chọn asset bố cục sân đỗ TSN")]
        public static void SelectLayout()
        {
            Selection.activeObject = EnsureLayout();
            EditorGUIUtility.PingObject(Selection.activeObject);
        }

        public static void Build()
        {
            var layout = EnsureLayout();
            var errors = layout.Validate();
            if (errors.Count > 0)
            {
                Debug.LogError("[AGVS/Map] Bố cục lỗi, không dựng:\n- " + string.Join("\n- ", errors));
                return;
            }
            EnsureLayers();
            Directory.CreateDirectory(PartsDir);
            Directory.CreateDirectory(MeshDir);
            Directory.CreateDirectory(MatDir);

            var main = OpenOrCreate(Main, OpenSceneMode.Single);
            BuildMain(main);
            var logic = OpenOrCreate(Logic, OpenSceneMode.Additive);
            var zones = BuildLogic(logic, layout);
            var ground = OpenOrCreate(Ground, OpenSceneMode.Additive);
            BuildGround(ground, layout);
            var buildings = OpenOrCreate(Buildings, OpenSceneMode.Additive);
            BuildBuildings(buildings, layout);

            var lightingScene = OpenOrCreate(Lighting, OpenSceneMode.Additive);
            ApronLightingBuilder.Build(Root(lightingScene), layout);

            var propsScene = OpenOrCreate(Props, OpenSceneMode.Additive);
            var propsRoot = Root(propsScene);
            ApronSigns.Build(propsRoot, layout);
            ApronDetails.Build(propsRoot, layout);
            ApronServiceVehicles.Build(propsRoot, layout);
            var scenery = OpenOrCreate(Scenery, OpenSceneMode.Additive);
            ApronScenery.Build(Root(scenery), layout);
            SceneManager.SetActiveScene(main);

            foreach (var s in new[] { main, logic, ground, buildings, lightingScene, propsScene, scenery }) EditorSceneManager.SaveScene(s);
            foreach (var n in new[] { Main, Logic, Ground, Buildings, Lighting, Props, Scenery }) VehicleExploreBuilder.AddToBuildSettings(ScenePath(n));
            SceneManager.SetActiveScene(main);
            AgvsLog.Info("Map", $"Đã dựng sân đỗ TSN: {layout.stands.Count} stand, {layout.roads.Count} đường, {zones} vùng, " +
                                $"{layout.points.Count} điểm, {layout.routes.Count} tuyến");
        }

        // ------------------------------------------------------------------ asset + layer
        public static ApronLayout EnsureLayout()
        {
            var layout = AssetDatabase.LoadAssetAtPath<ApronLayout>(LayoutPath);
            if (layout != null)
            {
                if (ApronLayoutDefaults.Upgrade(layout))
                {
                    EditorUtility.SetDirty(layout);
                    AssetDatabase.SaveAssets();
                }
                return layout;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(LayoutPath)!);
            layout = ScriptableObject.CreateInstance<ApronLayout>();
            ApronLayoutDefaults.Fill(layout);
            AssetDatabase.CreateAsset(layout, LayoutPath);
            AssetDatabase.SaveAssets();
            return layout;
        }

        /// <summary>Thêm layer va chạm còn thiếu vào TagManager (ô trống từ 8 trở đi), không đổi layer đã có.</summary>
        public static void EnsureLayers()
        {
            var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tm.FindProperty("layers");
            foreach (var name in Layers)
            {
                var exists = false;
                for (var i = 0; i < layers.arraySize; i++)
                    if (layers.GetArrayElementAtIndex(i).stringValue == name) exists = true;
                if (exists) continue;
                for (var i = 8; i < layers.arraySize; i++)
                {
                    var p = layers.GetArrayElementAtIndex(i);
                    if (!string.IsNullOrEmpty(p.stringValue)) continue;
                    p.stringValue = name;
                    break;
                }
            }
            tm.ApplyModifiedProperties();
        }

        private static int Layer(string name) => Mathf.Max(0, LayerMask.NameToLayer(name));

        private static Scene OpenOrCreate(string name, OpenSceneMode mode)
        {
            var path = ScenePath(name);
            if (File.Exists(path)) return EditorSceneManager.OpenScene(path, mode);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, mode == OpenSceneMode.Single ? NewSceneMode.Single : NewSceneMode.Additive);
            EditorSceneManager.SaveScene(scene, path);
            return scene;
        }

        /// <summary>Xoá rồi tạo lại gốc [Generated] của cảnh — chỉ phần builder quản lý.</summary>
        private static Transform Root(Scene scene, string name = Generated)
        {
            foreach (var go in scene.GetRootGameObjects())
                if (go.name == name) Object.DestroyImmediate(go);
            var root = new GameObject(name);
            SceneManager.MoveGameObjectToScene(root, scene);
            return root.transform;
        }

        private static Transform Child(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        // ------------------------------------------------------------------ cảnh chính
        private static void BuildMain(Scene scene)
        {
            var root = Root(scene);
            var camGo = new GameObject("FlyCamera", typeof(Camera), typeof(AudioListener), typeof(ApronFlyCamera));
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(root, false);
            var cam = camGo.GetComponent<Camera>();
            cam.farClipPlane = 4000f;
            cam.nearClipPlane = 0.1f;
            cam.fieldOfView = 60f;
            VehicleExploreBuilder.EnableUrpPostProcessing(cam);
            var views = new[]
            {
                (new Vector3(250f, 160f, 60f), new Vector3(45f, 0f, 0f)),     // 1: toàn cảnh từ phía nam
                (new Vector3(60f, 6f, 175f), new Vector3(8f, 0f, 0f)),        // 2: đứng ở bãi GSE nhìn qua chỗ cắt X1
                (new Vector3(240f, 4f, 238f), new Vector3(10f, 0f, 0f)),      // 3: đường công vụ nhìn stand 14
                (new Vector3(250f, 700f, 150f), new Vector3(90f, 0f, 0f)),    // 4: nhìn thẳng từ trên (bản đồ)
            };
            var fly = camGo.GetComponent<ApronFlyCamera>();
            fly.SetViews(System.Array.ConvertAll(views, v => v.Item1), System.Array.ConvertAll(views, v => v.Item2));
            camGo.transform.SetPositionAndRotation(views[0].Item1, Quaternion.Euler(views[0].Item2));

            var weather = new GameObject("Weather", typeof(ApronWeather));
            weather.transform.SetParent(root, false);

            var set = new GameObject("SceneSet", typeof(ApronSceneSet));
            set.transform.SetParent(root, false);
            set.GetComponent<ApronSceneSet>().Setup(new List<string> { Lighting, Logic, Ground, Buildings, Props, Scenery });
        }

        // ------------------------------------------------------------------ logic
        private static int BuildLogic(Scene scene, ApronLayout l)
        {
            var root = Root(scene);
            var zonesRoot = Child(root, "Zones");
            var markersRoot = Child(root, "Markers");
            var routesRoot = Child(root, "Routes");
            var zones = new List<ApronZone>();
            var markers = new List<ApronMarker>();
            var routes = new List<ApronRoute>();
            var left = new List<Vector2>();
            var right = new List<Vector2>();

            ApronZone Zone(string id, ZoneKind kind, List<Vector2> poly, float speed, VehicleMask v, string owner)
            {
                var go = new GameObject($"Zone_{id}") { layer = Layer("Zone") };
                go.transform.SetParent(zonesRoot, false);
                var z = go.AddComponent<ApronZone>();
                z.Setup(id, kind, poly, speed, v, owner);
                zones.Add(z);
                return z;
            }

            ApronMarker Marker(string id, MarkerKind kind, Vector2 pos, float heading, string owner)
            {
                var go = new GameObject($"Marker_{id}");
                go.transform.SetParent(markersRoot, false);
                go.transform.SetPositionAndRotation(ApronGeometry.ToWorld(pos), Quaternion.Euler(0f, heading, 0f));
                var m = go.AddComponent<ApronMarker>();
                m.Setup(id, kind, owner);
                markers.Add(m);
                return m;
            }

            foreach (var a in l.areas)
            {
                var kind = a.kind switch
                {
                    AreaKind.GsePark => ZoneKind.GsePark,
                    AreaKind.Baggage => ZoneKind.Baggage,
                    AreaKind.ApronConcrete => ZoneKind.Apron,
                    _ => ZoneKind.Forbidden,
                };
                Zone(a.id, kind, new List<Vector2>(a.polygon), a.speedLimitKmh, a.vehicles, a.id);
            }

            foreach (var r in l.roads)
            {
                if (r.kind == RoadKind.Runway || r.kind == RoadKind.Taxiway) continue; // vùng nền: ngoài mọi vùng = cấm
                ApronGeometry.Ribbon(r.points, r.width, left, right);
                var poly = new List<Vector2>(left);
                for (var i = right.Count - 1; i >= 0; i--) poly.Add(right[i]);
                var kind = r.kind == RoadKind.Taxilane ? ZoneKind.Taxilane : ZoneKind.ServiceRoad;
                Zone(r.id, kind, poly, r.speedLimitKmh, r.vehicles, r.id);
            }

            foreach (var s in l.stands)
            {
                var spec = l.Spec(s.aircraft);
                Zone($"ERA-{s.id}", ZoneKind.Era, ApronGeometry.EraOf(s, spec), l.eraSpeedKmh, VehicleMask.All, s.id);
                var wp = ApronGeometry.WaitPointOf(s, l.waitPointDistance);
                Zone($"WAIT-{s.id}", ZoneKind.WaitPoint, ApronGeometry.Rect(wp, s.headingDeg, 3f, 2f), l.eraSpeedKmh, VehicleMask.F16D, s.id);
                // xe kéo đẩy đỗ chờ quay mũi về phía tàu bay
                Marker($"WAIT-{s.id}", MarkerKind.WaitPoint, wp, s.headingDeg + 180f, s.id);
                Marker($"NOSEGEAR-{s.id}", MarkerKind.NoseGear, ApronGeometry.NoseGearOf(s, spec), s.headingDeg, s.id);
                Marker($"STOP-NOSE-{s.id}", MarkerKind.Stop, s.nose, s.headingDeg, s.id);
            }

            foreach (var c in l.crossings)
            {
                var f = ApronGeometry.Forward(c.headingDeg);
                for (var side = -1; side <= 1; side += 2)
                {
                    var p = c.center + f * (c.stopOffset * side);
                    var tag = side < 0 ? "N" : "S";
                    Zone($"{c.id}-STOP-{tag}", ZoneKind.CrossingStop, ApronGeometry.Rect(p, c.headingDeg, c.width, 2f), 5f, VehicleMask.All, c.id);
                    // hướng dừng: quay mặt về phía đường lăn
                    Marker($"{c.id}-STOP-{tag}", MarkerKind.Stop, p, c.headingDeg + (side < 0 ? 0f : 180f), c.id);
                }
            }

            foreach (var p in l.points) Marker(p.id, p.kind, p.position, p.headingDeg, null);

            foreach (var r in l.routes)
            {
                var go = new GameObject($"Route_{r.id}");
                go.transform.SetParent(routesRoot, false);
                var route = go.AddComponent<ApronRoute>();
                route.Setup(r.id, r.description, new List<Vector2>(r.points), r.corridorWidth);
                routes.Add(route);
                if (r.id.StartsWith("PB-")) Marker($"{r.id}-LIMIT", MarkerKind.PushbackLimit, r.points[^1],
                    Mathf.Atan2(r.points[^1].x - r.points[^2].x, r.points[^1].y - r.points[^2].y) * Mathf.Rad2Deg, r.id);
            }

            var mapGo = new GameObject("ApronMap", typeof(ApronMap));
            mapGo.transform.SetParent(root, false);
            mapGo.GetComponent<ApronMap>().Setup(l, zones, markers, routes);
            return zones.Count;
        }

        // ------------------------------------------------------------------ mặt bằng khối thô
        private static void BuildGround(Scene scene, ApronLayout l)
        {
            var root = Root(scene);
            var left = new List<Vector2>();
            var right = new List<Vector2>();

            // nền cỏ + collider mặt đất duy nhất (một box lớn, rẻ hơn MeshCollider của từng mảnh)
            var grass = Quad(root, "Grass", new Vector2(250f, 0f), l.groundSize, -0.02f, ApronSurfaceMaterials.Get(ApronSurfaceMaterials.Surface.Grass));
            grass.layer = Layer("Ground");
            var col = grass.AddComponent<BoxCollider>();
            col.size = new Vector3(l.groundSize.x, 0.2f, l.groundSize.y);
            col.center = new Vector3(0f, -0.1f, 0f);

            foreach (var a in l.areas)
            {
                var (surface, y) = a.kind switch
                {
                    AreaKind.GsePark => (ApronSurfaceMaterials.Surface.GsePark, 0.023f),
                    AreaKind.Baggage => (ApronSurfaceMaterials.Surface.Baggage, 0.023f),
                    AreaKind.Grass => (ApronSurfaceMaterials.Surface.Grass, 0.0f),
                    _ => (ApronSurfaceMaterials.Surface.Concrete, 0.02f),
                };
                var go = MeshObject(root, $"Area_{a.id}", PolygonMesh(a.polygon, y), ApronSurfaceMaterials.Get(surface), $"Area_{a.id}");
                go.layer = Layer("Ground");
            }

            // tầng trệt nhà ga lùi vào so với mép mái: lót bê tông dưới mái để không lộ cỏ, không tính vào vùng xe chạy
            var underRoof = Quad(root, "Concrete_UnderTerminal", new Vector2(255f, l.terminalFrontZ + TerminalApronDepth * 0.5f), new Vector2(640f, TerminalApronDepth), 0.02f,
                ApronSurfaceMaterials.Get(ApronSurfaceMaterials.Surface.Concrete));
            underRoof.layer = Layer("Ground");

            foreach (var r in l.roads)
            {
                var (surface, y) = r.kind switch
                {
                    RoadKind.ServiceRoad or RoadKind.Connector => (ApronSurfaceMaterials.Surface.Asphalt, 0.032f),
                    RoadKind.Runway => (ApronSurfaceMaterials.Surface.Runway, 0.026f),
                    _ => (ApronSurfaceMaterials.Surface.Taxiway, 0.026f),
                };
                ApronGeometry.Ribbon(r.points, r.width, left, right);
                var go = MeshObject(root, $"Road_{r.id}", RibbonMesh(left, right, y), ApronSurfaceMaterials.Get(surface), $"Road_{r.id}");
                go.layer = Layer("Ground");
            }

            // vạch sơn (MAP-03): toàn bộ sinh từ bố cục, gộp mỗi màu một mesh
            var marks = ApronMarkings.Build(l, Child(root, "Markings"));
            AgvsLog.Info("Map", $"Vạch sơn: {marks.LineCount} đoạn vạch, {marks.TextCount} chữ");
        }

        // ------------------------------------------------------------------ tàu bay + nhà ga
        private static void BuildBuildings(Scene scene, ApronLayout l)
        {
            var root = Root(scene);
            ApronAirportModels.Build(root, l);
            // đài kiểm soát phía sau nhà ga, nhà chứa máy bay phía tây sân đỗ, cửa quay về sân đỗ
            ApronServiceVehicles.PlaceBuilding(root, "Apron_ControlTower", new Vector3(97f, 0f, 475f), 180f);
            ApronServiceVehicles.PlaceBuilding(root, "Apron_Hangar", new Vector3(-170f, 0f, 300f), 90f);
            ApronServiceVehicles.PlaceBuilding(root, "Apron_Hangar", new Vector3(-285f, 0f, 300f), 90f);
            ApronServiceVehicles.PlaceBuilding(root, "Apron_Hangar", new Vector3(735f, 0f, 400f), 180f); // khu hàng hoá sau khu hành lý
        }

        // ------------------------------------------------------------------ mesh + material
        private static GameObject Box(Transform parent, string name, Vector3 localPos, Vector3 size, Material mat, string layer)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.layer = Layer(layer);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = size;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject Quad(Transform parent, string name, Vector2 center, Vector2 size, float y, Material mat)
        {
            var h = size * 0.5f;
            var poly = new List<Vector2> { center + new Vector2(-h.x, -h.y), center + new Vector2(-h.x, h.y), center + new Vector2(h.x, h.y), center + new Vector2(h.x, -h.y) };
            var go = MeshObject(parent, name, PolygonMesh(poly, y), mat, name);
            return go;
        }

        private static GameObject MeshObject(Transform parent, string name, Mesh mesh, Material mat, string assetName)
        {
            mesh.name = assetName;
            var path = $"{MeshDir}/{assetName}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                // ghi vào asset cũ để giữ GUID (cảnh khác có thể tham chiếu)
                existing.Clear();
                EditorUtility.CopySerialized(mesh, existing);
                mesh = existing;
            }
            else AssetDatabase.CreateAsset(mesh, path);
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            go.isStatic = true;
            return go;
        }

        private static Material Mat(string name, Color color)
        {
            var path = $"{MatDir}/M_Blockout_{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = $"M_Blockout_{name}" };
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Smoothness", 0.15f);
            m.enableInstancing = true;
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        /// <summary>Đa giác phẳng (cắt tai — đúng cả đa giác lõm), UV theo mét để texture MAP-02 lặp đúng tỉ lệ.</summary>
        public static Mesh PolygonMesh(IReadOnlyList<Vector2> poly, float y)
        {
            var verts = new List<Vector3>();
            var uv = new List<Vector2>();
            foreach (var p in poly)
            {
                verts.Add(new Vector3(p.x, y, p.y));
                uv.Add(p);
            }
            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(Triangulate(poly), 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Mesh RibbonMesh(List<Vector2> left, List<Vector2> right, float y)
        {
            var verts = new List<Vector3>();
            var uv = new List<Vector2>();
            var tris = new List<int>();
            var along = 0f;
            for (var i = 0; i < left.Count; i++)
            {
                if (i > 0) along += Vector2.Distance((left[i] + right[i]) * 0.5f, (left[i - 1] + right[i - 1]) * 0.5f);
                var w = Vector2.Distance(left[i], right[i]);
                verts.Add(new Vector3(left[i].x, y, left[i].y));
                verts.Add(new Vector3(right[i].x, y, right[i].y));
                uv.Add(new Vector2(0f, along));
                uv.Add(new Vector2(w, along));
                if (i == 0) continue;
                var b = i * 2;
                tris.AddRange(new[] { b - 2, b, b - 1, b - 1, b, b + 1 });
            }
            var mesh = new Mesh();
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            // ribbon có thể bị lật mặt nếu điểm đi theo chiều ngược → luôn cho pháp tuyến hướng lên
            var n = mesh.normals;
            if (n.Length > 0 && n[0].y < 0f)
            {
                for (var i = 0; i < tris.Count; i += 3) (tris[i + 1], tris[i + 2]) = (tris[i + 2], tris[i + 1]);
                mesh.SetTriangles(tris, 0);
                mesh.RecalculateNormals();
            }
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Viền khép kín của đa giác (vạch ERA).</summary>
        public static Mesh OutlineMesh(List<Vector2> poly, float width, float y)
        {
            var closed = new List<Vector2>(poly) { poly[0], poly[1] };
            var left = new List<Vector2>();
            var right = new List<Vector2>();
            ApronGeometry.Ribbon(closed, width, left, right);
            left.RemoveAt(0);
            right.RemoveAt(0);
            return RibbonMesh(left, right, y);
        }

        /// <summary>Cắt tai đa giác đơn (không tự cắt) → chỉ số tam giác, mặt hướng lên +Y.</summary>
        public static int[] Triangulate(IReadOnlyList<Vector2> poly)
        {
            var n = poly.Count;
            var idx = new List<int>();
            for (var i = 0; i < n; i++) idx.Add(i);
            var area = 0f;
            for (int i = 0, j = n - 1; i < n; j = i++) area += poly[j].x * poly[i].y - poly[i].x * poly[j].y;
            if (area < 0f) idx.Reverse(); // về chiều ngược kim đồng hồ trên mặt (x, z)
            var tris = new List<int>();
            var guard = 0;
            while (idx.Count > 3 && guard++ < 10000)
            {
                var cut = false;
                for (var i = 0; i < idx.Count; i++)
                {
                    int a = idx[(i + idx.Count - 1) % idx.Count], b = idx[i], c = idx[(i + 1) % idx.Count];
                    var cross = (poly[b].x - poly[a].x) * (poly[c].y - poly[a].y) - (poly[b].y - poly[a].y) * (poly[c].x - poly[a].x);
                    if (cross <= 0f) continue;
                    var inside = false;
                    foreach (var k in idx)
                    {
                        if (k == a || k == b || k == c) continue;
                        if (ApronGeometry.Contains(new[] { poly[a], poly[b], poly[c] }, poly[k])) { inside = true; break; }
                    }
                    if (inside) continue;
                    // (x, z) ngược kim đồng hồ nhìn từ trên → đảo thứ tự để Unity (tay trái) thấy mặt hướng lên
                    tris.AddRange(new[] { a, c, b });
                    idx.RemoveAt(i);
                    cut = true;
                    break;
                }
                if (!cut) break;
            }
            if (idx.Count == 3) tris.AddRange(new[] { idx[0], idx[2], idx[1] });
            return tris.ToArray();
        }
    }
}
