using System.Collections.Generic;
using System.IO;
using AGVS.Scenarios.Apron;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Xe / thiết bị phục vụ mặt đất đỗ làm cảnh nền (MAP-04 phần 2). Xe thang, băng chuyền hành lý, xe nâng container (ULD),
    /// xe nguồn điện (GPU), xe tra nhiên liệu, xe buýt sân đỗ, đài kiểm soát, nhà chứa máy bay: FBX trong <c>Art/Models/Apron/GSE</c>
    /// (script <c>AGVS_Model_3D/Environment/ApronGSE/02_Blender/build_apron_gse.py</c>), dùng chung 1 atlas + 1 material nên mỗi xe
    /// 1 draw call. Mỗi xe có LODGroup, collider hộp layer Obstacle. F4D / dolly / cần kéo dùng prefab có sẵn, gỡ script.
    /// Xoá prefab <c>PF_Svc_*</c> rồi dựng lại khi xuất lại FBX.
    /// </summary>
    internal static class ApronServiceVehicles
    {
        private const string PrefabDir = "Assets/_AGVS/Prefabs/Environment/Apron/Vehicles";
        private const string MeshDir = "Assets/_AGVS/Art/Models/Apron/Generated/Vehicles";
        private const string MatDir = "Assets/_AGVS/Art/Materials/Apron/Vehicles";
        private const string ModelDir = "Assets/_AGVS/Art/Models/Apron/GSE";
        private const string AtlasDir = "Assets/_AGVS/Art/Textures/Apron/GSE";

        public static int Build(Transform root, ApronLayout l)
        {
            Directory.CreateDirectory(PrefabDir);
            Directory.CreateDirectory(MeshDir);
            Directory.CreateDirectory(MatDir);
            var group = new GameObject("ServiceVehicles").transform;
            group.SetParent(root, false);
            var layer = Mathf.Max(0, LayerMask.NameToLayer("Obstacle"));
            foreach (var v in l.serviceVehicles)
            {
                var prefab = Prefab(v.kind);
                if (prefab == null) continue;
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                go.name = $"{v.kind}_{v.id}";
                go.transform.SetParent(group, false);
                go.transform.SetPositionAndRotation(new Vector3(v.position.x, 0f, v.position.y), Quaternion.Euler(0f, v.headingDeg, 0f));
                foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
                ApronSigns.Batch(go);
            }
            return l.serviceVehicles.Count;
        }

        /// <summary>Tạo các prefab xe còn thiếu (không đặt vào cảnh); trả về số prefab tạo được.</summary>
        public static int EnsurePrefabs()
        {
            Directory.CreateDirectory(PrefabDir);
            Directory.CreateDirectory(MeshDir);
            Directory.CreateDirectory(MatDir);
            var n = 0;
            foreach (ServiceVehicleKind k in System.Enum.GetValues(typeof(ServiceVehicleKind)))
            {
                try { if (Prefab(k) != null) n++; }
                catch (System.Exception e) { Debug.LogError($"[AGVS/Map] Prefab xe {k}: {e}"); }
            }
            return n;
        }

        // ------------------------------------------------------------------ prefab
        private static GameObject Prefab(ServiceVehicleKind kind)
        {
            var path = $"{PrefabDir}/PF_Svc_{kind}.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;
            GameObject root;
            switch (kind)
            {
                case ServiceVehicleKind.F4D: root = Wrap("Assets/_AGVS/Prefabs/Vehicles/F4D.prefab", kind.ToString(), true); break;
                case ServiceVehicleKind.Dolly: root = Wrap("Assets/_AGVS/Prefabs/Equipment/Dolly.prefab", kind.ToString(), false); break;
                case ServiceVehicleKind.Towbar: root = Wrap("Assets/_AGVS/Prefabs/Equipment/Towbar.prefab", kind.ToString(), false); break;
                default: root = Model($"Svc_{kind}"); break;
            }
            if (root == null) return null;
            root.name = $"PF_Svc_{kind}";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        /// <summary>Bọc prefab có sẵn: bản tĩnh (gỡ script), thêm LOD (khối hộp thay thế ở xa) và collider hộp.</summary>
        private static GameObject Wrap(string sourcePath, string name, bool proxy)
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath);
            if (src == null) { Debug.LogWarning($"[AGVS/Map] Thiếu prefab {sourcePath}"); return null; }
            var root = new GameObject(name);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(src);
            PrefabUtility.UnpackPrefabInstance(model, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            model.name = "Model";
            model.transform.SetParent(root.transform, false);
            foreach (var mb in model.GetComponentsInChildren<MonoBehaviour>(true)) Object.DestroyImmediate(mb);
            foreach (var c in model.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
            foreach (var li in model.GetComponentsInChildren<Light>(true)) Object.DestroyImmediate(li);
            // gộp hàng trăm renderer của model gốc thành 1 renderer nhiều submesh (theo vật liệu): xe nền chỉ tốn vài draw call
            var renderers = new Renderer[] { Merge(model, name) };
            var b = BoundsOf(renderers);
            var local = new Bounds(root.transform.InverseTransformPoint(b.center), b.size);
            var lod = root.AddComponent<LODGroup>();
            if (proxy)
            {
                var box = Box(root.transform, "Proxy", local, Mat("Body_Yellow", new Color(0.9f, 0.75f, 0.1f), 0.4f));
                lod.SetLODs(new[] { new LOD(0.06f, renderers), new LOD(0.01f, new[] { box }) });
            }
            else lod.SetLODs(new[] { new LOD(0.01f, renderers) });
            lod.RecalculateBounds(); // không gọi thì LODGroup dùng kích thước mặc định 1 m → tính sai % màn hình
            var col = root.AddComponent<BoxCollider>();
            col.center = local.center;
            col.size = local.size;
            return root;
        }

        private static Renderer Merge(GameObject model, string name)
        {
            var groups = new Dictionary<Material, List<CombineInstance>>();
            var order = new List<Material>();
            foreach (var mr in model.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mf = mr.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null) continue;
                var mats = mr.sharedMaterials;
                for (var i = 0; i < mf.sharedMesh.subMeshCount; i++)
                {
                    var mat = mats[Mathf.Min(i, mats.Length - 1)];
                    if (mat == null) continue;
                    if (!groups.TryGetValue(mat, out var list)) { list = new List<CombineInstance>(); groups[mat] = list; order.Add(mat); }
                    list.Add(new CombineInstance { mesh = mf.sharedMesh, subMeshIndex = i, transform = mr.transform.localToWorldMatrix });
                }
            }
            var subs = new List<CombineInstance>();
            foreach (var mat in order)
            {
                var sub = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                sub.CombineMeshes(groups[mat].ToArray(), true, true);
                subs.Add(new CombineInstance { mesh = sub, transform = Matrix4x4.identity });
            }
            var merged = new Mesh { name = $"Svc_{name}", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            merged.CombineMeshes(subs.ToArray(), false, false);
            merged.RecalculateBounds();
            AssetDatabase.CreateAsset(merged, $"{MeshDir}/Svc_{name}.asset");
            for (var i = model.transform.childCount - 1; i >= 0; i--) Object.DestroyImmediate(model.transform.GetChild(i).gameObject);
            foreach (var c in model.GetComponents<Component>()) if (!(c is Transform)) Object.DestroyImmediate(c);
            model.AddComponent<MeshFilter>().sharedMesh = merged;
            var r = model.AddComponent<MeshRenderer>();
            r.sharedMaterials = order.ToArray();
            return r;
        }

        // ------------------------------------------------------------------ model từ Blender
        /// <summary>Đặt công trình dùng chung atlas (đài kiểm soát, nhà chứa máy bay) vào cảnh.</summary>
        public static void PlaceBuilding(Transform root, string name, Vector3 position, float heading)
        {
            var path = $"{PrefabDir}/PF_{name}.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Directory.CreateDirectory(PrefabDir);
                var built = Model(name);
                built.name = $"PF_{name}";
                prefab = PrefabUtility.SaveAsPrefabAsset(built, path);
                Object.DestroyImmediate(built);
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.name = name;
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, heading, 0f));
            var layer = Mathf.Max(0, LayerMask.NameToLayer("Building"));
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
            ApronSigns.Batch(go);
        }

        private static GameObject Model(string name)
        {
            var path = $"{ModelDir}/{name}.fbx";
            var importer = (ModelImporter)AssetImporter.GetAtPath(path);
            importer.importNormals = ModelImporterNormals.Calculate;
            importer.normalSmoothingAngle = 35f;
            importer.bakeAxisConversion = true;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.SaveAndReimport();
            var root = new GameObject(name);
            var model = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path), root.transform);
            model.name = "Model";
            model.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); // đầu xe trong Blender là -Y, ra Unity thành -Z
            Object.DestroyImmediate(model.GetComponent<LODGroup>()); // Unity tự tạo khi tên có đuôi _LOD<n>
            var near = model.transform.Find($"{name}_LOD0").GetComponent<MeshRenderer>();
            var far = model.transform.Find($"{name}_LOD1").GetComponent<MeshRenderer>();
            near.sharedMaterial = far.sharedMaterial = AtlasMaterial();
            var lod = root.AddComponent<LODGroup>();
            lod.SetLODs(new[] { new LOD(0.08f, new Renderer[] { near }), new LOD(0.006f, new Renderer[] { far }) });
            lod.RecalculateBounds();
            var b = near.GetComponent<MeshFilter>().sharedMesh.bounds;
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(-b.center.x, b.center.y, -b.center.z);
            col.size = b.size;
            return root;
        }

        private static Material AtlasMaterial()
        {
            var path = $"{MatDir}/M_Apron_GSE.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            var baseMap = $"{AtlasDir}/T_Apron_GSE_Atlas.png";
            var normalMap = $"{AtlasDir}/T_Apron_GSE_Atlas_N.png";
            var ti = (TextureImporter)AssetImporter.GetAtPath(normalMap);
            ti.textureType = TextureImporterType.NormalMap;
            ti.maxTextureSize = 2048;
            ti.SaveAndReimport();
            ti = (TextureImporter)AssetImporter.GetAtPath(baseMap);
            ti.maxTextureSize = 4096;
            ti.anisoLevel = 4;
            ti.SaveAndReimport();
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "M_Apron_GSE", enableInstancing = true };
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(baseMap));
            m.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(normalMap));
            m.EnableKeyword("_NORMALMAP");
            // kênh alpha của atlas là độ bóng từng ô: kính bóng, cao su mờ
            m.SetFloat("_Smoothness", 1f);
            m.SetFloat("_SmoothnessTextureChannel", 1f);
            m.EnableKeyword("_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A");
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        private static Renderer Box(Transform parent, string name, Bounds b, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<BoxCollider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = b.center;
            go.transform.localScale = b.size;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return mr;
        }

        private static Bounds BoundsOf(Renderer[] rs)
        {
            var b = rs.Length > 0 ? rs[0].bounds : new Bounds(Vector3.zero, Vector3.one);
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        private static readonly Dictionary<string, Material> Cache = new();

        private static Material Mat(string name, Color c, float smooth)
        {
            var path = $"{MatDir}/M_Svc_{name}.mat";
            if (Cache.TryGetValue(path, out var cached) && cached != null) return cached;
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = $"M_Svc_{name}", enableInstancing = true };
                m.SetColor("_BaseColor", c);
                m.SetFloat("_Smoothness", smooth);
                AssetDatabase.CreateAsset(m, path);
            }
            Cache[path] = m;
            return m;
        }
    }
}
