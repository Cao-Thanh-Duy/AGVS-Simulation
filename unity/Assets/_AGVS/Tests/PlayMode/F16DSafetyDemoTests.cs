using System.Collections;
using AGVS.Core;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// "Xem hoạt động" F16D — thiết bị an toàn (LVS-ANIM-F16D-12, #112): bình cứu hoả (5 bước, bột phun), chèn bánh (2 bước),
    /// nắp thùng nhiên liệu (4 bước) chạy hết, bộ phận cử động đúng biên độ, xong mọi thứ về như cũ.
    /// </summary>
    public class F16DSafetyDemoTests
    {
        [UnityTest]
        public IEnumerator Binh_cuu_hoa_chen_banh_va_nap_nhien_lieu()
        {
            yield return VehicleDemoTestRunner.LoadScene(SceneNames.F16DExplore);

            var ext = new VehicleDemoTestRunner();
            yield return ext.Play("binh_cuu_hoa", 0, 5);
            Assert.That(ext.Move("Equip_FireExtinguisher"), Is.EqualTo(0.50f).Within(0.02f), "bình nhấc thẳng lên khỏi giá");
            Assert.That(ext.Move("Equip_FireExtinguisher_Pin"), Is.EqualTo(0.07f).Within(0.01f), "chốt rút ra");
            Assert.That(ext.Angle("Equip_FireExtinguisher_Hose"), Is.InRange(55f, 65f), "vòi hướng ra ~60°");
            Assert.That(ext.Angle("Equip_FireExtinguisher_Handle"), Is.InRange(15f, 25f), "cò bóp ~20°");
            Assert.That(ext.MaxVfx, Is.GreaterThan(0), "bột phun");

            var chock = new VehicleDemoTestRunner();
            yield return chock.Play("chen_banh", 0, 2);
            Assert.That(chock.Move("Wheel locker"), Is.GreaterThan(2f), "chèn 1 xuống đất");
            Assert.That(chock.Move("Wheel locker2"), Is.GreaterThan(3f), "chèn 2 xuống đất");

            var fuel = new VehicleDemoTestRunner();
            yield return fuel.Play("thung_nhien_lieu", 0, 4);
            Assert.That(fuel.Angle("Fuel Cap"), Is.InRange(85f, 91f), "nắp xoay ~90°");
            Assert.That(fuel.Move("Fuel Cap"), Is.EqualTo(0.06f).Within(0.005f), "nắp nhấc ra");
            Assert.That(fuel.MaxVfx, Is.GreaterThan(0), "chữ mức nhiên liệu trên EDM");
        }
    }
}
