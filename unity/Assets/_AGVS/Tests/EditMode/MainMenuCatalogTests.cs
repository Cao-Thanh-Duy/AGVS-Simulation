using System.Linq;
using AGVS.Core;
using AGVS.Training;
using NUnit.Framework;

namespace AGVS.Tests
{
    /// <summary>Kiểm tra logic thuần của Main Menu (S-01, S-02, S-08, S-09 tạm): phân quyền mục theo vai trò, danh mục kịch bản, cài đặt.</summary>
    public class MainMenuCatalogTests
    {
        [Test]
        public void Trainee_thay_dung_8_muc_va_khong_thay_Bai_da_duyet()
        {
            var entries = MainMenuCatalog.GetEntriesForRole(MenuUserRole.Trainee);
            var ids = entries.Select(e => e.Id).ToArray();

            Assert.That(entries.Count, Is.EqualTo(8));
            Assert.That(ids, Is.EqualTo(new[]
            {
                "learn_vehicle",
                "learn_procedure",
                "practice",
                "assigned",
                "history",
                "join_class",
                "settings",
                "quit",
            }));
            Assert.That(ids, Does.Not.Contain("approved_demo"));

            var assigned = entries.First(e => e.Id == "assigned");
            Assert.That(assigned.Badge, Is.EqualTo("3"));
            Assert.That(assigned.IsComingSoon, Is.True);

            var quit = entries.Last();
            Assert.That(quit.Id, Is.EqualTo("quit"));
            Assert.That(quit.IsSeparatedAtBottom, Is.True);
        }

        [Test]
        public void Instructor_va_TrainingManager_thay_dung_5_muc_va_co_Bai_da_duyet()
        {
            foreach (var role in new[] { MenuUserRole.Instructor, MenuUserRole.TrainingManager })
            {
                var entries = MainMenuCatalog.GetEntriesForRole(role);
                var ids = entries.Select(e => e.Id).ToArray();

                Assert.That(entries.Count, Is.EqualTo(5));
                Assert.That(ids, Is.EqualTo(new[]
                {
                    "learn_vehicle",
                    "learn_procedure",
                    "approved_demo",
                    "settings",
                    "quit",
                }));
            }
        }

        [Test]
        public void Danh_sach_S09_co_19_kich_ban_va_T02_mo_Apron_T02()
        {
            Assert.That(MainMenuCatalog.Scenarios.Count, Is.EqualTo(19));

            var t02 = MainMenuCatalog.Scenarios.FirstOrDefault(s => s.Code == "T-02");
            Assert.That(t02, Is.Not.Null);
            Assert.That(t02.Available, Is.True);
            Assert.That(t02.SceneName, Is.EqualTo(SceneNames.ApronT02));

            var unavailableCount = MainMenuCatalog.Scenarios.Count(s => !s.Available);
            Assert.That(unavailableCount, Is.EqualTo(18));
        }

        [Test]
        public void ParseRole_nhan_dung_chuoi_vai_tro_Backend()
        {
            Assert.That(MainMenuCatalog.ParseRole("TRAINEE"), Is.EqualTo(MenuUserRole.Trainee));
            Assert.That(MainMenuCatalog.ParseRole("INSTRUCTOR"), Is.EqualTo(MenuUserRole.Instructor));
            Assert.That(MainMenuCatalog.ParseRole("TRAINING_MANAGER"), Is.EqualTo(MenuUserRole.TrainingManager));
            Assert.That(MainMenuCatalog.ParseRole(null, MenuUserRole.Instructor), Is.EqualTo(MenuUserRole.Instructor));
        }
    }
}
