using System;
using System.Collections.Generic;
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
using Object = UnityEngine.Object;

namespace AGVS.Editor
{
    /// <summary>
    /// Gắn tính năng tìm hiểu cấu tạo xe (khám phá tự do + xem 360°) vào cảnh tìm hiểu xe đã bố trí sẵn, KHÔNG dựng lại
    /// nhà xưởng. Dùng chung cho F16D, F4D và thiết bị kết nối (cần kéo đẩy, dolly — không cabin): mỗi đối tượng chỉ khác
    /// <see cref="VehicleExploreSpec"/> (danh mục bộ phận, chỗ ngồi, chữ trên UI). Chạy lại bao nhiêu lần cũng được: xoá phần đã gắn lần trước ([Explore] dưới xe,
    /// Systems/ExploreSystem, UI) rồi gắn lại; nội dung PartInfo đã sửa tay được giữ nguyên trừ khi chọn ghi đè.
    /// <para>Hierarchy của cảnh được xếp theo nhóm (thứ tự cố định):
    /// Environment (Structure, Props, Lighting + LookVolume) · Vehicle (xe) · Interactables (biển thông tin) · Player ·
    /// Systems (ExploreSystem: điều phối, camera 360°, làm sáng, ảnh bộ phận) · UI (EventSystem, ExploreUI = Canvas dựng sẵn).</para>
    /// </summary>
    internal static class VehicleExploreBuilder
    {
        private const string HighlightMaterialPath = "Assets/_AGVS/Art/Materials/Training/M_PartHighlight.mat";
        private const string DimMaterialPath = "Assets/_AGVS/Art/Materials/Training/M_PartDim.mat";
        private const string LogoPath = "Assets/_AGVS/Art/Textures/UI/T_AGVS_Logo_White.png";
        private const string IconPath = "Assets/_AGVS/Art/Textures/UI/T_AGVS_Icon.png";
        private const string LogoCompactPath = "Assets/_AGVS/Art/Textures/UI/T_AGVS_Logo_White_NoTagline.png";
        private const string WordmarkPath = "Assets/_AGVS/Art/Textures/UI/T_AGVS_Wordmark_White.png";
        private const string MouseLeftPath = "Assets/_AGVS/Art/Textures/UI/T_UI_Mouse_Left.png";
        private const string MouseRightPath = "Assets/_AGVS/Art/Textures/UI/T_UI_Mouse_Right.png";
        private const string MouseWheelPath = "Assets/_AGVS/Art/Textures/UI/T_UI_Mouse_Wheel.png";
        private const string MouseMovePath = "Assets/_AGVS/Art/Textures/UI/T_UI_Mouse_Move.png";
        private const string GeneratedUiFolder = "Assets/_AGVS/Art/Textures/UI/Generated";

        // nhóm gốc của Hierarchy, theo thứ tự hiển thị
        private const string GroupEnvironment = "Environment";
        private const string GroupVehicle = "Vehicle";
        private const string GroupInteractables = "Interactables";
        private const string GroupPlayer = "Player";
        private const string GroupSystems = "Systems";
        private const string GroupUI = "UI";

        public static bool ConfirmOverwrite(VehicleExploreSpec spec) => EditorUtility.DisplayDialog("Ghi đè nội dung bộ phận",
            $"Nội dung các PartInfo {spec.Code} (kể cả phần giảng viên đã sửa) sẽ bị thay bằng nội dung trong danh mục. Tiếp tục?", "Ghi đè", "Huỷ");

        public static void Build(VehicleExploreSpec spec, bool overwriteContent)
        {
            if (!OpenScene(spec.ScenePath)) return;
            ImportUiSprites();
            var highlight = EnsureHighlightMaterial();
            var infos = EnsurePartInfos(spec, overwriteContent, out var overview);

            var vehicle = FindVehicle(spec.Code);
            if (vehicle == null)
            {
                AgvsLog.Error("Editor", $"Không thấy xe '{spec.Code}' (gốc cảnh hoặc trong nhóm {GroupVehicle}) trong cảnh {spec.ScenePath}");
                return;
            }

            RemovePrevious(vehicle);
            OrganizeHierarchy(vehicle);
            if (spec.StripLegacyInteraction) StripLegacyInteraction(vehicle);
            spec.PrepareVehicle?.Invoke(vehicle.transform);
            var exploreRoot = new GameObject("[Explore]").transform;
            exploreRoot.SetParent(vehicle.transform, false);
            var partsRoot = new GameObject("Parts").transform;
            partsRoot.SetParent(exploreRoot, false);
            spec.AddDoors?.Invoke(vehicle.transform, exploreRoot);

            Transform seat = null, exit = null;
            if (spec.HasCabin)
            {
                seat = new GameObject("SeatAnchor").transform;
                seat.SetParent(exploreRoot, false);
                seat.localPosition = spec.SeatEyeLocal;
                exit = new GameObject("SeatExit").transform;
                exit.SetParent(exploreRoot, false);
                exit.localPosition = spec.SeatExitLocal;
                exit.localRotation = Quaternion.Euler(0f, spec.SeatExitYaw, 0f); // ra khỏi xe thì quay mặt vào xe
            }

            var parts = BuildParts(spec, vehicle.transform, partsRoot, infos);
            if (spec.HasCabin) ComputeCabinViewPoints(spec, vehicle.transform, parts);
            var (player, cam) = ConfigurePlayer(spec, vehicle.transform);
            RepointInfoBoard(spec, overview);
            BuildSystem(spec, vehicle.transform, parts, player, cam, highlight, seat, exit);
            TuneLighting(spec);
            SortGroups();
            AddToBuildSettings(spec.ScenePath);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            AgvsLog.Info("Editor", $"Đã gắn tìm hiểu xe {spec.Code}: {parts.Count} bộ phận ({parts.Count(p => p.Zone == PartZone.Exterior)} ngoại thất, {parts.Count(p => p.Zone == PartZone.Cabin)} cabin)");
        }

        // ------------------------------------------------------------------ cảnh
        private static bool OpenScene(string scenePath)
        {
            var active = SceneManager.GetActiveScene();
            if (active.path == scenePath) return true;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            return true;
        }

        private static GameObject FindVehicle(string code)
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.name == code) return root;
                if (root.name != GroupVehicle) continue;
                var v = root.transform.Find(code);
                if (v != null) return v.gameObject;
            }
            return null;
        }

        private static void RemovePrevious(GameObject vehicle)
        {
            var old = vehicle.transform.Find("[Explore]");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                // bản cũ để [ExploreSystem] ở gốc cảnh; TrainingUI cũ (của F4DTrainingSceneBuilder) không dùng nữa
                if (root.name == "[ExploreSystem]" || root.GetComponent<TrainingUI>() != null) { Object.DestroyImmediate(root); continue; }
                if (root.name == GroupSystems || root.name == GroupUI) Object.DestroyImmediate(root);
            }
            var look = FindDeepIn(GroupEnvironment, "LookVolume");
            if (look != null) Object.DestroyImmediate(look.gameObject);
        }

        /// <summary>Lấy (hoặc tạo) nhóm gốc rỗng ở toạ độ 0 — chỉ để gom object cho Hierarchy dễ đọc.</summary>
        private static Transform Group(string name)
        {
            var go = SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == name);
            if (go == null) go = new GameObject(name);
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            go.transform.localScale = Vector3.one;
            return go.transform;
        }

        private static Transform FindDeepIn(string rootName, string child)
        {
            var root = SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == rootName);
            return root == null ? null : root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == child);
        }

        /// <summary>Gom xe và biển thông tin (đang nằm rời ở gốc cảnh) vào nhóm; giữ nguyên vị trí thế giới.</summary>
        private static void OrganizeHierarchy(GameObject vehicle)
        {
            if (vehicle.transform.parent == null) vehicle.transform.SetParent(Group(GroupVehicle), true);
            foreach (var board in Object.FindObjectsByType<InfoBoardInteractable>(FindObjectsInactive.Include))
            {
                // biển là con sâu trong một object gốc (vd. InfoBoard_TongQuan) → chuyển cả object gốc đó
                var top = board.transform.root;
                if (top.name is GroupEnvironment or GroupInteractables or GroupVehicle) continue;
                top.SetParent(Group(GroupInteractables), true);
            }
        }

        private static void SortGroups()
        {
            var order = new[] { GroupEnvironment, GroupVehicle, GroupInteractables, GroupPlayer, GroupSystems, GroupUI };
            var i = 0;
            foreach (var name in order)
            {
                var go = SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == name);
                if (go != null) go.transform.SetSiblingIndex(i++);
            }
        }

        /// <summary>
        /// Gỡ tương tác kiểu cũ trên xe (TrainingUI): component *Interactable và collider gắn thẳng trên mesh. Collider
        /// mới của bộ phận nằm dưới [Explore]/Parts. Giữ F4DVehicleState (đèn xe, đèn báo đồng hồ), PlanarMirror.
        /// </summary>
        private static void StripLegacyInteraction(GameObject vehicle)
        {
            var interactables = vehicle.GetComponentsInChildren<Interactable>(true);
            foreach (var c in interactables) Object.DestroyImmediate(c);
            var colliders = vehicle.GetComponentsInChildren<Collider>(true);
            foreach (var c in colliders) Object.DestroyImmediate(c);
            if (interactables.Length + colliders.Length > 0)
                AgvsLog.Info("Editor", $"Gỡ tương tác cũ trên xe: {interactables.Length} interactable, {colliders.Length} collider");
        }

        internal static void AddToBuildSettings(string scenePath)
        {
            var scenes = EditorBuildSettings.scenes.ToList();
            if (scenes.Any(s => s.path == scenePath)) return;
            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        // ------------------------------------------------------------------ asset
        internal static void ImportUiSprites()
        {
            foreach (var path in new[] { LogoPath, IconPath, LogoCompactPath, MouseLeftPath, MouseRightPath, MouseWheelPath, MouseMovePath })
            {
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                if (importer.textureType == TextureImporterType.Sprite && importer.maxTextureSize == 1024) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = 1024;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }
        }

        internal static Material EnsureHighlightMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(HighlightMaterialPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("AGVS/PartHighlight")) { name = "M_PartHighlight" };
                AssetDatabase.CreateAsset(mat, HighlightMaterialPath);
            }
            // phủ nhẹ (8%) + viền rõ: đủ thấy bộ phận đang nhắm mà không đổi màu sơn/lốp
            mat.SetColor("_Color", new Color(1f, 0.6f, 0.28f, 1f));
            mat.SetFloat("_Fill", 0.08f);
            mat.SetFloat("_RimPower", 2.2f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        internal static Material EnsureDimMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(DimMaterialPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("AGVS/PartDim")) { name = "M_PartDim" };
                AssetDatabase.CreateAsset(mat, DimMaterialPath);
            }
            // xanh đen gần như đen; độ phủ do PartHighlighter điều khiển (_Intensity)
            mat.SetColor("_Color", new Color(0.015f, 0.02f, 0.03f, 1f));
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Dictionary<string, PartInfo> EnsurePartInfos(VehicleExploreSpec spec, bool overwrite, out PartInfo overview)
        {
            if (!AssetDatabase.IsValidFolder(spec.InfoFolder)) AssetDatabase.CreateFolder("Assets/_AGVS/ScriptableObjects/Training", spec.Code);
            var map = new Dictionary<string, PartInfo>();
            overview = EnsureInfo(spec, spec.Overview, overwrite);
            foreach (var e in spec.Entries) map[e.Id] = EnsureInfo(spec, e, overwrite);
            AssetDatabase.SaveAssets();
            return map;
        }

        private static PartInfo EnsureInfo(VehicleExploreSpec spec, ExploreCatalogEntry e, bool overwrite)
        {
            var path = $"{spec.InfoFolder}/PI_{spec.Code}_{e.Id}.asset";
            var info = AssetDatabase.LoadAssetAtPath<PartInfo>(path);
            var created = info == null;
            if (created)
            {
                info = ScriptableObject.CreateInstance<PartInfo>();
                AssetDatabase.CreateAsset(info, path);
            }
            if (created || overwrite)
            {
                var specs = new List<PartInfo.Spec>();
                if (e.Specs != null)
                    for (var i = 0; i < e.Specs.GetLength(0); i++) specs.Add(new PartInfo.Spec(e.Specs[i, 0], e.Specs[i, 1], e.Specs[i, 2]));
                info.InitFromCatalog(e.Id, e.Code, e.Title, e.Category, e.Summary, specs, e.Location, e.Usage, e.Inspection, e.Safety, e.Source);
                EditorUtility.SetDirty(info);
            }
            return info;
        }

        // ------------------------------------------------------------------ bộ phận
        private static List<VehiclePart> BuildParts(VehicleExploreSpec spec, Transform vehicle, Transform partsRoot, Dictionary<string, PartInfo> infos)
        {
            var all = vehicle.GetComponentsInChildren<Transform>(true).Where(t => !t.IsChildOf(partsRoot.parent)).ToList();
            var claimed = new Dictionary<Renderer, string>();
            var parts = new List<VehiclePart>();
            var eyeLocal = spec.SeatEyeLocal;

            foreach (var e in spec.Entries)
            {
                var go = new GameObject("Part_" + e.Id);
                go.transform.SetParent(partsRoot, false);
                var renderers = new List<Renderer>();
                var colliders = new List<Collider>();
                var anchors = new List<Vector3>();
                Bounds first = default;
                var firstSet = false;

                for (var pi = 0; pi < e.Pieces.Length; pi++)
                {
                    var pieceRenderers = new List<Renderer>();
                    foreach (var pattern in e.Pieces[pi])
                    foreach (var r in Match(all, pattern))
                    {
                        if (claimed.TryGetValue(r, out var owner))
                        {
                            if (owner != e.Id) AgvsLog.Warn("Editor", $"'{r.name}' đã thuộc bộ phận {owner}, bỏ khỏi {e.Id}");
                            continue;
                        }
                        claimed[r] = e.Id;
                        pieceRenderers.Add(r);
                    }
                    if (pieceRenderers.Count == 0)
                    {
                        AgvsLog.Warn("Editor", $"{e.Id}: cụm {pi + 1} không khớp object nào ({string.Join(", ", e.Pieces[pi])})");
                        continue;
                    }
                    var b = LocalBounds(vehicle, pieceRenderers);
                    var manual = e.PieceAnchors != null && pi < e.PieceAnchors.Length ? e.PieceAnchors[pi] : null;
                    if (manual != null && manual.Length > 0)
                    {
                        // mesh gộp nhiều chi tiết rời (vd. hai gương trước chung một mesh) → hộp bao rơi vào khoảng trống;
                        // dùng điểm neo đặt tay, cụm đại diện thu về quanh điểm đầu tiên
                        anchors.AddRange(manual);
                        if (!firstSet) { first = new Bounds(manual[0], Vector3.one * 0.4f); firstSet = true; }
                    }
                    else
                    {
                        if (!firstSet) { first = b; firstSet = true; }
                        var dir = e.Zone == PartZone.Cabin ? (eyeLocal - b.center) : OutDirection(spec, e, b.center);
                        anchors.Add(SurfacePoint(b, dir));
                    }
                    renderers.AddRange(pieceRenderers);
                    foreach (var r in pieceRenderers)
                    {
                        var col = AddCollider(go.transform, r);
                        if (col != null) colliders.Add(col);
                    }
                }
                if (!firstSet)
                {
                    AgvsLog.Warn("Editor", $"Bỏ bộ phận {e.Id}: không có mesh nào");
                    Object.DestroyImmediate(go);
                    continue;
                }

                // tâm / bán kính / hướng nhìn theo cụm đầu tiên (đại diện, vd. bánh trước trái)
                var radius = Mathf.Max(first.extents.magnitude, 0.04f);
                Vector3 view;
                float previewMax = 0f;
                if (e.Zone == PartZone.Cabin)
                {
                    view = (first.center - eyeLocal).normalized;
                    previewMax = Vector3.Distance(first.center, eyeLocal) + 0.02f;
                }
                else view = (-OutDirection(spec, e, first.center) + Vector3.down * 0.35f).normalized;
                // bộ phận nhỏ thắng bộ phận lớn khi cùng nằm dưới tia nhắm
                var priority = -Mathf.RoundToInt(radius * 1000f);

                var part = go.AddComponent<VehiclePart>();
                part.Setup(infos[e.Id], e.Zone, vehicle, renderers, colliders, anchors, first.center, radius, view, priority, e.EntersCabin, previewMax);
                if (e.Demos != null) part.SetDemos(e.Demos.Where(d => d != null).Select(d => BindDemo(e, d, all)).ToList());
                parts.Add(part);
            }
            ShareRelatedDemos(parts);
            return parts;
        }

        /// <summary>
        /// Demo của một bộ phận cũng hiện ở mọi bộ phận tham gia vào nó (vd. "Khởi động động cơ" của ổ khoá điện có ở cả cần
        /// số, phanh tay, đèn báo): bộ phận có chuyển động (trừ chuyển động chỉ đặt trạng thái), được tô sáng hoặc có nhãn
        /// trong demo thì nhận demo đó. Demo của chính bộ phận đứng trước, demo liên quan xếp sau theo thứ tự danh mục.
        /// </summary>
        private static void ShareRelatedDemos(List<VehiclePart> parts)
        {
            var own = parts.ToDictionary(p => p, p => p.Demos.Where(d => d != null && !d.IsEmpty).ToList());
            var rendererOwner = new Dictionary<Renderer, VehiclePart>();
            foreach (var p in parts)
            foreach (var r in p.Renderers)
                if (r != null) rendererOwner[r] = p;

            var shared = parts.ToDictionary(p => p, _ => new List<PartDemo>());
            foreach (var source in parts)
            foreach (var demo in own[source])
            {
                var targets = new HashSet<Transform>();
                foreach (var a in demo.AllActions())
                    if (a.Target != null && a.Highlights) targets.Add(a.Target);
                foreach (var h in demo.AllHighlights()) if (h.Target != null) targets.Add(h.Target);
                foreach (var l in demo.AllLabels()) if (l.Target != null) targets.Add(l.Target);
                var involved = new HashSet<VehiclePart>();
                foreach (var t in targets)
                foreach (var r in t.GetComponentsInChildren<Renderer>(true))
                    if (rendererOwner.TryGetValue(r, out var owner) && owner != source) involved.Add(owner);
                foreach (var p in involved)
                    if (!own[p].Any(d => d.Title == demo.Title) && !shared[p].Any(d => d.Title == demo.Title)) shared[p].Add(demo);
            }
            foreach (var p in parts)
                if (shared[p].Count > 0) p.SetDemos(own[p].Concat(shared[p]).ToList());
        }

        /// <summary>
        /// Gán object (theo tên trong FBX, đúng tên) cho mọi chuyển động + nhãn của demo. Tên sai thì cảnh báo và bỏ
        /// chuyển động đó lúc chạy (PartDemoPlayer bỏ qua object rỗng). Demo được sao chép sâu bằng JsonUtility để mỗi
        /// lần dựng không dùng chung object với danh mục tĩnh.
        /// </summary>
        private static PartDemo BindDemo(ExploreCatalogEntry e, PartDemo source, List<Transform> all)
        {
            var demo = JsonUtility.FromJson<PartDemo>(JsonUtility.ToJson(source));
            Transform Find(string name)
            {
                var t = all.FirstOrDefault(x => x.name == name);
                if (t == null) AgvsLog.Warn("Editor", $"{e.Id}: demo \"{demo.Title}\" không thấy object '{name}'");
                return t;
            }
            foreach (var a in demo.AllActions()) a.Bind(Find(a.TargetName));
            foreach (var l in demo.AllLabels()) l.Bind(Find(l.TargetName));
            foreach (var h in demo.AllHighlights()) h.Bind(Find(h.TargetName));
            return demo;
        }

        /// <summary>
        /// Bộ phận trong cabin: từ mắt người lái nhiều bộ phận bị che (màn EDM sau vô-lăng, bàn đạp dưới táp-lô). Dò quanh
        /// hướng nhìn từ mắt người lái (lệch ngang/dọc tới 45°) một điểm đặt camera gần bộ phận mà tia tới tâm bộ phận không
        /// vướng bộ phận khác; không tìm được thì dùng mắt người lái. Camera 360° (cabin) và ảnh xem trước dùng điểm này.
        /// </summary>
        private static void ComputeCabinViewPoints(VehicleExploreSpec spec, Transform vehicle, List<VehiclePart> parts)
        {
            Physics.SyncTransforms();
            var eye = vehicle.TransformPoint(spec.SeatEyeLocal);
            var backfaces = Physics.queriesHitBackfaces;
            Physics.queriesHitBackfaces = true;
            foreach (var part in parts.Where(p => p.Zone == PartZone.Cabin))
            {
                var best = FindClearViewPoint(spec.CabinInterior, vehicle, part, eye) ?? eye;
                part.SetViewPoint(vehicle.InverseTransformPoint(best));
            }
            Physics.queriesHitBackfaces = backfaces;
        }

        private static Vector3? FindClearViewPoint(Bounds cabinInterior, Transform vehicle, VehiclePart part, Vector3 eye)
        {
            var center = part.Center;
            var baseDir = (center - eye).normalized;
            var right = Vector3.Cross(Vector3.up, baseDir).normalized;
            var dist = Mathf.Clamp(part.Radius * 3.2f, 0.3f, 0.65f);
            foreach (var pitch in new[] { 0f, -15f, 15f, -30f, -45f })
            foreach (var yaw in new[] { 0f, 15f, -15f, 30f, -30f, 45f, -45f, 60f, -60f })
            {
                var dir = Quaternion.AngleAxis(yaw, Vector3.up) * Quaternion.AngleAxis(pitch, right) * baseDir;
                var pos = center - dir * dist;
                if (!cabinInterior.Contains(vehicle.InverseTransformPoint(pos))) continue; // không đưa camera ra khỏi cabin
                if (LineIsClear(pos, center, part)) return pos;
            }
            return null;
        }

        private static bool LineIsClear(Vector3 from, Vector3 to, VehiclePart part)
        {
            var dir = to - from;
            // vướng bộ phận khác ở sát đích (< 6 cm) thì bỏ qua: hộp va chạm của công tắc bên cạnh thường bao lấy đích
            var length = dir.magnitude;
            foreach (var hit in Physics.RaycastAll(from, dir / length, length, ~0, QueryTriggerInteraction.Ignore))
                if (hit.distance < length - 0.06f && hit.collider.GetComponentInParent<VehiclePart>() != part) return false;
            return true;
        }

        /// <summary>"=Tên": đúng object; "Tiền tố*": mọi object có tên bắt đầu bằng tiền tố; "Tên": object và các con.</summary>
        private static IEnumerable<Renderer> Match(List<Transform> all, string pattern)
        {
            if (pattern.StartsWith("="))
            {
                var name = pattern.Substring(1);
                return all.Where(t => t.name == name).Select(t => t.GetComponent<Renderer>()).Where(r => r != null);
            }
            if (pattern.EndsWith("*"))
            {
                var prefix = pattern.TrimEnd('*');
                return all.Where(t => t.name.StartsWith(prefix, StringComparison.Ordinal)).Select(t => t.GetComponent<Renderer>()).Where(r => r != null);
            }
            return all.Where(t => t.name == pattern).SelectMany(t => t.GetComponentsInChildren<Renderer>(true));
        }

        private static Bounds LocalBounds(Transform vehicle, List<Renderer> renderers)
        {
            var b = new Bounds();
            var init = false;
            foreach (var r in renderers)
            {
                var wb = r.bounds;
                for (var i = 0; i < 8; i++)
                {
                    var corner = wb.center + Vector3.Scale(wb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var p = vehicle.InverseTransformPoint(corner);
                    if (!init) { b = new Bounds(p, Vector3.zero); init = true; }
                    else b.Encapsulate(p);
                }
            }
            return b;
        }

        private static Vector3 OutDirection(VehicleExploreSpec spec, ExploreCatalogEntry e, Vector3 center)
        {
            if (e.Out.HasValue) return e.Out.Value.normalized;
            var d = center - spec.VehicleLocalCenter;
            d.y *= 0.35f;
            return d.sqrMagnitude < 1e-4f ? Vector3.up : d.normalized;
        }

        /// <summary>Điểm trên mặt hộp bao theo hướng dir tính từ tâm (chỗ đặt chấm, không chìm vào trong bộ phận).</summary>
        private static Vector3 SurfacePoint(Bounds b, Vector3 dir)
        {
            dir = dir.sqrMagnitude < 1e-6f ? Vector3.up : dir.normalized;
            var t = float.MaxValue;
            for (var i = 0; i < 3; i++)
                if (Mathf.Abs(dir[i]) > 1e-4f) t = Mathf.Min(t, b.extents[i] / Mathf.Abs(dir[i]));
            if (t == float.MaxValue) t = 0f;
            return b.center + dir * t;
        }

        private static Collider AddCollider(Transform parent, Renderer r)
        {
            var filter = r.GetComponent<MeshFilter>();
            var mesh = filter != null ? filter.sharedMesh : null;
            if (mesh == null || mesh.vertexCount < 3) return null;
            var go = new GameObject("Col_" + r.name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation);
            go.transform.localScale = Vector3.Scale(r.transform.lossyScale, InverseScale(parent.lossyScale));
            // Hộp bao cho: chi tiết nhỏ (≤ 35 cm — công tắc, bu-lông, đèn: dễ nhắm trúng) và mesh lưu ở tỉ lệ rất nhỏ rồi
            // scale lên (vd. bánh xe: mesh ~5 cm × scale 10 — PhysX làm sạch mất tam giác nên MeshCollider rỗng).
            // Còn lại MeshCollider bám đúng hình: hộp bao của vật lớn/lõm (ghế, thân, cửa) phình ra che vật khác.
            var size = r.bounds.size;
            var meshSize = mesh.bounds.size;
            var maxSize = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
            var tinyMesh = Mathf.Max(meshSize.x, Mathf.Max(meshSize.y, meshSize.z)) < 0.12f && maxSize > 0.3f;
            // vật mảnh dài (cần gạt mưa, dải đèn, thanh, bu-lông dài) khó nhắm trúng mesh → hộp bao
            var slender = Mathf.Min(size.x, Mathf.Min(size.y, size.z)) < 0.1f && maxSize <= 2.5f;
            if (maxSize <= 0.35f || tinyMesh || slender)
            {
                var scale = go.transform.lossyScale;
                if (scale.x < 0f || scale.y < 0f || scale.z < 0f)
                {
                    // object lật gương (scale âm): BoxCollider không nhận scale âm → hộp theo bao thế giới, không xoay
                    go.transform.SetPositionAndRotation(r.bounds.center, parent.rotation);
                    go.transform.localScale = Vector3.one;
                    var worldBox = go.AddComponent<BoxCollider>();
                    worldBox.size = Vector3.Max(parent.InverseTransformVector(r.bounds.size).Abs(), Vector3.one * 0.02f);
                    return worldBox;
                }
                var box = go.AddComponent<BoxCollider>();
                var b = mesh.bounds;
                // mặt phẳng mỏng (nhãn dán, kính) vẫn có độ dày tối thiểu 2 cm để tia bắt được
                var min = new Vector3(0.02f / Mathf.Max(Mathf.Abs(scale.x), 1e-4f), 0.02f / Mathf.Max(Mathf.Abs(scale.y), 1e-4f), 0.02f / Mathf.Max(Mathf.Abs(scale.z), 1e-4f));
                box.center = b.center;
                box.size = Vector3.Max(b.size, min);
                return box;
            }
            var col = go.AddComponent<MeshCollider>();
            col.sharedMesh = mesh;
            return col;
        }

        private static Vector3 InverseScale(Vector3 s) => new(1f / s.x, 1f / s.y, 1f / s.z);

        private static Vector3 Abs(this Vector3 v) => new(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

        // ------------------------------------------------------------------ người chơi / camera
        private static (FirstPersonController, Camera) ConfigurePlayer(VehicleExploreSpec spec, Transform vehicle)
        {
            var player = Object.FindAnyObjectByType<FirstPersonController>();
            if (player == null) throw new InvalidOperationException("Cảnh chưa có Player (FirstPersonController)");
            var old = player.GetComponent<PlayerInteractor>();
            if (old != null) Object.DestroyImmediate(old);
            // tốc độ đi bộ thật (~1,8 m/s), chạy 3,6 m/s; mắt người lớn 1,65 m
            player.Configure(1.8f, 3.6f, 1.65f, false);
            player.transform.position = vehicle.TransformPoint(spec.PlayerStartLocal);
            var look = vehicle.TransformPoint(spec.PlayerLookLocal) - player.transform.position;
            look.y = 0f;
            player.transform.rotation = Quaternion.LookRotation(look);
            EditorUtility.SetDirty(player);

            var cam = player.GetComponentInChildren<Camera>();
            cam.fieldOfView = 62f;
            cam.nearClipPlane = 0.03f;
            cam.farClipPlane = 300f;
            EnableUrpPostProcessing(cam);
            EditorUtility.SetDirty(cam);
            return (player, cam);
        }

        /// <summary>Bật hậu kỳ (tonemapping, bloom của Global Volume) + khử răng cưa SMAA cho camera — không cần tham chiếu URP.</summary>
        internal static void EnableUrpPostProcessing(Camera cam)
        {
            var type = Type.GetType("UnityEngine.Rendering.Universal.UniversalAdditionalCameraData, Unity.RenderPipelines.Universal.Runtime");
            if (type == null) return;
            var data = cam.GetComponent(type);
            if (data == null) data = cam.gameObject.AddComponent(type);
            var so = new SerializedObject(data);
            so.FindProperty("m_RenderPostProcessing").boolValue = true;
            var aa = so.FindProperty("m_Antialiasing");
            if (aa != null) aa.intValue = 2; // SMAA
            var q = so.FindProperty("m_AntialiasingQuality");
            if (q != null) q.intValue = 2; // cao
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void RepointInfoBoard(VehicleExploreSpec spec, PartInfo overview)
        {
            foreach (var board in Object.FindObjectsByType<InfoBoardInteractable>(FindObjectsInactive.Include))
            {
                var so = new SerializedObject(board);
                so.FindProperty("_info").objectReferenceValue = overview;
                so.ApplyModifiedPropertiesWithoutUndo();
                // chữ trên biển (uGUI Text do F4DTrainingSceneBuilder tạo)
                foreach (var c in board.transform.parent.GetComponentsInChildren<Component>(true))
                {
                    if (c == null || c.GetType().Name != "Text") continue;
                    var t = new SerializedObject(c);
                    var p = t.FindProperty("m_Text");
                    if (p == null || !p.stringValue.Contains(spec.BoardTextMatch)) continue;
                    p.stringValue = spec.BoardText;
                    t.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        private static void BuildSystem(VehicleExploreSpec spec, Transform vehicle, List<VehiclePart> parts, FirstPersonController player, Camera cam,
            Material highlight, Transform seat, Transform exit)
        {
            var root = new GameObject("ExploreSystem");
            root.transform.SetParent(Group(GroupSystems), false);
            var orbit = root.AddComponent<OrbitCameraController>();
            var highlighter = root.AddComponent<PartHighlighter>();
            highlighter.Setup(highlight);
            highlighter.SetupDemo(EnsureDimMaterial());
            var preview = root.AddComponent<PartPreviewRenderer>();
            var ui = BuildUI(spec);
            var controller = root.AddComponent<ExploreController>();
            controller.Setup(cam, player, orbit, highlighter, preview, ui, vehicle, parts, seat, exit);
            // "Xem hoạt động" chỉ cần khi có bộ phận khai báo demo
            if (parts.Any(p => p.HasDemo))
            {
                var demo = root.AddComponent<PartDemoPlayer>();
                demo.Setup(highlighter);
                controller.SetupDemo(demo);
            }
            var so = new SerializedObject(controller);
            so.FindProperty("_vehicleLocalCenter").vector3Value = spec.OrbitLocalCenter;
            so.FindProperty("_orbitDistance").floatValue = spec.OrbitDistance;
            so.ApplyModifiedPropertiesWithoutUndo();
            foreach (var c in root.GetComponentsInChildren<Component>(true)) EditorUtility.SetDirty(c);
        }

        /// <summary>
        /// Nhóm UI: EventSystem + ExploreUI (Canvas) với toàn bộ giao diện tĩnh dựng sẵn — thấy/chỉnh được trong Hierarchy
        /// và Game view khi chưa Play. Các bảng (thẻ, chi tiết, tạm dừng, màn chọn chế độ) để tắt: bật ô active để xem.
        /// </summary>
        private static ExploreUI BuildUI(VehicleExploreSpec spec)
        {
            var group = Group(GroupUI);
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            es.transform.SetParent(group, false);

            var uiGo = new GameObject("ExploreUI", typeof(RectTransform));
            uiGo.transform.SetParent(group, false);
            var ui = uiGo.AddComponent<ExploreUI>();
            ui.Setup(AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath), spec.UiTitle, spec.UiSubtitle);
            ui.SetSubject(spec.HasCabin, spec.Noun);
            RebuildUI(ui);
            return ui;
        }

        /// <summary>
        /// Dựng lại giao diện tìm hiểu xe đã có trong cảnh theo code hiện tại (giữ tên xe, chế độ cabin đã lưu): nạp lại
        /// font, icon, logo rồi Build(). Dùng khi đổi bố cục UI mà không chạy lại cả builder.
        /// </summary>
        internal static void RebuildUI(ExploreUI ui)
        {
            var uiGo = ui.gameObject;
            ui.SetIcons(AssetDatabase.LoadAssetAtPath<Sprite>(LogoCompactPath), AssetDatabase.LoadAssetAtPath<Sprite>(MouseLeftPath),
                AssetDatabase.LoadAssetAtPath<Sprite>(MouseRightPath), AssetDatabase.LoadAssetAtPath<Sprite>(MouseWheelPath),
                AssetDatabase.LoadAssetAtPath<Sprite>(MouseMovePath), UiMouseSpriteAssetBuilder.Ensure());
            var fonts = UiFontAssetBuilder.Ensure();
            ui.SetFonts(fonts.regular, fonts.semibold, fonts.bold);
            ui.SetIconSet(UiIconSetBuilder.Ensure());
            ui.SetBrandMarks(AssetDatabase.LoadAssetAtPath<Sprite>(IconPath), AssetDatabase.LoadAssetAtPath<Sprite>(WordmarkPath));
            // sprite UI vẽ bằng code phải thành asset thì cảnh mới lưu được tham chiếu
            UiSprites.Persist = PersistSprite;
            try { ui.Build(); }
            finally { UiSprites.Persist = null; }
            foreach (var c in uiGo.GetComponentsInChildren<Component>(true)) EditorUtility.SetDirty(c);
        }

        internal static Sprite PersistSprite(string key, Sprite temp)
        {
            var path = $"{GeneratedUiFolder}/T_UI_{key.Replace('.', 'p')}.png";
            var existing = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (existing != null) return existing;

            System.IO.Directory.CreateDirectory(GeneratedUiFolder);
            System.IO.File.WriteAllBytes(path, temp.texture.EncodeToPNG());
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.spriteBorder = temp.border; // 9-slice
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed; // ảnh nhỏ, nén làm nhoè mép bo góc
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect; // bắt buộc cho Image.Type.Sliced
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // ------------------------------------------------------------------ ánh sáng
        /// <summary>
        /// Chỉnh hình ảnh riêng cho cảnh tìm hiểu xe (giá trị cố định nên chạy lại không cộng dồn). Profile hậu kỳ chung
        /// (Assets/Settings/Global Volume Profile) dùng cho nhiều cảnh nên KHÔNG sửa; thêm một Volume ưu tiên cao hơn
        /// với profile riêng: giảm phơi sáng/bloom (xưởng tường trắng + nền bóng bị cháy sáng), tăng tương phản nhẹ,
        /// thêm vignette để mắt tập trung vào xe.
        /// </summary>
        private static void TuneLighting(VehicleExploreSpec spec)
        {
            RenderSettings.ambientIntensity = 1.0f;
            RenderSettings.reflectionIntensity = 0.85f;

            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(spec.LookProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, spec.LookProfilePath);
            }
            var color = Get<ColorAdjustments>(profile);
            color.postExposure.Override(-0.2f);
            color.contrast.Override(16f);
            color.saturation.Override(8f);
            var bloom = Get<Bloom>(profile);
            bloom.threshold.Override(1.05f);
            bloom.intensity.Override(0.3f);
            bloom.dirtIntensity.Override(0f);
            var vignette = Get<Vignette>(profile);
            vignette.intensity.Override(0.26f);
            vignette.smoothness.Override(0.5f);
            vignette.color.Override(Color.black);
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            // Volume hậu kỳ thuộc về ánh sáng của cảnh → Environment/Lighting (không có thì để thẳng trong Environment)
            var lighting = FindDeepIn(GroupEnvironment, "Lighting");
            var go = new GameObject("LookVolume");
            go.transform.SetParent(lighting != null ? lighting : Group(GroupEnvironment), false);
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            volume.sharedProfile = profile;
        }

        private static T Get<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (!profile.TryGet<T>(out var c))
            {
                c = profile.Add<T>(false); // false: chỉ ghi đè đúng các thông số đặt bên dưới
                c.name = typeof(T).Name;
                AssetDatabase.AddObjectToAsset(c, profile);
            }
            return c;
        }
    }
}
