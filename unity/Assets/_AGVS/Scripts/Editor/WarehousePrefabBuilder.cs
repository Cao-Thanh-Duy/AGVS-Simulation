// WarehousePrefabBuilder.cs
// Dựng prefab chuẩn (Prefab Variant của FBX export) cho các asset lấy từ "Simulation stuffs".
// Menu: AGVS ▸ Dựng lại prefab kho hàng (Warehouse)
//
// Với mỗi FBX trong Assets/_AGVS/Art/Models/Warehouse:
//   1. Tìm prefab gốc cùng tên trong Assets/_AGVS/_SimStuffReference/Prefabs (chép tạm Prefabs + FBX
//      từ [Notes]/SourceMirror/Assets/Warehouse kèm .meta, chạy xong thì xoá).
//   2. Ghép cây object của FBX với prefab gốc (theo tên đã chuẩn hoá và thứ tự anh em).
//   3. Remap material nhúng của FBX sang đúng .mat mà prefab gốc dùng cho renderer đó.
//   4. Chép trạng thái (active, renderer enabled, shadow, layer, static) và component mà FBX không mang theo
//      (Light, Collider, Rigidbody...). Object chỉ có trong prefab gốc (đèn) được nhân bản sang.
//   5. Lưu thành Prefab Variant ở Assets/_AGVS/Prefabs/<Nhóm>/<tên>.prefab và so kích thước bounds với prefab gốc.
// Không cần project "Simulation stuffs".

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditorInternal;
using AGVS.Core;
using UnityEngine;

namespace AGVS.Editor
{
public static class WarehousePrefabBuilder
{
    public const string ModelsDir = "Assets/_AGVS/Art/Models/Warehouse";
    public const string ReferenceDir = "Assets/_AGVS/_SimStuffReference/Prefabs";
    public const string OutRoot = "Assets/_AGVS/Prefabs";

    static readonly Dictionary<string, string> Category = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        {"barrel","Environment/Warehouse/Props"},{"box_large","Environment/Warehouse/Props"},{"box_long_flat","Environment/Warehouse/Props"},{"box_med","Environment/Warehouse/Props"},
        {"box_wide_flat","Environment/Warehouse/Props"},{"coneBucket","Environment/Warehouse/Props"},{"coneLight","Environment/Warehouse/Props"},{"coneSmall","Environment/Warehouse/Props"},
        {"large_container","Environment/Warehouse/Props"},{"pallet","Environment/Warehouse/Props"},{"pallet_box_pack","Environment/Warehouse/Props"},{"pallet_boxes","Environment/Warehouse/Props"},
        {"plastic_container","Environment/Warehouse/Props"},
        {"barrier","Environment/Warehouse/Barriers"},{"cornerFence","Environment/Warehouse/Barriers"},{"steelBarrier","Environment/Warehouse/Barriers"},{"walkway_Fence","Environment/Warehouse/Barriers"},
        {"shelfLarge","Environment/Warehouse/Storage"},{"shelfLarge_GRP_01","Environment/Warehouse/Storage"},{"shelfLarge_GRP_02","Environment/Warehouse/Storage"},
        {"shelf_forklift","Environment/Warehouse/Storage"},{"shelf_forklift_GRP_01","Environment/Warehouse/Storage"},
        {"ceiling_GRP_type_01","Environment/Warehouse/Structure"},{"ceiling_GRP_type_02","Environment/Warehouse/Structure"},{"corner","Environment/Warehouse/Structure"},
        {"floor_TYPE_A_01","Environment/Warehouse/Structure"},{"floor_TYPE_B_01","Environment/Warehouse/Structure"},{"floor_TYPE_C_01","Environment/Warehouse/Structure"},
        {"poles_GRP","Environment/Warehouse/Structure"},{"wall_chargers_GRP","Environment/Warehouse/Structure"},{"wall_chargers_simple_GRP","Environment/Warehouse/Structure"},
        {"wall_door_GRP","Environment/Warehouse/Structure"},{"wall_door_stair_GRP","Environment/Warehouse/Structure"},{"wall_empty_small","Environment/Warehouse/Structure"},
        {"wall_gate_GRP","Environment/Warehouse/Structure"},{"wall_plain_GRP","Environment/Warehouse/Structure"},{"wall_plain_Type_B_GRP","Environment/Warehouse/Structure"},
        {"wall_type_A_sub_01","Environment/Warehouse/Structure"},{"wall_type_B_sub_01","Environment/Warehouse/Structure"},{"wall_type_C_sub_01","Environment/Warehouse/Structure"},
        {"truck_trailer","Environment/Warehouse/Vehicles"},{"Moto","Environment/Warehouse/Robots"},{"RobotManager","Environment/Warehouse/Robots"},
    };

    static readonly HashSet<Type> SkipCopy = new HashSet<Type> { typeof(Transform), typeof(MeshFilter), typeof(MeshRenderer), typeof(SkinnedMeshRenderer), typeof(LODGroup) };

    [MenuItem("AGVS/Dựng lại prefab kho hàng (Warehouse)")]
    public static void BuildAllMenu() => AgvsLog.Info("Editor", BuildAll());

    public static string BuildAll()
    {
        var sb = new StringBuilder();
        foreach (var path in Directory.GetFiles(ModelsDir, "*.fbx").Select(p => p.Replace('\\', '/')).OrderBy(p => p))
        {
            try { sb.AppendLine(Build(path)); }
            catch (Exception e) { sb.AppendLine($"LỖI {path}: {e.Message}"); }
        }
        AssetDatabase.SaveAssets();
        return sb.ToString();
    }

    public static string BaseName(string modelPath) => Regex.Replace(Path.GetFileNameWithoutExtension(modelPath), "_prefab$", "");

    public static string Build(string modelPath)
    {
        var log = new StringBuilder();
        var baseName = BaseName(modelPath);
        var refPath = FindReference(Path.GetFileNameWithoutExtension(modelPath));
        log.Append($"{baseName}: ");
        if (refPath == null) { log.Append("không có prefab gốc"); return log.ToString(); }

        var refRoot = PrefabUtility.LoadPrefabContents(refPath);
        try
        {
            // --- 1. remap material theo renderer khớp ---
            var imp0 = (ModelImporter)AssetImporter.GetAtPath(modelPath);
            var old = imp0.GetExternalObjectMap().Keys.Where(k => k.type == typeof(Material)).ToList();
            if (old.Count > 0) { foreach (var k in old) imp0.RemoveRemap(k); imp0.SaveAndReimport(); }
            var modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            var pairs = MatchTrees(modelAsset.transform, refRoot.transform);
            var importer = (ModelImporter)AssetImporter.GetAtPath(modelPath);
            var embeddedNames = AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<Material>().Select(m => m.name).ToList();
            var existing = importer.GetExternalObjectMap().Where(kv => kv.Key.type == typeof(Material)).ToDictionary(kv => kv.Key.name, kv => kv.Value as Material);
            var remap = new Dictionary<string, Material>();
            var conflicts = new HashSet<string>();
            foreach (var (n, r) in pairs)
            {
                var nr = n.GetComponent<Renderer>(); var rr = r.GetComponent<Renderer>();
                if (!nr || !rr) continue;
                var nm = nr.sharedMaterials; var rm = rr.sharedMaterials;
                for (int i = 0; i < Math.Min(nm.Length, rm.Length); i++)
                {
                    if (!nm[i] || !rm[i]) continue;
                    var target = Resolve(rm[i]);
                    var key = SourceName(nm[i], existing);
                    if (key == null) continue;
                    if (remap.TryGetValue(key, out var prev) && prev != target) conflicts.Add(key); else remap[key] = target;
                }
            }
            // dự phòng: khớp theo tên với material trong prefab gốc
            var refMats = refRoot.GetComponentsInChildren<Renderer>(true).SelectMany(r => r.sharedMaterials).Where(m => m).Select(Resolve).Distinct().ToList();
            foreach (var n in embeddedNames.Concat(existing.Keys).Distinct())
            {
                if (remap.ContainsKey(n)) continue;
                var k = Norm(n); var k2 = Regex.Replace(k, "_\\d+$", "");
                var hit = refMats.FirstOrDefault(m => Norm(m.name) == k) ?? refMats.FirstOrDefault(m => Norm(m.name) == k2);
                if (hit) remap[n] = hit;
            }
            foreach (var kv in remap) importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), kv.Key), kv.Value);
            importer.SaveAndReimport();
            var unmapped = AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<Material>().Select(m => m.name).ToList();

            // --- 2. dựng instance và chép trạng thái ---
            modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
            inst.name = baseName;
            try
            {
                pairs = MatchTrees(inst.transform, refRoot.transform);
                var matchedRef = new HashSet<Transform>(pairs.Select(p => p.Item2));
                int copiedComps = 0, copiedValues = 0, clonedObjs = 0, meshFromRef = 0, skippedScripts = 0;
                var unmatchedNames = new List<string>();
                foreach (var (n, r) in pairs)
                {
                    var ng = n.gameObject; var rg = r.gameObject;
                    ng.SetActive(rg.activeSelf);
                    ng.layer = rg.layer; ng.tag = rg.tag;
                    GameObjectUtility.SetStaticEditorFlags(ng, GameObjectUtility.GetStaticEditorFlags(rg));
                    var nr = ng.GetComponent<Renderer>(); var rr = rg.GetComponent<Renderer>();
                    if (nr && rr)
                    {
                        nr.enabled = rr.enabled;
                        nr.shadowCastingMode = rr.shadowCastingMode; nr.receiveShadows = rr.receiveShadows;
                        nr.lightProbeUsage = rr.lightProbeUsage; nr.reflectionProbeUsage = rr.reflectionProbeUsage;
                        nr.renderingLayerMask = rr.renderingLayerMask; nr.motionVectorGenerationMode = rr.motionVectorGenerationMode;
                        if (nr.sharedMaterials.Length == rr.sharedMaterials.Length && rr.sharedMaterials.All(m => m)) nr.sharedMaterials = rr.sharedMaterials.Select(Resolve).ToArray();
                    }
                    foreach (var c in rg.GetComponents<Component>())
                    {
                        if (c == null) { skippedScripts++; continue; }
                        if (SkipCopy.Contains(c.GetType())) continue;
                        if (c is MonoBehaviour mb && !IsKnownComponent(mb)) { skippedScripts++; continue; }
                        var same = ng.GetComponent(c.GetType());
                        if (same) { ComponentUtility.CopyComponent(c); ComponentUtility.PasteComponentValues(same); copiedValues++; if (same is MeshCollider smc) { var smf = ng.GetComponent<MeshFilter>(); smc.sharedMesh = smf ? smf.sharedMesh : null; } continue; }
                        ComponentUtility.CopyComponent(c);
                        ComponentUtility.PasteComponentAsNew(ng);
                        copiedComps++;
                        if (c is MeshCollider) { var mc = ng.GetComponents<MeshCollider>().Last(); var mf = ng.GetComponent<MeshFilter>(); mc.sharedMesh = mf ? mf.sharedMesh : null; }
                    }
                    // object con chỉ có trong prefab gốc (đèn, collider rời...)
                    foreach (Transform rc in r)
                    {
                        if (matchedRef.Contains(rc)) continue;
                        if (unmatchedNames.Count < 6)
                        {
                            var spare = n.Cast<Transform>().Where(x => !pairs.Any(p => p.Item1 == x)).Select(x => x.name);
                            unmatchedNames.Add($"{r.name}/{rc.name} (FBX còn: {string.Join(",", spare.Take(4))})");
                        }
                        var clone = UnityEngine.Object.Instantiate(rc.gameObject, n, false);
                        clone.name = rc.name;
                        if (PrefabUtility.IsPartOfAnyPrefab(clone)) PrefabUtility.UnpackPrefabInstance(clone, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                        foreach (var t in clone.GetComponentsInChildren<Transform>(true)) skippedScripts += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                        foreach (var mb in clone.GetComponentsInChildren<MonoBehaviour>(true).Where(m => !IsKnownComponent(m)).ToList()) { UnityEngine.Object.DestroyImmediate(mb); skippedScripts++; }
                        meshFromRef += clone.GetComponentsInChildren<MeshFilter>(true).Length;
                        clonedObjs++;
                    }
                }

                // --- 3. lưu prefab variant ---
                var cat = Category.TryGetValue(baseName, out var c2) ? c2 : "Environment/Warehouse/Other";
                var outDir = $"{OutRoot}/{cat}";
                Directory.CreateDirectory(outDir);
                var outPath = $"{outDir}/{baseName}.prefab";
                PrefabUtility.SaveAsPrefabAsset(inst, outPath);

                // --- 4. đối chiếu ---
                var refInst = UnityEngine.Object.Instantiate(refRoot);
                var bRef = VisibleBounds(refInst); var bNew = VisibleBounds(inst);
                int lRef = refInst.GetComponentsInChildren<Light>(true).Length, lNew = inst.GetComponentsInChildren<Light>(true).Length;
                int cRef = refInst.GetComponentsInChildren<Collider>(true).Length, cNew = inst.GetComponentsInChildren<Collider>(true).Length;
                int vRef = refInst.GetComponentsInChildren<Renderer>(false).Count(x => x.enabled), vNew = inst.GetComponentsInChildren<Renderer>(false).Count(x => x.enabled);
                UnityEngine.Object.DestroyImmediate(refInst);
                float dc = Vector3.Distance(bRef.center, bNew.center), ds = Vector3.Distance(bRef.size, bNew.size);
                bool ok = dc < 0.02f && ds < 0.02f && lRef == lNew && cRef == cNew && vRef == vNew;
                log.Append(ok ? "OK" : "KIỂM TRA");
                log.Append($" | {outPath} | khớp {pairs.Count} node, remap {remap.Count} mat");
                if (conflicts.Count > 0) log.Append($", mat trùng tên khác nhau: {string.Join(",", conflicts)}");
                if (unmapped.Count > 0) log.Append($", mat nhúng còn lại: {string.Join(",", unmapped)}");
                log.Append($" | renderer hiện {vNew}/{vRef}, light {lNew}/{lRef}, collider {cNew}/{cRef}, Δcenter {dc:F3} Δsize {ds:F3}");
                if (copiedComps + clonedObjs + copiedValues > 0) log.Append($" | thêm {copiedComps} component, chép giá trị {copiedValues} component, nhân bản {clonedObjs} object");
                if (meshFromRef > 0) log.Append($" | CẢNH BÁO {meshFromRef} mesh lấy từ prefab gốc");
                if (skippedScripts > 0) log.Append($" | bỏ {skippedScripts} script");
                if (unmatchedNames.Count > 0) log.Append(" | không khớp: " + string.Join("; ", unmatchedNames));
            }
            finally { UnityEngine.Object.DestroyImmediate(inst); }
        }
        finally { PrefabUtility.UnloadPrefabContents(refRoot); }
        return log.ToString();
    }

    // Dựng prefab variant cho FBX không có prefab gốc (vd. xe F4D, càng kéo).
    public static string BuildPlain(string modelPath, string category, string name)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(model);
        inst.name = name;
        var outDir = $"{OutRoot}/{category}";
        Directory.CreateDirectory(outDir);
        var outPath = $"{outDir}/{name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(inst, outPath);
        var b = VisibleBounds(inst);
        UnityEngine.Object.DestroyImmediate(inst);
        var emb = AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<Material>().Select(m => m.name).ToList();
        return $"{name}: OK | {outPath} | size {b.size} | mat nhúng còn lại: {(emb.Count == 0 ? "-" : string.Join(",", emb))}";
    }

    public const string FromSourceDir = "Assets/_AGVS/Art/Materials/Warehouse/_FromSourceFBX";

    // Material nhúng trong FBX gốc (nằm trong thư mục tham chiếu tạm) được tách ra thành .mat thật để không phụ thuộc vào FBX gốc.
    static Material Resolve(Material m)
    {
        if (!m || !IsReferenceAsset(m)) return m;
        var src = Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(m));
        var dir = $"{FromSourceDir}/{src}";
        var path = $"{dir}/{m.name}.mat";
        var existingMat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existingMat) return existingMat;
        Directory.CreateDirectory(dir);
        var copy = new Material(m) { name = m.name };
        AssetDatabase.CreateAsset(copy, path);
        return copy;
    }

    static bool IsReferenceAsset(UnityEngine.Object o) => AssetDatabase.GetAssetPath(o).StartsWith("Assets/_AGVS/_SimStuffReference/");

    static bool IsKnownComponent(MonoBehaviour mb)
    {
        var t = mb.GetType();
        return t.Namespace != null && (t.Namespace.StartsWith("UnityEngine") || t.Namespace.StartsWith("Unity."));
    }

    static string SourceName(Material m, Dictionary<string, Material> existing)
    {
        if (string.IsNullOrEmpty(AssetDatabase.GetAssetPath(m)) || AssetDatabase.GetAssetPath(m).EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) return m.name;
        var kv = existing.FirstOrDefault(e => e.Value == m);
        return kv.Key;
    }

    static string FindReference(string fileName)
    {
        return Directory.GetFiles(ReferenceDir, fileName + ".prefab", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')).FirstOrDefault();
    }

    public static string Norm(string s)
    {
        s = Regex.Replace(s.ToLowerInvariant(), "[^a-z0-9]+", "_").Trim('_');
        return s;
    }

    static string Key(string s) => Regex.Replace(Norm(s), "_\\d+$", "");
    static string KeyAll(string s) => Regex.Replace(Norm(s), @"(_\d+)+$", "");

    // Ghép hai cây: con cùng tên trước, sau đó cùng tên gốc (bỏ hậu tố số) theo thứ tự.
    static List<(Transform, Transform)> MatchTrees(Transform a, Transform b)
    {
        var result = new List<(Transform, Transform)> { (a, b) };
        var used = new HashSet<Transform>();
        var bKids = b.Cast<Transform>().ToList();
        foreach (Transform ac in a)
        {
            var hit = bKids.FirstOrDefault(x => !used.Contains(x) && x.name == ac.name)
                      ?? bKids.FirstOrDefault(x => !used.Contains(x) && Norm(x.name) == Norm(ac.name))
                      // exporter thêm hậu tố _1, _2... để tên duy nhất toàn file: bỏ đúng một hậu tố ở phía FBX
                      ?? bKids.FirstOrDefault(x => !used.Contains(x) && Norm(x.name) == Key(ac.name))
                      ?? bKids.FirstOrDefault(x => !used.Contains(x) && Key(x.name) == Key(ac.name))
                      ?? bKids.FirstOrDefault(x => !used.Contains(x) && KeyAll(x.name) == KeyAll(ac.name));
            if (hit == null) continue;
            used.Add(hit);
            result.AddRange(MatchTrees(ac, hit));
        }
        return result;
    }

    static Bounds VisibleBounds(GameObject go)
    {
        var rs = go.GetComponentsInChildren<Renderer>(false).Where(r => r.enabled && !(r is ParticleSystemRenderer)).ToList();
        if (rs.Count == 0) return new Bounds(go.transform.position, Vector3.zero);
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }
}
}
