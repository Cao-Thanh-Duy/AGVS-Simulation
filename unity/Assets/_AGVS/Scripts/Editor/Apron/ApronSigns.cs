using System.Collections.Generic;
using System.IO;
using AGVS.Scenarios.Apron;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Biển báo + đồ vật + đèn tín hiệu chỗ cắt của sân đỗ (MAP-04), sinh từ <see cref="ApronLayout.signs"/> /
    /// <see cref="ApronLayout.props"/> / <see cref="ApronLayout.crossings"/> vào cảnh con Apron_TSN_Props.
    /// Mọi biển là một prefab <c>PF_Apron_Sign</c> (cột + mặt biển + collider hộp, layer Obstacle, LOD, instancing); mỗi biển
    /// chỉ đổi mesh mặt biển (UV tới ô atlas <see cref="ApronSignAtlas"/>), kích thước và chiều cao cột.
    /// </summary>
    internal static class ApronSigns
    {
        private const string PrefabDir = "Assets/_AGVS/Prefabs/Environment/Apron";
        private const string MatDir = "Assets/_AGVS/Art/Materials/Apron";
        private const string MeshDir = "Assets/_AGVS/Art/Models/Apron/Generated/Signs";
        private const string WarehouseDir = "Assets/_AGVS/Prefabs/Environment/Warehouse";
        private const float PanelDefaultY = 2.2f;

        public static int Build(Transform root, ApronLayout l)
        {
            Directory.CreateDirectory(PrefabDir);
            Directory.CreateDirectory(MeshDir);
            var keys = ApronSignAtlas.Keys(l);
            var atlas = ApronSignAtlas.Ensure(keys);
            var signMat = SignMaterial(atlas);
            var prefab = SignPrefab(signMat);

            var signRoot = new GameObject("Signs").transform;
            signRoot.SetParent(root, false);
            foreach (var s in l.signs) PlaceSign(signRoot, prefab, s, keys);

            var propRoot = new GameObject("Props", typeof(ApronDensityGroup)).transform; // thưa bớt theo mức chất lượng (ApronQuality)
            propRoot.SetParent(root, false);
            var n = 0;
            foreach (var p in l.props) n += PlaceProp(propRoot, p);

            var signalRoot = new GameObject("Signals").transform;
            signalRoot.SetParent(root, false);
            foreach (var c in l.crossings) Signals(signalRoot, c);
            AssetDatabase.SaveAssets();
            AgvsLogSafe($"Biển báo: {l.signs.Count} biển, {keys.Count} ô atlas, {n} đồ vật");
            return l.signs.Count;
        }

        private static void AgvsLogSafe(string msg) => AGVS.Core.AgvsLog.Info("Map", msg);

        // ------------------------------------------------------------------ biển
        private static Vector2 Forward(float deg) => new(Mathf.Sin(deg * Mathf.Deg2Rad), Mathf.Cos(deg * Mathf.Deg2Rad));

        private static float DefaultSize(SignKind k) => k switch
        {
            SignKind.Speed => 0.85f,
            SignKind.Stop => 0.95f,
            SignKind.NoEntry => 0.85f,
            SignKind.StandNumber => 0.9f,
            SignKind.DirGse or SignKind.DirBaggage or SignKind.DirExit => 1.25f,
            _ => 1.05f,
        };

        private static void PlaceSign(Transform parent, GameObject prefab, SignDef s, List<string> keys)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.name = $"Sign_{s.id}";
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(new Vector3(s.position.x, 0f, s.position.y), Quaternion.Euler(0f, s.headingDeg, 0f));
            go.GetComponent<ApronSign>().Setup(s.id, s.kind, s.value);
            Batch(go);

            var size = s.size > 0f ? s.size : (s.wallHeight > 0f ? 2.4f : DefaultSize(s.kind));
            var cell = keys.IndexOf(ApronSignAtlas.KeyOf(s));
            var panel = go.transform.Find("Panel");
            panel.GetComponent<MeshFilter>().sharedMesh = PanelMesh(s.kind, cell, keys.IndexOf(ApronSignAtlas.BackKey));
            panel.localScale = new Vector3(size, size, 1f);

            var pole = go.transform.Find("Pole");
            if (s.wallHeight > 0f)
            {
                // gắn tường: không cột, không collider; mặt biển sát tường
                pole.gameObject.SetActive(false);
                panel.localPosition = new Vector3(0f, s.wallHeight, -0.03f);
                return;
            }
            var panelY = PanelDefaultY;
            var poleH = panelY + size * 0.5f + 0.06f;
            panel.localPosition = new Vector3(0f, panelY, -0.06f);
            pole.localScale = new Vector3(0.07f, poleH, 0.07f);
            pole.localPosition = new Vector3(0f, poleH * 0.5f, 0f);
        }

        private static Mesh PanelMesh(SignKind kind, int cell, int backCell)
        {
            var round = kind == SignKind.Speed || kind == SignKind.NoEntry || kind == SignKind.HeightLimit;
            var octa = kind == SignKind.Stop;
            var shape = round ? "Disc" : octa ? "Oct" : "Rect";
            var path = $"{MeshDir}/SignPanel_{shape}_{cell}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;

            var pts = new List<Vector2>();
            if (round)
                for (var i = 0; i < 40; i++)
                {
                    var a = i / 40f * Mathf.PI * 2f;
                    pts.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 0.5f);
                }
            else if (octa)
                for (var i = 0; i < 8; i++)
                {
                    var a = (22.5f + i * 45f) * Mathf.Deg2Rad;
                    pts.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (0.5f / Mathf.Cos(22.5f * Mathf.Deg2Rad)));
                }
            else pts.AddRange(new[] { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(0.5f, 0.5f), new Vector2(-0.5f, 0.5f) }); // ngược chiều kim đồng hồ như đĩa / bát giác

            // thu về 97 % quanh tâm ô để mép không lấy mẫu sang ô bên cạnh khi mip
            Vector2 Uv(Vector2 p, int c)
            {
                var o = ApronSignAtlas.CellOrigin(c);
                return (o + (Vector2.one * 0.5f + p * 0.97f) * ApronSignAtlas.Cell) / ApronSignAtlas.Size;
            }

            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var normals = new List<Vector3>();
            var tris = new List<int>();
            // mặt trước (quay về −Z, người đọc), khung hình chiều kim đồng hồ khi nhìn từ −Z
            foreach (var p in pts) { verts.Add(new Vector3(p.x, p.y, 0f)); uvs.Add(Uv(p, cell)); normals.Add(Vector3.back); }
            for (var i = 1; i + 1 < pts.Count; i++) { tris.Add(0); tris.Add(i + 1); tris.Add(i); }
            // lưng biển
            var b0 = verts.Count;
            foreach (var p in pts) { verts.Add(new Vector3(p.x, p.y, 0.012f)); uvs.Add(Uv(Vector2.zero, backCell)); normals.Add(Vector3.forward); }
            for (var i = 1; i + 1 < pts.Count; i++) { tris.Add(b0); tris.Add(b0 + i); tris.Add(b0 + i + 1); }

            var mesh = new Mesh { name = Path.GetFileNameWithoutExtension(path) };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetNormals(normals);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static GameObject SignPrefab(Material signMat)
        {
            var path = $"{PrefabDir}/PF_Apron_Sign.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;

            var root = new GameObject("PF_Apron_Sign", typeof(ApronSign)) { layer = Layer("Obstacle") };
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pole.name = "Pole";
            pole.layer = Layer("Obstacle");
            pole.transform.SetParent(root.transform, false);
            pole.GetComponent<MeshRenderer>().sharedMaterial = Lit("M_Apron_SignPole", new Color(0.52f, 0.54f, 0.55f), Color.black, 0.45f);
            pole.GetComponent<BoxCollider>().size = Vector3.one; // hộp đơn giản quanh cột

            var panel = new GameObject("Panel", typeof(MeshFilter), typeof(MeshRenderer)) { layer = Layer("Obstacle") };
            panel.transform.SetParent(root.transform, false);
            panel.GetComponent<MeshRenderer>().sharedMaterial = signMat;

            // LOD: một mức đầy đủ, biến mất khi nhỏ hơn ~1 % màn hình (biển nhỏ, không cần mức thô hơn)
            var lod = root.AddComponent<LODGroup>();
            lod.SetLODs(new[] { new LOD(0.01f, new Renderer[] { pole.GetComponent<MeshRenderer>(), panel.GetComponent<MeshRenderer>() }) });
            lod.RecalculateBounds();

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static Material SignMaterial(Texture2D atlas)
        {
            var path = $"{MatDir}/M_Apron_Sign.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "M_Apron_Sign", enableInstancing = true };
                m.SetFloat("_Smoothness", 0.35f);
                m.SetFloat("_Metallic", 0f);
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetTexture("_BaseMap", atlas);
            m.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(m);
            return m;
        }

        // ------------------------------------------------------------------ đồ vật
        private static string PropPath(PropKind k) => k switch
        {
            PropKind.ConeSmall => "Props/coneSmall",
            PropKind.ConeLight => "Props/coneLight",
            PropKind.ConeBucket => "Props/coneBucket",
            PropKind.Barrier => "Barriers/barrier",
            PropKind.SteelBarrier => "Barriers/steelBarrier",
            PropKind.Fence => "Barriers/walkway_Fence",
            PropKind.Barrel => "Props/barrel",
            _ => "Props/pallet",
        };

        private static int PlaceProp(Transform parent, PropDef p)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{WarehouseDir}/{PropPath(p.kind)}.prefab");
            if (prefab == null) { Debug.LogWarning($"[AGVS/Map] Thiếu prefab đồ vật {p.kind}"); return 0; }
            var bounds = LocalBounds(prefab);
            var fwd = Forward(p.headingDeg);
            for (var i = 0; i < p.count; i++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                go.name = p.count > 1 ? $"{p.id}_{i + 1:00}" : p.id;
                go.transform.SetParent(parent, false);
                var pos = p.position + fwd * (p.spacing * i);
                go.transform.SetPositionAndRotation(new Vector3(pos.x, 0f, pos.y), Quaternion.Euler(0f, p.headingDeg, 0f));
                SetLayer(go, Layer("Obstacle"));
                Batch(go);
                var box = go.AddComponent<BoxCollider>(); // hộp đơn giản theo kích thước model (prefab kho không có collider)
                box.center = bounds.center;
                box.size = bounds.size;
                var lod = go.AddComponent<LODGroup>();
                lod.SetLODs(new[] { new LOD(0.006f, go.GetComponentsInChildren<Renderer>()) });
            }
            return p.count;
        }

        private static Bounds LocalBounds(GameObject prefab)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var rs = inst.GetComponentsInChildren<Renderer>();
            var b = rs.Length > 0 ? rs[0].bounds : new Bounds(Vector3.zero, Vector3.one);
            foreach (var r in rs) b.Encapsulate(r.bounds);
            Object.DestroyImmediate(inst);
            return b;
        }

        // ------------------------------------------------------------------ đèn tín hiệu chỗ cắt
        private static void Signals(Transform parent, CrossingDef c)
        {
            for (var side = -1; side <= 1; side += 2)
            {
                var travel = c.headingDeg + (side < 0 ? 0f : 180f); // phía −: người đi theo hướng chỗ cắt
                var t = Forward(travel);
                var right = new Vector2(t.y, -t.x);
                var line = c.center - t * c.stopOffset; // vạch dừng người đó gặp trước chỗ cắt
                var pos = line + right * (c.width * 0.5f + 2.5f) - t * 0.5f;
                var mast = new GameObject($"Signal_{c.id}_{(side < 0 ? "A" : "B")}");
                mast.transform.SetParent(parent, false);
                mast.transform.SetPositionAndRotation(new Vector3(pos.x, 0f, pos.y), Quaternion.Euler(0f, travel, 0f));
                SetLayer(mast, Layer("Obstacle"));
                Batch(mast);

                var pole = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pole.name = "Pole";
                pole.transform.SetParent(mast.transform, false);
                pole.transform.localScale = new Vector3(0.09f, 3.2f, 0.09f);
                pole.transform.localPosition = new Vector3(0f, 1.6f, 0f);
                pole.GetComponent<MeshRenderer>().sharedMaterial = Lit("M_Apron_SignPole", new Color(0.52f, 0.54f, 0.55f), Color.black, 0.45f);

                var head = GameObject.CreatePrimitive(PrimitiveType.Cube);
                head.name = "Housing";
                head.transform.SetParent(mast.transform, false);
                head.transform.localScale = new Vector3(0.62f, 0.34f, 0.2f);
                head.transform.localPosition = new Vector3(0f, 3.05f, -0.14f);
                head.GetComponent<MeshRenderer>().sharedMaterial = Lit("M_Apron_SignalHousing", new Color(0.04f, 0.04f, 0.04f), Color.black, 0.2f);
                Object.DestroyImmediate(head.GetComponent<BoxCollider>());

                var lampMat = Lit("M_Apron_SignalLamp", new Color(0.35f, 0.18f, 0.02f), new Color(1f, 0.55f, 0.05f), 0.6f);
                var lamps = new Renderer[2];
                for (var i = 0; i < 2; i++)
                {
                    var lamp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    lamp.name = $"Lamp{i + 1}";
                    lamp.transform.SetParent(mast.transform, false); // không con của Housing: cha co giãn không đều làm méo đèn
                    lamp.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    lamp.transform.localScale = new Vector3(0.24f, 0.03f, 0.24f);
                    lamp.transform.localPosition = new Vector3(i == 0 ? -0.2f : 0.2f, 3.05f, -0.255f);
                    Object.DestroyImmediate(lamp.GetComponent<CapsuleCollider>());
                    lamps[i] = lamp.GetComponent<MeshRenderer>();
                    lamps[i].sharedMaterial = lampMat;
                }
                mast.AddComponent<ApronBlinker>().Setup(lamps, new Color(1f, 0.55f, 0.05f));
                mast.AddComponent<LODGroup>().SetLODs(new[] { new LOD(0.006f, mast.GetComponentsInChildren<Renderer>()) });
            }
        }

        // ------------------------------------------------------------------ tiện ích
        private static int Layer(string name) => Mathf.Max(0, LayerMask.NameToLayer(name));

        /// <summary>Bật Static Batching cho cả cây — đồ vật nhỏ rời rạc gộp lại, giảm draw call (MAP-07).</summary>
        internal static void Batch(GameObject go)
        {
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
        }

        private static void SetLayer(GameObject go, int layer)
        {
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
        }

        private static Material Lit(string name, Color baseColor, Color emission, float smoothness)
        {
            var path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name, enableInstancing = true };
            m.SetColor("_BaseColor", baseColor);
            m.SetFloat("_Smoothness", smoothness);
            if (emission.maxColorComponent > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                m.SetColor("_EmissionColor", emission);
            }
            AssetDatabase.CreateAsset(m, path);
            return m;
        }
    }
}
