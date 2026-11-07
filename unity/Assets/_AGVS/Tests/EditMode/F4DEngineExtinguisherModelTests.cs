using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>
    /// Phần model của LVS-ANIM-F4D-09 (#93, nắp máy + khoang động cơ) và LVS-ANIM-F4D-10 (#94, bình cứu hoả tách bộ phận):
    /// đủ object, rotation 0, pivot đặt đúng chỗ cử động, khoang máy nằm gọn dưới nắp, material remap đúng tên.
    /// </summary>
    public class F4DEngineExtinguisherModelTests
    {
        private const string F4DFbx = "Assets/_AGVS/Art/Models/Vehicles/F4D/Src/F4D.fbx";

        private static readonly string[] EngineNames =
        {
            "Engine_Block", "Engine_Dipstick", "Engine_OilFillerCap", "Engine_CoolantReservoir", "Engine_Belt",
            "Engine_Radiator", "Engine_SteeringOilTank", "Engine_BrakeFluidTank", "Engine_AirFilter",
            // v2 (theo ảnh M-095 tr. 4-5)
            "Engine_ValveCover", "Engine_InjectorLines", "Engine_Alternator", "Engine_FuelFilter_1", "Engine_FuelFilter_2",
            "Engine_BrakeBooster", "Engine_RadiatorCap", "Engine_IntakeHose", "Engine_Battery",
        };

        private static readonly string[] ExtinguisherParts =
        {
            "Equip_FireExtinguisher_Body", "Equip_FireExtinguisher_Gauge", "Equip_FireExtinguisher_Pin",
            "Equip_FireExtinguisher_Handle", "Equip_FireExtinguisher_Hose", "Equip_FireExtinguisher_Nozzle",
        };

        private GameObject _f4d;

        [SetUp]
        public void SetUp()
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(F4DFbx);
            Assert.That(asset, Is.Not.Null, F4DFbx);
            _f4d = Object.Instantiate(asset);
        }

        [TearDown]
        public void TearDown()
        {
            if (_f4d != null) Object.DestroyImmediate(_f4d);
        }

        private Transform Find(string name) =>
            _f4d.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);

        private static Bounds BoundsOf(Transform t)
        {
            var rs = t.GetComponentsInChildren<Renderer>(true);
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        [Test]
        public void Moi_object_moi_co_rotation_0_tru_canh_quat()
        {
            // Arrange
            var all = _f4d.GetComponentsInChildren<Transform>(true).Where(t => t != _f4d.transform);

            // Act
            var rotated = all.Where(t => Quaternion.Angle(t.localRotation, Quaternion.identity) > 0.01f).Select(t => t.name).ToArray();

            // Assert — cánh quạt cabin là object duy nhất có rotation từ trước (05 §5)
            Assert.That(rotated, Is.EquivalentTo(new[] { "Equip_Fan_Blades" }));
        }

        [Test]
        public void Nap_may_co_pivot_o_ban_le_sau_va_xoay_quanh_X_nhac_mep_truoc()
        {
            // Arrange
            var hood = Find("Body_Hood");
            var handle = Find("Body_Hood_Handle");
            Assert.That(Find("Body_Hood_Hinge_L"), Is.Not.Null);
            Assert.That(Find("Body_Hood_Hinge_R"), Is.Not.Null);
            foreach (var s in new[] { "L", "R" }) Assert.That(Find("Body_Hood_Strut_" + s + "_Rod")?.parent?.name, Is.EqualTo("Body_Hood_Strut_" + s));
            Assert.That(handle.parent, Is.EqualTo(hood), "tay nắm đi theo nắp");
            Assert.That(Find("Decal_Hood_AGVS").parent, Is.EqualTo(hood), "mặt trên nắp (decal) đi theo nắp");
            var closedY = handle.position.y;

            // Act — mở nắp 40° theo một trong hai chiều quanh trục X local
            hood.localRotation = Quaternion.Euler(-40f, 0f, 0f);
            var openA = handle.position.y;
            hood.localRotation = Quaternion.Euler(40f, 0f, 0f);
            var openB = handle.position.y;

            // Assert
            Assert.That(hood.position.y, Is.EqualTo(1.23f).Within(0.02f), "trục bản lề cao 1,23 m");
            Assert.That(hood.position.z, Is.EqualTo(0.13f).Within(0.02f), "trục bản lề sát kính chắn gió (z = +0,13)");
            Assert.That(Mathf.Max(openA, openB) - closedY, Is.GreaterThan(0.3f), "mở 40° nhấc tay nắm lên > 0,3 m");
        }

        [Test]
        public void Khoang_dong_co_du_bo_phan_nam_gon_duoi_nap_va_dung_material()
        {
            // Arrange
            var hoodTop = BoundsOf(Find("Decal_Hood_AGVS"));

            foreach (var n in EngineNames)
            {
                // Act
                var t = Find(n);

                // Assert
                Assert.That(t, Is.Not.Null, $"thiếu {n}");
                var b = BoundsOf(t);
                Assert.That(b.max.y, Is.LessThan(hoodTop.min.y), $"{n} nhô lên quá nắp");
                Assert.That(Mathf.Abs(b.max.x) < 0.71f && Mathf.Abs(b.min.x) < 0.71f, Is.True, $"{n} lấn ra ngoài vách khoang (±0,72)");
                Assert.That(b.min.y, Is.GreaterThan(0.21f), $"{n} thấp hơn sàn khoang");
                Assert.That(b.min.z > 0.08f && b.max.z < 1.30f, Is.True, $"{n} lấn qua vách lửa / tấm trước");
                foreach (var m in t.GetComponent<Renderer>().sharedMaterials)
                    Assert.That(m.name, Does.StartWith("M_F4D_"), $"{n} dùng material nhúng ({m.name}) — thiếu remap trong F4D.fbx.meta");
            }
        }

        [TestCase("L")]
        [TestCase("R")]
        public void Ty_chong_khi_xoay_va_duoi_nhu_demo_thi_dau_can_bam_diem_bat_duoi_nap_mo_40_do(string side)
        {
            // Arrange — số giống F4DExploreCatalog.HoodStruts (thân −33,6°, cần trượt 0,259 m dọc (0; 0,3939; 0,9191))
            var hood = Find("Body_Hood");
            var strut = Find("Body_Hood_Strut_" + side);
            var rod = Find("Body_Hood_Strut_" + side + "_Rod");
            var mountOnHood = hood.InverseTransformPoint(rod.position);
            var closedLen = Vector3.Distance(strut.position, rod.position);

            // Act
            hood.localRotation = Quaternion.AngleAxis(-40f, Vector3.right);
            strut.localRotation = Quaternion.AngleAxis(-33.6f, Vector3.right);
            rod.localPosition += new Vector3(0f, 0.3939f, 0.9191f) * 0.259f;

            // Assert
            Assert.That(Vector3.Distance(rod.position, hood.TransformPoint(mountOnHood)), Is.LessThan(0.01f),
                "đầu cần ty chống bám điểm bắt dưới nắp khi nắp mở 40°");
            Assert.That(closedLen, Is.InRange(0.40f, 0.50f), "ty chống khi đóng dài ~0,46 m");
        }

        [Test]
        public void Binh_cuu_hoa_tach_bo_phan_cao_khoang_38_cm_va_gia_dung_yen()
        {
            // Arrange
            var group = Find("Equip_FireExtinguisher");

            // Act
            var b = BoundsOf(group);

            // Assert
            Assert.That(group.GetComponent<Renderer>(), Is.Null, "nhóm rỗng (pivot tâm đáy bình)");
            foreach (var n in ExtinguisherParts) Assert.That(Find(n), Is.Not.Null, $"thiếu {n}");
            Assert.That(Find("Equip_FireExtinguisher_Nozzle").parent.name, Is.EqualTo("Equip_FireExtinguisher_Hose"));
            Assert.That(Find("Equip_FireExtinguisher_Bracket").parent.name, Is.EqualTo("Equipment"), "giá treo không đi theo bình");
            Assert.That(b.size.y, Is.InRange(0.34f, 0.42f), "bình 2 kg cao ≈ 0,38 m");
            Assert.That(b.min.y, Is.EqualTo(group.position.y).Within(0.01f), "pivot nhóm ở đáy bình");
        }
    }
}
