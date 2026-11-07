using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>
    /// Kiểm tra model khoang động cơ DEUTZ TCD2011 F16D (LVS-ANIM-F16D-11, #111):
    /// - Nhóm Engine có đủ 11 bộ phận bắt buộc, tổng số tam giác ≤ 20.000, nằm gọn trong khoang máy.
    /// - Cửa thăm hông phải (Side Door R) mở −75° quanh trục đứng thì mở ra ngoài (+X), mang theo Logo R và khoá Body_SideDoor_Lock_R.
    /// - Nắp trên (Middle Trapdoor Front) mở −55° quanh trục ngang thì nâng mép trước lên (+Y).
    /// - Que thăm nhớt (Engine_Dipstick) rút ra 0,22 m đi lên và ra phía cửa hông.
    /// </summary>
    public class F16DEngineModelTests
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
        public void Khoang_dong_co_co_du_bo_phan_va_so_tam_giac_trong_gioi_han()
        {
            var eng = T("Engine");
            string[] expected =
            {
                "Engine_Block", "Engine_Dipstick", "Engine_OilFillerCap", "Engine_CoolantReservoir",
                "Engine_Radiator", "Engine_Belt", "Engine_AirFilter", "Engine_HydraulicTank",
                "Engine_TransmissionDipstick", "Engine_Battery_1", "Engine_Battery_2",
            };
            foreach (var n in expected)
                Assert.That(T(n).parent, Is.EqualTo(eng), n);

            var tris = eng.GetComponentsInChildren<MeshFilter>().Sum(mf => mf.sharedMesh.triangles.Length / 3);
            Assert.That(tris, Is.InRange(500, 20000), "tổng số tam giác nhóm Engine ≤ 20k");

            var bounds = VertexBounds(eng);
            Assert.That(bounds.min.x, Is.GreaterThan(0.45f), "nằm trong khoang hông phải");
            Assert.That(bounds.max.x, Is.LessThan(1.145f), "không xuyên ra ngoài cửa thăm khi đóng");
        }

        [Test]
        public void Cua_hong_va_nap_tren_mo_ra_ngoai_va_len_tren()
        {
            var door = T("Side Door R");
            var latch = T("Body_SideDoor_Lock_R");
            var trap = T("Middle Trapdoor Front");
            Assert.That(latch.parent, Is.EqualTo(door), "khoá phải gắn trên cánh cửa phải");
            Assert.That(T("Logo R").parent, Is.EqualTo(door), "Logo R gắn trên cánh cửa phải");

            var doorBefore = VertexBounds(door);
            door.localRotation *= Quaternion.AngleAxis(-75f, Axis(door, Vector3.up));
            var doorAfter = VertexBounds(door);
            Assert.That(doorAfter.max.x, Is.GreaterThan(doorBefore.max.x + 0.6f), "cửa hông phải mở ra ngoài (+X)");

            var trapBefore = VertexBounds(trap);
            trap.localRotation *= Quaternion.AngleAxis(-55f, Axis(trap, Vector3.right));
            var trapAfter = VertexBounds(trap);
            Assert.That(trapAfter.max.y, Is.GreaterThan(trapBefore.max.y + 0.4f), "nắp trên mở nâng lên (+Y)");
        }

        [Test]
        public void Que_tham_nhot_rut_len_va_ra_phia_cua_hong()
        {
            var stick = T("Engine_Dipstick");
            var p0 = stick.position;
            stick.localPosition += stick.localRotation * Axis(stick, new Vector3(0.14f, 0.99f, 0f)) * 0.22f;
            var d = stick.position - p0;
            Assert.That(d.magnitude, Is.EqualTo(0.22f).Within(0.005f));
            Assert.That(d.y, Is.GreaterThan(0.20f), "rút lên trên");
            Assert.That(d.x, Is.GreaterThan(0.02f), "nghiêng ra phía cửa hông phải");
        }
    }
}
