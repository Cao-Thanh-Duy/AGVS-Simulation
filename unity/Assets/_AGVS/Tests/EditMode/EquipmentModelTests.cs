using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>
    /// Model thiết bị kết nối đúng quy ước (AGVS_Model_3D/Equipment): đủ tên object, mọi rotation = 0, đúng tỉ lệ thật, vòng
    /// móc/vòng càng cao ngang chốt móc kéo của xe sẽ nối (cần kéo ↔ F16D, dolly ↔ F4D).
    /// </summary>
    public class EquipmentModelTests
    {
        private const string TowbarFbx = "Assets/_AGVS/Art/Models/Equipment/Towbar/Src/Towbar.fbx";
        private const string DollyFbx = "Assets/_AGVS/Art/Models/Equipment/Dolly/Src/Dolly.fbx";
        private const string F16DFbx = "Assets/_AGVS/Art/Models/Vehicles/F16D/Src/F16D.fbx";
        private const string F4DFbx = "Assets/_AGVS/Art/Models/Vehicles/F4D/Src/F4D.fbx";
        private const string ContainerFbx = "Assets/_AGVS/Art/Models/Equipment/Container_LD3/Src/Container_LD3.fbx";

        // Bảng tên issue LVS-EQ-02 (#76); con lăn Dolly_Roller_L/R_01…06 kiểm tra riêng
        private static readonly string[] DollyNames =
        {
            "Dolly_Frame", "Dolly_Deck_Turntable", "Dolly_Walkway", "Dolly_TurntableLock",
            "Dolly_StopPin_Rear_L", "Dolly_StopPin_Rear_R", "Dolly_StopPin_Rear_L_Chain", "Dolly_StopPin_Rear_R_Chain",
            "Dolly_StopPin_Side_L", "Dolly_StopPin_Side_R", "Dolly_StopPin_Side_L_Handle", "Dolly_StopPin_Side_R_Handle",
            "Dolly_Drawbar", "Dolly_Drawbar_Handle", "Dolly_Drawbar_Eye", "Dolly_RearHitch", "Dolly_RearHitch_Pin",
            "Dolly_Axle_Front", "Dolly_Axle_Rear", "Dolly_Wheel_FL", "Dolly_Wheel_FR", "Dolly_Wheel_RL", "Dolly_Wheel_RR",
            "Dolly_Brake_Drum_RL", "Dolly_Brake_Drum_RR", "Dolly_Brake_Cable",
        };

        private static readonly string[] TowbarNames =
        {
            "Towbar_Body", "Towbar_TowingEye", "Towbar_GuideHandle", "Towbar_Head", "Towbar_Head_Jaw_L", "Towbar_Head_Jaw_R",
            "Towbar_Head_LockLever", "Towbar_ShearPin_01", "Towbar_ShearPin_02", "Towbar_ShearPin_Spare_01", "Towbar_ShearPin_Spare_02",
            "Towbar_ShearPin_Holder", "Towbar_Lift_Pump", "Towbar_Lift_PumpHandle", "Towbar_Lift_Cylinder", "Towbar_Lift_Hose",
            "Towbar_Frame", "Towbar_Axle", "Towbar_Wheel_L", "Towbar_Wheel_R",
        };

        private GameObject _inst, _vehicle;

        [TearDown]
        public void TearDown()
        {
            if (_inst != null) Object.DestroyImmediate(_inst);
            if (_vehicle != null) Object.DestroyImmediate(_vehicle);
        }

        private static GameObject Spawn(string path)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.That(asset, Is.Not.Null, path);
            return Object.Instantiate(asset);
        }

        private static Bounds WorldBounds(GameObject go)
        {
            var rs = go.GetComponentsInChildren<Renderer>();
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        private static Transform Find(GameObject root, string name) =>
            root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);

        [Test]
        public void Can_keo_day_du_ten_rotation_0_va_dung_kich_thuoc_that()
        {
            _inst = Spawn(TowbarFbx);
            foreach (var n in TowbarNames) Assert.That(Find(_inst, n), Is.Not.Null, $"thiếu {n}");
            foreach (var t in _inst.GetComponentsInChildren<Transform>(true))
            {
                Assert.That(Quaternion.Angle(t.localRotation, Quaternion.identity), Is.LessThan(0.01f), $"{t.name} có rotation");
                Assert.That((t.localScale - Vector3.one).magnitude, Is.LessThan(1e-3f), $"{t.name} có scale");
            }
            var b = WorldBounds(_inst);
            Assert.That(b.min.y, Is.EqualTo(-0.55f).Within(0.01f), "đáy bánh (mặt đất) phải ở −0,55 m dưới tâm vòng móc");
            Assert.That(b.size.z, Is.EqualTo(5.27f).Within(0.03f), "dài 5.270 mm");
            Assert.That(b.size.x, Is.EqualTo(0.904f).Within(0.02f), "rộng 904 mm");
            // mép ngoài vòng móc cách tâm ~0,1 m
            Assert.That(b.max.z, Is.GreaterThan(0.03f).And.LessThan(0.15f), "vòng móc ở đầu +Z, gốc ở tâm vòng móc");
            Assert.That(Find(_inst, "Towbar_Head_Jaw_L").position.x, Is.LessThan(0f), "ngàm trái ở phía −X");
            Assert.That(Find(_inst, "Towbar_Wheel_L").position.x, Is.LessThan(0f), "bánh trái ở phía −X");
            Assert.That(Find(_inst, "Towbar_Head").position.z, Is.LessThan(-5f), "đầu móc tàu bay ở đầu −Z");
        }

        [Test]
        public void Vong_moc_keo_cao_ngang_chot_moc_keo_sau_F16D()
        {
            _inst = Spawn(TowbarFbx);
            _vehicle = Spawn(F16DFbx);
            var pin = Find(_vehicle, "Rear Tow Hook Lock").GetComponent<Renderer>().bounds.center;
            var eyeHeight = -WorldBounds(_inst).min.y; // gốc cần kéo = tâm vòng móc, đất = đáy bánh
            Assert.That(eyeHeight, Is.EqualTo(pin.y).Within(0.03f));
        }

        [Test]
        public void Dolly_du_ten_theo_bang_issue_rotation_0_va_dung_kich_thuoc_that()
        {
            // Arrange
            _inst = Spawn(DollyFbx);

            // Act
            var b = WorldBounds(_inst);
            var deckTop = _inst.GetComponentsInChildren<Renderer>().Where(r => r.name.StartsWith("Dolly_Roller_"))
                .Max(r => r.bounds.max.y);

            // Assert
            foreach (var n in DollyNames) Assert.That(Find(_inst, n), Is.Not.Null, $"thiếu {n}");
            for (var i = 1; i <= 6; i++)
            {
                Assert.That(Find(_inst, $"Dolly_Roller_L_{i:00}"), Is.Not.Null, $"thiếu Dolly_Roller_L_{i:00}");
                Assert.That(Find(_inst, $"Dolly_Roller_R_{i:00}"), Is.Not.Null, $"thiếu Dolly_Roller_R_{i:00}");
            }
            foreach (var t in _inst.GetComponentsInChildren<Transform>(true))
            {
                Assert.That(Quaternion.Angle(t.localRotation, Quaternion.identity), Is.LessThan(0.01f), $"{t.name} có rotation");
                Assert.That((t.localScale - Vector3.one).magnitude, Is.LessThan(1e-3f), $"{t.name} có scale");
            }
            Assert.That(b.min.y, Is.EqualTo(-0.29f).Within(0.01f), "gốc = tâm khoen càng kéo, đáy bánh ở −0,29 m");
            Assert.That(deckTop - b.min.y, Is.EqualTo(0.508f).Within(0.005f), "mặt sàn (đỉnh con lăn) cao 508 mm");
            Assert.That(Find(_inst, "Dolly_Drawbar_Eye").position.magnitude, Is.LessThan(0.001f), "tâm khoen = gốc Dolly");
            Assert.That(Find(_inst, "Dolly_Deck_Turntable").position.z, Is.LessThan(-1.5f), "thân dolly ở phía −Z, càng kéo +Z");
            Assert.That(Find(_inst, "Dolly_Wheel_FL").position.z, Is.GreaterThan(Find(_inst, "Dolly_Wheel_RL").position.z),
                "bánh trước ở phía càng kéo");
            Assert.That(Find(_inst, "Dolly_Wheel_FL").position.x, Is.LessThan(0f), "bánh trái ở phía −X (như cần kéo, F4D)");
            Assert.That(Find(_inst, "Dolly_Roller_L_01").position.x, Is.LessThan(0f), "dãy con lăn trái ở phía −X");
        }

        [Test]
        public void Dolly_dat_sau_F4D_khoen_cang_nam_trong_ngam_moc_keo_sau()
        {
            // Arrange: F4D ở gốc; dolly đặt sao cho tâm khoen trùng trục chốt Hitch_Rear_Pin, bánh dolly chạm đất
            _vehicle = Spawn(F4DFbx);
            _inst = Spawn(DollyFbx);
            var pin = Find(_vehicle, "Hitch_Rear_Pin").GetComponent<Renderer>().bounds;
            var jaw = Find(_vehicle, "Hitch_Rear_Jaw").GetComponent<Renderer>().bounds;
            var ground = WorldBounds(_vehicle).min.y;
            // F4D đầu xe +Z, móc sau ở −Z; dolly cùng hướng (càng kéo +Z) thì thân dolly nằm sau xe
            _inst.transform.position = new Vector3(pin.center.x, ground + 0.29f, pin.center.z);

            // Act
            var eye = Find(_inst, "Dolly_Drawbar_Eye").GetComponent<Renderer>().bounds;
            var dollyBody = Find(_inst, "Dolly_Deck_Turntable").position;

            // Assert
            Assert.That(eye.center.y, Is.InRange(jaw.min.y, jaw.max.y), "khoen nằm trong chiều cao ngàm móc sau F4D");
            Assert.That(eye.center.y, Is.InRange(pin.min.y, pin.max.y), "chốt Hitch_Rear_Pin xuyên qua khoen");
            Assert.That(WorldBounds(_inst).min.y, Is.EqualTo(ground).Within(0.02f), "bánh dolly chạm cùng mặt đất với F4D");
            Assert.That(dollyBody.z, Is.LessThan(pin.center.z - 1.5f), "dolly nằm sau xe");
        }

        [Test]
        public void Container_LD3_dung_kich_thuoc_AKE_va_dat_vua_san_dolly()
        {
            // Arrange
            _inst = Spawn(ContainerFbx);

            // Act
            var b = WorldBounds(_inst);

            // Assert
            Assert.That(b.min.y, Is.EqualTo(0f).Within(0.005f), "gốc container ở mặt đáy");
            Assert.That(b.size.y, Is.EqualTo(1.626f).Within(0.01f), "cao 1.626 mm");
            Assert.That(b.size.x, Is.EqualTo(2.05f).Within(0.05f), "rộng trên (kể vát) ~2.010 mm + nẹp");
            Assert.That(b.size.z, Is.LessThanOrEqualTo(1.575f), "chiều sâu đáy lọt sàn xoay 1.575 mm");
        }
    }
}
