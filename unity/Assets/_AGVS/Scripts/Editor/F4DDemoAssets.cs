using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Asset phụ cho "Xem hoạt động" của F4D, tạo bằng code khi builder cần (chạy lại thì dùng lại asset có sẵn):
    /// hiệu ứng bột chữa cháy phun ra từ loa phun bình cứu hoả (LVS-ANIM-F4D-10).
    /// </summary>
    internal static class F4DDemoAssets
    {
        private const string Folder = "Assets/_AGVS/Art/VFX/Training";
        private const string PowderPrefabPath = Folder + "/PF_VFX_ExtinguisherPowder.prefab";
        private const string PowderMaterialPath = Folder + "/M_VFX_Powder.mat";

        /// <summary>
        /// Prefab bột phun: gốc đặt đúng pivot của <c>Equip_FireExtinguisher_Nozzle</c> (đầu nối vòi), tia phun đi theo
        /// −Y local của loa (loa chĩa xuống khi bình treo) từ miệng loa cách pivot 6 cm.
        /// </summary>
        internal static GameObject PowderVfx()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PowderPrefabPath);
            if (existing != null) return existing;
            EnsureFolder(Folder);

            var mat = AssetDatabase.LoadAssetAtPath<Material>(PowderMaterialPath);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
                mat = new Material(shader);
                mat.SetFloat("_Surface", 1f);   // trong suốt
                mat.SetFloat("_Blend", 0f);     // alpha
                mat.SetColor("_BaseColor", new Color(0.97f, 0.97f, 0.95f, 0.75f));
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.renderQueue = 3000;
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                AssetDatabase.CreateAsset(mat, PowderMaterialPath);
            }

            var root = new GameObject("PF_VFX_ExtinguisherPowder");
            var spray = new GameObject("Spray");
            spray.transform.SetParent(root.transform, false);
            spray.transform.localPosition = new Vector3(0f, -0.065f, 0f);
            spray.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);   // trục phun +Z của hạt → −Y của loa

            var ps = spray.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 2f;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 0.9f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 3.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.12f);
            main.startColor = new Color(1f, 1f, 1f, 0.8f);
            main.gravityModifier = 0.25f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 400;
            var emission = ps.emission;
            emission.rateOverTime = 150f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 10f;
            shape.radius = 0.008f;
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.4f, 1f, 3f));
            var color = ps.colorOverLifetime;
            color.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0.85f, 0f), new GradientAlphaKey(0f, 1f) });
            color.color = fade;
            var pr = spray.GetComponent<ParticleSystemRenderer>();
            pr.sharedMaterial = mat;
            pr.renderMode = ParticleSystemRenderMode.Billboard;

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, PowderPrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        /// <summary>
        /// Tia nước rửa kính (LVS-ANIM-F4D-07): gốc tại pivot <c>Body_Washer_Nozzle_L/R</c> (đầu vòi, rotation 0 = khung xe),
        /// tia đi lên và lùi về sau dọc kính chắn gió (đầu vòi đứng trước mặt kính ~3 cm), dài ~0,3–0,4 m. Giá trị minh hoạ.
        /// </summary>
        internal static GameObject WasherJet()
        {
            const string path = Folder + "/PF_VFX_WasherJet.prefab", matPath = Folder + "/M_VFX_Water.mat";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;
            EnsureFolder(Folder);

            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetColor("_BaseColor", new Color(0.75f, 0.9f, 1f, 0.6f));
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.renderQueue = 3000;
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                AssetDatabase.CreateAsset(mat, matPath);
            }

            var root = new GameObject("PF_VFX_WasherJet");
            var jet = new GameObject("Jet");
            jet.transform.SetParent(root.transform, false);
            jet.transform.localRotation = Quaternion.LookRotation(new Vector3(0f, 0.9f, -0.42f), Vector3.back);

            var ps = jet.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 1f;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.15f, 0.22f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.8f, 2.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.008f, 0.018f);
            main.startColor = new Color(1f, 1f, 1f, 0.8f);
            main.gravityModifier = 0.4f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 300;
            var emission = ps.emission;
            emission.rateOverTime = 220f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 3f;
            shape.radius = 0.002f;
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 2.2f));
            var color = ps.colorOverLifetime;
            color.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0.1f, 1f) });
            color.color = fade;
            var pr = jet.GetComponent<ParticleSystemRenderer>();
            pr.sharedMaterial = mat;
            pr.renderMode = ParticleSystemRenderMode.Stretch;
            pr.velocityScale = 0.04f;
            pr.lengthScale = 1.5f;

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        /// <summary>
        /// Đèn pha (LVS-ANIM-F4D-06): Spot light gắn tại pivot <c>Light_Head_L/R</c>, chiếu ra trước (+Z local), chúc xuống
        /// 9° để vệt sáng in trên sàn xưởng trước xe. Cường độ, góc, tầm là giá trị minh hoạ.
        /// </summary>
        internal static GameObject HeadlightBeam() => WithBeam(SpotPrefab("PF_VFX_HeadlightBeam", new Color(1f, 0.95f, 0.85f),
            range: 14f, angle: 50f, intensity: 6f, euler: new Vector3(9f, 0f, 0f)), 1.2f, 0.4f, 0.55f);

        private const string BeamMaterialPath = Folder + "/M_VFX_LightBeam.mat";

        /// <summary>Material vệt sáng đèn (shader <c>AGVS/LightBeam</c>) dùng chung F4D / F16D.</summary>
        internal static Material LightBeamMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(BeamMaterialPath);
            if (mat != null) return mat;
            EnsureFolder(Folder);
            mat = new Material(Shader.Find(AGVS.Training.LightBeamCone.ShaderName));
            AssetDatabase.CreateAsset(mat, BeamMaterialPath);
            return mat;
        }

        /// <summary>
        /// Gắn vệt sáng nhìn thấy (<see cref="AGVS.Training.LightBeamCone"/>) vào mọi Spot trong prefab đèn — prefab tạo trước
        /// khi có vệt sáng cũng được bổ sung (không phải xoá prefab).
        /// </summary>
        internal static GameObject WithBeam(GameObject prefab, float strength, float lengthOfRange, float angleOfSpot)
        {
            if (prefab == null) return null;
            var path = AssetDatabase.GetAssetPath(prefab);
            var mat = LightBeamMaterial();
            var stale = false;
            foreach (var l in prefab.GetComponentsInChildren<Light>(true))
            {
                if (l.type != LightType.Spot) continue;
                var b = l.GetComponent<AGVS.Training.LightBeamCone>();
                stale |= b == null || b.Material != mat || !Mathf.Approximately(b.Strength, strength) ||
                         !Mathf.Approximately(b.LengthOfRange, lengthOfRange) || !Mathf.Approximately(b.AngleOfSpot, angleOfSpot);
            }
            if (!stale) return prefab;
            var root = PrefabUtility.LoadPrefabContents(path);
            foreach (var l in root.GetComponentsInChildren<Light>(true))
            {
                if (l.type != LightType.Spot) continue;
                if (!l.TryGetComponent<AGVS.Training.LightBeamCone>(out var beam)) beam = l.gameObject.AddComponent<AGVS.Training.LightBeamCone>();
                beam.Configure(mat, strength, lengthOfRange, angleOfSpot);
            }
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        /// <summary>
        /// Đèn xoay (LVS-ANIM-F4D-06): Spot light gắn vào <c>Light_Beacon_Reflector</c> (quay theo gương), chiếu ra phía mặt
        /// lõm của gương (−Z local ở tư thế gốc), hơi chúc xuống → vệt sáng vàng quét quanh xe khi gương quay.
        /// </summary>
        internal static GameObject BeaconSweep() => SpotPrefab("PF_VFX_BeaconSweep", new Color(1f, 0.6f, 0.1f),
            range: 9f, angle: 35f, intensity: 10f, euler: new Vector3(12f, 180f, 0f));

        private const string DollyFbx = "Assets/_AGVS/Art/Models/Equipment/Dolly/Src/Dolly.fbx";
        private const string F4DFbx = "Assets/_AGVS/Art/Models/Vehicles/F4D/Src/F4D.fbx";
        private const string GhostMaterialPath = Folder + "/M_VFX_Ghost.mat";

        /// <summary>
        /// Bản mờ càng kéo dolly trượt vào họng móc sau (LVS-ANIM-F4D-08, bước 3): gắn tại pivot <c>Hitch_Rear_Jaw</c>;
        /// khoen càng (gốc Dolly — 05 §5) đặt đúng trục chốt <c>Hitch_Rear_Pin</c>, cao 0,29 m; trượt từ 0,5 m phía sau vào.
        /// </summary>
        internal static GameObject DollyGhostSlide() => DollyGhost("PF_VFX_DollyGhost_Slide", new Vector3(0f, 0f, -0.5f), 1.2f, 0f);

        /// <summary>Bản mờ càng dolly đã nằm trong họng móc, lắc nhẹ dọc xe một lần (bước 4 — kiểm tra đã khoá).</summary>
        internal static GameObject DollyGhostEngaged() => DollyGhost("PF_VFX_DollyGhost_Engaged", Vector3.zero, 0f, 0.012f);

        private static GameObject DollyGhost(string name, Vector3 from, float duration, float wiggle)
        {
            var path = $"{Folder}/{name}.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;
            EnsureFolder(Folder);
            var dolly = AssetDatabase.LoadAssetAtPath<GameObject>(DollyFbx);
            var f4d = AssetDatabase.LoadAssetAtPath<GameObject>(F4DFbx);
            if (dolly == null || f4d == null)
            {
                AGVS.Core.AgvsLog.Warn("Editor", $"Thiếu {DollyFbx} hoặc {F4DFbx} — không tạo được {name}");
                return null;
            }

            // khung gốc F4D (asset): vị trí chốt sau và ngàm (pivot của object Hitch_Rear_Jaw = điểm gắn hiệu ứng)
            var jaw = FindDeep(f4d.transform, "Hitch_Rear_Jaw");
            var pin = FindDeep(f4d.transform, "Hitch_Rear_Pin");
            var pinMesh = pin.GetComponent<MeshFilter>().sharedMesh;
            var pinAxis = pin.TransformPoint(pinMesh.bounds.center);
            var eyeTarget = new Vector3(pinAxis.x, 0.29f, pinAxis.z);           // khoen cao 0,29 m trên mặt đất
            var alignLocal = jaw.InverseTransformPoint(eyeTarget);

            var mat = GhostMaterial();
            var root = new GameObject(name);
            var slide = new GameObject("Slide");
            slide.transform.SetParent(root.transform, false);
            var motion = slide.AddComponent<AGVS.Training.DemoGhostMotion>();
            motion.Configure(from, duration, wiggle, Vector3.forward);
            var align = new GameObject("Align");
            align.transform.SetParent(slide.transform, false);
            align.transform.localPosition = alignLocal;
            foreach (var part in new[] { "Dolly_Drawbar", "Dolly_Drawbar_Eye", "Dolly_Drawbar_Handle" })
            {
                var src = FindDeep(dolly.transform, part);
                if (src == null) continue;
                var go = new GameObject(part + "_Ghost");
                go.transform.SetParent(align.transform, false);
                // gốc Dolly = tâm khoen → vị trí của mảnh tính từ gốc Dolly (mọi rotation = 0)
                go.transform.localPosition = dolly.transform.InverseTransformPoint(src.position);
                go.AddComponent<MeshFilter>().sharedMesh = src.GetComponent<MeshFilter>().sharedMesh;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static Material GhostMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(GhostMaterialPath);
            if (mat != null) return mat;
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            // trong suốt (alpha) — cùng cách URP Lit đặt khi chọn Surface Type = Transparent
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            mat.SetColor("_BaseColor", new Color(0.35f, 0.75f, 1f, 0.35f));
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(0.1f, 0.3f, 0.5f));
            AssetDatabase.CreateAsset(mat, GhostMaterialPath);
            return mat;
        }

        private static Transform FindDeep(Transform t, string name)
        {
            if (t.name == name) return t;
            foreach (Transform c in t)
            {
                var r = FindDeep(c, name);
                if (r != null) return r;
            }
            return null;
        }

        private static GameObject SpotPrefab(string name, Color color, float range, float angle, float intensity, Vector3 euler)
        {
            var path = $"{Folder}/{name}.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;
            EnsureFolder(Folder);
            var root = new GameObject(name);
            var go = new GameObject("Spot");
            go.transform.SetParent(root.transform, false);
            go.transform.localRotation = Quaternion.Euler(euler);
            var light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = color;
            light.range = range;
            light.spotAngle = angle;
            light.innerSpotAngle = angle * 0.6f;
            light.intensity = intensity;
            light.shadows = LightShadows.None;   // demo ngắn, không cần bóng — nhẹ
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }
    }
}
