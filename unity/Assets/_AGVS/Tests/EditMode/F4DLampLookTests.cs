using AGVS.Training;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>
    /// Độ sáng chuẩn đèn F4D (F4DLampLook) khớp material thật: alpha kính đèn trong suốt và màu gốc đèn báo — đổi material
    /// mà quên sửa F4DLampLook thì đèn trong demo và ở Khám phá tự do lại sáng lệch nhau.
    /// </summary>
    public class F4DLampLookTests
    {
        private const string Folder = "Assets/_AGVS/Art/Models/Vehicles/F4D/Material/";

        private static Color Base(string name)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(Folder + name + ".mat");
            Assert.That(m, Is.Not.Null, name);
            return m.GetColor("_BaseColor");
        }

        [Test]
        public void Alpha_kinh_den_khop_material()
        {
            Assert.That(Base("M_F4D_Light_White").a, Is.EqualTo(F4DLampLook.WhiteLensAlpha).Within(0.01f));
            Assert.That(Base("M_F4D_Light_Orange").a, Is.EqualTo(F4DLampLook.AmberLensAlpha).Within(0.01f));
            Assert.That(Base("M_F4D_Light_Red").a, Is.EqualTo(F4DLampLook.RedLensAlpha).Within(0.01f));
        }

        [Test]
        public void Mau_goc_den_bao_khop_material()
        {
            Assert.That(Vector4.Distance(Base("M_F4D_Dash_Indicator_Green"), (Vector4)F4DLampLook.DashGreenBase), Is.LessThan(0.01f));
            Assert.That(Vector4.Distance(Base("M_F4D_Dash_Indicator_Blue"), (Vector4)F4DLampLook.DashBlueBase), Is.LessThan(0.01f));
            Assert.That(Vector4.Distance(Base("M_F4D_Dash_Indicator_Red"), (Vector4)F4DLampLook.DashRedBase), Is.LessThan(0.01f));
        }

        [Test]
        public void Muc_nhin_thay_sau_khi_bu_alpha_bang_nhau()
        {
            // phát sáng × alpha kính = mức chuẩn (kênh mạnh nhất của màu = 1)
            Assert.That(F4DLampLook.HeadLamp.maxColorComponent * F4DLampLook.WhiteLensAlpha, Is.EqualTo(F4DLampLook.Exterior).Within(0.01f));
            Assert.That(F4DLampLook.TurnLamp.maxColorComponent * F4DLampLook.AmberLensAlpha, Is.EqualTo(F4DLampLook.Exterior).Within(0.01f));
            Assert.That(F4DLampLook.TailLamp.maxColorComponent * F4DLampLook.RedLensAlpha, Is.EqualTo(F4DLampLook.Exterior).Within(0.01f));
            Assert.That(F4DLampLook.ReverseLamp, Is.EqualTo(F4DLampLook.HeadLamp));
            Assert.That(F4DLampLook.BrakeLamp.maxColorComponent, Is.GreaterThan(F4DLampLook.TailLamp.maxColorComponent));
        }
    }
}
