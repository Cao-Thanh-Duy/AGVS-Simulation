using UnityEngine;
using UnityEngine.SceneManagement;

namespace AGVS.Core
{
    /// <summary>
    /// Điểm khởi động duy nhất (đặt trong cảnh Bootstrap, Build index 0).
    /// 1) Đọc tham số Launcher  2) giữ cấu hình cho cả phiên  3) nạp cảnh tiếp theo.
    /// Task sau: đổi vé đăng nhập (AGVS.Networking.AuthSession), tải bài tập theo ExerciseId.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private AppConfig config;

        public static GameBootstrap Instance { get; private set; }
        public AppConfig Config => config;
        public LaunchArgs Args { get; private set; }

        /// <summary>API dùng cho phiên này: tham số Launcher thắng AppConfig.</summary>
        public string ApiBaseUrl => string.IsNullOrEmpty(Args?.ApiBaseUrl) ? config.ApiBaseUrl : Args.ApiBaseUrl;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject); // vào lại cảnh Bootstrap → giữ bản cũ
                return;
            }

            if (config == null)
            {
                AgvsLog.Error("Boot", "Chưa gán AppConfig cho GameBootstrap (cảnh Bootstrap).");
                enabled = false;
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Args = LaunchArgs.FromEnvironment();
            AgvsLog.Info("Boot", $"Khởi động {Application.productName} {Application.version} — {Args} — api={ApiBaseUrl}");
            if (!Args.HasTicket) AgvsLog.Warn("Boot", "Không có vé từ Launcher → chạy chế độ dev (chưa đăng nhập).");
        }

        private void Start()
        {
            if (Instance != this) return;
            var next = config.FirstSceneName;
            if (SceneManager.GetActiveScene().name == next) return;
            if (!Application.CanStreamedLevelBeLoaded(next))
            {
                AgvsLog.Error("Boot", $"Cảnh '{next}' chưa có trong Build Settings.");
                return;
            }

            SceneManager.LoadScene(next);
        }
    }
}
