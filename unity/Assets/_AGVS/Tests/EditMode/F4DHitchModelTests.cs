using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>
    /// Model móc kéo F4D cho LVS-ANIM-F4D-08 (#92): vòng kéo trước là con của chốt, pivot tay gạt ở mép dưới (chỗ nối),
    /// chốt trục đứng; bản mờ càng dolly đặt tại ngàm sau thì tâm khoen nằm trên trục chốt, cao 0,29 m.
    /// </summary>
    public class F4DHitchModelTests
    {
        private const string F4DFbx = "Assets/_AGVS/Art/Models/Vehicles/F4D/Src/F4D.fbx";
        private const string GhostPrefab = "Assets/_AGVS/Art/VFX/Training/PF_VFX_DollyGhost_Engaged.prefab";
        private GameObject _f4d, _ghost;

        [TearDown]
        public void TearDown()
        {
            if (_ghost != null) Object.DestroyImmediate(_ghost);
            if (_f4d != null) Object.DestroyImmediate(_f4d);
        }

        private Transform Find(string name) => _f4d.GetComponentsInChildren<Transform>(true).First(t => t.name == name);

        [Test]
        public void Vong_keo_truoc_la_con_cua_chot_va_pivot_tay_gat_o_cho_noi()
        {
            // Arrange
            _f4d = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(F4DFbx));

            // Act
            var frontHandle = Find("Hitch_Front_Handle");
            var rearHandle = Find("Hitch_Rear_Handle");

            // Assert
            Assert.That(frontHandle.parent.name, Is.EqualTo("Hitch_Front_Pin"), "vòng kéo đi theo chốt");
            Assert.That(frontHandle.GetComponent<Renderer>().bounds.min.y, Is.EqualTo(frontHandle.position.y).Within(0.003f),
                "pivot vòng kéo ở mép dưới (chỗ nối với chốt)");
            Assert.That(rearHandle.GetComponent<Renderer>().bounds.min.y, Is.EqualTo(rearHandle.position.y).Within(0.003f),
                "pivot tay gạt sau ở mép dưới");
        }

        [Test]
        public void Ban_mo_cang_dolly_gan_tai_ngam_sau_thi_khoen_nam_tren_truc_chot_cao_29_cm()
        {
            // Arrange
            _f4d = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(F4DFbx));
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(GhostPrefab);
            Assert.That(prefab, Is.Not.Null, "chưa có prefab bản mờ — chạy AGVS ▸ Tìm hiểu xe F4D ▸ Gắn tính năng");
            var jaw = Find("Hitch_Rear_Jaw");
            var pin = Find("Hitch_Rear_Pin").GetComponent<Renderer>().bounds;
            var ground = _f4d.GetComponentsInChildren<Renderer>().Min(r => r.bounds.min.y);

            // Act — giống MotionAction.Effect: gắn vào ngàm, local đơn vị (bỏ qua chuyển động trượt/rung)
            _ghost = (GameObject)PrefabUtility.InstantiatePrefab(prefab, jaw);
            var eye = _ghost.GetComponentsInChildren<Renderer>().First(r => r.name.StartsWith("Dolly_Drawbar_Eye")).bounds.center;

            // Assert
            Assert.That(new Vector2(eye.x - pin.center.x, eye.z - pin.center.z).magnitude, Is.LessThan(0.01f), "khoen đúng trục chốt");
            Assert.That(eye.y - ground, Is.EqualTo(0.29f).Within(0.01f), "khoen cao 0,29 m");
        }
    }
}
