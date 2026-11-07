using System.Collections.Generic;
using System.IO;
using AGVS.Scenarios.Apron;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Atlas mặt biển báo (MAP-04): 8 × 8 ô 256 px = 2048 px, mỗi ô một mặt biển (tốc độ, STOP, nhường tàu bay, cấm vào,
    /// khu vực hạn chế, vùng an toàn, luồng khí phản lực, chỉ hướng, số stand…) + 1 ô lưng biển. Mặt biển vẽ bằng camera trực
    /// giao trong Editor (hình khối + chữ Be Vietnam Pro Bold, tiếng Việt kèm tiếng Anh) rồi ghép vào một PNG — nên mọi biển
    /// dùng chung 1 material, 1 texture; danh sách ô lấy từ bố cục (số stand mới tự có ô mới).
    /// </summary>
    internal static class ApronSignAtlas
    {
        public const string Dir = "Assets/_AGVS/Art/Textures/Apron/Signs";
        public const string AtlasPath = Dir + "/T_Sign_Atlas.png";
        public const int Cell = 256, Cols = 8, Size = Cell * Cols;
        public const string BackKey = "back";
        private const int BakeLayer = 31;

        private static readonly Color Red = new(0.78f, 0.06f, 0.07f), Yellow = new(1f, 0.80f, 0.02f), Blue = new(0.02f, 0.30f, 0.60f),
            Green = new(0.02f, 0.47f, 0.25f), White = new(0.96f, 0.96f, 0.94f), Black = new(0.05f, 0.05f, 0.05f);

        /// <summary>Khoá mặt biển theo loại + giá trị — cũng là khoá ô trong atlas.</summary>
        public static string KeyOf(SignDef s) => s.kind switch
        {
            SignKind.Speed => "speed:" + s.value,
            SignKind.StandNumber => "stand:" + s.value,
            SignKind.HeightLimit => "height:" + s.value,
            _ => s.kind.ToString().ToLowerInvariant(),
        };

        /// <summary>Danh sách khoá của bố cục, thứ tự cố định (số ô không đổi khi thêm biển cùng loại).</summary>
        public static List<string> Keys(ApronLayout l)
        {
            var keys = new List<string>();
            foreach (var s in l.signs)
            {
                var k = KeyOf(s);
                if (!keys.Contains(k)) keys.Add(k);
            }
            keys.Sort(System.StringComparer.Ordinal);
            keys.Insert(0, BackKey);
            return keys;
        }

        public static Vector2 CellOrigin(int index) => new((index % Cols) * Cell, (index / Cols) * Cell);

        /// <summary>Dựng lại atlas nếu danh sách mặt biển đổi (chữ lưu trong userData để so).</summary>
        public static Texture2D Ensure(List<string> keys)
        {
            var sig = string.Join("|", keys) + "#v2";
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(AtlasPath);
            var imp = tex != null ? (TextureImporter)AssetImporter.GetAtPath(AtlasPath) : null;
            if (tex != null && imp.userData == sig) return tex;

            Directory.CreateDirectory(Dir);
            var atlas = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            var clear = new Color32[Size * Size];
            for (var i = 0; i < clear.Length; i++) clear[i] = new Color32(140, 145, 148, 255);
            atlas.SetPixels32(clear);

            var root = new GameObject("[SignBake]") { hideFlags = HideFlags.HideAndDontSave };
            root.transform.position = new Vector3(0f, -10000f, 0f);
            var camGo = new GameObject("Cam", typeof(Camera)) { hideFlags = HideFlags.HideAndDontSave };
            camGo.transform.SetParent(root.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 0f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 0.5f;
            cam.aspect = 1f;
            cam.cullingMask = 1 << BakeLayer;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.55f, 0.57f, 0.58f);
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 50f;
            cam.enabled = false;
            var font = UiFontAssetBuilder.Ensure().bold;
            var mat = new Material(Shader.Find("Sprites/Default")) { hideFlags = HideFlags.HideAndDontSave };

            try
            {
                for (var i = 0; i < keys.Count; i++)
                {
                    var face = new Face(root.transform, mat, font);
                    Draw(keys[i], face);
                    var rt = RenderTexture.GetTemporary(Cell, Cell, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB, 8);
                    cam.targetTexture = rt;
                    cam.Render();
                    cam.targetTexture = null;
                    var prev = RenderTexture.active;
                    RenderTexture.active = rt;
                    var img = new Texture2D(Cell, Cell, TextureFormat.RGBA32, false);
                    img.ReadPixels(new Rect(0, 0, Cell, Cell), 0, 0);
                    RenderTexture.active = prev;
                    RenderTexture.ReleaseTemporary(rt);
                    var o = CellOrigin(i);
                    atlas.SetPixels((int)o.x, (int)o.y, Cell, Cell, img.GetPixels());
                    Object.DestroyImmediate(img);
                    face.Dispose();
                }
            }
            finally
            {
                Object.DestroyImmediate(mat);
                Object.DestroyImmediate(root);
            }

            File.WriteAllBytes(AtlasPath, atlas.EncodeToPNG());
            Object.DestroyImmediate(atlas);
            AssetDatabase.ImportAsset(AtlasPath, ImportAssetOptions.ForceSynchronousImport);
            imp = (TextureImporter)AssetImporter.GetAtPath(AtlasPath);
            imp.textureType = TextureImporterType.Default;
            imp.sRGBTexture = true;
            imp.alphaSource = TextureImporterAlphaSource.None;
            imp.mipmapEnabled = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.anisoLevel = 8;
            imp.maxTextureSize = Size;
            imp.textureCompression = TextureImporterCompression.CompressedHQ;
            imp.userData = sig;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(AtlasPath);
        }

        // ------------------------------------------------------------------ nội dung từng mặt biển
        private static void Draw(string key, Face f)
        {
            if (key == BackKey) { f.Rect(new Color(0.55f, 0.57f, 0.58f), 0, 0, 1, 1, 0); return; }
            if (key.StartsWith("speed:"))
            {
                var v = key.Substring(6);
                f.Rect(White, 0, 0, 1, 1, 0);
                f.Disc(Red, 0.5f);
                f.Disc(White, 0.385f);
                if (v == "25")
                {
                    f.Text(v, Black, 0, 0.07f, 0.62f, 0.4f);
                    f.Text("F16D", Black, 0, -0.22f, 0.4f, 0.14f);
                }
                else f.Text(v, Black, 0, 0, 0.62f, v.Length > 1 ? 0.42f : 0.5f);
                return;
            }
            if (key.StartsWith("height:"))
            {
                f.Rect(White, 0, 0, 1, 1, 0);
                f.Disc(Red, 0.5f);
                f.Disc(White, 0.385f);
                f.Text(key.Substring(7) + " m", Black, 0, 0, 0.6f, 0.3f);
                return;
            }
            if (key.StartsWith("stand:"))
            {
                f.Rect(Yellow, 0, 0, 1, 1, 0);
                f.Rect(Black, 0, 0, 0.92f, 0.92f, 0);
                f.Text("STAND", Yellow, 0, 0.34f, 0.5f, 0.12f);
                f.Text(key.Substring(6), Yellow, 0, -0.06f, 0.8f, 0.62f);
                return;
            }
            switch (key)
            {
                case "stop":
                    f.Oct(White, 0.5f);
                    f.Oct(Red, 0.45f);
                    f.Text("DỪNG", White, 0, 0.1f, 0.74f, 0.3f);
                    f.Text("STOP", White, 0, -0.16f, 0.5f, 0.2f);
                    break;
                case "giveway":
                    f.Rect(Red, 0, 0, 1, 1, 0);
                    f.Rect(White, 0, 0, 0.9f, 0.9f, 0);
                    f.Text("NHƯỜNG", Red, 0, 0.3f, 0.76f, 0.2f);
                    f.Text("TÀU BAY", Red, 0, 0.1f, 0.76f, 0.2f);
                    f.Text("GIVE WAY TO", Black, 0, -0.14f, 0.7f, 0.1f);
                    f.Text("AIRCRAFT", Black, 0, -0.27f, 0.7f, 0.1f);
                    break;
                case "noentry":
                    f.Rect(White, 0, 0, 1, 1, 0);
                    f.Disc(Red, 0.5f);
                    f.Rect(White, 0, 0, 0.72f, 0.17f, 0);
                    break;
                case "restricted":
                    f.Rect(White, 0, 0, 1, 1, 0);
                    f.Rect(Red, 0, 0.32f, 1, 0.36f, 0);
                    f.Text("CẤM VÀO", White, 0, 0.36f, 0.86f, 0.18f);
                    f.Text("NO ENTRY", White, 0, 0.2f, 0.7f, 0.09f);
                    f.Text("KHU VỰC", Black, 0, -0.04f, 0.8f, 0.17f);
                    f.Text("HẠN CHẾ", Black, 0, -0.22f, 0.8f, 0.17f);
                    f.Text("RESTRICTED AREA", Red, 0, -0.38f, 0.86f, 0.08f);
                    break;
                case "safetyzone":
                    f.Rect(Black, 0, 0, 1, 1, 0);
                    f.Rect(Yellow, 0, 0, 0.92f, 0.92f, 0);
                    f.Text("VÙNG AN TOÀN", Black, 0, 0.3f, 0.82f, 0.14f);
                    f.Text("KHÔNG ĐỖ", Black, 0, 0.05f, 0.8f, 0.18f);
                    f.Text("THIẾT BỊ", Black, 0, -0.15f, 0.8f, 0.18f);
                    f.Text("NO EQUIPMENT PARKING", Black, 0, -0.36f, 0.86f, 0.07f);
                    break;
                case "jetblast":
                    f.Rect(Black, 0, 0, 1, 1, 0);
                    f.Rect(Yellow, 0, 0, 0.92f, 0.92f, 0);
                    f.Tri(Black, 0, 0.18f, 0.5f, 0.42f);
                    f.Text("!", Yellow, 0, 0.14f, 0.12f, 0.26f);
                    f.Text("CHÚ Ý LUỒNG KHÍ", Black, 0, -0.14f, 0.84f, 0.1f);
                    f.Text("PHẢN LỰC", Black, 0, -0.27f, 0.7f, 0.1f);
                    f.Text("JET BLAST", Black, 0, -0.39f, 0.6f, 0.08f);
                    break;
                case "dirgse":
                    f.Rect(Blue, 0, 0, 1, 1, 0);
                    f.Arrow(White, 0, 0.18f, 0.7f, 90f);
                    f.Text("BÃI THIẾT BỊ", White, 0, -0.14f, 0.86f, 0.14f);
                    f.Text("GSE PARK", White, 0, -0.3f, 0.6f, 0.11f);
                    break;
                case "dirbaggage":
                    f.Rect(Blue, 0, 0, 1, 1, 0);
                    f.Arrow(White, 0, 0.18f, 0.7f, -90f);
                    f.Text("KHU HÀNH LÝ", White, 0, -0.14f, 0.86f, 0.14f);
                    f.Text("BAGGAGE", White, 0, -0.3f, 0.6f, 0.11f);
                    break;
                case "direxit":
                    f.Rect(Green, 0, 0, 1, 1, 0);
                    f.Arrow(White, 0, 0.22f, 0.46f, 0f);
                    f.Text("CỔNG RA VÀO", White, 0, -0.14f, 0.86f, 0.14f);
                    f.Text("EXIT GATE", White, 0, -0.3f, 0.6f, 0.11f);
                    break;
                default:
                    f.Rect(Red, 0, 0, 1, 1, 0);
                    f.Text(key.ToUpperInvariant(), White, 0, 0, 0.9f, 0.2f);
                    break;
            }
        }

        // ------------------------------------------------------------------ bộ vẽ một ô
        private sealed class Face
        {
            private readonly Transform _root;
            private readonly Material _mat;
            private readonly TMP_FontAsset _font;
            private readonly List<Object> _owned = new();
            private int _layer;

            public Face(Transform root, Material mat, TMP_FontAsset font)
            {
                _root = root;
                _mat = mat;
                _font = font;
            }

            public void Dispose()
            {
                foreach (var o in _owned) Object.DestroyImmediate(o);
                _owned.Clear();
            }

            private GameObject Shape(Color c, List<Vector2> pts)
            {
                var mesh = new Mesh { hideFlags = HideFlags.HideAndDontSave };
                var verts = new Vector3[pts.Count];
                _layer++;
                for (var i = 0; i < pts.Count; i++) verts[i] = new Vector3(pts[i].x, pts[i].y, 0f);
                var tris = new List<int>();
                for (var i = 1; i + 1 < pts.Count; i++) { tris.Add(0); tris.Add(i + 1); tris.Add(i); }
                mesh.vertices = verts;
                mesh.triangles = tris.ToArray();
                var go = new GameObject("S", typeof(MeshFilter), typeof(MeshRenderer)) { layer = BakeLayer, hideFlags = HideFlags.HideAndDontSave };
                go.transform.SetParent(_root, false);
                go.transform.localPosition = new Vector3(0f, 0f, -0.01f * _layer);
                go.GetComponent<MeshFilter>().sharedMesh = mesh;
                var m = new Material(_mat) { color = c };
                go.GetComponent<MeshRenderer>().sharedMaterial = m;
                _owned.Add(mesh);
                _owned.Add(m);
                _owned.Add(go);
                return go;
            }

            public void Rect(Color c, float cx, float cy, float w, float h, float rotDeg)
            {
                var hw = w * 0.5f;
                var hh = h * 0.5f;
                var go = Shape(c, new List<Vector2> { new(-hw, -hh), new(-hw, hh), new(hw, hh), new(hw, -hh) });
                go.transform.localPosition = new Vector3(cx, cy, go.transform.localPosition.z);
                go.transform.localRotation = Quaternion.Euler(0f, 0f, rotDeg);
            }

            public void Disc(Color c, float r)
            {
                var pts = new List<Vector2>();
                for (var i = 0; i < 48; i++)
                {
                    var a = i / 48f * Mathf.PI * 2f;
                    pts.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r);
                }
                Shape(c, pts);
            }

            public void Oct(Color c, float r)
            {
                // cạnh tám cạnh ngang / dọc: đỉnh ở 22,5° + k·45°, bán kính ngoại tiếp để cạnh chạm khung = r
                var pts = new List<Vector2>();
                var rr = r / Mathf.Cos(22.5f * Mathf.Deg2Rad);
                for (var i = 0; i < 8; i++)
                {
                    var a = (22.5f + i * 45f) * Mathf.Deg2Rad;
                    pts.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rr);
                }
                Shape(c, pts);
            }

            public void Tri(Color c, float cx, float cy, float w, float h)
            {
                var go = Shape(c, new List<Vector2> { new(-w * 0.5f, -h * 0.5f), new(0f, h * 0.5f), new(w * 0.5f, -h * 0.5f) });
                go.transform.localPosition = new Vector3(cx, cy, go.transform.localPosition.z);
            }

            /// <summary>Mũi tên dài <paramref name="len"/>; rotDeg: 0 = lên, 90 = phải, −90 = trái.</summary>
            public void Arrow(Color c, float cx, float cy, float len, float rotDeg)
            {
                var hl = len * 0.5f;
                var pts = new List<Vector2>
                {
                    new(-0.06f, -hl), new(-0.06f, hl * 0.25f), new(-0.17f, hl * 0.25f), new(0f, hl), new(0.17f, hl * 0.25f), new(0.06f, hl * 0.25f), new(0.06f, -hl),
                };
                // đa giác lõm: cắt thành thân + đầu
                var body = Shape(c, new List<Vector2> { new(-0.06f, -hl), new(-0.06f, hl * 0.3f), new(0.06f, hl * 0.3f), new(0.06f, -hl) });
                var head = Shape(c, new List<Vector2> { new(-0.18f, hl * 0.25f), new(0f, hl), new(0.18f, hl * 0.25f) });
                foreach (var g in new[] { body, head })
                {
                    g.transform.localPosition = new Vector3(cx, cy, g.transform.localPosition.z);
                    g.transform.localRotation = Quaternion.Euler(0f, 0f, -rotDeg);
                }
                _ = pts;
            }

            public void Text(string text, Color c, float cx, float cy, float w, float h)
            {
                var go = new GameObject("T", typeof(TextMeshPro)) { layer = BakeLayer, hideFlags = HideFlags.HideAndDontSave };
                go.transform.SetParent(_root, false);
                go.transform.localPosition = new Vector3(cx, cy, -0.01f * (++_layer + 20));
                var tmp = go.GetComponent<TextMeshPro>();
                tmp.font = _font;
                tmp.text = text;
                tmp.color = c;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.textWrappingMode = TextWrappingModes.NoWrap;
                tmp.rectTransform.sizeDelta = new Vector2(w, h);
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 0.05f;
                tmp.fontSizeMax = 40f;
                tmp.ForceMeshUpdate();
                _owned.Add(go);
            }
        }
    }
}
