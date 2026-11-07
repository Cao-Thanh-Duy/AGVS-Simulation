using System;
using System.Collections.Generic;

namespace AGVS.Core
{
    /// <summary>
    /// Tham số dòng lệnh Launcher truyền khi mở bản mô phỏng (hợp đồng Launcher ↔ Unity):
    /// <code>AGVS.exe --launch-ticket=&lt;vé&gt; --api=&lt;url&gt; --exercise=&lt;id&gt; --lang=vi</code>
    /// Vé chỉ dùng một lần, sống ~60 giây — Unity đổi vé lấy token qua Backend (AuthSession.ExchangeTicketAsync).
    /// Không có vé (chạy thẳng từ Editor) → chế độ dev, dùng AppConfig.
    /// </summary>
    public sealed class LaunchArgs
    {
        public string LaunchTicket { get; private set; }
        public string ApiBaseUrl { get; private set; }
        public string ExerciseId { get; private set; }
        public string Language { get; private set; } = "vi";

        public bool HasTicket => !string.IsNullOrEmpty(LaunchTicket);

        /// <summary>Đọc từ tham số của tiến trình hiện tại.</summary>
        public static LaunchArgs FromEnvironment() => Parse(Environment.GetCommandLineArgs());

        /// <summary>Nhận dạng "--key=value" và "--key value"; bỏ qua tham số lạ (Unity tự thêm -batchmode…).</summary>
        public static LaunchArgs Parse(IReadOnlyList<string> args)
        {
            var result = new LaunchArgs();
            for (var i = 0; i < args.Count; i++)
            {
                var arg = args[i];
                if (!arg.StartsWith("--", StringComparison.Ordinal)) continue;

                string key, value;
                var eq = arg.IndexOf('=');
                if (eq > 2)
                {
                    key = arg.Substring(2, eq - 2);
                    value = arg.Substring(eq + 1);
                }
                else
                {
                    key = arg.Substring(2);
                    value = i + 1 < args.Count && !args[i + 1].StartsWith("-", StringComparison.Ordinal) ? args[++i] : string.Empty;
                }

                switch (key.ToLowerInvariant())
                {
                    case "launch-ticket": result.LaunchTicket = value; break;
                    case "api": result.ApiBaseUrl = value.TrimEnd('/'); break;
                    case "exercise": result.ExerciseId = value; break;
                    case "lang": result.Language = string.IsNullOrEmpty(value) ? "vi" : value; break;
                }
            }

            return result;
        }

        /// <summary>Chuỗi an toàn để ghi log (che vé đăng nhập).</summary>
        public override string ToString() =>
            $"ticket={(HasTicket ? "***" : "-")} api={ApiBaseUrl ?? "-"} exercise={ExerciseId ?? "-"} lang={Language}";
    }
}
