using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Độ sáng chuẩn của đèn F4D — dùng chung cho mọi "Xem hoạt động" (F4DExploreCatalog) và hệ điện ở Khám phá tự do
    /// (F4DVehicleState) để cùng một bóng đèn sáng như nhau dù bật từ đâu.
    /// <para>Kính đèn ngoài xe là material Transparent (alpha blend): phát sáng bị nhân với alpha khi trộn → màu phát sáng
    /// chia cho alpha của kính (trắng 0,28, cam 0,629, đỏ 0,75 — test F4DLampLookTests đối chiếu với material) để mức nhìn
    /// thấy bằng <see cref="Exterior"/>. Đèn báo trên đồng hồ là material đục: màu gốc × <see cref="Dash"/>.</para>
    /// </summary>
    public static class F4DLampLook
    {
        /// <summary>Mức sáng nhìn thấy của đèn ngoài xe: pha / cốt, kích thước – hậu, xi-nhan, lùi, đèn xoay.</summary>
        public const float Exterior = 4f;
        /// <summary>Đèn phanh dùng chung bóng đỏ với đèn hậu → sáng gấp đôi để phân biệt.</summary>
        public const float Brake = 8f;
        /// <summary>Đèn báo trên đồng hồ khi sáng: màu gốc của material × mức này.</summary>
        public const float Dash = 2f;
        /// <summary>Đèn báo tắt: màu gốc tối đi còn chừng này (icon in màu sáng sẵn trong material).</summary>
        public const float DashOff = 0.06f;

        public const float WhiteLensAlpha = 0.28f, AmberLensAlpha = 0.629f, RedLensAlpha = 0.75f;

        public static readonly Color White = new(1f, 0.95f, 0.85f);
        public static readonly Color Amber = new(1f, 0.5f, 0.06f);
        // đỏ gần như thuần: kênh xanh lá nhỏ, nếu không đèn phanh (mức cao) qua tonemap bị ngả vàng
        public static readonly Color Red = new(1f, 0.015f, 0.01f);
        // màu gốc của M_F4D_Dash_Indicator_Green / _Blue / _Red / _Orange
        public static readonly Color DashGreenBase = new(0.021f, 0.716f, 0.045f);
        public static readonly Color DashBlueBase = new(0.013f, 0.102f, 1f);
        public static readonly Color DashRedBase = new(0.831f, 0.013f, 0.013f);

        public static Color HeadLamp => White * (Exterior / WhiteLensAlpha);
        public static Color ReverseLamp => White * (Exterior / WhiteLensAlpha);
        public static Color TurnLamp => Amber * (Exterior / AmberLensAlpha);
        public static Color TailLamp => Red * (Exterior / RedLensAlpha);
        public static Color BrakeLamp => Red * (Brake / RedLensAlpha);
        /// <summary>Chóa đèn xoay (Light_Beacon, kính cam).</summary>
        public static Color BeaconLens => Amber * (Exterior / AmberLensAlpha);
        /// <summary>Gương phản xạ trong chóa (Light_Beacon_Reflector, material đục).</summary>
        public static Color BeaconReflector => Amber * Exterior;

        public static Color DashGreen => DashGreenBase * Dash;
        public static Color DashBlue => DashBlueBase * Dash;
        public static Color DashRed => DashRedBase * Dash;
        public static Color DashAmber => Amber * Dash;

        /// <summary>
        /// Màu phát sáng cho một renderer bất kỳ: màu × mức, chia alpha nếu material trong suốt (lúc chạy, khi không biết
        /// trước kính nào).
        /// </summary>
        public static Color For(Renderer r, Color color, float level)
        {
            var m = r != null ? r.sharedMaterial : null;
            var alpha = 1f;
            if (m != null && m.HasProperty("_Surface") && m.GetFloat("_Surface") > 0.5f && m.HasProperty("_BaseColor"))
                alpha = Mathf.Max(0.1f, m.GetColor("_BaseColor").a);
            return color * (level / alpha);
        }
    }
}
