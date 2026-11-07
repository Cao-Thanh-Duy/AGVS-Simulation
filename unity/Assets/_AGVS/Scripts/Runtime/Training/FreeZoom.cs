using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Mức phóng to của camera đi bộ / ngồi ghế lái (Khám phá tự do): ×1 (mặc định khi vào cảnh) … ×4, mỗi nấc con lăn
    /// ±0,5. Phóng to bằng thu hẹp FOV (camera không dời chỗ nên không xuyên vách cabin). Logic thuần để test EditMode.
    /// </summary>
    public sealed class FreeZoom
    {
        public const float Min = 1f, Max = 4f, StepSize = 0.5f;

        public float Level { get; private set; } = Min;
        public bool IsZoomed => Level > Min;

        /// <summary>Đổi mức theo số nấc con lăn (dương = phóng to). Trả về true nếu mức thay đổi.</summary>
        public bool Step(float notches)
        {
            if (Mathf.Approximately(notches, 0f)) return false;
            var next = Mathf.Clamp(Mathf.Round((Level + notches * StepSize) / StepSize) * StepSize, Min, Max);
            if (Mathf.Approximately(next, Level)) return false;
            Level = next;
            return true;
        }

        public void Reset() => Level = Min;

        /// <summary>
        /// FOV dọc cho mức phóng to: giữ đúng tỉ lệ ảnh (tan(fov/2) chia cho mức), không chia thẳng góc — ×4 với FOV 62°
        /// ra 16,9° chứ không phải 15,5°.
        /// </summary>
        public static float Fov(float baseFov, float level)
        {
            var k = Mathf.Clamp(level, Min, Max);
            return 2f * Mathf.Atan(Mathf.Tan(baseFov * 0.5f * Mathf.Deg2Rad) / k) * Mathf.Rad2Deg;
        }

        /// <summary>Số nấc từ giá trị con lăn của Input System (Windows: 120 / nấc; bàn di chuột cho số nhỏ hơn).</summary>
        public static float Notches(float scrollY)
        {
            if (Mathf.Abs(scrollY) < 0.01f) return 0f;
            return Mathf.Sign(scrollY) * Mathf.Clamp(Mathf.Abs(scrollY) / 120f, 1f, 3f);
        }

        /// <summary>Chữ hiển thị: "×1", "×1,5"… (dấu phẩy thập phân kiểu Việt).</summary>
        public static string Label(float level) => "×" + level.ToString(Mathf.Approximately(level % 1f, 0f) ? "0" : "0.0", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
    }
}
