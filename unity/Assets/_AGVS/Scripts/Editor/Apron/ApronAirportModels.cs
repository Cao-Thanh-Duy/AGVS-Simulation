using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AGVS.Scenarios.Apron;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Đặt tàu bay, nhà ga, ống lồng thật vào <c>Apron_TSN_Buildings</c> từ FBX chung <c>Vietjet_Airport_Scene</c>
    /// (<see cref="VietjetAirportPreviewBuilder"/>). Chỉ lấy 3 phần này: mặt đất và vạch sơn của FBX trùng với phần sinh từ
    /// <see cref="ApronLayout"/> nên bỏ. Mỗi phần gộp theo vật liệu thành 1 renderer có LODGroup, lưu thành prefab
    /// <c>PF_Apron_*</c>; đổi FBX hoặc <c>terminalFrontZ</c> thì xoá prefab để sinh lại.
    /// </summary>
    internal static class ApronAirportModels
    {
        private const string PrefabDir = "Assets/_AGVS/Prefabs/Environment/Apron/Airport";
        private const string MeshDir = "Assets/_AGVS/Art/Models/Apron/Generated/Airport";
        private const string AircraftPath = PrefabDir + "/PF_Apron_Aircraft_A320.prefab";
        private const string TerminalPath = PrefabDir + "/PF_Apron_Terminal.prefab";
        private const string JetBridgePath = PrefabDir + "/PF_Apron_JetBridge.prefab";
        private const float CorridorOverlap = 2f; // cắm hành lang vào mặt nhà ga để không hở khe
        private static readonly Vector3 DoorFromNose = new(-2.3f, 0f, -6f); // cửa trước bên trái, tính từ mũi tàu

        // Thân trong FBX dài hơn; đưa về đúng A320 (Airbus: dài 37,57 m, cao 11,76 m) bằng cách bỏ 2 đoạn thân thẳng, toạ độ tính từ mũi tàu.
        private const string GearPath = "Assets/_AGVS/Art/Models/Vietjet_Airport/NoseGear_A320.fbx";
        // Chữ hãng được cắt liền vào mặt thân từ z −18,5 tới −34,6 nên 2 đoạn cắt phải nằm ngoài dải đó.
        private const float CutFrontStart = -8.48f, CutFrontEnd = -14.3f; // trước cánh, gồm cửa thừa (z −13,06…−14,12)
        private const float CutRearStart = -34.75f, CutRearEnd = -35.75f; // sau dòng chữ, trước cửa sau
        private const float ExtraDoorStart = -23.93f, ExtraDoorEnd = -25.06f; // cửa thừa trên cánh, A320 không có
        private const float CutFront = CutFrontStart - CutFrontEnd, CutTotal = CutFront + CutRearStart - CutRearEnd;
        private const float HeightScale = 11.76f / 11.98f;
        // Khoảng cách 2 càng A320 là 12,64 m: 2 đoạn cắt tránh chữ hãng nên cánh, động cơ, càng chính phải dời thêm về sau.
        private const float WingShift = 1.34f, WingZoneStart = -14.3f, WingZoneEnd = -31f;
        private const float NoseTyre = 0.762f, MainTyre = 1.168f; // lốp 30x8.8R15 và 46x17R20
        private const float NoseGearFromNose = 5.07f;
        private static readonly Vector3 GearAxle = new(0.0125f, 0.345f, -0.002f); // tâm trục bánh trong NoseGear_A320.fbx
        private const float GearTyre = 0.678f; // đường kính lốp trong NoseGear_A320.fbx
        private const string GearGroup = "NoseGear";

        public static void Build(Transform root, ApronLayout l)
        {
            EnsurePrefabs(l);
            var contact = l.stands.Where(s => s.contact).ToArray(); // stand xa nằm ngoài mặt nhà ga
            var minX = contact.Min(s => s.nose.x);
            var maxX = contact.Max(s => s.nose.x);
            Place(TerminalPath, root, "Terminal_T1", new Vector3((minX + maxX) * 0.5f, 0f, l.terminalFrontZ), 0f, "Building");
            foreach (var s in l.stands)
            {
                var nose = ApronGeometry.ToWorld(s.nose);
                if (s.occupied) Place(AircraftPath, root, $"Aircraft_{s.id}", nose, s.headingDeg, "Aircraft");
                if (s.contact) Place(JetBridgePath, root, $"JetBridge_{s.id}", nose, s.headingDeg, "Building");
            }
        }

        private static void Place(string path, Transform root, string name, Vector3 position, float heading, string layer)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            go.name = name;
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, heading, 0f));
            var index = Mathf.Max(0, LayerMask.NameToLayer(layer));
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = index;
            ApronSigns.Batch(go);
            var gear = go.transform.Find(GearGroup);
            if (gear != null)
                foreach (var t in gear.GetComponentsInChildren<Transform>(true)) GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0); // static batching khoá bộ phận, không cử động được
        }

        private static void EnsurePrefabs(ApronLayout l)
        {
            if (File.Exists(AircraftPath) && File.Exists(TerminalPath) && File.Exists(JetBridgePath)) return;
            Directory.CreateDirectory(PrefabDir);
            Directory.CreateDirectory(MeshDir);
            // CombineMeshes cần đọc được đỉnh; mesh gộp lưu asset riêng nên trả FBX về như cũ ngay sau đó
            var importer = (ModelImporter)AssetImporter.GetAtPath(VietjetAirportPreviewBuilder.FbxPath);
            var gearImporter = (ModelImporter)AssetImporter.GetAtPath(GearPath);
            var readable = importer.isReadable;
            SetReadable(importer, true);
            SetReadable(gearImporter, true);
            try
            {
                var source = AssetDatabase.LoadAssetAtPath<GameObject>(VietjetAirportPreviewBuilder.PrefabPath);
                var renderers = source.GetComponentsInChildren<MeshRenderer>(true);
                BuildAircraft(source, out var nose);
                BuildJetBridge(renderers, nose, l);
                BuildTerminal(renderers, nose.y);
            }
            finally
            {
                SetReadable(importer, readable);
                SetReadable(gearImporter, false);
            }
        }

        private static void SetReadable(ModelImporter importer, bool readable)
        {
            if (importer.isReadable == readable) return;
            importer.isReadable = readable;
            importer.SaveAndReimport();
        }

        private static void BuildAircraft(GameObject source, out Vector3 nose)
        {
            var parts = source.transform.Find("Aircraft_Vietjet_A320").GetComponentsInChildren<MeshRenderer>(true);
            var bounds = BoundsOf(parts);
            nose = new Vector3(bounds.center.x, bounds.min.y, bounds.max.z);
            var length = bounds.size.z - CutTotal;
            var hull = ToA320(parts.First(r => r.name == "Aircraft_Fuselage_Wings_MainGear"), nose);
            // càng mũi giữ nguyên từng bộ phận để sau này cử động được, không gộp vào mesh thân
            var scale = NoseTyre / GearTyre;
            var gearRoot = new GameObject(GearGroup).transform;
            gearRoot.localPosition = new Vector3(0f, NoseTyre * 0.5f, -NoseGearFromNose) - GearAxle * scale;
            gearRoot.localScale = Vector3.one * scale;
            NoseGear().transform.SetParent(gearRoot, false);
            var fans = parts.Where(r => r.name.StartsWith("Aircraft_EngineFan_")).ToArray();
            var fanMove = Matrix4x4.Translate(new Vector3(0f, 0f, CutFront - WingShift)) * Matrix4x4.Scale(new Vector3(1f, HeightScale, 1f)) * Matrix4x4.Translate(-nose);
            var hullRenderer = hull.GetComponent<MeshRenderer>();
            var gearParts = gearRoot.GetComponentsInChildren<MeshRenderer>(true);
            Matrix4x4 Move(MeshRenderer r) => fans.Contains(r) ? fanMove : Matrix4x4.identity;

            var root = new GameObject("PF_Apron_Aircraft_A320") { isStatic = true };
            var full = Merged(root.transform, "Full", "Airport_Aircraft", new[] { hullRenderer }.Concat(fans), Matrix4x4.identity, Move);
            // ở xa bỏ cánh quạt và chi tiết nhỏ của càng mũi, giữ chân càng + bánh để tàu không lơ lửng
            var far = new[] { hullRenderer }.Concat(gearParts.Where(r => r.name == "NoseGear_A320" || r.name.StartsWith("front tire")));
            var body = Merged(root.transform, "Far", "Airport_Aircraft_Far", far, Matrix4x4.identity, Move);
            gearRoot.SetParent(root.transform, false);
            SetLods(root, new LOD(0.22f, new Renderer[] { full }.Concat(gearParts).ToArray()), new LOD(0.01f, new Renderer[] { body })); // 45 bộ phận càng mũi mỗi tàu: chỉ hiện khi tới gần
            UnityEngine.Object.DestroyImmediate(hull.GetComponent<MeshFilter>().sharedMesh);
            UnityEngine.Object.DestroyImmediate(hull);
            // collider khối đơn giản theo kích thước A320
            Box(root.transform, "Fuselage", new Vector3(0f, 3.9f, -length * 0.5f), new Vector3(4f, 4f, length));
            Box(root.transform, "Wing", new Vector3(0f, 3f, -15.3f), new Vector3(bounds.size.x, 0.8f, 6f));
            Box(root.transform, "Stabilizer", new Vector3(0f, 5.5f, -length * 0.95f), new Vector3(12.45f, 0.4f, 3f));
            Box(root.transform, "Fin", new Vector3(0f, 8.6f, -length * 0.94f), new Vector3(0.5f, 7f, 5f));
            Box(root.transform, "NoseGear_Collider", new Vector3(0f, 0.9f, -NoseGearFromNose), new Vector3(0.6f, 1.8f, 0.6f));
            Save(root, AircraftPath);
        }

        /// <summary>Càng mũi A320 chi tiết: gán vật liệu của model tàu bay, lốp và mâm tách riêng.</summary>
        private static GameObject NoseGear()
        {
            Material Mat(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{VietjetAirportPreviewBuilder.MatFolder}/{name}.mat");
            var gear = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(GearPath));
            foreach (var r in gear.GetComponentsInChildren<MeshRenderer>(true))
                r.sharedMaterials = r.sharedMaterials.Select(m => m != null && m.name.Contains("Black") ? Mat("Mat_NoseGear_Tire_Rubber")
                    : r.name.StartsWith("front tire") ? Mat("Mat_NoseGear_Wheel_Rim") : Mat("Mat_NoseGear_Strut_WhiteGray")).ToArray();
            return gear;
        }

        /// <summary>Đưa thân về đúng A320. Đỉnh trong đoạn cắt dồn về mép đoạn nên mặt thân vẫn liền; hệ toạ độ đặt tại mũi tàu.</summary>
        private static GameObject ToA320(MeshRenderer hull, Vector3 nose)
        {
            var source = hull.GetComponent<MeshFilter>().sharedMesh;
            var world = hull.localToWorldMatrix;
            var mats = hull.sharedMaterials;
            int Sub(string name) => System.Array.FindIndex(mats, m => m != null && m.name.StartsWith(name));
            var rigid = new HashSet<int>(source.GetIndices(Sub("Rear_titles")).Concat(source.GetIndices(Sub("Enjoy_Flying"))));
            var rubber = new HashSet<int>(source.GetIndices(Sub("_Black_")));
            var tyres = new HashSet<int>(rubber.Concat(source.GetIndices(Sub("_Gainsboro_"))));

            var original = source.vertices.Select(v => world.MultiplyPoint3x4(v) - nose).ToArray();
            var vertices = new List<Vector3>(original.Length);
            for (var i = 0; i < original.Length; i++)
            {
                var v = original[i];
                var side = Mathf.Abs(v.x);
                v.z = rigid.Contains(i) ? v.z + CutFront : ShortenZ(v.z) - WingOffset(side, original[i].z); // chữ dán sau thân vắt qua đoạn cắt: dời cả khối
                v.y *= HeightScale;
                vertices.Add(v);
            }
            var normals = source.normals.Select(n => world.MultiplyVector(n).normalized).ToList();
            var uv = new List<Vector2>(source.uv);
            var triangles = Enumerable.Range(0, source.subMeshCount).Select(s => new List<int>(source.GetTriangles(s))).ToArray();
            PaintOverExtraDoor(original, triangles[Sub("_132_LightGray")], triangles[Sub("Vietjet_Red")]);
            var array = vertices.ToArray();
            FitMainTyres(array, tyres, rubber, -1f);
            FitMainTyres(array, tyres, rubber, 1f);
            var mesh = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, subMeshCount = source.subMeshCount };
            mesh.SetVertices(array);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uv);
            for (var s = 0; s < triangles.Length; s++) mesh.SetTriangles(triangles[s], s);
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            var go = new GameObject("Hull", typeof(MeshFilter), typeof(MeshRenderer));
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterials = mats;
            return go;
        }

        /// <summary>Độ dời cánh về sau: tăng dần từ mép thân để gốc cánh vẫn liền, thân giữa và chữ hãng đứng yên.</summary>
        private static float WingOffset(float side, float z) =>
            z < WingZoneStart && z > WingZoneEnd ? WingShift * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.9f, 2.8f, side)) : 0f;

        /// <summary>Viền cửa thừa là nét cắt liền vào mặt thân: đổi sang màu thân, không xoá vì sẽ để lại khe hở trên thân.</summary>
        private static void PaintOverExtraDoor(Vector3[] original, List<int> titles, List<int> red)
        {
            bool OnDoor(int i)
            {
                var side = Mathf.Abs(original[i].x);
                return side > 1.3f && side < 2.25f && original[i].y > 3.35f && original[i].y < 5.5f && original[i].z < ExtraDoorStart + 0.1f && original[i].z > ExtraDoorEnd - 0.1f;
            }
            for (var i = titles.Count - 3; i >= 0; i -= 3)
            {
                if (!OnDoor(titles[i]) || !OnDoor(titles[i + 1]) || !OnDoor(titles[i + 2])) continue;
                red.AddRange(titles.GetRange(i, 3));
                titles.RemoveRange(i, 3);
            }
        }

        private static float ShortenZ(float z)
        {
            if (z >= CutFrontStart) return z;
            if (z > CutFrontEnd) return CutFrontStart;
            if (z >= CutRearStart) return z + CutFront;
            return z > CutRearEnd ? CutRearStart + CutFront : z + CutTotal;
        }

        /// <summary>Đưa lốp chính một bên về đường kính thật, đáy lốp chạm đất.</summary>
        private static void FitMainTyres(Vector3[] vertices, HashSet<int> tyres, HashSet<int> rubber, float side)
        {
            var tread = rubber.Where(i => Mathf.Sign(vertices[i].x) == side).Select(i => vertices[i]).ToArray();
            float minY = tread.Min(v => v.y), maxY = tread.Max(v => v.y), minZ = tread.Min(v => v.z), maxZ = tread.Max(v => v.z);
            float centerY = (minY + maxY) * 0.5f, centerZ = (minZ + maxZ) * 0.5f;
            foreach (var i in tyres.Where(i => Mathf.Sign(vertices[i].x) == side))
            {
                vertices[i].y = MainTyre * 0.5f + (vertices[i].y - centerY) * MainTyre / (maxY - minY);
                vertices[i].z = centerZ + (vertices[i].z - centerZ) * MainTyre / (maxZ - minZ);
            }
        }

        private static void BuildJetBridge(MeshRenderer[] renderers, Vector3 nose, ApronLayout l)
        {
            var parts = renderers.Where(r => r.name.StartsWith("GateTower_01_") || r.name.StartsWith("Jetway_Gate01_")).ToArray();
            var corridor = parts.First(r => r.name.EndsWith("FixedBridge_Corridor")).bounds;
            // Khoảng mũi tàu – nhà ga của TSN khác model: kéo dài hành lang cố định, phần tiếp giáp cửa tàu bay giữ nguyên
            var target = l.terminalFrontZ - l.stands[0].nose.y + CorridorOverlap;
            var scale = (target - (corridor.min.z - nose.z)) / corridor.size.z;
            var stretch = Matrix4x4.Translate(new Vector3(0f, 0f, corridor.min.z)) * Matrix4x4.Scale(new Vector3(1f, 1f, scale)) *
                          Matrix4x4.Translate(new Vector3(0f, 0f, -corridor.min.z));
            var origin = Matrix4x4.Translate(-nose);
            var tunnel = parts.First(r => r.name == "Jetway_Gate01_BridgeB");
            var dock = DockToDoor(tunnel, nose, out var hinge, out var head);
            var root = new GameObject("PF_Apron_JetBridge") { isStatic = true };
            var mesh = Merged(root.transform, "Model", "Airport_JetBridge", parts, origin,
                r => r == tunnel ? dock : r.name.EndsWith("FixedBridge_Corridor") ? stretch : Matrix4x4.identity);
            SetLods(root, new LOD(0.01f, new Renderer[] { mesh }));
            Box(root.transform, tunnel.name, (hinge + head) * 0.5f - nose, new Vector3(3.4f, 3.4f, Vector3.Distance(hinge, head)), Quaternion.LookRotation(head - hinge));
            foreach (var r in parts.Where(r => r != tunnel && (r.name.Contains("Corridor") || r.name.Contains("Jetway") || r.name.Contains("Support_Pillar"))))
            {
                var b = r.bounds;
                var center = b.center - nose;
                var size = b.size;
                if (r.name.EndsWith("FixedBridge_Corridor"))
                {
                    size.z *= scale;
                    center.z = corridor.min.z - nose.z + size.z * 0.5f;
                }
                Box(root.transform, r.name, center, size);
            }
            Save(root, JetBridgePath);
        }

        /// <summary>Model để ống lồng thu về: quay quanh đầu nối chân tháp và kéo dài tới cửa tàu bay.</summary>
        private static Matrix4x4 DockToDoor(MeshRenderer tunnel, Vector3 nose, out Vector3 hinge, out Vector3 head)
        {
            var local = tunnel.GetComponent<MeshFilter>().sharedMesh.bounds;
            var world = tunnel.transform.localToWorldMatrix;
            hinge = world.MultiplyPoint3x4(new Vector3(local.center.x, local.center.y, local.max.z));
            var tip = world.MultiplyPoint3x4(new Vector3(local.center.x, local.center.y, local.min.z));
            head = nose + DoorFromNose;
            head.y = hinge.y;
            var yaw = Vector3.SignedAngle(tip - hinge, head - hinge, Vector3.up);
            var axis = Matrix4x4.Rotate(tunnel.transform.rotation);
            var length = Matrix4x4.Scale(new Vector3(1f, 1f, Vector3.Distance(hinge, head) / Vector3.Distance(hinge, tip)));
            return Matrix4x4.Translate(hinge) * Matrix4x4.Rotate(Quaternion.Euler(0f, yaw, 0f)) * axis * length * axis.inverse * Matrix4x4.Translate(-hinge);
        }

        private static void BuildTerminal(MeshRenderer[] renderers, float groundY)
        {
            var parts = renderers.Where(r => r.name.StartsWith("Terminal_")).ToArray();
            var bounds = BoundsOf(parts);
            var pivot = new Vector3(bounds.center.x, groundY, bounds.min.z);
            var root = new GameObject("PF_Apron_Terminal") { isStatic = true };
            var mesh = Merged(root.transform, "Model", "Airport_Terminal", parts, Matrix4x4.Translate(-pivot));
            SetLods(root, new LOD(0.005f, new Renderer[] { mesh }));
            Box(root.transform, "Collider", bounds.center - pivot, bounds.size);
            Save(root, TerminalPath);
        }

        // ------------------------------------------------------------------ gộp mesh
        private static MeshRenderer Merged(Transform parent, string name, string asset, IEnumerable<MeshRenderer> parts, Matrix4x4 origin, Func<MeshRenderer, Matrix4x4> adjust = null)
        {
            var groups = new Dictionary<Material, List<CombineInstance>>();
            var order = new List<Material>();
            foreach (var mr in parts)
            {
                var mesh = mr.GetComponent<MeshFilter>().sharedMesh;
                var mats = mr.sharedMaterials;
                var transform = origin * (adjust?.Invoke(mr) ?? Matrix4x4.identity) * mr.localToWorldMatrix;
                for (var i = 0; i < mesh.subMeshCount; i++)
                {
                    var mat = mats[Mathf.Min(i, mats.Length - 1)];
                    if (mat == null) continue;
                    if (!groups.TryGetValue(mat, out var list)) { list = new List<CombineInstance>(); groups[mat] = list; order.Add(mat); }
                    list.Add(new CombineInstance { mesh = mesh, subMeshIndex = i, transform = transform });
                }
            }
            var subs = new List<CombineInstance>();
            var temp = new List<Mesh>();
            foreach (var mat in order)
            {
                var sub = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                sub.CombineMeshes(groups[mat].ToArray(), true, true);
                subs.Add(new CombineInstance { mesh = sub, transform = Matrix4x4.identity });
                temp.Add(sub);
            }
            var merged = new Mesh { name = asset, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            merged.CombineMeshes(subs.ToArray(), false, false);
            merged.RecalculateBounds();
            temp.ForEach(UnityEngine.Object.DestroyImmediate);
            var path = $"{MeshDir}/{asset}.asset";
            // ghi vào asset cũ để giữ GUID: tạo file mới làm prefab đang tham chiếu mất mesh
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                existing.Clear();
                EditorUtility.CopySerialized(merged, existing);
                UnityEngine.Object.DestroyImmediate(merged);
                merged = existing;
            }
            else AssetDatabase.CreateAsset(merged, path);
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)) { isStatic = true };
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = merged;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterials = order.ToArray();
            return renderer;
        }

        private static void SetLods(GameObject root, params LOD[] lods)
        {
            var group = root.AddComponent<LODGroup>();
            group.SetLODs(lods);
            group.RecalculateBounds(); // không gọi thì LODGroup dùng kích thước mặc định 1 m → tính sai % màn hình
        }

        private static void Box(Transform parent, string name, Vector3 center, Vector3 size, Quaternion? rotation = null)
        {
            var go = new GameObject(name) { isStatic = true };
            go.transform.SetParent(parent, false);
            go.transform.SetLocalPositionAndRotation(center, rotation ?? Quaternion.identity);
            go.AddComponent<BoxCollider>().size = size;
        }

        private static Bounds BoundsOf(IReadOnlyList<MeshRenderer> parts)
        {
            var bounds = parts[0].bounds;
            foreach (var r in parts) bounds.Encapsulate(r.bounds);
            return bounds;
        }

        private static void Save(GameObject root, string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
        }
    }
}
