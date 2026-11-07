using System.Collections;
using AGVS.Core;
using AGVS.Training;
using AGVS.Vehicles;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>Kiểm tra khói Main Menu (S-01 + S-02): mở cảnh MainMenu, kiểm tra lọc vai trò, chọn Tìm hiểu ▸ F4D chuyển sang F4D_Explore.</summary>
    public class MainMenuSmokeTests
    {
        [UnityTest]
        public IEnumerator Mo_MainMenu_doi_vai_tro_va_chon_Tim_hieu_F4D_mo_canh_F4D_Explore()
        {
            SceneManager.LoadScene(SceneNames.MainMenu);
            yield return null;
            yield return null;

            var controller = Object.FindAnyObjectByType<MainMenuController>();
            Assert.That(controller, Is.Not.Null, "Cảnh MainMenu phải có MainMenuController");
            Assert.That(controller.UI, Is.Not.Null, "MainMenuController phải nối với MainMenuUI");

            controller.SetMockRole(MenuUserRole.Trainee);
            Assert.That(controller.ActiveEntries.Count, Is.EqualTo(8));

            controller.SetMockRole(MenuUserRole.Instructor);
            Assert.That(controller.ActiveEntries.Count, Is.EqualTo(5));

            controller.OpenS02();
            Assert.That(controller.UI.IsS02Open, Is.True);

            controller.SelectVehicleForExplore(VehicleKind.BaggageTractor, true);
            yield return null;
            yield return null;

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(SceneNames.F4DExplore));
        }
    }
}
