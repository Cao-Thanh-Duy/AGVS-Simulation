using UnityEngine;

namespace AGVS.Core
{
    /// <summary>
    /// Log có tiền tố [AGVS/&lt;module&gt;] để lọc trong Console / file Player.log.
    /// Dùng thay cho Debug.Log rải rác: AgvsLog.Info("Net", "Đã đăng nhập").
    /// </summary>
    public static class AgvsLog
    {
        public static void Info(string module, string message) => Debug.Log($"[AGVS/{module}] {message}");

        public static void Warn(string module, string message) => Debug.LogWarning($"[AGVS/{module}] {message}");

        public static void Error(string module, string message) => Debug.LogError($"[AGVS/{module}] {message}");
    }
}
