using System.Collections.Generic;
using System.IO;
using AGVS.Scenarios.Apron;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Dựng cảnh con <c>Apron_TSN_Lighting</c> (MAP-06): mặt trời / trăng, bầu trời Procedural, hai Volume hậu kỳ riêng
    /// ngày / đêm (không sửa Global Volume Profile dùng chung — 05 §1), cột đèn pha sân đỗ (Spot realtime không bóng,
    /// Forward+), đèn mép đường lăn xanh dương (mesh phát sáng gộp một renderer), reflection probe cho mặt đường ướt và
    /// <see cref="ApronLighting"/> với 2 preset. Asset (material, profile) chỉ tạo khi chưa có — chỉnh tay được giữ.
    /// </summary>
    internal static class ApronLightingBuilder
    {
        private const string MatDir = "Assets/_AGVS/Art/Materials/Apron";
        private const string ProfileDir = "Assets/_AGVS/ScriptableObjects/Config";
        private const string MeshDir = "Assets/_AGVS/Art/Models/Apron/Generated";
        private const string MastModelPath = "Assets/_AGVS/Art/Models/Apron/HighMast/HighMast.fbx";
        private const string MastPrefabPath = "Assets/_AGVS/Prefabs/Environment/Apron/Airport/PF_Apron_HighMast.prefab";
        private const float MastHeight = 28f;
        private const float EdgeLightSpacing = 30f;

        public static ApronLighting Build(Transform root, ApronLayout l)
        {
            var sun = new GameObject("Sun", typeof(Light)).GetComponent<Light>();
            sun.transform.SetParent(root, false);
            sun.type = LightType.Directional;
            sun.lightmapBakeType = LightmapBakeType.Realtime;
            sun.shadows = LightShadows.Soft;

            var sky = Skybox();
            var day = Volume(root, "Volume_Day", Profile("VP_Apron_Day", false), 20);
            var night = Volume(root, "Volume_Night", Profile("VP_Apron_Night", true), 21);

            var floods = new List<Light>();
            var emissives = new List<Renderer>();
            Masts(root, l, floods, emissives);
            var edges = EdgeLights(root, l);
            if (edges != null) emissives.Add(edges);

            var probeGo = new GameObject("ReflectionProbe_Apron", typeof(ReflectionProbe));
            probeGo.transform.SetParent(root, false);
            probeGo.transform.position = new Vector3(250f, 12f, 260f);
            var probe = probeGo.GetComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.IndividualFaces;
            probe.size = new Vector3(700f, 60f, 260f);
            probe.resolution = 256;
            probe.boxProjection = false;
            probe.hdr = false; // kẹp phản xạ về [0,1]: không để điểm HDR rất sáng (đèn, bầu trời) bị mặt ướt hắt thành mảng chói

            var go = new GameObject("ApronLighting", typeof(ApronLighting));
            go.transform.SetParent(root, false);
            var lighting = go.GetComponent<ApronLighting>();
            lighting.Setup(sun, sky, day, night, probe, floods, emissives);
            var so = new SerializedObject(lighting);
            SetPreset(so.FindProperty("_day"), DayPreset());
            SetPreset(so.FindProperty("_night"), NightPreset());
            so.ApplyModifiedPropertiesWithoutUndo();
            return lighting;
        }

        // ------------------------------------------------------------------ preset
        // ngày 9:00 tại TP.HCM (10,8° Bắc): mặt trời cao ~40°, hướng đông – đông nam
        private static ApronLighting.Preset DayPreset() => new()
        {
            sunEuler = new Vector3(42f, 115f, 0f),
            sunColor = new Color(1f, 0.95f, 0.88f),
            sunIntensity = 1.5f,
            sunShadows = true,
            ambientSky = new Color(0.56f, 0.66f, 0.8f),
            ambientEquator = new Color(0.5f, 0.52f, 0.5f),
            ambientGround = new Color(0.3f, 0.28f, 0.24f),
            skyExposure = 1.15f,
            skyTint = new Color(0.48f, 0.52f, 0.58f),
            atmosphere = 1.05f,
            fogColor = new Color(0.72f, 0.78f, 0.86f),
            clearVisibility = 7000f,
            floodlights = 0f,
            emissive = 0f,
        };

        // đêm: trăng xanh lạnh rất yếu (giữ bóng đổ mờ để hình khối còn đọc được), đèn pha sân đỗ trắng ấm
        private static ApronLighting.Preset NightPreset() => new()
        {
            sunEuler = new Vector3(55f, 300f, 0f),
            sunColor = new Color(0.55f, 0.65f, 0.9f),
            sunIntensity = 0.06f,
            sunShadows = false,
            ambientSky = new Color(0.035f, 0.045f, 0.075f),
            ambientEquator = new Color(0.03f, 0.03f, 0.04f),
            ambientGround = new Color(0.015f, 0.015f, 0.015f),
            skyExposure = 0.08f,
            skyTint = new Color(0.2f, 0.25f, 0.4f),
            atmosphere = 0.4f,
            fogColor = new Color(0.05f, 0.055f, 0.07f),
            clearVisibility = 4500f,
            floodlights = 1500f, // URP suy giảm 1/d²: ~1 lux-tương-đương ở 40 m
            emissive = 6f,
        };

        private static void SetPreset(SerializedProperty p, ApronLighting.Preset v)
        {
            p.FindPropertyRelative("sunEuler").vector3Value = v.sunEuler;
            p.FindPropertyRelative("sunColor").colorValue = v.sunColor;
            p.FindPropertyRelative("sunIntensity").floatValue = v.sunIntensity;
            p.FindPropertyRelative("sunShadows").boolValue = v.sunShadows;
            p.FindPropertyRelative("ambientSky").colorValue = v.ambientSky;
            p.FindPropertyRelative("ambientEquator").colorValue = v.ambientEquator;
            p.FindPropertyRelative("ambientGround").colorValue = v.ambientGround;
            p.FindPropertyRelative("skyExposure").floatValue = v.skyExposure;
            p.FindPropertyRelative("skyTint").colorValue = v.skyTint;
            p.FindPropertyRelative("atmosphere").floatValue = v.atmosphere;
            p.FindPropertyRelative("fogColor").colorValue = v.fogColor;
            p.FindPropertyRelative("clearVisibility").floatValue = v.clearVisibility;
            p.FindPropertyRelative("floodlights").floatValue = v.floodlights;
            p.FindPropertyRelative("emissive").floatValue = v.emissive;
        }

        // ------------------------------------------------------------------ bầu trời + volume
        private static Material Skybox()
        {
            var path = $"{MatDir}/M_Apron_Sky.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Skybox/Procedural")) { name = "M_Apron_Sky" };
                m.SetFloat("_SunSize", 0.035f);
                m.SetFloat("_SunSizeConvergence", 6f);
                m.SetColor("_GroundColor", new Color(0.37f, 0.36f, 0.33f));
                AssetDatabase.CreateAsset(m, path);
            }
            // Không vẽ đĩa mặt trời: đĩa HDR rất sáng bị mặt đường ướt / vũng nước và Reflection Probe hắt lại → bloom trắng cả
            // mảng sân. Ánh nắng vẫn có từ Directional Light (đốm bóng nhỏ đúng vật lý).
            m.SetFloat("_SunDisk", 0f);
            m.DisableKeyword("_SUNDISK_HIGH_QUALITY");
            m.DisableKeyword("_SUNDISK_SIMPLE");
            m.EnableKeyword("_SUNDISK_NONE");
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Volume Volume(Transform root, string name, VolumeProfile profile, int priority)
        {
            var go = new GameObject(name, typeof(Volume));
            go.transform.SetParent(root, false);
            var v = go.GetComponent<Volume>();
            v.isGlobal = true;
            v.priority = priority;
            v.sharedProfile = profile;
            return v;
        }

        private static VolumeProfile Profile(string name, bool night)
        {
            var path = $"{ProfileDir}/{name}.asset";
            var p = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (p != null) return p;
            p = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(p, path);

            var tone = p.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);
            var color = p.Add<ColorAdjustments>(true);
            color.postExposure.Override(night ? 0.7f : 0f);
            color.contrast.Override(night ? 12f : 8f);
            color.saturation.Override(night ? -12f : 6f);
            color.colorFilter.Override(night ? new Color(0.86f, 0.9f, 1f) : Color.white);
            var bloom = p.Add<Bloom>(true);
            bloom.threshold.Override(night ? 0.85f : 1.1f);
            bloom.intensity.Override(night ? 1.2f : 0.25f);
            bloom.scatter.Override(night ? 0.75f : 0.6f);
            bloom.clamp.Override(night ? 30f : 8f); // chặn điểm quá sáng làm loá cả khung hình
            var vignette = p.Add<Vignette>(true);
            vignette.intensity.Override(night ? 0.28f : 0.15f);
            vignette.smoothness.Override(0.45f);
            var wb = p.Add<WhiteBalance>(true);
            wb.temperature.Override(night ? -8f : 4f);
            foreach (var c in p.components) AssetDatabase.AddObjectToAsset(c, p);
            EditorUtility.SetDirty(p);
            AssetDatabase.SaveAssets();
            return p;
        }

        // ------------------------------------------------------------------ cột đèn pha
        /// <summary>
        /// Cột đèn pha cao 28 m: một dãy giữa các stand sát mặt nhà ga (chiếu ra phía đuôi tàu bay), 2 cột ở bãi GSE,
        /// 1 cột ở chỗ cắt. Mỗi cột 1 Spot rộng, không bóng — đủ sáng để đọc vạch, rẻ trong Forward+.
        /// </summary>
        private static void Masts(Transform root, ApronLayout l, List<Light> floods, List<Renderer> emissives)
        {
            var group = new GameObject("Floodlights").transform;
            group.SetParent(root, false);
            var prefab = MastPrefab();

            var spots = new List<(Vector2 pos, float yaw, float pitch)>();
            var xs = new List<float>();
            foreach (var s in l.stands)
                if (s.contact) xs.Add(s.nose.x);
            xs.Sort();
            for (var i = 0; i + 1 < xs.Count; i++) // giữa hai stand, ngoài đường công vụ sát nhà ga
                spots.Add((new Vector2((xs[i] + xs[i + 1]) * 0.5f, l.terminalFrontZ - 16f), 180f, 58f));
            foreach (var s in l.stands)
                if (s.headingDeg != 0f) spots.Add((s.nose + new Vector2(36f, 0f), 0f, 70f)); // hàng stand bên kia đường lăn
            foreach (var a in l.areas)
            {
                if (a.kind != AreaKind.GsePark) continue;
                var min = new Vector2(float.MaxValue, float.MaxValue);
                var max = new Vector2(float.MinValue, float.MinValue);
                foreach (var p in a.polygon) { min = Vector2.Min(min, p); max = Vector2.Max(max, p); }
                spots.Add((new Vector2(Mathf.Lerp(min.x, max.x, 0.25f), (min.y + max.y) * 0.5f), 0f, 88f));
                spots.Add((new Vector2(Mathf.Lerp(min.x, max.x, 0.75f), (min.y + max.y) * 0.5f), 0f, 88f));
            }
            foreach (var c in l.crossings) spots.Add((c.center + new Vector2(14f, 0f), 270f, 70f));
            // đường công vụ cách dãy cột nhà ga ~70 m → tối; thêm cột ven đường mỗi 90 m, chiếu thẳng xuống
            foreach (var r in l.roads)
            {
                if (r.kind != RoadKind.ServiceRoad || r.width < 10f || r.points.Count < 2) continue; // đường sát nhà ga đã có dãy cột trước nhà ga
                for (var k = 0; k + 1 < r.points.Count; k++)
                {
                    var a = r.points[k];
                    var b = r.points[k + 1];
                    var len = Vector2.Distance(a, b);
                    if (len < 60f) continue;
                    var dir = (b - a) / len;
                    var side = new Vector2(-dir.y, dir.x) * (r.width * 0.5f + 3f);
                    for (var d = 45f; d < len; d += 90f) spots.Add((a + dir * d + side, 0f, 88f));
                }
            }

            var i2 = 0;
            foreach (var (pos, yaw, pitch) in spots)
            {
                var mast = new GameObject($"Mast_{++i2:00}").transform;
                mast.SetParent(group, false);
                mast.position = ApronGeometry.ToWorld(pos);
                var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, mast);
                model.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
                foreach (var t in model.GetComponentsInChildren<Transform>(true))
                {
                    t.gameObject.layer = Mathf.Max(0, LayerMask.NameToLayer("Obstacle"));
                    t.gameObject.isStatic = true;
                }
                foreach (var r in model.GetComponentsInChildren<MeshRenderer>(true))
                    if (r.name.StartsWith("Lens")) emissives.Add(r);

                var lightGo = new GameObject("Spot", typeof(Light));
                lightGo.transform.SetParent(mast, false);
                lightGo.transform.localPosition = new Vector3(0f, MastHeight, 0f);
                lightGo.transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
                var light = lightGo.GetComponent<Light>();
                light.type = LightType.Spot;
                light.lightmapBakeType = LightmapBakeType.Realtime; // mặc định của Light mới có thể là Baked → không chiếu khi chưa bake
                light.spotAngle = 120f;
                light.innerSpotAngle = 70f;
                light.range = 120f;
                light.color = new Color(1f, 0.86f, 0.66f); // natri cao áp / LED 3000 K
                light.shadows = LightShadows.None;
                light.intensity = 0f;
                light.enabled = false;
                floods.Add(light);
            }
        }

        /// <summary>
        /// Prefab cột đèn từ <c>HighMast.fbx</c> (object <c>Pole|Housing|Lens_LOD0..2</c>, script Blender
        /// <c>AGVS_Model_3D/Environment/HighMast/02_Blender/build_high_mast.py</c>). Xoá prefab rồi dựng lại khi xuất lại FBX.
        /// </summary>
        private static GameObject MastPrefab()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(MastPrefabPath);
            if (existing != null) return existing;
            var materials = new Dictionary<string, Material>
            {
                ["Pole"] = Lit("M_Apron_LightPole", new Color(0.55f, 0.56f, 0.57f), Color.black),
                ["Housing"] = Lit("M_Apron_LightHousing", new Color(0.2f, 0.21f, 0.2f), Color.black),
                ["Lens"] = Lit("M_Apron_LampHead", new Color(0.95f, 0.92f, 0.85f), new Color(1f, 0.85f, 0.62f)),
            };
            var root = new GameObject("PF_Apron_HighMast");
            var importer = (ModelImporter)AssetImporter.GetAtPath(MastModelPath);
            importer.importNormals = ModelImporterNormals.Calculate; // CAD không có normal
            importer.normalSmoothingAngle = 40f;
            importer.bakeAxisConversion = true;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.SaveAndReimport();
            var model = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(MastModelPath), root.transform);
            Object.DestroyImmediate(model.GetComponent<LODGroup>()); // Unity tự tạo khi tên có đuôi _LOD<n>; dùng LODGroup ở gốc prefab
            var heights = new[] { 0.06f, 0.015f, 0.002f }; // cột cao nên giữ xa; chỉ ẩn khi rất nhỏ trên màn hình
            var lods = new LOD[heights.Length];
            for (var i = 0; i < heights.Length; i++)
            {
                var renderers = new List<Renderer>();
                foreach (var r in model.GetComponentsInChildren<MeshRenderer>())
                {
                    var parts = r.name.Split("_LOD");
                    if (parts[1] != i.ToString()) continue;
                    r.sharedMaterial = materials[parts[0]];
                    renderers.Add(r);
                }
                lods[i] = new LOD(heights[i], renderers.ToArray());
            }
            root.AddComponent<LODGroup>().SetLODs(lods);
            var box = root.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, MastHeight * 0.5f, 0f);
            box.size = new Vector3(0.8f, MastHeight, 0.8f);
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, MastPrefabPath);
            Object.DestroyImmediate(root);
            return prefab;
        }

        /// <summary>Đèn mép đường lăn sân đỗ (xanh dương, Annex 14 §5.3.18) mỗi 30 m hai bên — gộp một mesh.</summary>
        private static Renderer EdgeLights(Transform root, ApronLayout l)
        {
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            var proto = tmp.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(tmp);
            var combine = new List<CombineInstance>();
            var left = new List<Vector2>();
            var right = new List<Vector2>();
            foreach (var r in l.roads)
            {
                if (r.kind != RoadKind.Taxilane && r.kind != RoadKind.Taxiway) continue;
                ApronGeometry.Ribbon(r.points, r.width + 1.5f, left, right);
                foreach (var side in new[] { left, right })
                {
                    var len = ApronGeometry.Length(side);
                    for (var d = 0f; d <= len; d += EdgeLightSpacing)
                    {
                        var p = PointAt(side, d);
                        combine.Add(new CombineInstance
                        {
                            mesh = proto,
                            transform = Matrix4x4.TRS(ApronGeometry.ToWorld(p, 0.18f), Quaternion.identity, new Vector3(0.25f, 0.18f, 0.25f)),
                        });
                    }
                }
            }
            if (combine.Count == 0) return null;
            var mesh = new Mesh { name = "EdgeLights_Blue", indexFormat = IndexFormat.UInt32 };
            mesh.CombineMeshes(combine.ToArray(), true, true);
            Directory.CreateDirectory(MeshDir);
            var path = $"{MeshDir}/EdgeLights_Blue.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) { existing.Clear(); EditorUtility.CopySerialized(mesh, existing); mesh = existing; }
            else AssetDatabase.CreateAsset(mesh, path);
            var go = new GameObject("EdgeLights_Blue", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(root, false);
            go.isStatic = true;
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = Lit("M_Apron_EdgeLight_Blue", new Color(0.15f, 0.3f, 1f), new Color(0.15f, 0.35f, 1f));
            mr.shadowCastingMode = ShadowCastingMode.Off;
            return mr;
        }

        private static Vector2 PointAt(List<Vector2> line, float distance)
        {
            for (var i = 0; i < line.Count - 1; i++)
            {
                var seg = Vector2.Distance(line[i], line[i + 1]);
                if (distance <= seg) return Vector2.Lerp(line[i], line[i + 1], seg < 1e-4f ? 0f : distance / seg);
                distance -= seg;
            }
            return line[^1];
        }

        private static GameObject Cube(Transform parent, string name, Vector3 pos, Vector3 size, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            go.layer = Mathf.Max(0, LayerMask.NameToLayer("Obstacle"));
            go.isStatic = true;
            return go;
        }

        private static Material Lit(string name, Color baseColor, Color emission)
        {
            var path = $"{MatDir}/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name, enableInstancing = true };
            m.SetColor("_BaseColor", baseColor);
            m.SetFloat("_Smoothness", 0.3f);
            if (emission.maxColorComponent > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                // màu phát sáng gốc = 1×; ApronLighting nhân hệ số theo ngày / đêm (ban ngày 0 → tắt)
                m.SetColor("_EmissionColor", emission);
            }
            AssetDatabase.CreateAsset(m, path);
            return m;
        }
    }
}
