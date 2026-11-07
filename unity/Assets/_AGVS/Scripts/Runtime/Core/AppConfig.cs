using UnityEngine;

namespace AGVS.Core
{
    /// <summary>
    /// Cấu hình chung của bản mô phỏng (một asset duy nhất: ScriptableObjects/Config/AppConfig.asset).
    /// Giá trị ở đây là mặc định khi chạy trong Editor; Launcher ghi đè bằng tham số dòng lệnh (LaunchArgs).
    /// </summary>
    [CreateAssetMenu(fileName = "AppConfig", menuName = "AGVS/Config/App Config")]
    public sealed class AppConfig : ScriptableObject
    {
        [Tooltip("Gốc API Backend, vd. http://localhost:5000/api/v1 (máy dev). Launcher truyền --api=... để ghi đè.")]
        [SerializeField] private string apiBaseUrl = "http://localhost:5000/api/v1";

        [Tooltip("Số mẫu telemetry gom thành một lô trước khi gửi (≈ 1–2 giây ở 20 mẫu/giây).")]
        [SerializeField, Min(1)] private int telemetryBatchSize = 30;

        [Tooltip("Số mẫu telemetry lấy mỗi giây.")]
        [SerializeField, Range(5, 60)] private int telemetrySampleRate = 20;

        [Tooltip("Cảnh nạp sau Bootstrap (khi không có bài cụ thể từ Launcher).")]
        [SerializeField] private string firstSceneName = SceneNames.MainMenu;

        public string ApiBaseUrl => apiBaseUrl;
        public int TelemetryBatchSize => telemetryBatchSize;
        public int TelemetrySampleRate => telemetrySampleRate;
        public string FirstSceneName => firstSceneName;
    }
}
