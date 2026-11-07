using System;
using System.Collections.Generic;
using System.Linq;
using AGVS.Core;
using UnityEngine;

namespace AGVS.Training
{
    /// <summary>Vai trò người dùng trong mô phỏng Unity (SRS v6.5 §3.1.1 — Admin không vào Unity).</summary>
    public enum MenuUserRole
    {
        Trainee,
        Instructor,
        TrainingManager,
    }

    /// <summary>Đích mở khi chọn một mục trong Main Menu (S-01).</summary>
    public enum MenuActionKind
    {
        /// <summary>Mở màn chọn phương tiện S-02 ngay trong cảnh Main Menu.</summary>
        VehicleSelection,
        /// <summary>Mở danh sách kịch bản học quy trình S-09 (tạm có T-02, 18 kịch bản Sắp có).</summary>
        LearnCatalog,
        /// <summary>Mở popup nhập mã lớp P-15.</summary>
        JoinClass,
        /// <summary>Mở hộp cài đặt S-08.</summary>
        Settings,
        /// <summary>Mở hộp xác nhận thoát.</summary>
        Quit,
        /// <summary>Mục chưa có màn hình đích — hiện mờ kèm chip "Sắp có", bấm vào hiện toast.</summary>
        ComingSoon,
    }

    /// <summary>Một mục dữ liệu trong Main Menu S-01 (không viết cứng từng nút).</summary>
    [Serializable]
    public sealed class MenuEntry
    {
        public string Id;
        public string Title;
        public string Subtitle;
        public string Icon;
        public MenuUserRole[] AllowedRoles;
        public MenuActionKind Action;
        public string TargetScene;
        public bool IsComingSoon;
        public string Badge;
        public bool IsSeparatedAtBottom;

        public bool IsAllowedFor(MenuUserRole role) => AllowedRoles != null && AllowedRoles.Contains(role);
    }

    /// <summary>Một kịch bản trong danh sách Học quy trình S-09 (SRS Table 26).</summary>
    public sealed class LearnScenarioItem
    {
        public string Code;
        public string Title;
        public string VehicleCode;
        public string Manual;
        public string SceneName;
        public bool Available;
    }

    /// <summary>
    /// Danh mục dữ liệu thuần của Main Menu (S-01, S-02, S-09 tạm) và cài đặt cục bộ S-08 — tách khỏi MonoBehaviour để test EditMode.
    /// </summary>
    public static class MainMenuCatalog
    {
        public const int AssignedMockCount = 3;

        private static readonly MenuUserRole[] AllRoles =
        {
            MenuUserRole.Trainee, MenuUserRole.Instructor, MenuUserRole.TrainingManager,
        };

        private static readonly MenuUserRole[] TraineeOnly =
        {
            MenuUserRole.Trainee,
        };

        private static readonly MenuUserRole[] StaffOnly =
        {
            MenuUserRole.Instructor, MenuUserRole.TrainingManager,
        };

        /// <summary>Toàn bộ 9 mục của S-01 theo bảng SRS v6.5 §3.1.1 + Screen Authorization.</summary>
        public static readonly IReadOnlyList<MenuEntry> AllEntries = new List<MenuEntry>
        {
            new()
            {
                Id = "learn_vehicle",
                Title = "Tìm hiểu phương tiện",
                Subtitle = "Khám phá cấu tạo 360° & tự do đi bộ quanh xe F4D, F16D",
                Icon = "01",
                AllowedRoles = AllRoles,
                Action = MenuActionKind.VehicleSelection,
            },
            new()
            {
                Id = "learn_procedure",
                Title = "Học quy trình",
                Subtitle = "19 kịch bản hướng dẫn từng bước (M-095 & M-096)",
                Icon = "02",
                AllowedRoles = AllRoles,
                Action = MenuActionKind.LearnCatalog,
                TargetScene = SceneNames.ApronT02,
            },
            new()
            {
                Id = "practice",
                Title = "Luyện tập",
                Subtitle = "10 bài luyện tập định sẵn trên sân đỗ",
                Icon = "03",
                AllowedRoles = TraineeOnly,
                Action = MenuActionKind.ComingSoon,
                IsComingSoon = true,
            },
            new()
            {
                Id = "assigned",
                Title = "Bài được giao",
                Subtitle = "Bài tập bắt buộc do giảng viên giao cho lớp",
                Icon = "04",
                AllowedRoles = TraineeOnly,
                Action = MenuActionKind.ComingSoon,
                IsComingSoon = true,
                Badge = AssignedMockCount.ToString(),
            },
            new()
            {
                Id = "approved_demo",
                Title = "Bài đã duyệt",
                Subtitle = "Trình diễn & chạy thử bài tập đã phê duyệt",
                Icon = "03",
                AllowedRoles = StaffOnly,
                Action = MenuActionKind.ComingSoon,
                IsComingSoon = true,
            },
            new()
            {
                Id = "history",
                Title = "Lịch sử luyện tập",
                Subtitle = "Xem lại điểm số, lỗi vi phạm và lộ trình các phiên trước",
                Icon = "05",
                AllowedRoles = TraineeOnly,
                Action = MenuActionKind.ComingSoon,
                IsComingSoon = true,
            },
            new()
            {
                Id = "join_class",
                Title = "Tham gia lớp",
                Subtitle = "Nhập mã lớp học do giảng viên cung cấp",
                Icon = "06",
                AllowedRoles = TraineeOnly,
                Action = MenuActionKind.JoinClass,
            },
            new()
            {
                Id = "settings",
                Title = "Cài đặt",
                Subtitle = "Âm lượng, chất lượng đồ hoạ, độ nhạy chuột",
                Icon = "CĐ",
                AllowedRoles = AllRoles,
                Action = MenuActionKind.Settings,
            },
            new()
            {
                Id = "quit",
                Title = "Thoát",
                Subtitle = "Đóng mô phỏng và quay về AGVS Launcher",
                Icon = "×",
                AllowedRoles = AllRoles,
                Action = MenuActionKind.Quit,
                IsSeparatedAtBottom = true,
            },
        };

        /// <summary>Lọc danh sách mục S-01 theo vai trò: Trainee 8 mục, Instructor / TM 5 mục.</summary>
        public static List<MenuEntry> GetEntriesForRole(MenuUserRole role)
        {
            var list = new List<MenuEntry>();
            foreach (var entry in AllEntries)
                if (entry.IsAllowedFor(role)) list.Add(entry);
            return list;
        }

        /// <summary>Chuyển chuỗi role từ Backend (<c>TRAINEE</c>, <c>INSTRUCTOR</c>, <c>TRAINING_MANAGER</c>) sang enum.</summary>
        public static MenuUserRole ParseRole(string roleString, MenuUserRole fallback = MenuUserRole.Trainee)
        {
            if (string.IsNullOrWhiteSpace(roleString)) return fallback;
            return roleString.Trim().ToUpperInvariant() switch
            {
                "INSTRUCTOR" => MenuUserRole.Instructor,
                "TRAINING_MANAGER" or "TM" => MenuUserRole.TrainingManager,
                "TRAINEE" => MenuUserRole.Trainee,
                _ => fallback,
            };
        }

        public static string RoleDisplayName(MenuUserRole role) => role switch
        {
            MenuUserRole.Instructor => "Giảng viên",
            MenuUserRole.TrainingManager => "Quản lý đào tạo",
            _ => "Học viên",
        };

        public static (string initials, string fullName, string roleLabel, string classLabel) GetMockUserInfo(MenuUserRole role) => role switch
        {
            MenuUserRole.Instructor => ("GV", "Trần Minh Quân", RoleDisplayName(role), "Giảng viên hướng dẫn · VJAA"),
            MenuUserRole.TrainingManager => ("QL", "Lê Hoàng Nam", RoleDisplayName(role), "Phòng Quản lý đào tạo · VJAA"),
            _ => ("HV", "Nguyễn Văn An", RoleDisplayName(role), "Lớp GSE-K26A"),
        };

        /// <summary>19 kịch bản chính thức (SRS Table 26): chỉ T-02 đã có cảnh <c>Apron_T02</c>, 18 kịch bản còn lại hiện "Sắp có".</summary>
        public static readonly IReadOnlyList<LearnScenarioItem> Scenarios = new List<LearnScenarioItem>
        {
            new() { Code = "T-01", Title = "Kiểm tra xe đầu kéo F4D trước ca", VehicleCode = "F4D", Manual = "M-095 Ch.4" },
            new() { Code = "T-02", Title = "Khởi động động cơ F4D", VehicleCode = "F4D", Manual = "M-095 §3.1", SceneName = SceneNames.ApronT02, Available = true },
            new() { Code = "T-03", Title = "Di chuyển & dừng xe F4D đúng vạch", VehicleCode = "F4D", Manual = "M-095 §3.2" },
            new() { Code = "T-04", Title = "Tắt máy & đỗ xe F4D an toàn", VehicleCode = "F4D", Manual = "M-095 §3.3" },
            new() { Code = "T-05", Title = "Kết nối & tháo dolly hành lý", VehicleCode = "F4D", Manual = "M-095 §3.4" },
            new() { Code = "T-06", Title = "Kéo đoàn dolly qua đường công vụ", VehicleCode = "F4D", Manual = "M-095 §3.5" },
            new() { Code = "T-07", Title = "Tiếp cận vùng phục vụ tàu bay A320", VehicleCode = "F4D", Manual = "M-095 §3.6" },
            new() { Code = "T-08", Title = "Lùi đoàn dolly vào vị trí chất xếp", VehicleCode = "F4D", Manual = "M-095 §3.7" },
            new() { Code = "T-09", Title = "Vận hành F4D ban đêm / mưa", VehicleCode = "F4D", Manual = "M-095 §3.8" },
            new() { Code = "T-10", Title = "Xử lý tình huống khẩn cấp F4D", VehicleCode = "F4D", Manual = "M-095 Ch.5" },
            new() { Code = "G-01", Title = "Kiểm tra xe kéo đẩy F16D & cần kéo trước ca", VehicleCode = "F16D", Manual = "M-096 Ch.7" },
            new() { Code = "G-02", Title = "Khởi động động cơ & chọn chế độ lái F16D", VehicleCode = "F16D", Manual = "M-096 §8.1" },
            new() { Code = "G-03", Title = "Đấu nối cần kéo đẩy với xe F16D", VehicleCode = "F16D", Manual = "M-096 §8.3" },
            new() { Code = "G-04", Title = "Tiếp cận & đấu nối cần kéo vào mũi tàu bay A320", VehicleCode = "F16D", Manual = "M-096 §8.4" },
            new() { Code = "G-05", Title = "Đẩy lùi (Pushback) tàu bay A320 ra đường lăn", VehicleCode = "F16D", Manual = "M-096 §8.5" },
            new() { Code = "G-06", Title = "Kéo (Towing) tàu bay A320 vào vị trí đỗ", VehicleCode = "F16D", Manual = "M-096 §8.6" },
            new() { Code = "G-07", Title = "Tháo cần kéo & rút khỏi vùng an toàn tàu bay", VehicleCode = "F16D", Manual = "M-096 §8.7" },
            new() { Code = "G-08", Title = "Kéo đẩy tàu bay ban đêm / thời tiết xấu", VehicleCode = "F16D", Manual = "M-096 §8.8" },
            new() { Code = "G-09", Title = "Xử lý gãy chốt cắt (Shear Pin) & dừng khẩn cấp", VehicleCode = "F16D", Manual = "M-096 Ch.9" },
        };
    }

    /// <summary>Cài đặt S-08 tạm lưu trong PlayerPrefs: âm lượng, chất lượng đồ hoạ, độ nhạy chuột.</summary>
    public sealed class MainMenuSettings
    {
        public const string VolumeKey = "agvs.settings.volume";
        public const string QualityKey = "agvs.settings.quality";
        public const string SensitivityKey = "agvs.settings.mouseSensitivity";

        public static readonly string[] QualityLabels = { "Thấp", "Trung bình", "Cao" };

        public float Volume { get; private set; } = 0.8f;
        public int QualityIndex { get; private set; } = 2;
        public float MouseSensitivity { get; private set; } = 1.0f;

        public string QualityLabel => QualityLabels[Mathf.Clamp(QualityIndex, 0, QualityLabels.Length - 1)];

        public static MainMenuSettings Load()
        {
            var s = new MainMenuSettings
            {
                Volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 0.8f)),
                QualityIndex = Mathf.Clamp(PlayerPrefs.GetInt(QualityKey, 2), 0, QualityLabels.Length - 1),
                MouseSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey, 1.0f), 0.2f, 3.0f),
            };
            s.ApplyRuntime();
            return s;
        }

        public void StepVolume(int dir)
        {
            Volume = Mathf.Clamp01(Mathf.Round((Volume + dir * 0.1f) * 10f) / 10f);
            Save();
        }

        public void StepQuality(int dir)
        {
            QualityIndex = (QualityIndex + dir + QualityLabels.Length) % QualityLabels.Length;
            Save();
        }

        public void StepSensitivity(int dir)
        {
            MouseSensitivity = Mathf.Clamp(Mathf.Round((MouseSensitivity + dir * 0.2f) * 10f) / 10f, 0.2f, 3.0f);
            Save();
        }

        public void Save()
        {
            PlayerPrefs.SetFloat(VolumeKey, Volume);
            PlayerPrefs.SetInt(QualityKey, QualityIndex);
            PlayerPrefs.SetFloat(SensitivityKey, MouseSensitivity);
            PlayerPrefs.Save();
            ApplyRuntime();
        }

        private void ApplyRuntime()
        {
            AudioListener.volume = Volume;
            var qCount = QualitySettings.names != null ? QualitySettings.names.Length : 0;
            if (qCount > 0)
            {
                var mapped = Mathf.Clamp(Mathf.RoundToInt(QualityIndex / (float)(QualityLabels.Length - 1) * (qCount - 1)), 0, qCount - 1);
                QualitySettings.SetQualityLevel(mapped, false);
            }
        }
    }
}
