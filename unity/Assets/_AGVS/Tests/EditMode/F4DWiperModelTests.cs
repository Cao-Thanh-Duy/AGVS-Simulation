using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>
    /// Model gạt mưa / rửa kính F4D cho LVS-ANIM-F4D-07 (#91): cần gạt quét 90° quanh pháp tuyến kính (trục, chiều như
    /// <c>F4DExploreCatalog.WiperDemo</c>) thì cần + lưỡi vẫn nằm trong khung kính; hai vòi phun nhỏ dưới chân kính chắn gió.
    /// </summary>
    public class F4DWiperModelTests
    {
        private const string F4DFbx = "Assets/_AGVS/Art/Models/Vehicles/F4D/Src/F4D.fbx";
        private GameObject _f4d;

        [TearDown]
        public void TearDown()
        {
            if (_f4d != null) Object.DestroyImmediate(_f4d);
        }

        private Transform Find(string name) => _f4d.GetComponentsInChildren<Transform>(true).First(t => t.name == name);

        private static Bounds Union(Transform t)
        {
            var rs = t.GetComponentsInChildren<Renderer>();
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        [TestCase("Wiper_Front_Arm", "Glass_Windshield", 0f, 0.3f, 0.954f, -1f)]
        [TestCase("Wiper_Rear_Motor", "Glass_RearWindow", 0.042f, -0.426f, 0.904f, 1f)]
        public void Can_gat_quet_90_do_van_nam_trong_khung_kinh(string arm, string glass, float ax, float ay, float az, float sign)
        {
            // Arrange
            _f4d = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(F4DFbx));
            var t = Find(arm);
            var g = Find(glass).GetComponent<Renderer>().bounds;
            var rest = t.localRotation;
            const float tol = 0.02f;

            foreach (var deg in new[] { 0f, 30f, 60f, 90f })
            {
                // Act
                t.localRotation = rest * Quaternion.AngleAxis(sign * deg, new Vector3(ax, ay, az).normalized);
                var b = Union(t);

                // Assert
                Assert.That(b.min.x, Is.GreaterThan(g.min.x - tol), $"{arm} {deg}° lọt ra trái kính");
                Assert.That(b.max.x, Is.LessThan(g.max.x + tol), $"{arm} {deg}° lọt ra phải kính");
                Assert.That(b.min.y, Is.GreaterThan(g.min.y - tol), $"{arm} {deg}° lọt xuống dưới kính");
                Assert.That(b.max.y, Is.LessThan(g.max.y + tol), $"{arm} {deg}° lọt lên trên kính");
            }
            t.localRotation = rest;
            Assert.That(Union(t).max.y, Is.GreaterThan(g.center.y), $"{arm}: vị trí nghỉ ở nửa trên kính (mô-tơ ở mép trên)");
        }

        [Test]
        public void Hai_voi_phun_nuoc_nho_nam_duoi_chan_kinh_chan_gio()
        {
            // Arrange
            _f4d = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(F4DFbx));
            var glass = Find("Glass_Windshield").GetComponent<Renderer>().bounds;

            foreach (var name in new[] { "Body_Washer_Nozzle_L", "Body_Washer_Nozzle_R" })
            {
                // Act
                var n = Find(name);
                var b = n.GetComponent<Renderer>().bounds;

                // Assert
                Assert.That(n.parent.name, Is.EqualTo("Body"), name);
                Assert.That(Quaternion.Angle(n.localRotation, Quaternion.identity), Is.LessThan(0.01f), $"{name} rotation 0");
                Assert.That(Mathf.Max(b.size.x, b.size.y), Is.LessThan(0.025f), $"{name} cỡ ~15 × 10 mm");
                Assert.That(b.max.y, Is.LessThan(glass.min.y + 0.01f), $"{name} ở chân kính");
                Assert.That(b.center.x, Is.InRange(glass.min.x, glass.max.x), $"{name} trong bề ngang kính");
            }
        }
    }
}
