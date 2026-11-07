using UnityEngine;

namespace AGVS.UI
{
    /// <summary>
    /// Màu nhận diện AGVS dùng chung với Web/Launcher (mực đen + nhấn cam cháy). UI trong Unity lấy màu từ đây,
    /// không gõ mã màu rải rác trong prefab/script.
    /// </summary>
    public static class UiTheme
    {
        public static readonly Color Ink = new Color32(0x0A, 0x0B, 0x0D, 0xFF);
        public static readonly Color Foreground = new Color32(0xF2, 0xF1, 0xEE, 0xFF);
        public static readonly Color Accent = new Color32(0xCF, 0x80, 0x47, 0xFF);
        public static readonly Color Ok = new Color32(0x2E, 0xE5, 0x9D, 0xFF);
        public static readonly Color Warn = new Color32(0xFF, 0xC7, 0x2C, 0xFF);
        public static readonly Color Danger = new Color32(0xFF, 0x5A, 0x5F, 0xFF);
    }
}
