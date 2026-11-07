using AGVS.Training;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// "Xem hoạt động" — khoang động cơ DEUTZ TCD2011 của xe F16D (LVS-ANIM-F16D-11, #111).
    /// Nguồn: giáo trình VJC-VJAA-M-096 §2.3.2.4–2.3.2.5 (tr. 2-4 – 2-5: DEUTZ TCD2011 3,4 L, 76 kW, nhớt 15W40 10 L; hộp số
    /// DANA T12000 DEXRON III 15 L), §2.3.2.12 (ắc-quy 2 × 12 V – 90 Ah), §7.1, §7.4 (kiểm tra hằng ngày trước ca).
    /// Lưu ý: dùng property (=>) cho mọi hằng/màu để không phụ thuộc thứ tự khởi tạo static giữa các file partial.
    /// </summary>
    internal static partial class F16DExploreCatalog
    {
        private const string SrcEngine = "M-096 §2.3.2.4–2.3.2.5 (tr. 2-4 – 2-5); §7.1, 7.4";
        private static Color EngineAmber => new(1f, 0.68f, 0.18f);
        private static Color EngineGreen => new(0.25f, 0.92f, 0.45f);

        private static Vector3 CamEngineSide => new(2.75f, 1.35f, -1.45f);
        private static Vector3 CamEngineTarget => new(0.88f, 0.82f, -0.76f);
        private static Vector3 CamEngineClose => new(2.15f, 1.15f, -0.95f);
        private static Vector3 CamEngineTop => new(2.25f, 1.95f, -1.05f);

        /// <summary>Demo 6 bước: mở khoá + cửa thăm hông + nắp trên → rò rỉ → que thăm nhớt → bình nước/dầu → dây đai/lọc gió/ắc-quy → đóng nắp & khoá.</summary>
        private static PartDemo EngineBayDemo()
        {
            const string door = "Side Door R", latch = "Body_SideDoor_Lock_R";
            const string trap = "Middle Trapdoor Front", prop = "Body_Trapdoor_Prop";
            const string block = "Engine_Block", stick = "Engine_Dipstick";
            const string coolant = "Engine_CoolantReservoir", hyd = "Engine_HydraulicTank", tdip = "Engine_TransmissionDipstick";
            const string belt = "Engine_Belt", air = "Engine_AirFilter", bat1 = "Engine_Battery_1", bat2 = "Engine_Battery_2";
            const float doorOpen = -75f, latchOpen = -90f, trapOpen = -55f, propOpen = -58f, pull = 0.22f;

            var doorAxis = F16DModel.LocalAxis(door, Vector3.up);
            var latchAxis = F16DModel.LocalAxis(latch, Vector3.right);
            var trapAxis = F16DModel.LocalAxis(trap, Vector3.right);
            var propAxis = F16DModel.LocalAxis(prop, Vector3.right);
            var stickAxis = F16DModel.LocalAxis(stick, new Vector3(0.14f, 0.99f, 0f));
            var beltDeflect = F16DModel.LocalAxis(belt, Vector3.left);

            return new PartDemo("Kiểm tra khoang động cơ đầu ca", "M-096 mục 2.3.2.4–2.3.2.5 (tr. 2-4 – 2-5); mục 7.1, 7.4",
                new DemoStep("Động cơ đã tắt, nguội; mở khoá, mở cửa thăm hông phải và nắp trên.", SrcEngine)
                    .Camera(CamEngineTop, CamEngineTarget)
                    .Add(MotionAction.Rotate(latch, latchAxis, 0f, latchOpen, 0.35f, 0.1f, note: Illustrative),
                        MotionAction.Rotate(door, doorAxis, 0f, doorOpen, 0.9f, 0.45f, note: Illustrative),
                        MotionAction.Rotate(trap, trapAxis, 0f, trapOpen, 0.9f, 0.45f, MotionRole.Secondary, Illustrative),
                        MotionAction.Rotate(prop, propAxis, 0f, propOpen, 0.9f, 0.45f, MotionRole.Secondary, Illustrative))
                    .Label(latch, new Vector3(0.1f, 0.14f, 0f), "Khoá hông: MỞ")
                    .Label(door, new Vector3(0.25f, 0.2f, -0.45f), "Cửa thăm: MỞ ~75°")
                    .Label(trap, new Vector3(0f, 0.2f, 0.3f), "Nắp trên: MỞ", MotionRole.Secondary),
                new DemoStep("Quan sát khoang máy DEUTZ TCD2011: kiểm tra rò rỉ dầu, nước làm mát, nhiên liệu.", SrcEngine)
                    .Camera(CamEngineSide, new Vector3(0.85f, 0.65f, -0.75f))
                    .Add(MotionAction.Light(block, EmissionMode.Blink, EngineAmber * 0.55f, 2.2f, 1.5f, 0.2f, MotionRole.Secondary))
                    .Label(block, new Vector3(0.25f, -0.1f, 0f), "Dầu · nước · nhiên liệu: KHÔNG RÒ", MotionRole.Secondary)
                    .WithNote("Kiểm tra cả đáy khoang máy và mặt sân đỗ dưới gầm xe trước khi nổ máy."),
                new DemoStep("Nhớt động cơ (15W40, các-te 10 L): rút que thăm, lau sạch, cắm lại hết hành trình, rút ra đọc.", SrcEngine)
                    .Camera(CamEngineClose, new Vector3(0.95f, 0.78f, -0.68f))
                    .Add(MotionAction.Translate(stick, stickAxis, 0f, pull, 0.7f, 0.2f, note: Illustrative),
                        MotionAction.Translate(stick, stickAxis, pull, 0f, 0.55f, 1.2f).NoArrow(),
                        MotionAction.Translate(stick, stickAxis, 0f, pull, 0.7f, 2.0f).NoArrow(),
                        MotionAction.Translate(stick, stickAxis, pull, 0f, 0.55f, 3.4f).NoArrow())
                    .Label(stick, new Vector3(0.15f, 0.28f, 0f), "Nhớt 15W40: giữa MIN – MAX")
                    .AtLeast(4.3f),
                new DemoStep("Nước làm mát, dầu thuỷ lực (lái / phanh), dầu hộp số (DEXRON III 15 L) trong giới hạn.", SrcEngine)
                    .Camera(CamEngineSide, CamEngineTarget)
                    .Add(MotionAction.Light(coolant, EmissionMode.Blink, EngineGreen * 0.55f, 1.2f, 2f, 0.1f, MotionRole.Secondary),
                        MotionAction.Light(hyd, EmissionMode.Blink, EngineGreen * 0.55f, 1.2f, 2f, 1.3f, MotionRole.Secondary),
                        MotionAction.Light(tdip, EmissionMode.Blink, EngineGreen * 0.55f, 1.2f, 2f, 2.5f, MotionRole.Secondary))
                    .Label(coolant, new Vector3(0.15f, 0.18f, 0f), "Nước làm mát: MIN – MAX", MotionRole.Secondary)
                    .Label(hyd, new Vector3(0.18f, 0.08f, 0f), "Dầu thuỷ lực: đủ mức", MotionRole.Secondary)
                    .Label(tdip, new Vector3(0.15f, 0.14f, 0f), "Dầu hộp số: DEXRON III", MotionRole.Secondary)
                    .WithNote("Không mở nắp két nước khi động cơ đang nóng.")
                    .AtLeast(3.9f),
                new DemoStep("Dây đai không chùng, không nứt; lọc gió không báo tắc; 2 bình ắc-quy 12 V – 90 Ah sạch, chắc.", SrcEngine)
                    .Camera(CamEngineClose, new Vector3(0.90f, 0.76f, -0.62f))
                    .Add(MotionAction.Light(belt, EmissionMode.Blink, EngineAmber * 0.55f, 1.8f, 1.5f, 0.1f, MotionRole.Secondary),
                        MotionAction.Translate(belt, beltDeflect, 0f, 0.012f, 0.2f, 0.5f, MotionRole.Secondary, Illustrative),
                        MotionAction.Translate(belt, beltDeflect, 0.012f, 0f, 0.2f, 0.75f, MotionRole.Secondary).NoArrow(),
                        MotionAction.Light(air, EmissionMode.Blink, EngineGreen * 0.5f, 1.2f, 2f, 1.1f, MotionRole.Secondary),
                        MotionAction.Light(bat1, EmissionMode.Blink, EngineGreen * 0.5f, 1.2f, 2f, 1.6f, MotionRole.Secondary),
                        MotionAction.Light(bat2, EmissionMode.Blink, EngineGreen * 0.5f, 1.2f, 2f, 1.6f, MotionRole.Secondary))
                    .Label(belt, new Vector3(0.12f, 0.15f, 0.1f), "Dây đai: CĂNG ĐÚNG", MotionRole.Secondary)
                    .Label(air, new Vector3(0.15f, 0.14f, 0f), "Lọc gió: KHÔNG TẮC", MotionRole.Secondary)
                    .Label(bat2, new Vector3(0.16f, 0.14f, 0f), "Ắc-quy 24 V: TỐT", MotionRole.Secondary)
                    .AtLeast(3.0f),
                new DemoStep("Đóng nắp trên, đóng cửa thăm hông và xoay khoá chắc chắn.", SrcEngine)
                    .Camera(CamEngineTop, CamEngineTarget)
                    .Add(MotionAction.Rotate(prop, propAxis, propOpen, 0f, 0.7f, 0.1f, MotionRole.Secondary).NoArrow(),
                        MotionAction.Rotate(trap, trapAxis, trapOpen, 0f, 0.8f, 0.15f, MotionRole.Secondary).NoArrow(),
                        MotionAction.Rotate(door, doorAxis, doorOpen, 0f, 0.85f, 0.15f).NoArrow(),
                        MotionAction.Rotate(latch, latchAxis, latchOpen, 0f, 0.35f, 1.05f).NoArrow())
                    .Label(door, new Vector3(0.15f, 0.15f, -0.45f), "Cửa thăm & khoá: ĐÓNG"))
                .WithNote("Góc mở cửa hông (~75°), nắp trên (~55°), hành trình que thăm (~22 cm) và độ võng dây đai (~1,2 cm) là giá trị minh hoạ.");
        }
    }
}
