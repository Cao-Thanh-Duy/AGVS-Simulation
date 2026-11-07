using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>
    /// Model + tư thế cuối demo của LVS-ANIM-F16D-12 (#112): bình cứu hoả tách bộ phận (loa phun là con của ống), chèn bánh
    /// sau khi xoay −19° (dựng đứng) + dời như demo thì nằm sát mặt đất cạnh lốp bánh sau trái, nắp nhiên liệu nhấc ra phía ngoài (−X).
    /// Trục đổi từ hệ xe sang local chỉ theo phép quay — như F16DModel.LocalAxis.
    /// </summary>
    public class F16DSafetyModelTests
    {
        private const string Fbx = "Assets/_AGVS/Art/Models/Vehicles/F16D/Src/F16D.fbx";
        private GameObject _f16d;

        [SetUp]
        public void SetUp() => _f16d = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Fbx));

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_f16d);

        private Transform T(string name) => _f16d.GetComponentsInChildren<Transform>(true).First(t => t.name == name);

        private Vector3 Axis(Transform t, Vector3 vehicleDir) =>
            (Quaternion.Inverse(Quaternion.Inverse(_f16d.transform.rotation) * t.rotation) * vehicleDir).normalized;

        private static Bounds VertexBounds(Transform t)
        {
            Bounds? b = null;
            foreach (var mf in t.GetComponentsInChildren<MeshFilter>())
            foreach (var v in mf.sharedMesh.vertices)
            {
                var w = mf.transform.TransformPoint(v);
                if (b == null) b = new Bounds(w, Vector3.zero);
                else { var x = b.Value; x.Encapsulate(w); b = x; }
            }
            return b.Value;
        }

        [Test]
        public void Binh_cuu_hoa_tach_bo_phan_dung_cay()
        {
            // Act
            var group = T("Equip_FireExtinguisher");
            var body = VertexBounds(T("Equip_FireExtinguisher_Body"));

            // Assert
            Assert.That(group.GetComponent<Renderer>(), Is.Null, "nhóm rỗng");
            foreach (var n in new[] { "_Body", "_Pin", "_Handle", "_Hose" })
                Assert.That(T("Equip_FireExtinguisher" + n).parent, Is.EqualTo(group), n);
            Assert.That(T("Equip_FireExtinguisher_Nozzle").parent.name, Is.EqualTo("Equip_FireExtinguisher_Hose"));
            Assert.That(body.size.y, Is.InRange(0.4f, 0.55f), "bình bột 4–6 kg cao 0,45–0,55 m");
            Assert.That(body.min.y, Is.EqualTo(group.position.y).Within(0.01f), "pivot nhóm ở đáy bình");
        }

        [TestCase("Wheel locker", -0.99f, 0.036f, -1.236f)]
        [TestCase("Wheel locker2", -0.99f, 0.06f, -2.656f)]
        public void Chen_banh_sau_demo_nam_sat_dat_canh_lop(string name, float fx, float fy, float fz)
        {
            // Arrange — như F16DExploreCatalog.ChockMove
            var t = T(name);
            var rest = t.position;
            var d = new Vector3(fx, fy, fz) - rest;

            var restRot = t.localRotation;
            var restPos = t.localPosition;
            var turn = Axis(t, Vector3.right);
            var move = Axis(t, d);

            // Act — như PartDemoPlayer: quay = rest × AngleAxis, dời = rest + restRot × trục × m
            t.localRotation = restRot * Quaternion.AngleAxis(-19f, turn);
            t.localPosition = restPos + restRot * move * d.magnitude;
            var b = VertexBounds(t);
            var tyre = VertexBounds(T("Wheel out B1"));

            // Assert
            Assert.That(b.min.y, Is.InRange(-0.03f, 0.06f), $"{name} chạm đất");
            Assert.That(b.center.x, Is.InRange(tyre.min.x - 0.05f, tyre.max.x + 0.05f), $"{name} thẳng hàng với lốp");
            var gap = Mathf.Min(Mathf.Abs(b.min.z - tyre.max.z), Mathf.Abs(b.max.z - tyre.min.z));
            Assert.That(gap, Is.LessThan(0.35f), $"{name} sát lốp (trước hoặc sau)");
        }

        [Test]
        public void Nap_nhien_lieu_nhac_ra_phia_ngoai_xe()
        {
            // Arrange
            var cap = T("Fuel Cap");
            var x0 = cap.position.x;

            // Act — dời như demo: rest + restRot × axis × 0,06
            cap.localPosition += cap.localRotation * Axis(cap, Vector3.left) * 0.06f;

            // Assert
            Assert.That(cap.position.x - x0, Is.EqualTo(-0.06f).Within(0.005f), "nắp đi ra ngoài hông trái (−X)");
        }
    }
}
