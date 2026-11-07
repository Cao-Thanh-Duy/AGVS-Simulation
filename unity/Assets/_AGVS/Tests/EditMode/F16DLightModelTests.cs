using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>
    /// Model đèn F16D cho LVS-ANIM-F16D-06 (#106): bóng đèn tách trái / phải đúng bên (trái xe = −X), đèn chống mù sau
    /// nằm ở đuôi xe, gương đèn nhận biết trong chóa, 4 công tắc mới cùng hàng với công tắc có sẵn.
    /// </summary>
    public class F16DLightModelTests
    {
        private const string Fbx = "Assets/_AGVS/Art/Models/Vehicles/F16D/Src/F16D.fbx";
        private GameObject _f16d;

        [SetUp]
        public void SetUp() => _f16d = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Fbx));

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_f16d);

        private Bounds B(string name)
        {
            var t = _f16d.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == name);
            Assert.That(t, Is.Not.Null, $"thiếu {name}");
            return t.GetComponent<Renderer>().bounds;
        }

        [TestCase("Light_Front_{0}"), TestCase("Light_Front_{0}_Turn"), TestCase("Light_Rear_{0}_Turn"),
         TestCase("Light_Rear_{0}_Tail"), TestCase("Light_Rear_{0}_Reverse")]
        public void Bong_den_tach_trai_phai_dung_ben(string pattern)
        {
            // Act
            var left = B(string.Format(pattern, "L"));
            var right = B(string.Format(pattern, "R"));

            // Assert
            Assert.That(left.max.x, Is.LessThan(0f), "bóng trái nằm bên trái xe (−X)");
            Assert.That(right.min.x, Is.GreaterThan(0f), "bóng phải nằm bên phải xe (+X)");
            Assert.That(left.size.x, Is.LessThan(0.3f), "mỗi object chỉ còn một bóng");
        }

        [Test]
        public void Den_chong_mu_sau_guong_den_nhan_biet_va_4_cong_tac_moi()
        {
            // Act
            var fog = B("Light_Rear_Fog");
            var tail = B("Light_Rear_L_Tail");
            var dome = B("TopFront Light.003");
            var refl = B("Light_Beacon_Reflector");
            var row = new[] { "Dash_Switch_HitchLight", "Dash_Switch_RearFog", "Dash_Switch_RearWiper", "Dash_Switch_EmergencyPump" }
                .Select(B).ToArray();
            var steering = B("Dash_Switch_SteeringMode");

            // Assert
            Assert.That(fog.center.z, Is.LessThan(-2.7f), "đèn chống mù ở đuôi xe");
            Assert.That(Mathf.Abs(fog.center.y - tail.center.y), Is.LessThan(0.03f), "ngang tầng đèn hậu");
            Assert.That(fog.size.x, Is.InRange(0.1f, 0.16f), "cỡ ≈ 1 tầng đèn hậu");
            Assert.That(dome.Contains(refl.center), Is.True, "gương nằm trong chóa đèn nhận biết");
            foreach (var b in row)
            {
                Assert.That(b.size.magnitude, Is.EqualTo(steering.size.magnitude).Within(0.002f), "cùng cỡ công tắc có sẵn");
                Assert.That(Vector3.Distance(b.center, steering.center), Is.InRange(0.02f, 0.1f), "cùng hàng trên");
            }
        }
    }
}
