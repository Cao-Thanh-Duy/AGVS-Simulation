using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>
    /// Model gạt mưa / rửa kính / còi F16D cho LVS-ANIM-F16D-07 (#107): cần gạt trước quét 0–80° quanh pháp tuyến kính
    /// (chiều như demo) và cần gạt sau quét 0–160° quanh trục dọc xe vẫn nằm trong khung kính; có 2 vòi phun dưới chân kính
    /// trước và điểm phát còi.
    /// </summary>
    public class F16DWiperModelTests
    {
        private const string Fbx = "Assets/_AGVS/Art/Models/Vehicles/F16D/Src/F16D.fbx";
        private GameObject _f16d;

        [SetUp]
        public void SetUp() => _f16d = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Fbx));

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_f16d);

        private Transform T(string name) =>
            _f16d.GetComponentsInChildren<Transform>(true).First(t => t.name == name);

        /// <summary>Hộp bao theo từng đỉnh mesh (Renderer.bounds của object xoay rộng hơn thực tế).</summary>
        private static Bounds Union(Transform t)
        {
            Bounds? b = null;
            foreach (var mf in t.GetComponentsInChildren<MeshFilter>())
            foreach (var v in mf.sharedMesh.vertices)
            {
                var w = mf.transform.TransformPoint(v);
                if (b == null) b = new Bounds(w, Vector3.zero);
                else { var x = b.Value; x.Encapsulate(w); b = x; }
            }
            return b ?? new Bounds(t.position, Vector3.zero);
        }

        [TestCase("Wiper L", "glass", 0f, 0.373f, 0.928f, 80f)]
        [TestCase("Wiper R", "glass", 0f, 0.373f, 0.928f, 80f)]
        [TestCase("Wiper_Rear_Arm", "Cabin Back Glass", 0f, 0f, 1f, 160f)]
        public void Can_gat_quet_van_nam_trong_khung_kinh(string arm, string glass, float ax, float ay, float az, float sweep)
        {
            // Arrange — trục như F16DModel.LocalDir: hướng hệ xe → local của cần
            var t = T(arm);
            var g = T(glass).GetComponent<Renderer>().bounds;
            var axis = t.InverseTransformDirection(_f16d.transform.TransformDirection(new Vector3(ax, ay, az))).normalized;
            var rest = t.localRotation;
            const float tol = 0.03f;

            foreach (var deg in new[] { 0f, sweep / 3f, sweep * 2f / 3f, sweep })
            {
                // Act
                t.localRotation = rest * Quaternion.AngleAxis(deg, axis);
                var b = Union(t);

                // Assert
                Assert.That(b.min.x > g.min.x - tol && b.max.x < g.max.x + tol, Is.True, $"{arm} {deg}°: ra ngoài bề ngang kính");
                // trục mô-tơ gạt trước nằm trên ốp dưới chân kính (thấp hơn mép kính ~7 cm) → mép dưới nới 0,08 m
                Assert.That(b.min.y > g.min.y - 0.08f && b.max.y < g.max.y + tol, Is.True, $"{arm} {deg}°: ra ngoài chiều cao kính — cần {b.min.y:0.000}…{b.max.y:0.000}, kính {g.min.y:0.000}…{g.max.y:0.000}");
            }
        }

        [Test]
        public void Co_2_voi_rua_kinh_duoi_chan_kinh_truoc_va_diem_phat_coi()
        {
            // Arrange
            var glass = T("glass").GetComponent<Renderer>().bounds;

            // Act
            var nozzles = new[] { "Body_Washer_Nozzle_L", "Body_Washer_Nozzle_R" }.Select(n => T(n).GetComponent<Renderer>().bounds).ToArray();
            var horn = T("Body_Horn");

            // Assert
            Assert.That(nozzles[0].center.x, Is.LessThan(0f), "vòi trái bên trái xe");
            Assert.That(nozzles[1].center.x, Is.GreaterThan(0f), "vòi phải bên phải xe");
            foreach (var b in nozzles)
            {
                Assert.That(Mathf.Max(b.size.x, b.size.y), Is.LessThan(0.03f), "vòi cỡ ~15 × 10 mm");
                Assert.That(b.center.y, Is.EqualTo(glass.min.y).Within(0.05f), "ở chân kính trước");
            }
            Assert.That(horn.position.z, Is.GreaterThan(2.2f), "còi ở đầu xe");
        }
    }
}
