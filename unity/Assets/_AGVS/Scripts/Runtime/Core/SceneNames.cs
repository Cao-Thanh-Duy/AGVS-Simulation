namespace AGVS.Core
{
    /// <summary>
    /// Tên cảnh dùng trong code — KHÔNG viết chuỗi tên cảnh rải rác. Thêm cảnh: thêm hằng ở đây + Build Settings.
    /// </summary>
    public static class SceneNames
    {
        /// <summary>Cảnh đầu tiên (Build index 0): đọc tham số Launcher, khởi tạo dịch vụ, chuyển cảnh.</summary>
        public const string Bootstrap = "Bootstrap";

        /// <summary>Màn hình chính S-01 (Build index 1): menu theo vai trò + chọn phương tiện S-02 (Scenes/Core).</summary>
        public const string MainMenu = "MainMenu";

        /// <summary>Cảnh thử nghiệm cho dev (không có trong bản phát hành).</summary>
        public const string Sandbox = "Sandbox";

        /// <summary>Tìm hiểu xe F4D: đi bộ quanh xe trong nhà xưởng, xem thông số từng bộ phận (Scenes/Training).</summary>
        public const string F4DExplore = "F4D_Explore";

        /// <summary>Tìm hiểu cấu tạo xe F16D: khám phá tự do (đi bộ) hoặc xem 360°, thẻ thông tin từng bộ phận (Scenes/Training).</summary>
        public const string F16DExplore = "F16D_Explore";

        /// <summary>Tìm hiểu cần kéo đẩy HYDRO TOWA320S20RH1 (thiết bị kết nối, không cabin) — Scenes/Training.</summary>
        public const string TowbarExplore = "Towbar_Explore";

        /// <summary>Tìm hiểu dolly hành lý 5 feet (thiết bị kết nối, không cabin) — Scenes/Training.</summary>
        public const string DollyExplore = "Dolly_Explore";

        /// <summary>Học quy trình (mode LEARN) kịch bản T-02 Khởi động động cơ F4D — Scenes/Apron.</summary>
        public const string ApronT02 = "Apron_T02";

        /// <summary>Cảnh dev lái thử F4D trên sân đỗ TSN (CB-4.3).</summary>
        public const string ApronF4DDrive = "Apron_F4D_Drive";
    }
}
