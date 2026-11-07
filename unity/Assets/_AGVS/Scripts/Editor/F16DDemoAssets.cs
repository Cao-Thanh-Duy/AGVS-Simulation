using System.Linq;
using AGVS.Training;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Hiệu ứng "Xem hoạt động" của F16D (tạo khi dựng cảnh, có rồi thì dùng lại): chùm sáng Spot gắn vào bóng đèn.
    /// Object F16D có rotation riêng → mỗi đèn một prefab, hướng chiếu khai báo theo hệ xe rồi đổi sang local của bóng đèn
    /// (<see cref="F16DModel"/>). Cường độ, góc, tầm chiếu là giá trị minh hoạ.
    /// </summary>
    internal static class F16DDemoAssets
    {
        private const string Folder = "Assets/_AGVS/Art/VFX/F16D";   // không dùng VFX/Training (nhánh F4D tạo riêng) để tránh trùng thư mục khi merge

        /// <summary>Đèn cốt: chúc xuống ~12°, tầm 14 m, góc 70°; vệt sáng nhìn thấy ngắn (gần).</summary>
        internal static GameObject LowBeam(string lamp) =>
            F4DDemoAssets.WithBeam(Spot("PF_VFX_F16D_LowBeam_" + Safe(lamp), lamp, new Vector3(0f, -0.21f, 1f), new Color(1f, 0.95f, 0.85f), 14f, 70f, 6f), 1.2f, 0.3f, 0.45f);

        /// <summary>Đèn pha: gần như ngang, tầm 30 m, góc 40°, sáng hơn; vệt sáng dài, hẹp (xa).</summary>
        internal static GameObject HighBeam(string lamp) =>
            F4DDemoAssets.WithBeam(Spot("PF_VFX_F16D_HighBeam_" + Safe(lamp), lamp, new Vector3(0f, -0.05f, 1f), new Color(1f, 0.97f, 0.9f), 30f, 40f, 14f), 1.0f, 0.4f, 0.5f);

        /// <summary>Đèn nhận biết: vệt cam quét ngang quanh xe (gắn vào gương quay).</summary>
        internal static GameObject BeaconSweep(string reflector) =>
            Spot("PF_VFX_F16D_BeaconSweep", reflector, new Vector3(1f, -0.12f, 0f), new Color(1f, 0.6f, 0.1f), 18f, 35f, 8f);

        /// <summary>Đèn làm việc / chiếu chốt kéo: chiếu theo hướng cho trước (hệ xe), tầm 8 m.</summary>
        internal static GameObject WorkLight(string lamp, Vector3 vehicleDir) =>
            Spot("PF_VFX_F16D_Work_" + Safe(lamp), lamp, vehicleDir, new Color(1f, 1f, 0.95f), 8f, 80f, 5f);

        /// <summary>
        /// Bản mờ cần kéo đẩy (mesh từ <c>Prefabs/Equipment/Towbar.prefab</c>, gốc = tâm vòng móc) gắn vào gốc xe: vòng móc đặt
        /// đúng trục chốt kéo (<paramref name="eye"/>, hệ xe), thân cần kéo hướng ra ngoài xe (<paramref name="outward"/>).
        /// slideFrom ≠ 0 → trượt vào họng móc; shake &gt; 0 → lắc nhẹ (đã khoá).
        /// </summary>
        internal static GameObject TowbarGhost(string name, Vector3 eye, Vector3 outward, Vector3 slideFrom, float duration, float shake)
        {
            var path = $"{Folder}/{name}.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;
            EnsureFolder();
            var towbar = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_AGVS/Prefabs/Equipment/Towbar.prefab");
            var root = new GameObject(name);
            var ghost = (GameObject)PrefabUtility.InstantiatePrefab(towbar, root.transform);
            ghost.name = "Ghost";
            PrefabUtility.UnpackPrefabInstance(ghost, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            foreach (var c in ghost.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
            foreach (var mb in ghost.GetComponentsInChildren<MonoBehaviour>(true)) Object.DestroyImmediate(mb);
            var mat = GhostMaterial();
            foreach (var r in ghost.GetComponentsInChildren<Renderer>(true))
            {
                r.sharedMaterials = Enumerable.Repeat(mat, r.sharedMaterials.Length).ToArray();
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            ghost.transform.localPosition = eye;
            // +Z của cần kéo = phía vòng móc → hướng vào xe (ngược outward)
            ghost.transform.localRotation = Quaternion.LookRotation(-outward.normalized, Vector3.up);
            ghost.AddComponent<DemoSlideIn>().Configure(slideFrom, duration, shake, Vector3.right);
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        /// <summary>Tia nước rửa kính tại vòi (rotation 0 theo gốc xe): đi lên dọc kính trước (≈ pháp tuyến kính xoay xuống).</summary>
        internal static GameObject WasherJet() => Particles("PF_VFX_F16D_WasherJet", new Vector3(0f, 0.9f, -0.45f),
            new Color(0.75f, 0.9f, 1f, 0.7f), 0.18f, 2.2f, 0.012f, 220f, 3f, 0.4f, ParticleSystemShapeType.Cone);

        /// <summary>Bột chữa cháy phun từ loa phun bình (hướng khai báo ở tư thế nghỉ của vòi, theo hệ xe).</summary>
        internal static GameObject ExtinguisherPowder(string nozzle, Vector3 restDir) => Particles("PF_VFX_F16D_ExtinguisherPowder",
            restDir, new Color(0.97f, 0.97f, 0.95f, 0.8f), 0.8f, 3f, 0.08f, 160f, 10f, 0.25f, ParticleSystemShapeType.Cone, nozzle);

        /// <summary>Sóng âm còi: các vòng chấm toả ra trước xe từ vị trí còi (gốc xe).</summary>
        internal static GameObject HornWaves() => Particles("PF_VFX_F16D_HornWaves", new Vector3(0f, 0f, 1f),
            new Color(1f, 0.95f, 0.6f, 0.9f), 0.7f, 1.6f, 0.03f, 0f, 0f, 0f, ParticleSystemShapeType.Circle);

        private static GameObject Particles(string name, Vector3 vehicleDir, Color color, float life, float speed, float size,
            float rate, float coneAngle, float gravity, ParticleSystemShapeType shapeType, string target = null)
        {
            var path = $"{Folder}/{name}.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;
            EnsureFolder();
            var matPath = $"{Folder}/M_VFX_F16D_Particle.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                mat.SetFloat("_Surface", 1f);
                mat.SetFloat("_Blend", 0f);
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = 3000;
                AssetDatabase.CreateAsset(mat, matPath);
            }
            var root = new GameObject(name);
            var fx = new GameObject("Fx");
            fx.transform.SetParent(root.transform, false);
            var up = Mathf.Abs(vehicleDir.normalized.y) > 0.95f ? Vector3.forward : Vector3.up;
            if (target == null) fx.transform.localRotation = Quaternion.LookRotation(vehicleDir.normalized, up);
            else
            {
                // object gắn có rotation / tỉ lệ riêng (vd. loa phun bình cứu hoả tỉ lệ 0,1) → đổi hướng + bù tỉ lệ
                fx.transform.localRotation = F16DModel.LocalLook(target, vehicleDir, up);
                fx.transform.localScale = Vector3.one / Mathf.Max(0.01f, F16DModel.Scale(target));
            }
            var ps = fx.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true;
            main.duration = 0.45f;
            main.startLifetime = life;
            main.startSpeed = speed;
            main.startSize = size;
            main.startColor = color;
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 600;
            var emission = ps.emission;
            emission.rateOverTime = rate;
            if (shapeType == ParticleSystemShapeType.Circle)
                emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 72) });   // mỗi 0,45 s một vòng chấm
            var shape = ps.shape;
            shape.shapeType = shapeType;
            if (shapeType == ParticleSystemShapeType.Cone) { shape.angle = coneAngle; shape.radius = 0.002f; }
            else { shape.radius = 0.05f; shape.radiusThickness = 0f; shape.arc = 360f; }
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            col.color = fade;
            var pr = fx.GetComponent<ParticleSystemRenderer>();
            pr.sharedMaterial = mat;
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        private static Material GhostMaterial()
        {
            var path = $"{Folder}/M_VFX_F16D_Ghost.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) return mat;
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetColor("_BaseColor", new Color(0.35f, 0.75f, 1f, 0.35f));
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static void EnsureFolder()
        {
            var parent = "Assets/_AGVS/Art";
            foreach (var part in new[] { "VFX", "F16D" })
            {
                if (!AssetDatabase.IsValidFolder($"{parent}/{part}")) AssetDatabase.CreateFolder(parent, part);
                parent = $"{parent}/{part}";
            }
        }

        private static string Safe(string s) => s.Replace(' ', '_').Replace('.', '_');

        private static GameObject Spot(string name, string target, Vector3 vehicleDir, Color color, float range, float angle, float intensity)
        {
            var path = $"{Folder}/{name}.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing;
            var parent = "Assets/_AGVS/Art";
            foreach (var part in new[] { "VFX", "F16D" })
            {
                if (!AssetDatabase.IsValidFolder($"{parent}/{part}")) AssetDatabase.CreateFolder(parent, part);
                parent = $"{parent}/{part}";
            }

            var up = Mathf.Abs(Vector3.Dot(vehicleDir.normalized, Vector3.up)) > 0.95f ? Vector3.forward : Vector3.up;
            var root = new GameObject(name);
            var beam = new GameObject("Beam");
            beam.transform.SetParent(root.transform, false);
            beam.transform.localRotation = F16DModel.LocalLook(target, vehicleDir, up);
            var s = F16DModel.Scale(target);
            beam.transform.localScale = Vector3.one / Mathf.Max(0.01f, s);
            var light = beam.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = color;
            light.range = range;
            light.spotAngle = angle;
            light.innerSpotAngle = angle * 0.55f;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }
    }
}
