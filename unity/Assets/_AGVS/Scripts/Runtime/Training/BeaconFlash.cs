namespace AGVS.Training
{
    /// <summary>
    /// Nhịp chớp của đèn nhận biết (logic thuần, test EditMode): mỗi chu kỳ 1 giây = [bật 0,08 s · tắt 0,08 s] × 4 rồi nghỉ
    /// dài 0,36 s (4 × 0,16 + 0,36 = 1,00 s), lặp tới khi tắt công tắc; bắt đầu bằng nhịp bật. Quy ước theo yêu cầu của
    /// Thái Minh Hoàng (28/10) — đèn chớp, không xoay; không có trong giáo trình.
    /// </summary>
    public static class BeaconFlash
    {
        public const float OnSeconds = 0.08f;
        public const float OffSeconds = 0.08f;
        public const int Flashes = 4;
        public const float PauseSeconds = 0.36f;
        public const float Period = Flashes * (OnSeconds + OffSeconds) + PauseSeconds;

        /// <summary>Đèn sáng ở thời điểm <paramref name="seconds"/> tính từ lúc bật.</summary>
        public static bool IsOn(float seconds)
        {
            if (seconds < 0f) return false;
            var t = seconds % Period;
            if (t >= Flashes * (OnSeconds + OffSeconds)) return false;
            return t % (OnSeconds + OffSeconds) < OnSeconds;
        }
    }
}
