using System.Collections.Generic;
using AGVS.Training;
using UnityEngine;
using Entry = AGVS.Editor.ExploreCatalogEntry;

namespace AGVS.Editor
{
    /// <summary>
    /// Danh mục bộ phận tìm hiểu được của xe F4D: gắn nội dung (từ "Danh mục linh kiện xe kéo AGVS", mã F4D-0xx, + giáo
    /// trình VJC-VJAA-M-095) với object trong FBX F4D (tên theo 05 §5: Nhóm_BộPhận[_Bên][_Số]).
    /// Mẫu tên object: xem <see cref="ExploreCatalogEntry"/>. Hộp số, các-đăng, cầu sau, nhíp, ắc-quy, máy phát không có
    /// mesh riêng → ghi vào thông số của bộ phận gần nhất (khoang động cơ, bánh xe, công tắc nguồn).
    /// </summary>
    internal static class F4DExploreCatalog
    {
        /// <summary>Thông tin chung của xe — gắn vào bảng thông tin đặt trong xưởng, không phải bộ phận.</summary>
        internal static readonly Entry Overview = new()
        {
            Id = "tong_quan", Code = "F4D-017", Title = "Xe đầu kéo hành lý BLISS-FOX F4D", Category = "Tổng quan", Zone = PartZone.Exterior,
            Summary = "Xe đầu kéo kéo dolly, moóc hành lý và thiết bị không tự hành trên sân đỗ. Động cơ diesel Cummins truyền mô-men qua hộp số tự động OKAMURA và trục các-đăng tới cầu sau chủ động; lái hai bánh trước có trợ lực thủy lực.",
            Specs = new[,] { { "Dài × rộng × cao (có cabin)", "3.295 × 1.440 × 1.980", "mm" }, { "Trọng lượng", "3.700", "kg" }, { "Tốc độ tối đa", "27", "km/h" }, { "Lực kéo", "25", "kN" }, { "Đoàn dolly tối đa", "40", "tấn" }, { "Động cơ", "Cummins QSF 2.8t3NA60, 43 kW", "" } },
            Location = "Xe đặt giữa xưởng, có vùng cọc tiêu bao quanh.",
            Usage = "Đi quanh xe để tìm từng bộ phận: nhìn vào bộ phận để làm sáng, bấm E để mở thẻ thông tin. Ngồi vào ghế lái (nhắm vào cabin hoặc tay nắm, bấm F) để tìm hiểu bảng đồng hồ và công tắc.",
            Inspection = "Trước ca: khung, kính, gương, đèn, gạt mưa, thiết bị PCCC; khoang động cơ và gầm (dầu, nước làm mát, nhiên liệu, dây cua-roa); dầu trợ lực lái; lốp và áp suất; thử phanh ở khu vực thử.",
            Safety = "Các trị số là của F4D trong M-095; không áp sang xe F16D.",
            Source = "M-095 mục 2.2 (tr. 2-1 – 2-3); Ch.4 kiểm tra trước ca",
        };

        // ============================================================ XEM HOẠT ĐỘNG
        // Trục cột lái (local Interior_SteeringWheel, hướng về phía người lái): đo từ mesh — pháp tuyến mặt vành lái khớp
        // tốt nhất (lệch 2° so với đường nối vô-lăng → Interior_SteeringColumn_Link), tâm vành lái trùng pivot của object.
        // Object để rotation 0 theo quy ước F4D nên trục xoay khai báo bằng véc-tơ thay vì trục X/Y/Z local.
        // Xoay dương quanh trục này = theo chiều kim đồng hồ khi người lái nhìn → đánh lái trái là góc âm.
        private static readonly Vector3 SteeringAxis = new(0.046f, 0.628f, -0.777f);
        private const string Illustrative = "giá trị minh hoạ";

        /// <summary>
        /// Demo "Đánh lái" (M-095 §2.3.2.4, tr. 2-5; trợ lực thủy lực): vô-lăng quay 1 vòng (giá trị minh hoạ), hai bánh
        /// trước xoay quanh trục đứng qua tâm bánh (pivot của Wheel_FL/FR — đơn giản hoá, xe thật xoay quanh trụ đứng
        /// cam lái lệch vào trong) tới ~35° bánh trong / ~30° bánh ngoài (giá trị minh hoạ, theo bán kính quay nhỏ nhất
        /// 3.000 mm — M-095 §2.2.1). Ở 35° mép trong lốp chạm vách hốc bánh của khung (chỉ thấy từ dưới gầm, nhìn ngang và
        /// từ trên không thấy; ở 20° đã chạm) nên giữ 35°.
        /// </summary>
        private static PartDemo SteeringDemo()
        {
            const string wheel = "Interior_SteeringWheel", fl = "Wheel_FL", fr = "Wheel_FR";
            const float turn = 1.5f, back = 1.2f;
            const float inner = 35f, outer = 30f, wheelTurn = 360f;
            // camera chéo trước – trái, hơi cao: thấy vô-lăng qua kính chắn gió và bánh trước trái xoay (không bị cản che)
            var camNear = new Vector3(-2.7f, 2.4f, 2.0f);
            var camNearTarget = new Vector3(-0.35f, 0.8f, 0.25f);
            var labelWheel = new Vector3(0f, 0.5f, 0.25f);
            var labelTyre = new Vector3(-0.45f, 0.4f, 0.35f);
            const string src = "M-095 §2.3.2.4, tr. 2-5";
            return new PartDemo("Đánh lái", "M-095 mục 2.3.2.4 (tr. 2-5)",
                new DemoStep("Đánh lái sang trái.", src)
                    .Camera(camNear, camNearTarget)
                    .Add(MotionAction.Rotate(wheel, SteeringAxis, 0f, -wheelTurn, turn, 0.3f, note: Illustrative),
                        MotionAction.Rotate(fl, Vector3.up, 0f, -inner, turn, 0.3f, MotionRole.Secondary, Illustrative),
                        // bánh phải bị cản trước che khi nhìn chéo trái → không vẽ mũi tên (mũi tên lơ lửng gây rối)
                        MotionAction.Rotate(fr, Vector3.up, 0f, -outer, turn, 0.3f, MotionRole.Secondary, Illustrative).NoArrow())
                    .Label(wheel, labelWheel, "Vô-lăng: TRÁI 1 vòng")
                    .Label(fl, labelTyre, "Bánh trước: TRÁI ~35°", MotionRole.Secondary),
                new DemoStep("Trả lái về giữa.", src)
                    .Add(MotionAction.Rotate(wheel, SteeringAxis, -wheelTurn, 0f, back),
                        MotionAction.Rotate(fl, Vector3.up, -inner, 0f, back, 0f, MotionRole.Secondary),
                        MotionAction.Rotate(fr, Vector3.up, -outer, 0f, back, 0f, MotionRole.Secondary).NoArrow())
                    .Label(wheel, labelWheel, "Vô-lăng: VỀ GIỮA")
                    .Label(fl, labelTyre, "Bánh trước: THẲNG", MotionRole.Secondary),
                // rẽ phải: bánh phải là bánh trong, quay nhiều hơn
                new DemoStep("Đánh lái sang phải.", src)
                    .Add(MotionAction.Rotate(wheel, SteeringAxis, 0f, wheelTurn, turn, 0f, note: Illustrative),
                        MotionAction.Rotate(fl, Vector3.up, 0f, outer, turn, 0f, MotionRole.Secondary, Illustrative),
                        MotionAction.Rotate(fr, Vector3.up, 0f, inner, turn, 0f, MotionRole.Secondary, Illustrative).NoArrow())
                    .Label(wheel, labelWheel, "Vô-lăng: PHẢI 1 vòng")
                    .Label(fl, labelTyre, "Bánh trước: PHẢI ~35°", MotionRole.Secondary),
                new DemoStep("Vô-lăng điều khiển hai bánh trước qua hệ thống lái trợ lực thủy lực.", "M-095 §2.3.2.4, tr. 2-5; Ch.4 tr. 4-5 – 4-6")
                    // lùi ra trước – trên: thấy rõ vô-lăng qua kính và mũi xe, bánh trước ở hai góc cản
                    .Camera(new Vector3(-1.8f, 3.1f, 3.8f), new Vector3(-0.2f, 0.8f, 0.3f))
                    .WithNote("Trợ lực thủy lực — lái nặng hoặc mất trợ lực → ngừng khai thác.")
                    .Highlight(MotionRole.Primary, wheel)
                    .Highlight(MotionRole.Secondary, fl, fr)
                    .Label("Interior_SteeringColumn_Housing", new Vector3(0f, 0.5f, 0.3f), "Trợ lực lái: THỦY LỰC")
                    .AtLeast(3.8f))
                .WithNote("Số vòng vô-lăng (1 vòng) và góc bánh trước (~35° / ~30°) là giá trị minh hoạ; giáo trình chỉ cho bán kính quay nhỏ nhất 3.000 mm.");
        }

        // ------------------------------------------------------------ nguồn điện & khởi động (LVS-ANIM-F4D-01)
        // Hướng đo từ mesh F4D.fbx (mọi object rotation 0 → trục local = trục của xe):
        // - Chìa khoá Interior_Key: trục dài của chìa trùng đường chìa → tâm ổ Interior_Ignition (lệch < 1°), pivot nằm trên
        //   trục ổ. KeyAxis hướng ra phía người lái: xoay dương = theo chiều kim đồng hồ khi người lái nhìn (OFF 0° → ON 90°).
        // - Công tắc nguồn Dash_MainSwitch là núm xoay chữ T trên mặt táp-lô (nhãn OFF ← / ON ↑) — không phải công tắc lật:
        //   xoay quanh pháp tuyến mặt táp-lô, tư thế trong model = ON, OFF = −90°.
        // - Kim đồng hồ: pivot = tâm *_NeedleHub; trục = pháp tuyến mặt đồng hồ (mặt phẳng các vạch *_Tick_*). Góc đo từ kim
        //   ở tư thế model: nhiệt độ dầu hộp số 0° = vạch 80, vạch 40 = −106°, 120 = +107°; nhiên liệu 0° ≈ 50 %, vạch đầu
        //   (cạn) = −110°, đầy = +105°.
        // - Màn LCD Dash_LCD_Screen là texture in sẵn ("0 rpm"): số vòng tua là chữ 3D có nền tối che lên chữ số in sẵn.
        // - Đèn xông (hâm nóng): giáo trình yêu cầu chờ đèn này tắt nhưng bảng vị trí 1–15 không liệt kê — trên model là
        //   Dash_Icon_01 (biểu tượng cuộn dây trong khối động cơ, cạnh đồng hồ nhiên liệu), không cần thêm object.
        private static readonly Vector3 KeyAxis = new(0.013f, -0.643f, -0.766f);
        private static readonly Vector3 DashNormal = new(-0.102f, 0.682f, -0.724f);
        private static readonly Vector3 TempGaugeAxis = new(-0.100f, 0.695f, -0.712f);
        private static readonly Vector3 FuelGaugeAxis = new(-0.098f, 0.707f, -0.700f);
        private static readonly Vector3 LcdNormal = new(-0.100f, 0.695f, -0.712f);
        private static readonly Vector3 LcdUp = Vector3.ProjectOnPlane(Vector3.up, LcdNormal).normalized;
        // ô "0 rpm" in sẵn nằm lệch phải ~16 mm so với tâm màn hình (màn rộng 56 mm), cùng hàng với "0 km/h"
        private static readonly Vector3 LcdRpmOffset = Vector3.Cross(LcdUp, -LcdNormal).normalized * 0.016f;
        private const float KeyOn = 90f, KeyStart = 120f, KeyInsert = 0.015f, SwitchOff = -90f;
        private const float TempCold = -106f, FuelEmpty = -110f;

        private const string Key = "Interior_Key", MainSwitch = "Dash_MainSwitch", Lcd = "Dash_LCD_Screen";
        private const string TempNeedle = "Dash_TempGauge_Needle", FuelNeedle = "Dash_FuelGauge_Needle";
        private const string LampN = "Dash_Gear_N", LampPark = "Dash_Warn_ParkingBrake", LampOil = "Dash_Warn_OilPressure",
            LampBattery = "Dash_Warn_Battery", LampGlow = "Dash_Icon_01";
        // mọi đèn trên bảng đồng hồ (tắt hết khi nguồn chính tắt)
        private static readonly string[] AllDashLamps =
        {
            "Dash_Warn_AirFilter", "Dash_Warn_Battery", "Dash_Warn_CoolantTemp", "Dash_Warn_FuelEmpty", "Dash_Warn_OilPressure", "Dash_Warn_ParkingBrake",
            "Dash_Warn_SeatBelt", "Dash_Warn_WaterInFuel", "Dash_Icon_01", "Dash_Icon_02", "Dash_Icon_03", "Dash_Gear_L", "Dash_Gear_D", "Dash_Gear_N", "Dash_Gear_R",
            "Dash_Lamp_HighBeam", "Dash_Lamp_LowBeam", "Dash_Lamp_Position", "Dash_Turn_L", "Dash_Turn_R",
        };
        private static readonly string[] LcdParts = { "Dash_LCD_Screen", "Dash_Icon_Display_01", "Dash_Icon_Display_02" };
        // camera: giữa hai ghế nhìn xuống bệ cần số / phanh tay; sau vai phải người lái nhìn bảng đồng hồ + ổ khoá + núm nguồn
        private static readonly Vector3 CamConsole = new(0.1f, 1.75f, -0.85f), CamConsoleTarget = new(-0.05f, 1.02f, -0.35f);
        private static readonly Vector3 CamDash = new(0.06f, 1.55f, -0.68f), CamDashTarget = new(0.08f, 1.12f, -0.22f);
        private static readonly Vector3 Up = new(0f, 0.05f, -0.03f); // nhãn lệch lên trên, về phía người lái

        private static MotionAction[] Lamps(EmissionMode mode, float delay, params string[] names)
        {
            var list = new MotionAction[names.Length];
            for (var i = 0; i < names.Length; i++) list[i] = MotionAction.Lamp(names[i], mode, 0.05f, delay, intensity: F4DLampLook.Dash).Silent();
            return list;
        }

        private static MotionAction RpmDisplay(float from, float to, float duration, float delay) =>
            MotionAction.Display(Lcd, LcdRpmOffset, LcdNormal, LcdUp, "{0:0} <size=50%>rpm</size>", from, to, duration, delay, 0.008f, Illustrative);

        /// <summary>
        /// Demo "Khởi động động cơ" (M-095 §3.1, tr. 3-1 – 3-2): N + phanh tay → bật nguồn chính → cắm chìa → ON (đèn kiểm
        /// tra, đèn xông, kim nhiên liệu, màn hình) → chờ đèn xông tắt → START → nổ máy, chìa tự về ON → kiểm tra đồng hồ.
        /// Bắt đầu từ trạng thái nguồn chính tắt (mọi đèn, màn hình tắt, kim về 0); xong trả về trạng thái của cảnh.
        /// </summary>
        private static PartDemo StartEngineDemo()
        {
            const string src = "M-095 §3.1, tr. 3-1";
            const string src2 = "M-095 §3.1, tr. 3-1 – 3-2";
            var off = new List<MotionAction>
            {
                // trạng thái ban đầu: nguồn chính tắt, chìa rút ra một đoạn, mọi đèn / màn hình tắt, kim về 0
                MotionAction.Rotate(MainSwitch, DashNormal, SwitchOff, SwitchOff, 0.01f).Silent(),
                MotionAction.Translate(Key, -KeyAxis, -KeyInsert, -KeyInsert, 0.01f).Silent(),
                MotionAction.Rotate(TempNeedle, TempGaugeAxis, TempCold, TempCold, 0.01f).Silent(),
                MotionAction.Rotate(FuelNeedle, FuelGaugeAxis, FuelEmpty, FuelEmpty, 0.01f).Silent(),
            };
            off.AddRange(Lamps(EmissionMode.Dark, 0f, AllDashLamps));
            off.AddRange(Lamps(EmissionMode.Dark, 0f, LcdParts));
            // nháy 1 lần đèn số N và đèn phanh tay để chỉ chỗ, rồi tắt lại (nguồn chưa bật)
            off.Add(MotionAction.Lamp(LampN, EmissionMode.Blink, 0.7f, 0.5f, 1.4f, intensity: F4DLampLook.Dash).Silent());
            off.Add(MotionAction.Lamp(LampPark, EmissionMode.Blink, 0.7f, 0.5f, 1.4f, intensity: F4DLampLook.Dash).Silent());
            off.AddRange(Lamps(EmissionMode.Dark, 1.25f, LampN, LampPark));

            var on = new List<MotionAction>
            {
                MotionAction.Rotate(Key, KeyAxis, 0f, KeyOn, 0.4f, 0.2f),
                MotionAction.Rotate(FuelNeedle, FuelGaugeAxis, FuelEmpty, 0f, 0.8f, 0.6f, MotionRole.Secondary).NoArrow(),
                RpmDisplay(0f, 0f, 0.05f, 0.6f),
            };
            on.AddRange(Lamps(EmissionMode.On, 0.6f, LampOil, LampBattery, LampPark, LampGlow, LampN));
            on.Add(MotionAction.Lamp(Lcd, EmissionMode.On, 0.05f, 0.6f, intensity: 0.35f).Silent());
            on.AddRange(Lamps(EmissionMode.On, 0.6f, "Dash_Icon_Display_01", "Dash_Icon_Display_02"));

            return new PartDemo("Khởi động động cơ", "M-095 mục 3.1 (tr. 3-1 – 3-2)",
                new DemoStep("Cần số ở N, phanh tay đang gài.", src)
                    .Camera(CamConsole, CamConsoleTarget)
                    .Add(off.ToArray())
                    .Highlight(MotionRole.Secondary, "Interior_GearLever", "Interior_HandBrake_Lever", LampN, LampPark)
                    .Label("Interior_GearLever", new Vector3(0f, 0.12f, 0f), "Cần số: N", MotionRole.Secondary)
                    .Label("Interior_HandBrake_Lever", new Vector3(0.05f, 0.12f, 0f), "Phanh tay: GÀI", MotionRole.Secondary)
                    .AtLeast(2.6f),
                new DemoStep("Bật công tắc nguồn chính.", "M-095 §3.1, tr. 3-1; nhãn ON/OFF trên táp-lô")
                    .Camera(CamDash, CamDashTarget)
                    .Add(MotionAction.Rotate(MainSwitch, DashNormal, SwitchOff, 0f, 0.4f, 0.4f))
                    .Label(MainSwitch, Up, "Nguồn chính: ON"),
                new DemoStep("Ấn chìa khoá vào hết ổ khoá.", src)
                    .Add(MotionAction.Translate(Key, -KeyAxis, -KeyInsert, 0f, 0.4f, 0.2f))
                    .Highlight(MotionRole.Secondary, "Interior_Ignition")
                    .Label(Key, Up, "Chìa khoá: OFF"),
                new DemoStep("Xoay chìa ¼ vòng theo chiều kim đồng hồ: một số đèn tín hiệu sáng.", src)
                    .Add(on.ToArray())
                    .Highlight(MotionRole.Secondary, LampOil, LampBattery, LampPark, LampGlow, FuelNeedle, Lcd)
                    .Label(Key, Up, "Chìa khoá: ON")
                    .Label(LampGlow, new Vector3(0.04f, 0.05f, -0.03f), "Đèn xông: SÁNG", MotionRole.Secondary, 0.7f)
                    .HoldFor(1.2f),
                new DemoStep("Chờ đèn xông tắt (động cơ được hâm nóng).", src2)
                    .Add(Lamps(EmissionMode.Dark, 3f, LampGlow))
                    .Highlight(MotionRole.Secondary, LampGlow)
                    .Label(LampGlow, new Vector3(0.04f, 0.05f, -0.03f), "Đèn xông: SÁNG", MotionRole.Secondary, 0f, 3f)
                    .Label(LampGlow, new Vector3(0.04f, 0.05f, -0.03f), "Đèn xông: TẮT", MotionRole.Secondary, 3f)
                    .CountDown(3f, "Còn {0} giây — thực tế chờ 5–10 giây (demo rút gọn)."),
                new DemoStep("Xoay tiếp để khởi động (không giữ quá 30 giây).", src2)
                    .Add(MotionAction.Rotate(Key, KeyAxis, KeyOn, KeyStart, 0.3f, 0.2f),
                        RpmDisplay(0f, 800f, 1.2f, 0.4f),
                        MotionAction.ShakeFor("F4D", 0.0015f, 22f, 1.3f, 0.4f, Illustrative))
                    .Highlight(MotionRole.Secondary, Lcd)
                    .Label(Key, Up, "Chìa khoá: START")
                    .Label(Lcd, new Vector3(0.03f, 0.05f, -0.03f), "Vòng tua: ~800 v/ph (minh hoạ)", MotionRole.Secondary, 0.4f)
                    .HoldFor(0.4f),
                new DemoStep("Động cơ nổ: thả tay, chìa tự về vị trí ON.", src2)
                    .Add(MotionAction.Rotate(Key, KeyAxis, KeyStart, KeyOn, 0.2f).WithEase(PrimeTween.Ease.OutQuad),
                        MotionAction.Rotate(TempNeedle, TempGaugeAxis, TempCold, -88f, 2.4f, 0.4f, MotionRole.Secondary, Illustrative).NoArrow())
                    .Add(Lamps(EmissionMode.Dark, 0.35f, LampOil, LampBattery))
                    .Highlight(MotionRole.Secondary, LampOil, LampBattery, TempNeedle)
                    .Label(Key, Up, "Chìa khoá: ON")
                    .Label(LampOil, new Vector3(-0.04f, 0.05f, -0.03f), "Áp suất nhớt, sạc: TẮT", MotionRole.Secondary, 0.4f)
                    .HoldFor(0.6f),
                new DemoStep("Kiểm tra các đèn báo và đồng hồ.", "M-095 §2.4 (tr. 2-8 – 2-10); §3.1")
                    .Label("Dash_TempGauge", new Vector3(-0.04f, 0.06f, -0.03f), "(1) Nhiệt độ dầu hộp số", MotionRole.Secondary, 0f, 1.5f)
                    .Label("Dash_FuelGauge", new Vector3(0.05f, 0.06f, -0.03f), "(14) Nhiên liệu", MotionRole.Secondary, 1.5f, 1.5f)
                    .Label(Lcd, new Vector3(0f, 0.07f, -0.03f), "(15) Màn hình thông số", MotionRole.Secondary, 3f, 1.5f)
                    .Label(LampPark, new Vector3(0.03f, 0.06f, -0.03f), "(10) Phanh tay vẫn gài: đèn sáng", MotionRole.Secondary, 4.5f)
                    .AtLeast(6.3f),
                new DemoStep("Lưu ý khi khởi động.", "M-095 §3.1, tr. 3-2")
                    .Highlight(MotionRole.Primary, Key)
                    .WithNote("Không khởi động được: xoay chìa về tắt, chờ tối thiểu 20 giây rồi mới khởi động lại.")
                    .AtLeast(3.8f))
                .WithNote("Vòng tua ~800 v/ph, độ rung thân xe, thời gian chờ đèn xông 3 giây là giá trị minh hoạ (thực tế 5–10 giây).");
        }

        /// <summary>
        /// Demo phụ "Tắt máy" (M-095 §3.4): bắt đầu từ động cơ đang chạy (chìa ON, màn hình 800 rpm) → về N → kéo phanh tay
        /// → xoay chìa về tắt (màn hình, kim, đèn tắt) → tắt công tắc nguồn chính.
        /// </summary>
        private static PartDemo StopEngineDemo()
        {
            const string src = "M-095 §3.4, tr. 3-2";
            var running = new List<MotionAction>
            {
                MotionAction.Rotate(Key, KeyAxis, KeyOn, KeyOn, 0.01f).Silent(),
                RpmDisplay(800f, 800f, 0.05f, 0f),
                MotionAction.Lamp(Lcd, EmissionMode.On, 0.05f, 0f, intensity: 0.35f).Silent(),
            };
            running.AddRange(Lamps(EmissionMode.Dark, 0f, AllDashLamps));
            running.AddRange(Lamps(EmissionMode.On, 0f, LampN));
            running.AddRange(Lamps(EmissionMode.On, 0f, "Dash_Icon_Display_01", "Dash_Icon_Display_02"));

            var keyOff = new List<MotionAction>
            {
                MotionAction.Rotate(Key, KeyAxis, KeyOn, 0f, 0.4f, 0.2f),
                RpmDisplay(800f, 0f, 0.8f, 0.4f),
                MotionAction.Rotate(FuelNeedle, FuelGaugeAxis, 0f, FuelEmpty, 1f, 0.6f, MotionRole.Secondary).NoArrow(),
                MotionAction.Rotate(TempNeedle, TempGaugeAxis, 0f, TempCold, 1f, 0.6f, MotionRole.Secondary).NoArrow(),
            };
            keyOff.AddRange(Lamps(EmissionMode.Dark, 1.2f, LampN, LampPark));
            keyOff.AddRange(Lamps(EmissionMode.Dark, 1.2f, LcdParts));

            return new PartDemo("Tắt máy", "M-095 mục 3.4 (tr. 3-2)",
                new DemoStep("Dừng xe, đưa cần số về N.", src)
                    .Camera(CamConsole, CamConsoleTarget)
                    .Add(running.ToArray())
                    .Highlight(MotionRole.Secondary, "Interior_GearLever", LampN)
                    .Label("Interior_GearLever", new Vector3(0f, 0.12f, 0f), "Cần số: N", MotionRole.Secondary)
                    .AtLeast(2f),
                new DemoStep("Kéo phanh tay.", src)
                    .Add(Lamps(EmissionMode.On, 0.4f, LampPark))
                    .Highlight(MotionRole.Secondary, "Interior_HandBrake_Lever", LampPark)
                    .Label("Interior_HandBrake_Lever", new Vector3(0.05f, 0.12f, 0f), "Phanh tay: GÀI", MotionRole.Secondary)
                    .AtLeast(2f),
                new DemoStep("Xoay chìa khoá về vị trí tắt: màn hình, kim đồng hồ và đèn báo tắt.", src)
                    .Camera(CamDash, CamDashTarget)
                    .Add(keyOff.ToArray())
                    .Highlight(MotionRole.Secondary, FuelNeedle, TempNeedle, Lcd)
                    .Label(Key, Up, "Chìa khoá: OFF")
                    .HoldFor(1f),
                new DemoStep("Tắt công tắc nguồn chính.", "M-095 §3.4; cuối ca ngắt nguồn chính sau khi tắt khoá điện")
                    .Add(MotionAction.Rotate(MainSwitch, DashNormal, 0f, SwitchOff, 0.4f, 0.2f))
                    .Label(MainSwitch, Up, "Nguồn chính: OFF")
                    .WithNote("Tránh để bật phụ tải lâu khi động cơ đã tắt — làm cạn ắc-quy.")
                    .AtLeast(3f));
        }

        // ------------------------------------------------------------ cần số (LVS-ANIM-F4D-02)
        // Đo từ mesh F4D.fbx (mọi object rotation 0 → trục local = trục của xe):
        // - Interior_GearLever: pivot ở núm (cao 1,008 m), không ở chân cần → xoay quanh tâm riêng GearPivot = khớp chân cần
        //   trong hộp Interior_GearLever_Base (cao 0,81 m, dưới mặt khe 0,10 m), trục X local: góc dương = ngả về đầu xe.
        // - Khe cần số trên mặt _Base dài 81 mm theo trục Z (x ±9 mm); tấm _Plate in L D N R từ trước ra sau. Tâm chữ trên tấm
        //   (so với cần): L +39, D +14, N −11, R −36 mm; cần (Ø ~19 mm ở chân) chỉ đi được ±31 mm trong khe → L, R đặt ở hai đầu
        //   khe. Góc = atan(dời / 0,1015 m): L +17°, D +8°, N −6°, R −17°.
        // - Model để cần ở giữa khe (giữa D và N, góc 0) → demo đặt về N ngay đầu; xong trả về tư thế của model.
        // - Bàn đạp phanh: dùng PressBrake chung (xem phần bàn đạp ga & phanh, LVS-ANIM-F4D-04).
        private static readonly Vector3 GearPivot = new(0f, -0.198f, 0f), BrakePivot = new(0f, 0.306f, 0.208f);
        private const float GearL = 17f, GearD = 8f, GearN = -6f, GearR = -17f, BrakePress = -20f;
        private const string Lever = "Interior_GearLever", BrakePedal = "Interior_Pedal_01", HandBrake = "Interior_HandBrake_Lever";
        private const string LampGearL = "Dash_Gear_L", LampGearD = "Dash_Gear_D", LampGearR = "Dash_Gear_R";
        private static readonly string[] ReverseLights =
            { "Light_RearUpper_L_Reverse", "Light_RearUpper_R_Reverse", "Light_RearLower_L_Reverse", "Light_RearLower_R_Reverse" };
        private static readonly string[] GearLamps = { LampGearL, LampGearD, LampN, LampGearR };
        // camera: sau ghế phụ nhìn chéo xuống — thấy bàn đạp, cần số và bảng đồng hồ cùng lúc; gần hơn cho bước chọn số; sau
        // đuôi xe nhìn đèn lùi
        private static readonly Vector3 CamPedal = new(0.18f, 1.42f, -0.8f), CamPedalTarget = new(-0.08f, 0.95f, -0.25f);
        private static readonly Vector3 CamGear = new(0.24f, 1.4f, -0.8f), CamGearTarget = new(-0.03f, 1.04f, -0.3f);
        private static readonly Vector3 CamRear = new(1.1f, 1.7f, -3.0f), CamRearTarget = new(0f, 1.3f, -1.05f);
        private static readonly Vector3 LabelGear = new(0.06f, 0.1f, 0f);
        // độ sáng đèn F4D lấy chung từ F4DLampLook (đã bù alpha của kính đèn trong suốt)
        private static Color ReverseWhite => F4DLampLook.ReverseLamp;

        /// <summary>Đạp / nhả bàn đạp phanh (bản lề ở đầu trên cần bàn đạp; góc âm = đạp). Dùng chung cho mọi demo.</summary>
        private static MotionAction PressBrake(float from, float to, float duration, float delay, MotionRole role = MotionRole.Primary) =>
            MotionAction.Rotate(BrakePedal, Vector3.right, from, to, duration, delay, role, Illustrative).AroundPivot(BrakePivot);

        private static MotionAction LeverTo(float from, float to, float delay = 0.3f) =>
            MotionAction.Rotate(Lever, Vector3.right, from, to, 0.4f, delay).AroundPivot(GearPivot);

        /// <summary>Đèn báo số: tắt các số khác, sáng số đang chọn (lúc cần vào nấc).</summary>
        private static MotionAction[] GearLamp(string on, float delay)
        {
            var list = new List<MotionAction>();
            foreach (var lamp in GearLamps)
                list.Add(MotionAction.Lamp(lamp, lamp == on ? EmissionMode.On : EmissionMode.Dark, 0.05f, delay, intensity: F4DLampLook.Dash).Silent());
            return list.ToArray();
        }

        private static MotionAction[] ReverseLamps(EmissionMode mode, float delay)
        {
            var list = new MotionAction[ReverseLights.Length];
            for (var i = 0; i < list.Length; i++)
                list[i] = MotionAction.Light(ReverseLights[i], mode, ReverseWhite, 0.05f, delay: delay, role: MotionRole.Secondary);
            return list;
        }

        /// <summary>
        /// Demo "Chọn số" (M-095 §2.3.2.3 tr. 2-4, §3.2–3.4 tr. 3-2, Ch.7 tr. 7-2): đạp phanh → N→D → D→L → N→R (đèn lùi)
        /// → R→N, gài phanh tay → lưu ý an toàn. Động cơ coi như đang chạy (màn hình 800 v/ph như demo Tắt máy).
        /// </summary>
        private static PartDemo GearDemo()
        {
            const string src = "M-095 §2.3.2.3, tr. 2-4";
            const string src32 = "M-095 §3.2, tr. 3-2";
            var start = new List<MotionAction>
            {
                // trạng thái ban đầu: máy chạy, cần ở N (model để giữa D–N), chỉ đèn N sáng
                LeverTo(GearN, GearN, 0f).Silent(),
                RpmDisplay(800f, 800f, 0.05f, 0f),
                MotionAction.Lamp(Lcd, EmissionMode.On, 0.05f, 0f, intensity: 0.35f).Silent(),
                PressBrake(0f, BrakePress, 0.5f, 0.4f),
            };
            start.AddRange(Lamps(EmissionMode.Dark, 0f, AllDashLamps));
            // phanh tay đã nhả (xe giữ bằng phanh chân) — bước dừng xe gài lại
            start.AddRange(Lamps(EmissionMode.On, 0f, LampN, "Dash_Icon_Display_01", "Dash_Icon_Display_02"));

            var toR = new List<MotionAction> { LeverTo(GearL, GearN, 0.2f), LeverTo(GearN, GearR, 1.0f) };
            toR.AddRange(GearLamp(LampN, 0.6f));
            toR.AddRange(GearLamp(LampGearR, 1.4f));
            toR.AddRange(ReverseLamps(EmissionMode.On, 1.4f));

            var toN = new List<MotionAction> { LeverTo(GearR, GearN, 0.3f) };
            toN.AddRange(GearLamp(LampN, 0.7f));
            toN.AddRange(ReverseLamps(EmissionMode.Dark, 0.7f));
            toN.AddRange(Lamps(EmissionMode.On, 1.2f, LampPark));

            return new PartDemo("Chọn số", "M-095 mục 2.3.2.3 (tr. 2-4); 3.2–3.4 (tr. 3-2)",
                new DemoStep("Đạp phanh chân trước khi chọn số.", "M-095 §3.2–3.4, tr. 3-2")
                    .Camera(CamPedal, CamPedalTarget)
                    .Add(start.ToArray())
                    .Label(BrakePedal, new Vector3(0f, 0.32f, 0.05f), "Phanh chân: ĐẠP")
                    .HoldFor(1.2f),
                new DemoStep("N → D: tiến trên sân bằng.", src32)
                    .Camera(CamGear, CamGearTarget)
                    .Add(LeverTo(GearN, GearD))
                    .Add(GearLamp(LampGearD, 0.7f))
                    .Highlight(MotionRole.Secondary, LampGearD)
                    .Label(Lever, LabelGear, "Cần số: D")
                    .Label(LampGearD, Up, "Đèn báo: D", MotionRole.Secondary, 0.7f)
                    .HoldFor(1.2f),
                new DemoStep("L: chỉ dùng khi kéo hàng nặng hoặc lên / xuống dốc.", src)
                    .Add(LeverTo(GearD, GearL))
                    .Add(GearLamp(LampGearL, 0.7f))
                    .Highlight(MotionRole.Secondary, LampGearL)
                    .Label(Lever, LabelGear, "Cần số: L")
                    .Label(LampGearL, Up, "Đèn báo: L", MotionRole.Secondary, 0.7f)
                    .HoldFor(1.4f),
                new DemoStep("R: lùi — đèn lùi phía sau sáng.", "M-095 §3.3, tr. 3-2")
                    .Add(toR.ToArray())
                    .Highlight(MotionRole.Secondary, LampGearR)
                    .Label(Lever, LabelGear, "Cần số: N", MotionRole.Primary, 0f, 1.0f)
                    .Label(Lever, LabelGear, "Cần số: R", MotionRole.Primary, 1.0f)
                    .Label(LampGearR, Up, "Đèn báo: R", MotionRole.Secondary, 1.4f)
                    .HoldFor(1f),
                new DemoStep("Số lùi: hai cụm đèn lùi trắng phía sau sáng để người xung quanh biết xe sắp lùi.", "M-095 §3.3, tr. 3-2; đèn hậu theo mô hình 3D")
                    .Camera(CamRear, CamRearTarget)
                    .Highlight(MotionRole.Secondary, ReverseLights)
                    .Label("Light_RearUpper_R_Reverse", new Vector3(0.25f, 0.15f, -0.1f), "Đèn lùi: SÁNG", MotionRole.Secondary)
                    .AtLeast(3f),
                new DemoStep("Dừng xe: trả về N, rồi gài phanh tay.", "M-095 §3.4, tr. 3-2")
                    .Camera(CamGear, CamGearTarget)
                    .Add(toN.ToArray())
                    .Highlight(MotionRole.Secondary, HandBrake, LampPark)
                    .Label(Lever, LabelGear, "Cần số: N")
                    .Label(HandBrake, new Vector3(0.05f, 0.12f, 0f), "Phanh tay: GÀI", MotionRole.Secondary, 1.2f)
                    .HoldFor(1.6f),
                new DemoStep("An toàn khi chọn số.", "M-095 Ch.7, tr. 7-2; §2.3.2.3")
                    .Highlight(MotionRole.Primary, Lever)
                    .Highlight(MotionRole.Secondary, GearLamps)
                    .WithNote("Không đổi hướng khi xe còn đang chuyển động. Số hiển thị không đúng → không cho xe chạy.")
                    .AtLeast(4f))
                .WithNote("Hành trình bàn đạp phanh (~10°) là giá trị minh hoạ; góc cần số ở từng nấc đo theo tấm số của mô hình 3D. Đèn báo L thêm theo tấm số (ảnh bảng đồng hồ tr. 2-8 chỉ in D N R).");
        }

        // ------------------------------------------------------------ phanh tay (LVS-ANIM-F4D-03)
        // Đo từ mesh F4D.fbx (rotation 0 → trục local = trục xe):
        // - Interior_HandBrake_Lever: pivot của object ở giữa thân cần (cao 0,930 m), không ở chốt quay → xoay quanh tâm
        //   riêng HandBrakePivot = đáy cần trong hộp _Base (cao 0,818 m, z −0,687), trục X local. Model để cần ở tư thế GÀI
        //   (ngả về trước ~22° so với phương đứng); NHẢ = hạ cần về trước thêm 30° (góc dương) — tới 35° đầu cần chạm hộp cần
        //   số phía trước nên giữ 30° (giá trị minh hoạ).
        // - Interior_HandBrake_Button: object riêng ở đầu cần (Ø ~14 mm). Ấn = dời 8 mm (giá trị minh hoạ) vào trong dọc trục
        //   cần (HandBrakeAxis, từ đáy lên đầu cần). Nút không phải con của cần → khi cần xoay, nút xoay cùng quanh chốt
        //   (HandBrakeButtonPivot = chốt quay tính trong hệ local của nút); dời + xoay ghép được (PartDemoPlayer).
        private static readonly Vector3 HandBrakePivot = new(0f, -0.112f, -0.043f);
        private static readonly Vector3 HandBrakeButtonPivot = new(-0.002f, -0.159f, -0.072f);
        private static readonly Vector3 HandBrakeAxis = new(0.057f, 0.922f, 0.385f);
        private const float HandBrakeReleased = 30f, HandBrakePush = 0.008f;
        private const string HandBrakeButton = "Interior_HandBrake_Button";
        private static readonly string[] RearWheels = { "Wheel_RL", "Wheel_RR" };
        // camera: trên ghế phụ nhìn chéo sang bệ phanh tay (thấy rõ cần nghiêng, nút, cần số phía trước); bước đèn báo dùng
        // CamDash (nhìn cụm đồng hồ) như demo khởi động
        private static readonly Vector3 CamHandBrake = new(0.42f, 1.35f, -0.55f), CamHandBrakeTarget = new(0.0f, 0.95f, -0.62f);
        private static readonly Vector3 CamRearWheels = new(2.6f, 1.4f, -2.6f), CamRearWheelsTarget = new(0f, 0.45f, -0.75f);
        private static readonly Vector3 LabelHandBrake = new(0.06f, 0.12f, 0f);

        private static MotionAction HandBrakeTo(float from, float to, float duration = 0.6f, float delay = 0.2f) =>
            MotionAction.Rotate(HandBrake, Vector3.right, from, to, duration, delay, note: Illustrative).AroundPivot(HandBrakePivot);

        // nút xoay theo cần (không mũi tên, không tô riêng — cùng bộ phận với cần)
        private static MotionAction ButtonFollows(float from, float to, float duration = 0.6f, float delay = 0.2f) =>
            MotionAction.Rotate(HandBrakeButton, Vector3.right, from, to, duration, delay).AroundPivot(HandBrakeButtonPivot).NoArrow();

        private static MotionAction ButtonPush(float from, float to, float delay = 0.2f) =>
            MotionAction.Translate(HandBrakeButton, -HandBrakeAxis, from, to, 0.2f, delay, note: Illustrative);

        /// <summary>Đèn báo lúc bắt đầu: máy đang chạy (màn hình 800 v/ph), số N; đèn phanh tay theo tư thế cần.</summary>
        private static List<MotionAction> RunningDash(bool parkLamp)
        {
            var list = new List<MotionAction>
            {
                RpmDisplay(800f, 800f, 0.05f, 0f),
                MotionAction.Lamp(Lcd, EmissionMode.On, 0.05f, 0f, intensity: 0.35f).Silent(),
                LeverTo(GearN, GearN, 0f).Silent(),
            };
            list.AddRange(Lamps(EmissionMode.Dark, 0f, AllDashLamps));
            list.AddRange(Lamps(EmissionMode.On, 0f, LampN, "Dash_Icon_Display_01", "Dash_Icon_Display_02"));
            if (parkLamp) list.AddRange(Lamps(EmissionMode.On, 0f, LampPark));
            return list;
        }

        /// <summary>Demo "Nhả phanh tay" (M-095 §3.2, tr. 3-2): ấn nút → hạ cần hết → thả nút, đèn phanh tay tắt.</summary>
        private static PartDemo ReleaseHandBrakeDemo()
        {
            const string src = "M-095 §3.2, tr. 3-2";
            var start = RunningDash(true);
            start.Add(ButtonPush(0f, -HandBrakePush));
            var release = new List<MotionAction> { ButtonPush(-HandBrakePush, 0f) };
            release.AddRange(Lamps(EmissionMode.Dark, 0.3f, LampPark));

            return new PartDemo("Nhả phanh tay", "M-095 mục 3.2 (tr. 3-2)",
                new DemoStep("Ấn mạnh vào nút bấm trên đầu cần.", src)
                    .Camera(CamHandBrake, CamHandBrakeTarget)
                    .Add(start.ToArray())
                    .Highlight(MotionRole.Secondary, LampPark)
                    .Label(HandBrakeButton, new Vector3(0.05f, 0.06f, 0.02f), "Nút: ẤN")
                    .HoldFor(1f),
                new DemoStep("Hạ cần xuống hết.", src)
                    .Add(HandBrakeTo(0f, HandBrakeReleased), ButtonFollows(0f, HandBrakeReleased))
                    .Label(HandBrake, LabelHandBrake, "Phanh tay: NHẢ", MotionRole.Primary, 0.8f)
                    .HoldFor(1f),
                new DemoStep("Thả nút — đèn cảnh báo phanh trên bảng đồng hồ tắt.", "M-095 §3.2, tr. 3-2; §2.4 vị trí 10 (tr. 2-9)")
                    .Camera(CamDash, CamDashTarget)
                    .Add(release.ToArray())
                    .Highlight(MotionRole.Secondary, LampPark)
                    .Label(LampPark, Up, "Đèn phanh tay: TẮT", MotionRole.Secondary, 0.3f)
                    .HoldFor(1.4f),
                new DemoStep("Đèn phanh tay vẫn sáng sau khi đã nhả → dừng và kiểm tra hệ thống phanh.", "M-095 §2.4 vị trí 10 (tr. 2-9); §3.2 (tr. 3-2)")
                    .Camera(CamHandBrake, CamHandBrakeTarget)
                    .Highlight(MotionRole.Primary, HandBrake)
                    .Highlight(MotionRole.Secondary, LampPark)
                    .WithNote("Sau đó nhả phanh chân, từ từ tác động bàn đạp ga cho xe di chuyển.")
                    .AtLeast(3.5f))
                .WithNote("Góc hạ cần (~30°) và hành trình nút (~8 mm) là giá trị minh hoạ, đo theo mô hình 3D.");
        }

        /// <summary>
        /// Demo "Gài phanh tay" (M-095 §3.4, tr. 3-2; Ch.7 tr. 7-2): đạp phanh chân, về N → ấn nút → kéo cần lên hết → thả nút,
        /// đèn phanh sáng → phanh tay tác động lên bánh sau.
        /// </summary>
        private static PartDemo ApplyHandBrakeDemo()
        {
            const string src = "M-095 §3.4, tr. 3-2";
            var start = RunningDash(false);
            // tư thế đầu: cần đã hạ (nhả), nút xoay theo cần
            start.Add(HandBrakeTo(HandBrakeReleased, HandBrakeReleased, 0.01f, 0f).Silent());
            start.Add(ButtonFollows(HandBrakeReleased, HandBrakeReleased, 0.01f, 0f).Silent());
            start.Add(PressBrake(0f, BrakePress, 0.5f, 0.4f, MotionRole.Secondary));
            var apply = new List<MotionAction> { ButtonPush(-HandBrakePush, 0f) };
            apply.AddRange(Lamps(EmissionMode.On, 0.3f, LampPark));

            return new PartDemo("Gài phanh tay", "M-095 mục 3.4 (tr. 3-2)",
                new DemoStep("Từ từ đạp phanh chân cho xe dừng hẳn, trả cần số về N.", src)
                    .Camera(CamPedal, CamPedalTarget)
                    .Add(start.ToArray())
                    .Highlight(MotionRole.Secondary, Lever, LampN)
                    .Label(BrakePedal, new Vector3(0f, 0.32f, 0.05f), "Phanh chân: ĐẠP", MotionRole.Secondary)
                    .Label(Lever, LabelGear, "Cần số: N", MotionRole.Secondary)
                    .HoldFor(1.2f),
                new DemoStep("Ấn mạnh vào nút bấm trên đầu cần.", src)
                    .Camera(CamHandBrake, CamHandBrakeTarget)
                    .Add(ButtonPush(0f, -HandBrakePush))
                    .Label(HandBrakeButton, new Vector3(0.05f, 0.06f, 0.02f), "Nút: ẤN")
                    .HoldFor(0.8f),
                new DemoStep("Kéo cần lên hết.", src)
                    .Add(HandBrakeTo(HandBrakeReleased, 0f), ButtonFollows(HandBrakeReleased, 0f))
                    .HoldFor(0.8f),
                new DemoStep("Thả nút — đèn cảnh báo phanh trên bảng đồng hồ sáng.", "M-095 §3.4, tr. 3-2; §2.4 vị trí 10 (tr. 2-9)")
                    .Camera(CamDash, CamDashTarget)
                    .Add(apply.ToArray())
                    .Highlight(MotionRole.Secondary, LampPark)
                    .Label(HandBrake, LabelHandBrake, "Phanh tay: GÀI")
                    .Label(LampPark, Up, "Đèn phanh tay: SÁNG", MotionRole.Secondary, 0.3f)
                    .HoldFor(1.4f),
                new DemoStep("Phanh tay tác động cơ khí lên hai bánh sau, giữ xe đứng yên khi đỗ.", "M-095 §2.3.2.5 (tr. 2-6); Ch.7 tr. 7-2")
                    .Camera(CamRearWheels, CamRearWheelsTarget)
                    .Highlight(MotionRole.Secondary, RearWheels)
                    .Label("Wheel_RR", new Vector3(0.25f, 0.35f, 0f), "Bánh sau: GIỮ", MotionRole.Secondary)
                    .WithNote("Không dùng phanh tay để hãm xe hoặc khi xe chưa dừng hẳn (trừ trường hợp sự cố).")
                    .AtLeast(4f))
                .WithNote("Góc kéo cần (~30°), hành trình nút (~8 mm) và bàn đạp phanh (~10°) là giá trị minh hoạ, đo theo mô hình 3D.");
        }

        // ------------------------------------------------------------ bàn đạp ga & phanh (LVS-ANIM-F4D-04)
        // Đo từ mesh F4D.fbx (rotation 0 → trục local = trục xe):
        // - Interior_Pedal_01 (phanh, lớn, bên trái) là bàn đạp TREO: cần từ dưới táp-lô xuống (dài 0,34 m), mặt đạp ở dưới;
        //   pivot của object ở mép dưới mặt đạp → xoay quanh bản lề ở đầu trên của cần (BrakePivot), trục X local, góc âm =
        //   mặt đạp đi về trước. Đạp 20° (~11 cm ở mặt đạp) là giá trị minh hoạ.
        // - Interior_Pedal_02 (ga, nhỏ, bên phải) là bàn đạp ĐẶT SÀN: tấm gân 74 × 194 mm nghiêng ~25°, mép thấp ở phía sau
        //   (gót chân) → bản lề ở mép dưới – sau (ThrottlePivot), trục X local, góc dương = đầu trên ấn xuống. Đạp 15° (còn ~10°
        //   so với sàn) là giá trị minh hoạ.
        // - Đèn hậu: mỗi cụm có hai ô đỏ Tail_01 / Tail_02 cùng material M_F4D_Light_Red (model không tách đèn phanh với đèn
        //   kích thước) → khi phanh cho cả 8 ô đỏ sáng mạnh (mức phanh), đèn kích thước là mức yếu (chưa dùng trong demo này).
        // - Wheel_RL/RR: pivot ở tâm trục (Ø 0,64 m), quay quanh X local; góc dương = lăn về đầu xe.
        private static readonly Vector3 ThrottlePivot = new(0f, -0.045f, -0.095f);
        private const float ThrottlePress = 15f;
        private const string ThrottlePedal = "Interior_Pedal_02";
        private static readonly string[] BrakeLights =
        {
            "Light_RearUpper_L_Tail_01", "Light_RearUpper_L_Tail_02", "Light_RearUpper_R_Tail_01", "Light_RearUpper_R_Tail_02",
            "Light_RearLower_L_Tail_01", "Light_RearLower_L_Tail_02", "Light_RearLower_R_Tail_01", "Light_RearLower_R_Tail_02",
        };
        private static Color BrakeRed => F4DLampLook.BrakeLamp;
        private static readonly Vector3 CamRearLights = new(1.1f, 1.7f, -3.0f), CamRearLightsTarget = new(0f, 1.3f, -1.05f);

        private static MotionAction ThrottleTo(float from, float to, float duration, float delay = 0.2f, MotionRole role = MotionRole.Primary) =>
            MotionAction.Rotate(ThrottlePedal, Vector3.right, from, to, duration, delay, role, Illustrative).AroundPivot(ThrottlePivot);

        private static MotionAction[] BrakeLamps(EmissionMode mode, float delay)
        {
            var list = new MotionAction[BrakeLights.Length];
            for (var i = 0; i < list.Length; i++)
                list[i] = MotionAction.Light(BrakeLights[i], mode, BrakeRed, 0.05f, delay: delay, role: MotionRole.Secondary);
            return list;
        }

        private static MotionAction[] RearWheelsRoll(float from, float to, float duration, PrimeTween.Ease ease, float delay = 0f)
        {
            var list = new MotionAction[RearWheels.Length];
            for (var i = 0; i < list.Length; i++)
                list[i] = MotionAction.Rotate(RearWheels[i], Vector3.right, from, to, duration, delay, MotionRole.Secondary, Illustrative).WithEase(ease).NoArrow();
            return list;
        }

        /// <summary>
        /// Demo "Phanh" (M-095 §2.3.2.5 tr. 2-6, §3.2 Lưu ý, §3.4 tr. 3-2): nhả ga, chuyển chân phải sang phanh → đạp tăng dần
        /// → đèn phanh sau sáng → thả phanh, bàn đạp tự hồi → lưu ý.
        /// </summary>
        private static PartDemo BrakeDemo()
        {
            const string src = "M-095 §3.4, tr. 3-2";
            var start = RunningDash(false);
            start.Add(ThrottleTo(ThrottlePress, 0f, 0.4f, 0.3f, MotionRole.Secondary));
            return new PartDemo("Phanh", "M-095 mục 2.3.2.5 (tr. 2-6); 3.4 (tr. 3-2)",
                new DemoStep("Nhả ga hoàn toàn, chuyển chân phải sang bàn đạp phanh.", "M-095 §3.2 (Lưu ý), tr. 3-2")
                    .Camera(CamPedal, CamPedalTarget)
                    .Add(start.ToArray())
                    .Highlight(MotionRole.Primary, BrakePedal)
                    .Label(ThrottlePedal, new Vector3(0.02f, 0.18f, 0.05f), "Ga: NHẢ", MotionRole.Secondary)
                    .WithNote("Xe số tự động: chỉ dùng một chân phải để đạp ga hoặc phanh.")
                    .HoldFor(1.6f),
                new DemoStep("Đạp phanh tăng dần.", src)
                    .Add(PressBrake(0f, BrakePress, 0.6f, 0.2f).WithEase(PrimeTween.Ease.InQuad))
                    .Label(BrakePedal, new Vector3(0f, 0.32f, 0.05f), "Phanh chân: ĐẠP", MotionRole.Primary, 0.5f)
                    .HoldFor(0.8f),
                new DemoStep("Đèn phanh phía sau sáng đỏ.", "Theo mô hình 3D; M-095 §2.3.2.5 (tr. 2-6)")
                    .Camera(CamRearLights, CamRearLightsTarget)
                    .Add(BrakeLamps(EmissionMode.On, 0.3f))
                    .Highlight(MotionRole.Secondary, BrakeLights)
                    .Label("Light_RearUpper_R_Tail_02", new Vector3(0.25f, 0.15f, -0.1f), "Đèn phanh: SÁNG", MotionRole.Secondary, 0.3f)
                    .AtLeast(2.6f),
                new DemoStep("Thả phanh — bàn đạp tự hồi về vị trí cũ, đèn phanh tắt.", "M-095 §4 (tr. 4-6)")
                    .Camera(CamPedal, CamPedalTarget)
                    .Add(BrakeLamps(EmissionMode.Dark, 0.2f))
                    .Add(PressBrake(BrakePress, 0f, 0.3f, 0.5f).WithEase(PrimeTween.Ease.OutQuad))
                    .Label(BrakePedal, new Vector3(0f, 0.32f, 0.05f), "Phanh chân: NHẢ — tự hồi", MotionRole.Primary, 0.5f)
                    .HoldFor(1.4f),
                new DemoStep("Bàn đạp mềm, không hồi, phanh lệch hoặc yếu → ngừng dùng.", "M-095 §2.3.2.5 (tr. 2-6); 4-6")
                    .Camera(CamPedal, CamPedalTarget)
                    .Highlight(MotionRole.Primary, BrakePedal)
                    .WithNote("Kéo dolly / moóc thì quãng dừng dài hơn — giảm tốc sớm, đạp phanh từ từ.")
                    .AtLeast(3.8f))
                .WithNote("Hành trình bàn đạp (~20°) là giá trị minh hoạ. Model chưa tách đèn phanh với đèn kích thước: khi phanh cả 8 ô đỏ sáng mạnh.");
        }

        /// <summary>
        /// Demo "Ga" (M-095 §3.2–3.3, tr. 3-2): số D, nhả phanh tay và phanh chân → từ từ đạp ga (vòng tua tăng) → hai bánh sau
        /// (cầu chủ động) quay, tối đa 27 km/h → nhả ga, xe giảm tốc.
        /// </summary>
        private static PartDemo ThrottleDemo()
        {
            const string src = "M-095 §3.2, tr. 3-2";
            var start = RunningDash(false);
            // số D, phanh tay đã nhả (nút xoay theo cần), bàn đạp phanh đang đạp rồi nhả
            start.Add(LeverTo(GearD, GearD, 0f).Silent());
            start.AddRange(GearLamp(LampGearD, 0f));
            start.Add(HandBrakeTo(HandBrakeReleased, HandBrakeReleased, 0.01f, 0f).Silent());
            start.Add(ButtonFollows(HandBrakeReleased, HandBrakeReleased, 0.01f, 0f).Silent());
            start.Add(PressBrake(BrakePress, 0f, 0.4f, 0.6f, MotionRole.Secondary));

            var accelerate = new List<MotionAction>
            {
                ThrottleTo(0f, ThrottlePress, 1f, 0.2f),
                RpmDisplay(800f, 1800f, 1.2f, 0.3f),
            };
            var roll = new List<MotionAction>();
            roll.AddRange(RearWheelsRoll(0f, 720f, 2.4f, PrimeTween.Ease.InQuad, 0.2f));
            var release = new List<MotionAction>
            {
                ThrottleTo(ThrottlePress, 0f, 0.4f, 0.1f),
                RpmDisplay(1800f, 800f, 1.2f, 0.2f),
            };
            release.AddRange(RearWheelsRoll(720f, 900f, 1.6f, PrimeTween.Ease.OutQuad, 0.1f));

            return new PartDemo("Ga", "M-095 mục 3.2–3.3 (tr. 3-2)",
                new DemoStep("Sau khi chọn số, nhả phanh tay và phanh chân.", src)
                    .Camera(CamPedal, CamPedalTarget)
                    .Add(start.ToArray())
                    .Highlight(MotionRole.Secondary, Lever, HandBrake, LampGearD)
                    .Label(Lever, LabelGear, "Cần số: D", MotionRole.Secondary)
                    .Label(BrakePedal, new Vector3(0f, 0.32f, 0.05f), "Phanh chân: NHẢ", MotionRole.Secondary, 0.6f)
                    .HoldFor(1.2f),
                new DemoStep("Từ từ tác động bàn đạp ga — vòng tua động cơ tăng.", src)
                    .Add(accelerate.ToArray())
                    .Highlight(MotionRole.Secondary, Lcd)
                    .Label(ThrottlePedal, new Vector3(0.02f, 0.18f, 0.05f), "Ga: ĐẠP TỪ TỪ")
                    .Label(Lcd, new Vector3(0.03f, 0.05f, -0.03f), "Vòng tua: ~1.800 v/ph (minh hoạ)", MotionRole.Secondary, 0.4f)
                    .WithNote("Chỉ dùng một chân phải cho ga và phanh; tăng ga đột ngột làm giật đoàn moóc.")
                    .HoldFor(1f),
                new DemoStep("Cầu sau chủ động: hai bánh sau quay, xe chạy tới (tối đa 27 km/h).", "M-095 §2.3.2.3 (tr. 2-4); thông số xe")
                    .Camera(CamRearWheels, CamRearWheelsTarget)
                    .Add(roll.ToArray())
                    .Highlight(MotionRole.Secondary, RearWheels)
                    .Label("Wheel_RR", new Vector3(0.25f, 0.35f, 0f), "Tốc độ tối đa 27 km/h", MotionRole.Secondary)
                    .HoldFor(0.4f),
                new DemoStep("Nhả ga — xe giảm tốc.", "M-095 §3.4, tr. 3-2")
                    .Add(release.ToArray())
                    .Highlight(MotionRole.Primary, ThrottlePedal)
                    .Label("Wheel_RR", new Vector3(0.25f, 0.35f, 0f), "Ga: NHẢ — giảm tốc", MotionRole.Secondary)
                    .HoldFor(1f))
                .WithNote("Hành trình bàn đạp (~15°), vòng tua (~1.800 v/ph) và tốc độ quay bánh là giá trị minh hoạ; 27 km/h theo thông số xe.");
        }

        // Hướng trong khung gốc xe (= khung local của mọi object F4D, rotation 0): +Z đầu xe, +Y lên, −X trái (phía lái).
        private static readonly Color DemoAmber = new(1f, 0.55f, 0.1f);
        private static readonly Color DemoGreen = new(0.2f, 1f, 0.35f);

        /// <summary>
        /// Demo "Kiểm tra khoang động cơ hằng ngày" (M-095 §4.1, tr. 4-1 – 4-2), LVS-ANIM-F4D-09 (#93).
        /// Nắp máy xoay quanh bản lề sau (pivot Body_Hood, trục X): góc âm = mép trước nhấc lên; mở ~40° (giá trị minh hoạ).
        /// Hai ty chống khí Body_Hood_Strut_L/R (v2, theo ảnh M-095 tr. 4-5): thân xoay quanh X tại chân (−33,6°), cần _Rod trượt
        /// dọc ty 0,259 m (trục local (0; 0,394; 0,919)) — cùng thời gian, cùng ease với nắp thì đầu cần bám điểm bắt dưới nắp
        /// (lệch ≤ 1,5 cm giữa hành trình, 0 ở hai đầu; tính trong f4d_patch_engine_v2.py: chân y 0,88 z 0,30, đầu y 1,06 z 0,72).
        /// </summary>
        private static PartDemo EngineBayDemo()
        {
            const string hood = "Body_Hood", stick = "Engine_Dipstick", block = "Engine_Block";
            const string coolant = "Engine_CoolantReservoir", steer = "Engine_SteeringOilTank", brake = "Engine_BrakeFluidTank";
            const string belt = "Engine_Belt";
            const float hoodOpen = -40f, pull = 0.30f;
            const string src = "M-095 §4.1, tr. 4-1 – 4-2";
            // camera trước – trái, cao: nhìn vào khoang dưới nắp đang mở (nắp lật lên phía kính chắn gió)
            var camBay = new Vector3(-1.3f, 2.4f, 2.9f);
            var camBayTarget = new Vector3(0f, 0.75f, 0.7f);
            return new PartDemo("Kiểm tra khoang động cơ hằng ngày", "M-095 mục 4.1 (tr. 4-1 – 4-2)",
                new DemoStep("Mở nắp máy — hai ty chống khí tự duỗi giữ nắp.", src)
                    .Camera(camBay, camBayTarget)
                    .Add(Concat(new[] { MotionAction.Rotate(hood, Vector3.right, 0f, hoodOpen, 1.0f, 0.3f, note: Illustrative) },
                        HoodStruts(0f, 1f, 1.0f, 0.3f)))
                    .Label("Body_Hood_Handle", new Vector3(0f, 0.25f, 0f), "Nắp máy: MỞ")
                    .Label("Body_Hood_Strut_R", new Vector3(0.15f, 0.25f, 0.1f), "Ty chống khí: DUỖI", MotionRole.Secondary),
                new DemoStep("Rò rỉ chất lỏng?", src)
                    // nhìn thấp hơn vào đáy khoang
                    .Camera(new Vector3(-1.5f, 1.3f, 2.6f), new Vector3(0f, 0.4f, 0.7f))
                    .Add(MotionAction.Light(block, EmissionMode.Blink, DemoAmber * 0.6f, 2.4f, 1.5f, 0.2f, MotionRole.Secondary))
                    .Label(block, new Vector3(0f, -0.2f, 0.45f), "Dầu · nước · nhiên liệu: KHÔNG RÒ", MotionRole.Secondary)
                    .WithNote("Nhìn đáy khoang máy và mặt sàn dưới xe: vệt dầu, nước làm mát, nhiên liệu."),
                new DemoStep("Mức nhớt: rút que thăm, lau, cắm lại, rút ra đọc.", src)
                    .Camera(new Vector3(1.1f, 1.9f, 1.6f), new Vector3(0.25f, 0.95f, 0.42f))
                    .Add(MotionAction.Translate(stick, Vector3.up, 0f, pull, 0.8f, 0.2f, note: Illustrative),
                        MotionAction.Translate(stick, Vector3.up, pull, 0f, 0.6f, 1.4f).NoArrow(),
                        MotionAction.Translate(stick, Vector3.up, 0f, pull, 0.8f, 2.3f).NoArrow(),
                        MotionAction.Translate(stick, Vector3.up, pull, 0f, 0.6f, 4.0f).NoArrow())
                    .Label(stick, new Vector3(0f, 0.45f, 0f), "Nhớt: giữa MIN – MAX")
                    .HoldFor(1.0f),
                new DemoStep("Nước làm mát, dầu trợ lực, dầu phanh trong giới hạn.", src)
                    .Camera(camBay, camBayTarget)
                    .Add(MotionAction.Light(coolant, EmissionMode.Blink, DemoGreen * 0.5f, 1.3f, 2f, 0f, MotionRole.Secondary),
                        MotionAction.Light(steer, EmissionMode.Blink, DemoGreen * 0.5f, 1.3f, 2f, 1.4f, MotionRole.Secondary),
                        MotionAction.Light(brake, EmissionMode.Blink, DemoGreen * 0.5f, 1.3f, 2f, 2.8f, MotionRole.Secondary))
                    .Label(coolant, new Vector3(0f, 0.2f, 0f), "Nước làm mát: MIN – MAX", MotionRole.Secondary)
                    .Label(steer, new Vector3(0f, 0.2f, 0f), "Dầu trợ lực: DEXRON II", MotionRole.Secondary)
                    .Label(brake, new Vector3(0.1f, 0.25f, 0f), "Dầu phanh: đủ mức", MotionRole.Secondary),
                new DemoStep("Dây cua-roa không chùng, không nứt.", src)
                    // dây ở mặt trước khối máy, sau két nước → nhìn từ trên – trái
                    .Camera(new Vector3(0.9f, 1.9f, 1.85f), new Vector3(0.1f, 0.6f, 1.06f))
                    .Add(MotionAction.Light(belt, EmissionMode.On, DemoAmber * 0.5f, 2.4f, 1f, 0f, MotionRole.Secondary),
                        // ấn thử giữa dây: võng ~1 cm rồi bật lại (giá trị minh hoạ)
                        MotionAction.Translate(belt, Vector3.right, 0f, 0.012f, 0.2f, 0.5f, MotionRole.Secondary, Illustrative),
                        MotionAction.Translate(belt, Vector3.right, 0.012f, 0f, 0.25f, 0.8f, MotionRole.Secondary).NoArrow(),
                        MotionAction.Translate(belt, Vector3.right, 0f, 0.012f, 0.2f, 1.3f, MotionRole.Secondary).NoArrow(),
                        MotionAction.Translate(belt, Vector3.right, 0.012f, 0f, 0.25f, 1.6f, MotionRole.Secondary).NoArrow())
                    .Label(belt, new Vector3(0f, 0.35f, 0f), "Dây cua-roa: CĂNG, không nứt", MotionRole.Secondary),
                new DemoStep("Đóng nắp máy, khoá chắc.", src)
                    .Camera(camBay, camBayTarget)
                    .Add(Concat(new[] { MotionAction.Rotate(hood, Vector3.right, hoodOpen, 0f, 1.0f, 0.2f).NoArrow() },
                        HoodStruts(1f, 0f, 1.0f, 0.2f)))
                    .Label("Body_Hood_Handle", new Vector3(0f, 0.25f, 0f), "Nắp máy: ĐÓNG"))
                .WithNote("Góc mở nắp (~40°), đoạn rút que thăm (30 cm) và độ võng dây (~1 cm) là giá trị minh hoạ.");
        }

        // ty chống khí nắp máy (v2): góc thân và đoạn trượt cần ứng với nắp mở 40° (f4d_patch_engine_v2.py in ra)
        internal const float StrutDeg = -33.6f, StrutRodExt = 0.259f;
        internal static readonly Vector3 StrutRodAxis = new(0f, 0.3939f, 0.9191f);

        /// <summary>Hai ty chống đi theo nắp: <paramref name="from"/>/<paramref name="to"/> = 0 (đóng) … 1 (mở 40°).</summary>
        private static MotionAction[] HoodStruts(float from, float to, float duration, float delay)
        {
            var list = new System.Collections.Generic.List<MotionAction>();
            foreach (var s in new[] { "L", "R" })
            {
                list.Add(MotionAction.Rotate("Body_Hood_Strut_" + s, Vector3.right, from * StrutDeg, to * StrutDeg, duration, delay,
                    MotionRole.Secondary).NoArrow());
                list.Add(MotionAction.Translate("Body_Hood_Strut_" + s + "_Rod", StrutRodAxis, from * StrutRodExt, to * StrutRodExt,
                    duration, delay, MotionRole.Secondary).NoArrow());
            }
            return list.ToArray();
        }

        /// <summary>
        /// Demo "Dùng bình cứu hoả" (M-095 — xử lý sự cố cháy / chập điện: ngắt khoá mát, dùng bình chữa cháy, báo cán bộ
        /// trực), LVS-ANIM-F4D-10 (#94). Bình treo sau cabin, bên phải. Nhóm Equip_FireExtinguisher (pivot tâm đáy) tịnh
        /// tiến ra sau (−Z) và hơi lên khỏi đai giá; chốt rút ra sau (−Z); vòi (pivot đầu nối thân) xoay quanh Z ra ngoài
        /// (+X); cò (pivot chốt cò) xoay quanh Z xuống.
        /// </summary>
        private static PartDemo ExtinguisherDemo()
        {
            const string grp = "Equip_FireExtinguisher", pin = "Equip_FireExtinguisher_Pin", hose = "Equip_FireExtinguisher_Hose";
            const string handle = "Equip_FireExtinguisher_Handle", nozzle = "Equip_FireExtinguisher_Nozzle", gauge = "Equip_FireExtinguisher_Gauge";
            const string src = "M-095 — xử lý sự cố: cháy, chập điện";
            var camBack = new Vector3(1.7f, 1.6f, -2.7f);
            var camBackTarget = new Vector3(0.5f, 1.0f, -1.3f);
            var outDir = new Vector3(0f, 0.25f, -1f);   // ra sau xe, nhấc nhẹ khỏi đai giá
            return new PartDemo("Dùng bình cứu hoả", "M-095 — quy trình xử lý sự cố (cháy / chập điện)",
                new DemoStep("Tháo bình khỏi giá.", src)
                    .Camera(camBack, camBackTarget)
                    .Add(MotionAction.Translate(grp, outDir, 0f, 0.22f, 1.0f, 0.3f, note: Illustrative))
                    .Label(grp, new Vector3(0.25f, 0.35f, -0.2f), "Bình: THÁO KHỎI GIÁ"),
                new DemoStep("Rút chốt an toàn.", src)
                    .Add(MotionAction.Translate(pin, Vector3.back, 0f, 0.07f, 0.6f, 0.2f))
                    .Label(pin, new Vector3(0.12f, 0.12f, -0.1f), "Chốt an toàn: RÚT"),
                new DemoStep("Hướng vòi vào gốc lửa.", src)
                    .Add(MotionAction.Rotate(hose, Vector3.forward, 0f, 60f, 0.8f, 0.2f, MotionRole.Primary, Illustrative))
                    .Label(nozzle, new Vector3(0.25f, -0.05f, 0f), "Vòi: hướng vào GỐC LỬA"),
                new DemoStep("Bóp cò.", src)
                    .Add(MotionAction.Rotate(handle, Vector3.forward, 0f, 20f, 0.3f, 0.2f, MotionRole.Primary, Illustrative),
                        MotionAction.Effect(nozzle, F4DDemoAssets.PowderVfx(), 2.0f, 0.4f))
                    .Label(handle, new Vector3(-0.1f, 0.15f, 0f), "Cò: BÓP — bột phun")
                    .WithNote("Phun vào gốc lửa, quét qua lại; cháy lớn → rời xa, báo cán bộ trực.")
                    .HoldFor(0.6f),
                new DemoStep("Kiểm tra trước ca: kim đồng hồ ở vùng xanh, còn chốt, còn niêm phong.", "M-095 Ch.4 — kiểm tra thiết bị PCCC trước ca")
                    .Add(MotionAction.Rotate(handle, Vector3.forward, 20f, 0f, 0.3f, 0f, MotionRole.Primary).NoArrow(),
                        MotionAction.Translate(pin, Vector3.back, 0.07f, 0f, 0.5f, 0.2f).NoArrow(),
                        MotionAction.Light(gauge, EmissionMode.Blink, DemoGreen * 0.6f, 2.4f, 1.5f, 0.6f, MotionRole.Secondary))
                    .Label(gauge, new Vector3(0.12f, 0.12f, -0.08f), "Kim: vùng XANH", MotionRole.Secondary)
                    .AtLeast(3.5f))
                .WithNote("Khoảng tháo bình (22 cm), góc vòi (60°), góc bóp cò (~20°) và thời gian phun (2 giây) là giá trị minh hoạ.");
        }

        // ============================================================ MÓC KÉO (LVS-ANIM-F4D-08, #92)
        private const float PinLift = 0.06f;   // nhấc chốt 60 mm — đủ hở họng ngàm (giá trị minh hoạ)
        private static readonly Vector3 CamRearHitch = new(-1.1f, 1.0f, -2.6f), CamRearHitchTarget = new(0f, 0.38f, -1.34f);
        private static readonly Vector3 CamFrontHitch = new(-1.1f, 1.1f, 2.7f), CamFrontHitchTarget = new(0f, 0.42f, 1.37f);

        /// <summary>
        /// Demo "Nối dolly vào móc sau" (M-095 §1.3.2.1 / §2.3.2.1 móc chữ "E" + chốt đứng; quy trình đấu nối dolly). Chốt
        /// Hitch_Rear_Pin tịnh tiến theo Y; tay gạt Hitch_Rear_Handle lật quanh X tại chỗ nối (pivot dời trong
        /// f4d_patch_hitch.py). Càng dolly là bản mờ (prefab hiệu ứng gắn tại ngàm, khoen đúng trục chốt, cao 0,29 m).
        /// </summary>
        private static PartDemo RearHitchDemo()
        {
            const string pin = "Hitch_Rear_Pin", handle = "Hitch_Rear_Handle", jaw = "Hitch_Rear_Jaw";
            const string src = "M-095 §2.3.2.1; quy trình đấu nối dolly";
            var slide = F4DDemoAssets.DollyGhostSlide();
            var engaged = F4DDemoAssets.DollyGhostEngaged();
            return new PartDemo("Nối dolly vào móc sau", "M-095 mục 1.3.2.1, 2.3.2.1; quy trình đấu nối dolly",
                new DemoStep("Xe đã dừng hẳn, về N, gài phanh tay.", "M-095 quy trình đấu nối — an toàn")
                    .Camera(CamLightDash, CamLightDashTarget)
                    // cần số + phanh tay sáng phụ (xoay 0° chỉ để làm sáng, không cử động); đèn N và đèn phanh tay sáng
                    .Add(MotionAction.Rotate("Interior_GearLever", Vector3.right, 0f, 0f, 0.1f, 0f, MotionRole.Secondary).NoArrow(),
                        MotionAction.Rotate("Interior_HandBrake_Lever", Vector3.right, 0f, 0f, 0.1f, 0f, MotionRole.Secondary).NoArrow(),
                        MotionAction.Light("Dash_Gear_N", EmissionMode.On, DashGreen, 0.2f, 1f, 0.2f, MotionRole.Secondary),
                        MotionAction.Light("Dash_Warn_ParkingBrake", EmissionMode.On, F4DLampLook.DashRed, 0.2f, 1f, 0.2f, MotionRole.Secondary))
                    .Label("Interior_GearLever", new Vector3(0.1f, 0.2f, 0f), "Số: N · Phanh tay: GÀI", MotionRole.Secondary)
                    .WithNote("Chỉ đấu nối khi xe đã dừng hẳn.")
                    .AtLeast(2.5f),
                new DemoStep("Nhấc tay nắm chốt.", src)
                    .Camera(CamRearHitch, CamRearHitchTarget)
                    .Add(MotionAction.Rotate(handle, Vector3.right, 0f, -40f, 0.5f, 0.2f, note: Illustrative),
                        MotionAction.Translate(pin, Vector3.up, 0f, PinLift, 0.5f, 0.2f, note: Illustrative))
                    .Label(pin, new Vector3(-0.15f, 0.25f, -0.05f), "Chốt: NHẤC"),
                new DemoStep("Đưa khoen càng dolly vào họng móc.", src)
                    .Add(MotionAction.Effect(jaw, slide, 1.8f, 0.1f))
                    .Label(jaw, new Vector3(-0.2f, 0.15f, -0.3f), "Khoen càng → họng móc", MotionRole.Secondary),
                new DemoStep("Hạ chốt xuống hết, lắc nhẹ kiểm tra.", src)
                    .Add(MotionAction.Translate(pin, Vector3.up, PinLift, 0f, 0.5f, 0.2f),
                        MotionAction.Rotate(handle, Vector3.right, -40f, 0f, 0.5f, 0.2f),
                        MotionAction.Effect(jaw, engaged, 2.2f, 0f))
                    .Label(pin, new Vector3(-0.15f, 0.25f, -0.05f), "Đã khoá"),
                new DemoStep("An toàn khi đấu nối dolly.", "M-095 PL2; quy định khai thác (giới hạn đoàn dolly)")
                    .Camera(new Vector3(-2.4f, 1.8f, -4.0f), new Vector3(0f, 0.5f, -1.8f))
                    .Add(MotionAction.Effect(jaw, engaged, 3.0f, 0f))
                    .WithNote("Không đứng giữa xe và dolly khi đang đấu nối. Kéo tối đa 4 dolly, tổng chiều dài ≤ 12,2 m.")
                    .AtLeast(3.2f))
                .WithNote("Độ nhấc chốt (60 mm) và góc tay gạt (~40°) là giá trị minh hoạ.");
        }

        /// <summary>Demo "Móc trước": chỉ nhấc – hạ chốt (vòng kéo Hitch_Front_Handle là con của chốt, lật quanh X tại chỗ nối).</summary>
        private static PartDemo FrontHitchDemo()
        {
            const string pin = "Hitch_Front_Pin", handle = "Hitch_Front_Handle", src = "M-095 §1.3.2.1 — móc chữ \"E\" + chốt đứng";
            return new PartDemo("Nhấc – hạ chốt móc trước", "M-095 mục 1.3.2.1",
                new DemoStep("Nhấc tay nắm chốt.", src)
                    .Camera(CamFrontHitch, CamFrontHitchTarget)
                    .Add(MotionAction.Rotate(handle, Vector3.right, 0f, 35f, 0.4f, 0.2f, MotionRole.Secondary, Illustrative),
                        MotionAction.Translate(pin, Vector3.up, 0f, PinLift, 0.5f, 0.5f, note: Illustrative))
                    .Label(pin, new Vector3(-0.15f, 0.3f, 0.05f), "Chốt: NHẤC")
                    .WithNote("Dùng để kéo / đẩy thiết bị phía trước khi cần."),
                new DemoStep("Hạ chốt xuống hết.", src)
                    .Add(MotionAction.Translate(pin, Vector3.up, PinLift, 0f, 0.5f, 0.2f),
                        MotionAction.Rotate(handle, Vector3.right, 35f, 0f, 0.4f, 0.7f, MotionRole.Secondary))
                    .Label(pin, new Vector3(-0.15f, 0.3f, 0.05f), "Đã khoá"))
                .WithNote("Độ nhấc chốt (60 mm) và góc lật vòng kéo (~35°) là giá trị minh hoạ.");
        }

        // ============================================================ ĐÈN (LVS-ANIM-F4D-06, #90)
        // Màu phát sáng (HDR) khi "bật" đèn trong demo — chung với Khám phá tự do (F4DLampLook), emission qua MaterialPropertyBlock.
        private static Color LampWhite => F4DLampLook.HeadLamp;
        private static Color LampAmber => F4DLampLook.TurnLamp;
        private static Color LampRed => F4DLampLook.TailLamp;
        private static Color DashGreen => F4DLampLook.DashGreen;
        private static Color DashBlue => F4DLampLook.DashBlue;
        private const float TurnHz = 1.5f;          // ≈ 90 lần/phút — giá trị minh hoạ
        private const float FourBeats = 4f / TurnHz; // 4 nhịp nháy

        private static readonly string[] TurnFrontL = { "Light_FrontTurn_L_Lens_01", "Light_FrontTurn_L_Lens_02", "Light_FrontTurn_L_Lens_03" };
        private static readonly string[] TurnFrontR = { "Light_FrontTurn_R_Lens_01", "Light_FrontTurn_R_Lens_02", "Light_FrontTurn_R_Lens_03" };
        private static readonly string[] TurnRearL = { "Light_RearLower_L_Turn", "Light_RearUpper_L_Turn" };
        private static readonly string[] TurnRearR = { "Light_RearLower_R_Turn", "Light_RearUpper_R_Turn" };
        private static readonly string[] TailLights =
        {
            "Light_RearLower_L_Tail_01", "Light_RearLower_L_Tail_02", "Light_RearUpper_L_Tail_01", "Light_RearUpper_L_Tail_02",
            "Light_RearLower_R_Tail_01", "Light_RearLower_R_Tail_02", "Light_RearUpper_R_Tail_01", "Light_RearUpper_R_Tail_02",
        };

        // camera (local gốc xe): ghế lái nhìn bảng công tắc / chéo trước – trái / chéo sau – trái / chéo sau – phải
        private static readonly Vector3 CamLightDash = new(-0.42f, 1.45f, -0.78f), CamLightDashTarget = new(-0.32f, 1.14f, -0.2f);
        private static readonly Vector3 CamFrontL = new(-2.6f, 2.0f, 3.6f), CamFrontLTarget = new(0f, 0.8f, 0.8f);
        private static readonly Vector3 CamRearL = new(-2.3f, 2.0f, -3.6f), CamRearLTarget = new(0f, 1.1f, -1.0f);
        private static readonly Vector3 CamRearR = new(2.3f, 2.0f, -3.6f), CamRearRTarget = new(0f, 1.1f, -1.0f);

        private static MotionAction[] Lamps(System.Collections.Generic.IEnumerable<string> names, EmissionMode mode, Color color,
            float duration, float delay, MotionRole role = MotionRole.Secondary)
        {
            var list = new System.Collections.Generic.List<MotionAction>();
            foreach (var n in names) list.Add(MotionAction.Light(n, mode, color, duration, TurnHz, delay, role));
            return list.ToArray();
        }

        private static MotionAction[] Concat(params MotionAction[][] parts)
        {
            var list = new System.Collections.Generic.List<MotionAction>();
            foreach (var p in parts) list.AddRange(p);
            return list.ToArray();
        }

        /// <summary>Công tắc bập bênh: lật quanh X local tại pivot giữa công tắc (đo từ mô hình), ~12° — giá trị minh hoạ.</summary>
        private static MotionAction Rocker(string sw, float from, float to) =>
            MotionAction.Rotate(sw, Vector3.right, from, to, 0.2f, 0.2f, note: Illustrative);

        /// <summary>Demo 1 — công tắc đèn pha (17): đèn kích thước + hậu, đèn báo (5) → đèn pha + đèn báo (6)/(9) → tắt.</summary>
        private static PartDemo HeadlightDemo()
        {
            const string sw = "Dash_Switch_WorkingLamp", src = "M-095 §2.4.2, tr. 2-9";
            return new PartDemo("Bật đèn pha (công tắc 17)", "M-095 mục 2.4.2 (tr. 2-9); 2.3.2.6 (tr. 2-7)",
                new DemoStep("Bấm công tắc đèn pha (17).", src)
                    .Camera(CamLightDash, CamLightDashTarget)
                    .Add(Rocker(sw, 0f, 12f))
                    .Label(sw, new Vector3(0f, 0.08f, 0f), "Công tắc 17: BẬT"),
                new DemoStep("Đèn kích thước và đèn hậu sáng; đèn báo kích thước (5) trên bảng đồng hồ sáng.", "M-095 §2.4.1 vị trí 5 (tr. 2-8)")
                    .Camera(CamRearL, CamRearLTarget)
                    .Add(Concat(Lamps(TailLights, EmissionMode.On, LampRed, 0.2f, 0.3f),
                        new[] { MotionAction.Light("Dash_Lamp_Position", EmissionMode.On, DashGreen, 0.2f, 1f, 0.3f, MotionRole.Secondary) }))
                    .Label("Light_RearUpper_L_Tail_01", new Vector3(-0.2f, 0.25f, -0.2f), "Đèn hậu: SÁNG", MotionRole.Secondary)
                    .AtLeast(2.5f),
                new DemoStep("Đèn pha trước sáng; đèn báo cốt (6) / pha (9) sáng.", "M-095 §2.4.1 vị trí 6, 9 (tr. 2-8 – 2-9)")
                    .Camera(CamFrontL, CamFrontLTarget)
                    .Add(Concat(Lamps(new[] { "Light_Head_L", "Light_Head_R" }, EmissionMode.On, LampWhite, 0.2f, 0.3f, MotionRole.Primary),
                        new[]
                        {
                            MotionAction.Effect("Light_Head_L", F4DDemoAssets.HeadlightBeam(), 3.2f, 0.3f),
                            MotionAction.Effect("Light_Head_R", F4DDemoAssets.HeadlightBeam(), 3.2f, 0.3f),
                            MotionAction.Light("Dash_Lamp_LowBeam", EmissionMode.On, DashGreen, 0.2f, 1f, 0.3f, MotionRole.Secondary),
                            MotionAction.Light("Dash_Lamp_HighBeam", EmissionMode.On, DashBlue, 0.2f, 1f, 0.3f, MotionRole.Secondary),
                        }))
                    .Label("Light_Head_L", new Vector3(-0.2f, 0.3f, 0.2f), "Đèn pha: SÁNG")
                    .WithNote("Bật đèn khi trời tối, mưa, sương mù (kịch bản đêm).")
                    .AtLeast(3.6f),
                new DemoStep("Tắt đèn.", src)
                    .Camera(CamLightDash, CamLightDashTarget)
                    .Add(Concat(new[] { Rocker(sw, 12f, 0f) },
                        Lamps(TailLights, EmissionMode.Off, Color.black, 0.2f, 0.3f),
                        Lamps(new[] { "Light_Head_L", "Light_Head_R" }, EmissionMode.Off, Color.black, 0.2f, 0.3f, MotionRole.Primary),
                        Lamps(new[] { "Dash_Lamp_Position", "Dash_Lamp_LowBeam", "Dash_Lamp_HighBeam" }, EmissionMode.Off, Color.black, 0.2f, 0.3f)))
                    .Label(sw, new Vector3(0f, 0.08f, 0f), "Công tắc 17: TẮT"))
                .WithNote("Góc lật công tắc (~12°), độ sáng và vệt chiếu đèn pha là giá trị minh hoạ.");
        }

        /// <summary>
        /// Demo 2 — cần xi-nhan: Interior_Stalk_01 (pivot ở gốc cần, núm Stalk_02 là con) xoay quanh Z local (trục dọc xe):
        /// góc dương nhấc đầu cần lên. Quy ước gạt LÊN = rẽ PHẢI, gạt XUỐNG = rẽ TRÁI (thông dụng; giáo trình không ghi
        /// chiều) — giá trị minh hoạ. Mô hình đặt cần bên phải cột lái (giáo trình: bên trái) — ghi cho người làm model.
        /// </summary>
        private static PartDemo TurnSignalDemo()
        {
            const string stalk = "Interior_Stalk_01", src = "M-095 §2.4.1 vị trí 7 (tr. 2-8)";
            return new PartDemo("Bật xi-nhan trái / phải", "M-095 mục 2.4 vị trí 7 (tr. 2-8)",
                new DemoStep("Gạt cần xi-nhan xuống — xi-nhan TRÁI nháy.", src)
                    .Camera(CamFrontL, CamFrontLTarget)
                    .Add(Concat(new[] { MotionAction.Rotate(stalk, Vector3.forward, 0f, -10f, 0.2f, 0.2f, note: Illustrative) },
                        Lamps(TurnFrontL, EmissionMode.Blink, LampAmber, FourBeats, 0.4f),
                        Lamps(TurnRearL, EmissionMode.Blink, LampAmber, FourBeats, 0.4f),
                        Lamps(new[] { "Dash_Turn_L" }, EmissionMode.Blink, DashGreen, FourBeats, 0.4f)))
                    .Label("Light_FrontTurn_L_Lens_01", new Vector3(-0.2f, 0.25f, 0.1f), "Xi-nhan TRÁI: nháy", MotionRole.Secondary)
                    .Label(stalk, new Vector3(0.05f, 0.1f, 0f), "Cần: XUỐNG"),
                new DemoStep("Trả cần về giữa — tắt xi-nhan.", src)
                    .Add(MotionAction.Rotate(stalk, Vector3.forward, -10f, 0f, 0.2f, 0.1f))
                    .AtLeast(1.2f),
                new DemoStep("Gạt cần xi-nhan lên — xi-nhan PHẢI nháy.", src)
                    .Camera(CamRearR, CamRearRTarget)
                    .Add(Concat(new[] { MotionAction.Rotate(stalk, Vector3.forward, 0f, 10f, 0.2f, 0.2f, note: Illustrative) },
                        Lamps(TurnFrontR, EmissionMode.Blink, LampAmber, FourBeats, 0.4f),
                        Lamps(TurnRearR, EmissionMode.Blink, LampAmber, FourBeats, 0.4f),
                        Lamps(new[] { "Dash_Turn_R" }, EmissionMode.Blink, DashGreen, FourBeats, 0.4f)))
                    .Label("Light_RearUpper_R_Turn", new Vector3(0.2f, 0.25f, -0.2f), "Xi-nhan PHẢI: nháy", MotionRole.Secondary)
                    .Label(stalk, new Vector3(0.05f, 0.1f, 0f), "Cần: LÊN"),
                new DemoStep("Trả cần về giữa — tắt xi-nhan.", src)
                    .Add(MotionAction.Rotate(stalk, Vector3.forward, 10f, 0f, 0.2f, 0.1f))
                    .AtLeast(1.2f))
                .WithNote("Nhịp nháy 1,5 Hz (≈ 90 lần/phút), góc gạt cần ~10° và chiều gạt (lên = phải) là giá trị minh hoạ.");
        }

        /// <summary>Demo 3 — khẩn nguy (18): mọi xi-nhan + hai đèn báo xi-nhan nháy cùng nhịp → tắt.</summary>
        private static PartDemo HazardDemo()
        {
            const string sw = "Dash_Switch_EmergencyFlasher", src = "M-095 §2.4.2 vị trí 18 (tr. 2-10)";
            var all = new System.Collections.Generic.List<string>();
            all.AddRange(TurnFrontL); all.AddRange(TurnFrontR); all.AddRange(TurnRearL); all.AddRange(TurnRearR);
            const float beats = 6f / TurnHz;
            return new PartDemo("Đèn khẩn nguy (công tắc 18)", "M-095 mục 2.4 vị trí 18 (tr. 2-10)",
                new DemoStep("Bấm công tắc khẩn nguy (18).", src)
                    .Camera(CamLightDash, CamLightDashTarget)
                    .Add(Rocker(sw, 0f, 12f))
                    .Label(sw, new Vector3(0f, 0.08f, 0f), "Công tắc 18: BẬT"),
                new DemoStep("Tất cả xi-nhan và hai đèn báo xi-nhan nháy cùng nhịp.", src)
                    .Camera(CamFrontL, CamFrontLTarget)
                    .Add(Concat(Lamps(all, EmissionMode.Blink, LampAmber, beats, 0.2f),
                        Lamps(new[] { "Dash_Turn_L", "Dash_Turn_R" }, EmissionMode.Blink, DashGreen, beats, 0.2f)))
                    .Label("Light_FrontTurn_L_Lens_01", new Vector3(-0.2f, 0.25f, 0.1f), "Khẩn nguy: NHÁY", MotionRole.Secondary)
                    .WithNote("Dùng khi dừng khẩn cấp / sự cố (M-095 quy trình xử lý sự cố)."),
                new DemoStep("Tắt khẩn nguy.", src)
                    .Camera(CamLightDash, CamLightDashTarget)
                    .Add(Rocker(sw, 12f, 0f))
                    .Label(sw, new Vector3(0f, 0.08f, 0f), "Công tắc 18: TẮT"))
                .WithNote("Nhịp nháy 1,5 Hz và góc lật công tắc ~12° là giá trị minh hoạ.");
        }

        /// <summary>
        /// Demo 4 — đèn nhận biết (16): chóa cam + gương trong chóa chớp tại chỗ (không xoay) theo BeaconFlash — 4 chớp
        /// 0,08 s bật / 0,08 s tắt rồi nghỉ 0,36 s, 1 giây / chu kỳ (quy ước task, không có trong giáo trình) → tắt.
        /// </summary>
        private static PartDemo BeaconDemo()
        {
            const string sw = "Dash_Switch_AlarmLamp", refl = "Light_Beacon_Reflector", src = "M-095 §2.4.2 vị trí 16 (tr. 2-10)";
            const float run = 5f; // 5 chu kỳ chớp
            return new PartDemo("Đèn nhận biết (công tắc 16)", "M-095 mục 2.4 vị trí 16 (tr. 2-10); 2.3.2.6",
                new DemoStep("Bấm công tắc đèn nhận biết (16).", src)
                    .Camera(CamLightDash, CamLightDashTarget)
                    .Add(Rocker(sw, 0f, 12f))
                    .Label(sw, new Vector3(0f, 0.08f, 0f), "Công tắc 16: BẬT")
                    .AtLeast(1.2f),
                new DemoStep("Đèn nhận biết trên nóc chớp vàng: 4 chớp nhanh rồi nghỉ, lặp lại mỗi giây tới khi tắt công tắc.", src)
                    .Camera(new Vector3(-3.2f, 3.4f, 2.4f), new Vector3(0f, 1.6f, -0.4f))
                    .Add(MotionAction.Light(refl, EmissionMode.Strobe, F4DLampLook.BeaconReflector, run, 1f, 0.2f, MotionRole.Primary),
                        MotionAction.Light("Light_Beacon", EmissionMode.Strobe, F4DLampLook.BeaconLens, run, 1f, 0.2f, MotionRole.Secondary),
                        MotionAction.Light(refl, EmissionMode.Off, Color.black, 0.05f, 1f, 0.2f + run, MotionRole.Primary),
                        MotionAction.Light("Light_Beacon", EmissionMode.Off, Color.black, 0.05f, 1f, 0.2f + run, MotionRole.Secondary))
                    .Label("Light_Beacon", new Vector3(0f, 0.3f, 0f), "Đèn nhận biết: CHỚP")
                    .WithNote("Bật khi xe hoạt động trong khu bay."),
                new DemoStep("Tắt đèn nhận biết.", src)
                    .Camera(CamLightDash, CamLightDashTarget)
                    .Add(Rocker(sw, 12f, 0f),
                        MotionAction.Light(refl, EmissionMode.Off, Color.black, 0.2f, 1f, 0f, MotionRole.Primary),
                        MotionAction.Light("Light_Beacon", EmissionMode.Off, Color.black, 0.2f, 1f, 0f, MotionRole.Secondary))
                    .Label(sw, new Vector3(0f, 0.08f, 0f), "Công tắc 16: TẮT"))
                .WithNote("Nhịp chớp (4 × 0,08 s bật / 0,08 s tắt + nghỉ 0,36 s = 1 giây) và độ sáng là giá trị minh hoạ.");
        }

        // ===================================================================== LVS-ANIM-F4D-07 (#91): gạt mưa, rửa kính, quạt
        // Mô-tơ gạt mưa F4D ở MÉP TRÊN kính (trong hộp che), cần gạt treo xuống, nghỉ nằm ngang sát mép trên. Cần quét quanh
        // pháp tuyến kính (đo từ mô hình): trước quét −90° (về phía dưới), sau quét +90° — vẫn nằm trong khung kính.
        internal static readonly Vector3 FrontGlassAxis = new(0f, 0.3f, 0.954f);
        internal static readonly Vector3 RearGlassAxis = new(0.042f, -0.426f, 0.904f);
        internal const float FrontWipeSign = -1f, RearWipeSign = 1f;
        internal const float WipeAngle = 90f, WipeBeat = 1.2f;   // ~90°, 1 nhịp đi – về / 1,2 s — giá trị minh hoạ
        private static readonly Vector3 CamFrontGlass = new(-0.9f, 2.2f, 2.6f), CamFrontGlassTarget = new(0.05f, 1.55f, 0f);
        private static readonly Vector3 CamRearGlass = new(0.9f, 2.2f, -3.3f), CamRearGlassTarget = new(0f, 1.45f, -1f);
        private static readonly Vector3 CamFan = new(-0.25f, 1.5f, -0.2f), CamFanTarget = new(0.569f, 1.798f, -0.853f);

        /// <summary>Cần gạt quét đi – về <paramref name="beats"/> nhịp, bắt đầu sau <paramref name="delay"/> giây.</summary>
        private static MotionAction[] Wipe(string arm, Vector3 axis, float sign, int beats, float delay)
        {
            var list = new System.Collections.Generic.List<MotionAction>();
            for (var i = 0; i < beats; i++)
            {
                var t = delay + i * WipeBeat;
                list.Add(MotionAction.Rotate(arm, axis, 0f, sign * WipeAngle, WipeBeat / 2f, t, note: Illustrative));
                list.Add(MotionAction.Rotate(arm, axis, sign * WipeAngle, 0f, WipeBeat / 2f, t + WipeBeat / 2f).NoArrow());
            }
            return list.ToArray();
        }

        /// <summary>Demo trên "Cần gạt mưa": gạt kính trước (19) rồi kính sau (22), mỗi bên 3 nhịp, về vị trí nghỉ.</summary>
        private static PartDemo WiperDemo()
        {
            const string front = "Wiper_Front_Arm", rear = "Wiper_Rear_Motor", src = "M-095 §2.4.3, tr. 2-10";
            return new PartDemo("Gạt mưa kính trước & sau (công tắc 19, 22)", "M-095 mục 2.4.3 vị trí 19, 22 (tr. 2-10)",
                new DemoStep("Bật công tắc gạt mưa kính trước (19).", src)
                    .Camera(CamLightDash, CamLightDashTarget)
                    .Add(Rocker("Dash_Switch_FrontWiper", 0f, 12f))
                    .Label("Dash_Switch_FrontWiper", new Vector3(0f, 0.08f, 0f), "Công tắc 19: BẬT", MotionRole.Secondary),
                new DemoStep("Cần gạt kính trước quét đi – về, ~1,2 giây một nhịp, rồi dừng ở vị trí nghỉ.", src)
                    .Camera(CamFrontGlass, CamFrontGlassTarget)
                    .Add(Wipe(front, FrontGlassAxis, FrontWipeSign, 3, 0.2f))
                    .Label(front, new Vector3(0.1f, 0.12f, 0.1f), "Gạt kính trước: 3 nhịp"),
                new DemoStep("Tắt 19, bật công tắc gạt mưa kính sau (22) — cần gạt kính sau quét đi – về.", src)
                    .Camera(CamRearGlass, CamRearGlassTarget)
                    .Add(Concat(new[] { Rocker("Dash_Switch_FrontWiper", 12f, 0f), Rocker("Dash_Switch_RearWiper", 0f, 12f) },
                        Wipe(rear, RearGlassAxis, RearWipeSign, 3, 0.4f)))
                    .Label(rear, new Vector3(0.1f, 0.12f, -0.1f), "Gạt kính sau: 3 nhịp")
                    .WithNote("Bật gạt kính sau trước khi lùi / nối moóc để nhìn rõ phía sau."),
                new DemoStep("Tắt công tắc 22 — hai cần gạt nằm ở vị trí nghỉ sát mép trên kính.", src)
                    .Camera(CamLightDash, CamLightDashTarget)
                    .Add(Rocker("Dash_Switch_RearWiper", 12f, 0f))
                    .Label("Dash_Switch_RearWiper", new Vector3(0f, 0.08f, 0f), "Công tắc 22: TẮT", MotionRole.Secondary))
                .WithNote("Góc quét ~90°, nhịp 1,2 giây và góc lật công tắc ~12° là giá trị minh hoạ.");
        }

        /// <summary>Demo trên "Công tắc gạt mưa…": giữ công tắc phun nước (20) — 2 tia nước lên kính, cần gạt quét 2 nhịp.</summary>
        private static PartDemo WasherDemo()
        {
            const string sw = "Dash_Switch_WasherSpray", front = "Wiper_Front_Arm", src = "M-095 §2.4.3 vị trí 20 (tr. 2-10)";
            const float spray = 1.6f;
            return new PartDemo("Phun nước rửa kính (công tắc 20)", "M-095 mục 2.4.3 vị trí 20 (tr. 2-10); F4D-040",
                new DemoStep("Bấm và giữ công tắc phun nước rửa kính (20).", src)
                    .Camera(CamLightDash, CamLightDashTarget)
                    .Add(Rocker(sw, 0f, 12f))
                    .Label(sw, new Vector3(0f, 0.08f, 0f), "Công tắc 20: GIỮ"),
                new DemoStep("Hai vòi dưới chân kính phun nước lên kính; cần gạt quét 2 nhịp làm sạch.", src)
                    .Camera(CamFrontGlass, CamFrontGlassTarget)
                    .Add(Concat(new[]
                        {
                            // xoay 0° → 0°: chỉ để vòi được làm sáng (màu phụ) trong demo
                            MotionAction.Rotate("Body_Washer_Nozzle_L", Vector3.right, 0f, 0f, 0.1f, 0f, MotionRole.Secondary).NoArrow(),
                            MotionAction.Rotate("Body_Washer_Nozzle_R", Vector3.right, 0f, 0f, 0.1f, 0f, MotionRole.Secondary).NoArrow(),
                            MotionAction.Effect("Body_Washer_Nozzle_L", F4DDemoAssets.WasherJet(), spray, 0.2f),
                            MotionAction.Effect("Body_Washer_Nozzle_R", F4DDemoAssets.WasherJet(), spray, 0.2f),
                        },
                        Wipe(front, FrontGlassAxis, FrontWipeSign, 2, 0.6f)))
                    .Label("Body_Washer_Nozzle_L", new Vector3(-0.15f, -0.08f, 0.15f), "Vòi phun nước", MotionRole.Secondary)
                    .WithNote("Kiểm tra nước rửa kính trước ca."),
                new DemoStep("Nhả công tắc — ngừng phun, cần gạt về vị trí nghỉ.", src)
                    .Camera(CamLightDash, CamLightDashTarget)
                    .Add(Rocker(sw, 12f, 0f))
                    .Label(sw, new Vector3(0f, 0.08f, 0f), "Công tắc 20: NHẢ"))
                .WithNote("Thời gian phun (~1,6 giây), tia nước, góc quét và nhịp gạt là giá trị minh hoạ.");
        }

        /// <summary>
        /// Demo trên "Quạt mát cabin": cánh <c>Equip_Fan_Blades</c> (pivot tâm trục, trục quay +Z local) tăng tốc trong 1 s
        /// (0 → 720°/s), chạy đều 3 s, giảm tốc 1 s rồi dừng. Góc cuối mỗi đoạn là bội 360° nên các đoạn nối liền nhau.
        /// </summary>
        private static PartDemo FanDemo()
        {
            const string sw = "Dash_Switch_CabinFan", blades = "Equip_Fan_Blades", src = "M-095 §2.4.3 vị trí 21 (tr. 2-10)";
            const float speed = 720f;
            return new PartDemo("Bật quạt mát cabin (công tắc 21)", "M-095 mục 2.4.3 vị trí 21 (tr. 2-10); F4D-042",
                new DemoStep("Bật công tắc quạt mát cabin (21).", src)
                    .Camera(CamLightDash, CamLightDashTarget)
                    .Add(Rocker(sw, 0f, 12f))
                    .Label(sw, new Vector3(0f, 0.08f, 0f), "Công tắc 21: BẬT", MotionRole.Secondary),
                new DemoStep("Quạt tăng tốc, chạy đều rồi giảm tốc dần khi tắt công tắc.", src)
                    .Camera(CamFan, CamFanTarget)
                    .Add(MotionAction.Rotate(blades, Vector3.forward, 0f, 360f, 1f, 0.2f, note: Illustrative).WithEase(PrimeTween.Ease.InQuad),
                        MotionAction.Spin(blades, Vector3.forward, speed, 3f, 1.2f, note: Illustrative).NoArrow(),
                        MotionAction.Rotate(blades, Vector3.forward, 0f, 360f, 1f, 4.2f).WithEase(PrimeTween.Ease.OutQuad).NoArrow(),
                        MotionAction.Rotate(sw, Vector3.right, 12f, 0f, 0.2f, 4.2f))
                    .Label(blades, new Vector3(-0.1f, -0.1f, 0.1f), "Quạt: CHẠY")
                    .WithNote("Không để quạt chạy lâu khi tắt máy — làm cạn ắc-quy.")
                    .AtLeast(5.4f),
                new DemoStep("Quạt dừng hẳn, công tắc 21 ở TẮT.", src)
                    .Camera(CamLightDash, CamLightDashTarget)
                    .Label(sw, new Vector3(0f, 0.08f, 0f), "Công tắc 21: TẮT", MotionRole.Secondary)
                    .AtLeast(1f))
                .WithNote("Tốc độ quạt (≈ 2 vòng/giây), thời gian tăng / giảm tốc là giá trị minh hoạ.");
        }

        internal static readonly Entry[] Entries =
        {
            // ============================================================ NGOẠI THẤT
            new()
            {
                Id = "khung_xe", Code = "F4D-001", Title = "Khung xe & thân vỏ", Category = "Khung & liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Body_Chassis", "=Trim_Underbody", "=Body_Side_Panel", "=Trim_Side_Yellow", "=Body_Rear", "=Body_Rear_Panel", "Body_SideFitting_R_*", "=Bumper_Front", "=Bumper_Front_Strip", "Trim_Front_Lower_*", "Body_Front_Corner_*", "=Decal_Rear_BlissFox" } },
                Out = new Vector3(1f, 0.1f, 0f),
                Summary = "Khung thép hàn là nền lắp động cơ, hộp số, cầu, cabin và hai móc kéo. Lực kéo của đoàn dolly đi từ móc kéo qua khung tới cầu và bánh xe.",
                Specs = new[,] { { "Kết cấu", "Thép hàn", "" }, { "Dài × rộng", "3.295 × 1.440", "mm" }, { "Trọng lượng xe", "3.700", "kg" }, { "Lực kéo danh định", "25", "kN" } },
                Location = "Toàn bộ thân xe dưới cabin và nắp máy; cản trước màu vàng, móc kéo ở hai đầu xe.",
                Usage = "Người lái không điều khiển khung riêng; giữ tải kéo và điểm móc đúng giới hạn của xe (đoàn dolly tối đa 40 tấn).",
                Inspection = "Quan sát vết nứt, biến dạng, mối hàn và vị trí gắn móc kéo trước ca.",
                Safety = "Khung hoặc điểm neo móc kéo biến dạng → ngừng dùng và báo bảo dưỡng.",
                Source = "M-095 mục 2.3.2.1 (tr. 2-4); Ch.4 kiểm tra trước ca",
            },
            new()
            {
                Id = "cabin", Code = "", Title = "Cabin lái", Category = "Khung & cabin", Zone = PartZone.Exterior, EntersCabin = true,
                Pieces = new[] { new[] { "=Body_Cabin", "Body_Cabin_Fixture_*", "Body_Cabin_Mount_*", "=Body_Cabin_VisorStrip", "=Body_Cabin_Floor", "=Body_Windshield_Frame", "Body_RearWindow_Frame_*", "=Body_Cowl", "=Body_Firewall", "=Body_FrontWiper_Cover", "=Body_RearWiper_Cover", "=Glass_Windshield", "=Glass_RearWindow", "Decal_Plate_Rear*" } },
                Out = new Vector3(0.35f, 0.4f, 1f),
                Summary = "Cabin hai chỗ ngồi đặt sau nắp máy, có kính chắn gió trước và kính sau, hai bên để mở (không có cửa) với tay nắm lên xuống. Trên nóc có đèn nhận biết, sau nóc có đèn làm việc.",
                Specs = new[,] { { "Chiều cao xe có cabin", "1.980", "mm" }, { "Ghế", "01 ghế lái + 01 ghế phụ", "" }, { "Tay lái", "Bên trái", "" }, { "Kính", "Kính chắn gió + kính sau, có gạt mưa", "" } },
                Location = "Giữa xe, ngay sau nắp máy. Người lái lên xuống ở phía trái (phía vô-lăng).",
                Usage = "Nắm tay nắm hai bên để lên xuống xe. Trong mô phỏng: nhắm vào cabin hoặc tay nắm và bấm F để ngồi vào ghế lái, bấm F lần nữa để ra.",
                Inspection = "Quan sát kính chắn gió, kính sau không nứt vỡ; gương, đèn, gạt mưa còn đủ và hoạt động.",
                Safety = "Chỉ lên/xuống xe khi xe đã dừng hẳn, cần số N và phanh tay đã gài.",
                Source = "Theo mô hình 3D; M-095 Ch.4 (kiểm tra kính, gương, gạt mưa trước ca)",
            },
            new()
            {
                Id = "tay_nam", Code = "", Title = "Tay nắm lên xuống cabin", Category = "Khung & cabin", Zone = PartZone.Exterior, EntersCabin = true,
                Pieces = new[] { new[] { "=Body_Cabin_GrabHandle_L" }, new[] { "=Body_Cabin_GrabHandle_R" } },
                Summary = "Hai tay nắm ở hai bên khung cabin giúp người lái giữ thăng bằng khi bước lên/xuống xe.",
                Specs = new[,] { { "Số lượng", "2 (trái + phải)", "" }, { "Phía lên xe của người lái", "Bên trái", "" } },
                Location = "Hai bên khung kính chắn gió, ngang tầm vai.",
                Usage = "Một tay nắm tay nắm, bước lên sàn cabin rồi ngồi vào ghế. Trong mô phỏng: nhắm tay nắm và bấm F để vào ghế lái.",
                Inspection = "Tay nắm chắc chắn, không lỏng hay nứt.",
                Safety = "Luôn giữ 3 điểm tiếp xúc khi lên xuống; không nhảy xuống từ cabin.",
                Source = "Theo mô hình 3D — giáo trình M-095 chưa mô tả; giảng viên bổ sung nếu cần",
            },
            new()
            {
                Id = "khoang_dong_co", Code = "F4D-003", Title = "Nắp máy & động cơ Cummins", Category = "Động lực & truyền động", Zone = PartZone.Exterior,
                // cụm 2 (LVS-ANIM-F4D-09): khoang máy dưới nắp — chỉ thấy khi mở nắp; nắp xoay quanh bản lề sau (trục X)
                Pieces = new[]
                {
                    new[] { "=Body_Hood", "=Body_Hood_Handle", "=Decal_Hood_AGVS", "=Body_FrontPanel", "=Body_FrontPanel_Lower", "Decal_Side_AGVS_*", "=Decal_Plate_Front", "Body_Hood_Hinge_*" },
                    new[] { "Engine_*", "Body_Hood_Strut_*", "Body_Hood_StrutMount_*" },
                },
                Out = new Vector3(0f, 0.6f, 1f),
                Demos = new[] { EngineBayDemo() },
                Summary = "Dưới nắp máy là động cơ diesel Cummins QSF 2.8t3NA60 — 4 xy-lanh thẳng hàng, 2,8 lít, làm mát bằng nước, phun nhiên liệu điện tử. Mô-men qua hộp số tự động OKAMURA, trục các-đăng và khớp nối tới cầu sau chủ động.",
                Specs = new[,] { { "Động cơ", "Cummins QSF 2.8t3NA60", "" }, { "Công suất", "43 kW @ 2.500", "vòng/phút" }, { "Dung tích", "2,8", "lít" }, { "Hộp số", "OKAMURA tự động: D, L, R (+ N)", "" }, { "Dầu hộp số", "DEXRON G III — kiểm tra mỗi 100 giờ", "" }, { "Cầu chủ động", "Cầu sau", "" } },
                Location = "Đầu xe, phía trước cabin; mở nắp máy bằng tay nắm trắng ở mép trước.",
                Usage = "Khởi động: cần số N, gài phanh tay, bật khóa điện và chờ đèn hâm nóng tắt (5–10 giây), rồi khởi động. Tăng ga êm, phù hợp tải kéo.",
                Inspection = "Mở nắp máy: rò rỉ dầu, nước làm mát, nhiên liệu; dây cua-roa; bình nước phụ (nhựa trắng) giữa Min–Max; tiếng nổ, rung, màu khí xả. Dưới gầm: rò dầu hộp số, cầu; khớp các-đăng không rơ, không rung.",
                Safety = "Dừng khai thác khi cảnh báo áp suất dầu hoặc nhiệt độ nước làm mát sáng. Chỉ mở nắp két khi động cơ nguội.",
                Source = "M-095 mục 2.3.2.2–2.3.2.3 (tr. 2-4); 3.1–3.2 (tr. 3-1 – 3-2); 4-5, 4-7 – 4-8",
            },
            new()
            {
                Id = "moc_keo_truoc", Code = "F4D-002", Title = "Móc kéo & chốt chặn trước", Category = "Khung & liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Hitch_Front_*" } },
                Demos = new[] { FrontHitchDemo() },
                Out = new Vector3(0f, 0.2f, 1f),
                Summary = "Móc kéo có chốt chặn ở đầu xe, để nối vòng càng kéo của dolly, moóc hoặc thiết bị được phép kéo.",
                Specs = new[,] { { "Kiểu", "Móc có chốt chặn", "" }, { "Vị trí", "Đầu xe, dưới cản trước", "" }, { "Số móc trên xe", "2 (trước + sau)", "" } },
                Location = "Chính giữa đầu xe, dưới cản trước màu vàng.",
                Usage = "Căn thẳng vòng càng với họng móc, đưa vòng vào, hạ chốt chặn hết hành trình rồi kiểm tra khóa bằng mắt trước khi chạy.",
                Inspection = "Chốt, khóa, độ rơ, mòn, nứt và vật cản tại họng móc.",
                Safety = "Không di chuyển khi chốt chưa khóa hoặc vòng càng chưa nằm trọn trong họng. Không đứng giữa xe và moóc khi xe chưa được cố định.",
                Source = "M-095 mục 2.3.2.1 (tr. 2-4)",
            },
            new()
            {
                Id = "moc_keo_sau", Code = "F4D-002", Title = "Móc kéo & chốt chặn sau", Category = "Khung & liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Hitch_Rear_*" } },
                Demos = new[] { RearHitchDemo() },
                Out = new Vector3(0f, 0.2f, -1f),
                Summary = "Móc kéo ở đuôi xe — điểm nối thường dùng cho đoàn dolly, moóc hành lý. Chốt chặn giữ vòng càng không tuột khi kéo.",
                Specs = new[,] { { "Kiểu", "Móc có chốt chặn", "" }, { "Vị trí", "Đuôi xe, trên trục giữa", "" }, { "Đoàn dolly tối đa", "40", "tấn" } },
                Location = "Chính giữa đuôi xe, dưới logo BLISS-FOX.",
                Usage = "Như móc trước: căn vòng càng, đưa vào họng, đóng chốt hết hành trình, kiểm tra rồi mới khởi hành. Tăng ga từ từ để không giật đoàn moóc.",
                Inspection = "Chốt, khóa, độ rơ, mòn, nứt; họng móc không có vật cản.",
                Safety = "Không khởi hành nếu chốt chưa ăn khớp. Trước khi rời xe, xác nhận càng kéo và đoàn moóc đã được bảo đảm.",
                Source = "M-095 mục 2.3.2.1 (tr. 2-4); 3.2 (tr. 3-2)",
            },
            new()
            {
                Id = "banh_truoc", Code = "F4D-008", Title = "Bánh trước & nhíp", Category = "Bánh & lái", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Wheel_FL" }, new[] { "=Wheel_FR" } },
                Summary = "Hai bánh trước đỡ tải đầu xe và đổi hướng theo vô-lăng (lái hai bánh trước). Bộ nhíp lá giữa khung và cầu trước giảm dao động mặt đường.",
                Specs = new[,] { { "Số bánh", "2", "" }, { "Cỡ lốp", "6.50/10", "" }, { "Áp suất tối đa", "60", "psi" }, { "Treo", "Nhíp lá", "" }, { "Góc lái tối đa", "~35° (minh hoạ)", "" } },
                Location = "Dưới nắp máy, hai bên đầu xe.",
                Usage = "Lái bằng vô-lăng; quan sát hướng bánh khi đánh lái, nhất là lúc tiếp cận càng kéo hoặc rẽ với đoàn moóc.",
                Inspection = "Đo áp suất (tối đa 60 psi); quan sát nứt, mòn, vật nhọn, độ rơ, đai ốc. Nhíp: lá gãy, lệch, lỏng kẹp, xe nghiêng bất thường.",
                Safety = "Không dùng lốp non, rách hoặc vượt áp suất. Không dùng thông số lốp của F16D cho F4D.",
                Source = "M-095 mục 2.3.2.3 (tr. 2-5); Ch.4 (tr. 4-1 – 4-2)",
            },
            new()
            {
                Id = "banh_sau", Code = "F4D-009", Title = "Bánh sau & cầu chủ động", Category = "Bánh & lái", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Wheel_RL" }, new[] { "=Wheel_RR" } },
                Summary = "Hai bánh sau lắp trên cầu sau chủ động: nhận mô-men từ trục các-đăng, giảm tốc và chia lực kéo xuống mặt sân đỗ.",
                Specs = new[,] { { "Số bánh", "2", "" }, { "Cỡ lốp", "7.00/15", "" }, { "Áp suất tối đa", "80", "psi" }, { "Cầu", "Cầu sau chủ động", "" } },
                Location = "Dưới cabin, hai bên phía sau xe.",
                Usage = "Tăng ga từ từ sau khi nhả phanh để tránh trượt bánh và giật càng moóc.",
                Inspection = "Gai lốp, áp suất (tối đa 80 psi), vết cắt, đai ốc, rò dầu moay-ơ; cầu sau không rò dầu, không tiếng hú/gõ.",
                Safety = "Trượt bánh làm giảm khả năng kéo và kiểm soát đoàn xe. Không chạy khi thiếu dầu cầu hoặc có tiếng gõ lớn.",
                Source = "M-095 mục 2.3.2.3 (tr. 2-4 – 2-5); Ch.4 (tr. 4-1 – 4-2)",
            },
            new()
            {
                Id = "den_truoc", Code = "F4D-016", Title = "Đèn pha & xi-nhan trước", Category = "Đèn & tín hiệu", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Light_Head_L", "Light_FrontTurn_L_*" }, new[] { "=Light_Head_R", "Light_FrontTurn_R_*" } },
                Demos = new[] { HeadlightDemo() },
                Out = new Vector3(0f, 0.1f, 1f),
                Summary = "Hai đèn trước (cốt/pha, trắng) chiếu sáng vùng lái; hai đèn xi-nhan cam trên mặt trước báo hướng rẽ và nháy khi bật đèn khẩn nguy.",
                Specs = new[,] { { "Đèn trắng", "Kích thước, cốt, pha", "" }, { "Đèn cam", "Xi-nhan, khẩn nguy", "" }, { "Công tắc đèn pha", "Vị trí 17", "" }, { "Công tắc khẩn nguy", "Vị trí 18", "" } },
                Location = "Hai góc mặt trước đầu xe: đèn pha thấp trên cản, xi-nhan phía trên.",
                Usage = "Bật đèn theo điều kiện ánh sáng và quy định sân bay; báo rẽ bằng cần xi-nhan trên trục lái.",
                Inspection = "Trước ca bật lần lượt đèn chiếu, xi-nhan, đèn nhận biết và quan sát từ ngoài: sáng đều, chao đèn không nứt vỡ.",
                Safety = "Đèn hỏng làm giảm khả năng nhận biết xe, nhất là ban đêm. Tránh bật pha gây chói người/phương tiện khác.",
                Source = "M-095 mục 2.3.2.6 (tr. 2-7); 2.4 (tr. 2-8 – 2-10)",
            },
            new()
            {
                Id = "den_hau", Code = "F4D-016", Title = "Cụm đèn hậu", Category = "Đèn & tín hiệu", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Light_RearUpper_L_*", "Light_RearLower_L_*", "=Light_RearBottom_L" }, new[] { "Light_RearUpper_R_*", "Light_RearLower_R_*", "=Light_RearBottom_R" } },
                Out = new Vector3(0f, 0f, -1f),
                Summary = "Hai bên đuôi xe có hai dãy đèn (trên nóc kính sau và dưới thân): đèn hậu/phanh đỏ, xi-nhan cam, đèn lùi trắng; cạnh móc kéo có tấm phản quang.",
                Specs = new[,] { { "Đèn đỏ", "Hậu, phanh", "" }, { "Đèn cam", "Xi-nhan, khẩn nguy", "" }, { "Đèn trắng", "Lùi", "" }, { "Số dãy", "2 mỗi bên (trên + dưới)", "" } },
                Location = "Đuôi xe: dãy trên ở mép trên kính sau cabin, dãy dưới hai bên thân sau.",
                Usage = "Hoạt động theo công tắc đèn, xi-nhan, phanh và cần số R.",
                Inspection = "Thử đèn sau, phanh, rẽ trước ca; kính đèn sạch, không nứt vỡ.",
                Safety = "Khi lùi hoặc nối moóc, đèn phía sau phải hoạt động để người khác nhận biết.",
                Source = "M-095 mục 2.3.2.6 (tr. 2-7)",
            },
            new()
            {
                Id = "den_lam_viec", Code = "F4D-016", Title = "Đèn làm việc phía sau", Category = "Đèn & tín hiệu", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Light_RearTop_R_*" } },
                Out = new Vector3(0.3f, 0.5f, -1f),
                Summary = "Đèn trắng trên góc nóc sau cabin chiếu xuống vùng móc kéo sau và đoàn moóc — giúp nối càng kéo khi thiếu sáng.",
                Specs = new[,] { { "Màu", "Trắng", "" }, { "Vị trí", "Góc phải nóc sau cabin", "" }, { "Công tắc", "Hàng công tắc bên trái táp-lô", "" } },
                Location = "Góc phải phía sau nóc cabin.",
                Usage = "Bật khi nối/tháo càng kéo hoặc làm việc phía sau xe trong điều kiện thiếu sáng; tắt khi không cần.",
                Inspection = "Đèn sáng, kính đèn sạch, không nứt.",
                Safety = "Không nối càng kéo khi không nhìn rõ chốt và họng móc.",
                Source = "Theo mô hình 3D; M-095 mục 2.3.2.6 chỉ nêu chung đèn chiếu sáng — giảng viên bổ sung nếu cần",
            },
            new()
            {
                Id = "den_nhan_biet", Code = "F4D-037", Title = "Đèn nhận biết (đèn xoay trên nóc)", Category = "Đèn & tín hiệu", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Light_Beacon", "=Light_Beacon_Base", "=Light_Beacon_Reflector" } },
                Demos = new[] { BeaconDemo() },
                Out = new Vector3(0f, 1f, 0.3f),
                Summary = "Đèn xoay màu cam trên nóc cabin giúp người và phương tiện khác trên sân đỗ nhận biết xe đang hoạt động.",
                Specs = new[,] { { "Màu", "Cam (hổ phách)", "" }, { "Vị trí", "Giữa nóc cabin", "" }, { "Công tắc", "Vị trí 16 — đèn nhận biết", "" } },
                Location = "Chính giữa nóc cabin.",
                Usage = "Bật trước khi đi vào vùng sân đỗ theo quy định ca trực, giữ bật suốt thời gian xe hoạt động.",
                Inspection = "Bật công tắc, quan sát đèn xoay sáng từ bên ngoài.",
                Safety = "Không vận hành khi đèn nhận biết bắt buộc bị hỏng.",
                Source = "M-095 mục 2.4 vị trí 16 (tr. 2-10); 2.3.2.6",
            },
            new()
            {
                Id = "guong_ngoai", Code = "", Title = "Gương chiếu hậu ngoài", Category = "Tầm nhìn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Mirror_L", "Mirror_L_*" }, new[] { "=Mirror_R", "Mirror_R_*" } },
                Out = new Vector3(0f, 0.2f, 1f),
                Summary = "Hai gương lắp trên tay đỡ hai bên cabin để quan sát hai bên hông và đoàn moóc phía sau.",
                Specs = new[,] { { "Số lượng", "2 (trái + phải)", "" }, { "Gá lắp", "Tay đỡ trên khung kính chắn gió", "" } },
                Location = "Hai bên cabin, ngang mép kính chắn gió.",
                Usage = "Điều chỉnh gương trước khi di chuyển để nhìn rõ hai bên và đoàn moóc; quan sát gương khi rẽ và khi lùi.",
                Inspection = "Gương không vỡ, tay đỡ chắc, nhìn rõ phía sau.",
                Safety = "Gương vỡ hoặc lệch không chỉnh được → báo kỹ thuật trước khi nhận xe.",
                Source = "M-095 Ch.4 (tr. 4-1 – 4-3): quan sát gương trước ca",
            },
            new()
            {
                Id = "gat_mua", Code = "F4D-040", Title = "Cần gạt mưa kính trước & sau", Category = "Tầm nhìn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Wiper_Front_Arm", "Body_Washer_Nozzle_*" }, new[] { "Wiper_Rear_Motor" } },
                Demos = new[] { WiperDemo() },
                Out = new Vector3(0f, 0.3f, 1f),
                Summary = "Một cần gạt cho kính chắn gió (kèm phun nước rửa kính) và một cần gạt cho kính sau cabin.",
                Specs = new[,] { { "Gạt kính trước", "Công tắc vị trí 19", "" }, { "Phun nước rửa kính", "Công tắc vị trí 20", "" }, { "Gạt kính sau", "Công tắc vị trí 22", "" } },
                Location = "Mép trên kính chắn gió và mép trên kính sau cabin; hai vòi phun nước ở chân kính chắn gió.",
                Usage = "Bật khi kính ướt hoặc bẩn; phun nước rồi gạt sạch để nhìn rõ đường đi. Bật gạt kính sau trước khi lùi/nối moóc.",
                Inspection = "Lưỡi gạt không rách, kẹt; gạt hết vùng nhìn; vòi phun có nước, không rò.",
                Safety = "Không vận hành khi tầm nhìn không bảo đảm; không lùi khi không nhìn rõ phía sau.",
                Source = "M-095 mục 2.4 vị trí 19, 20, 22 (tr. 2-10)",
            },
            new()
            {
                Id = "binh_cuu_hoa", Code = "", Title = "Bình cứu hỏa", Category = "An toàn", Zone = PartZone.Exterior,
                // LVS-ANIM-F4D-10: bình tách bộ phận — nhóm rỗng Equip_FireExtinguisher (+ con) và giá treo đứng yên
                Pieces = new[] { new[] { "Equip_FireExtinguisher", "=Equip_FireExtinguisher_Bracket" } },
                Demos = new[] { ExtinguisherDemo() },
                Out = new Vector3(0.3f, 0f, -1f),
                Summary = "Bình chữa cháy xách tay gắn trên giá ở mặt sau cabin — thiết bị PCCC phải có và phải kiểm tra khi nhận ca.",
                Specs = new[,] { { "Vị trí", "Mặt sau cabin, góc phải", "" }, { "Gá lắp", "Giá kẹp", "" } },
                Location = "Mặt sau cabin, góc phải, ngoài kính sau.",
                Usage = "Khi có cháy nhỏ: tháo bình khỏi giá, rút chốt an toàn, hướng loa phun vào gốc lửa, bóp cò và quét đều; báo ngay cho người phụ trách.",
                Inspection = "Bình còn trên giá, kẹp chắc, chốt và niêm phong nguyên, kim áp suất trong vùng cho phép.",
                Safety = "Chỉ dập đám cháy nhỏ khi bảo đảm an toàn cho bản thân; cháy lớn phải rời xa và báo động.",
                Source = "M-095 Ch.4 (thiết bị PCCC trước ca). Cách dùng bình: hướng dẫn PCCC chung",
            },

            // ============================================================ TRONG CABIN
            new()
            {
                Id = "vo_lang", Code = "F4D-021", Title = "Vô-lăng & trợ lực lái", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=Interior_SteeringWheel", "=Interior_SteeringColumn_Link", "=Interior_SteeringColumn_Housing" } },
                Summary = "Vô-lăng điều khiển hướng hai bánh trước qua hệ thống lái trợ lực thủy lực — giảm lực cần để đánh lái khi kéo đoàn moóc.",
                Specs = new[,] { { "Bánh lái", "2 bánh trước", "" }, { "Trợ lực", "Thủy lực", "" }, { "Dầu trợ lực", "DEXRON II", "" }, { "Bán kính quay nhỏ nhất", "3.000", "mm" }, { "Đánh hết lái", "~1 vòng (minh hoạ)", "" } },
                Location = "Trước ghế lái, bên trái cabin.",
                Usage = "Đánh lái êm, quan sát mũi xe và phần đuôi/đoàn moóc khi bẻ lái; trả lái êm.",
                Inspection = "Kiểm tra dầu trợ lực: nổ máy, đánh lái trái/phải/về giữa, tắt máy, lau thước rồi đọc — mức giữa Min–Max. Vô-lăng không rơ, không lệch, không tiếng lạ.",
                Safety = "Lái nặng, mất trợ lực hoặc không đáp ứng → ngừng khai thác.",
                Source = "M-095 mục 2.2.1, 2.3.2.4 (tr. 2-1, 2-5); 4-5 – 4-6. Số vòng vô-lăng và góc bánh trong \"Xem hoạt động\" là giá trị minh hoạ",
                Demos = new[] { SteeringDemo() },
            },
            new()
            {
                Id = "can_xi_nhan", Code = "F4D-028", Title = "Cần xi-nhan trên trục lái", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Interior_Stalk_*" } },
                Demos = new[] { TurnSignalDemo() },
                Summary = "Cần gạt bên trái trục lái để bật xi-nhan báo rẽ; đèn báo xi-nhan trên bảng đồng hồ (vị trí 7) nháy theo.",
                Specs = new[,] { { "Đèn báo", "Vị trí 7 — xi-nhan", "" }, { "Vị trí", "Trái trục lái", "" } },
                Location = "Bên trái trục vô-lăng, ngay dưới vành lái.",
                Usage = "Bật xi-nhan trước khi rẽ hoặc đổi hướng; quan sát nhịp nháy trên bảng và ngoài xe.",
                Inspection = "Thử xi-nhan hai phía trước ca, đèn ngoài nháy đều.",
                Safety = "Nháy bất thường có thể báo lỗi đèn hoặc mạch tín hiệu.",
                Source = "Theo mô hình 3D; M-095 mục 2.4 vị trí 7 (tr. 2-8)",
            },
            new()
            {
                Id = "ban_dap_ga", Code = "F4D-019", Title = "Bàn đạp ga", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=Interior_Pedal_02" } },
                Summary = "Bàn đạp dưới chân phải điều chỉnh tốc độ động cơ và lực kéo ở bánh sau.",
                Specs = new[,] { { "Chân điều khiển", "Chân phải", "" }, { "Tốc độ tối đa", "27", "km/h" } },
                Location = "Sàn cabin, bên phải bàn đạp phanh.",
                Usage = "Sau khi chọn số và nhả phanh, tăng ga từng bước để tránh giật đoàn moóc. Chỉ dùng một chân phải cho ga hoặc phanh.",
                Inspection = "Bàn đạp tự hồi, không kẹt.",
                Safety = "Không tăng ga đột ngột khi kéo đoàn moóc.",
                Source = "M-095 mục 3.2–3.3 (tr. 3-2). Hành trình bàn đạp, vòng tua trong \"Xem hoạt động\" là giá trị minh hoạ",
                Demos = new[] { ThrottleDemo() },
            },
            new()
            {
                Id = "ban_dap_phanh", Code = "F4D-020", Title = "Bàn đạp phanh", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=Interior_Pedal_01" } },
                Summary = "Bàn đạp phanh chính: phanh dầu kiểu tang trống tại bánh, có trợ lực chân không giúp giảm lực chân.",
                Specs = new[,] { { "Loại phanh", "Dầu, tang trống", "" }, { "Trợ lực", "Chân không", "" }, { "Độ rơ (tham khảo)", "1–2", "cm" } },
                Location = "Sàn cabin, bên trái bàn đạp ga.",
                Usage = "Nhả ga hoàn toàn, chuyển chân phải sang phanh, đạp tăng dần; dừng xong về N và gài phanh tay. Dự trù quãng dừng dài hơn khi kéo moóc.",
                Inspection = "Thử ở khu vực thử: cho xe nhích tiến rồi đạp phanh từ từ — xe dừng được, lực đạp nhẹ, bàn đạp hồi về, không đèn báo lỗi.",
                Safety = "Bàn đạp mềm, không hồi, phanh lệch hoặc yếu → ngừng dùng.",
                Source = "M-095 mục 2.3.2.5 (tr. 2-6); 3.4; 4-6. Hành trình bàn đạp trong \"Xem hoạt động\" là giá trị minh hoạ; model chưa tách đèn phanh với đèn kích thước (khi phanh cả 8 ô đỏ sáng mạnh)",
                Demos = new[] { BrakeDemo() },
            },
            new()
            {
                Id = "can_so", Code = "F4D-018", Title = "Cần số tự động D/L/N/R", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Interior_GearLever*" } },
                Summary = "Cần số chọn hướng và cấp truyền lực của hộp số tự động OKAMURA: D tiến thông thường, L tiến khi kéo nặng hoặc lên/xuống dốc, N trung hòa, R lùi.",
                Specs = new[,] { { "D", "Tiến thông thường (sân bằng)", "" }, { "L", "Tiến khi kéo nặng / dốc", "" }, { "N", "Trung hòa — khởi động, dừng", "" }, { "R", "Lùi", "" } },
                Location = "Giữa hai ghế, bên phải người lái.",
                Usage = "Giữ phanh chân, chọn số, xác nhận đèn báo số (vị trí 8), nhả phanh tay rồi phanh chân, tăng ga nhẹ. Dừng: về N rồi gài phanh tay.",
                Inspection = "Chỉ báo số trên bảng khớp vị trí cần; vào số không trễ, không trượt, không tiếng lạ.",
                Safety = "Không đổi hướng khi xe còn đang chuyển động. Số hiển thị không đúng → không cho xe di chuyển.",
                Source = "M-095 mục 2.3.2.3 (tr. 2-4); 3.2–3.4 (tr. 3-2); Ch.7 (tr. 7-2). Hành trình bàn đạp phanh trong \"Xem hoạt động\" là giá trị minh hoạ",
                Demos = new[] { GearDemo() },
            },
            new()
            {
                Id = "phanh_tay", Code = "F4D-013", Title = "Cần phanh tay", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Interior_HandBrake_*" } },
                Summary = "Cần phanh tay cơ khí tác động lên bánh sau, giữ xe đứng yên khi đỗ; khi gài, đèn báo phanh (vị trí 10) sáng.",
                Specs = new[,] { { "Tác động", "Bánh sau, cơ khí", "" }, { "Đèn báo", "Vị trí 10", "" } },
                Location = "Sau cần số, giữa hai ghế.",
                Usage = "Sau khi dừng: về N rồi kéo cần phanh lên. Trước khi chạy: bấm nút ở đầu cần và hạ cần hết.",
                Inspection = "Kiểm tra lực giữ ở khu vực thử: xe không trôi; nhả thì phanh nhả hết.",
                Safety = "Không dùng phanh tay thay phanh chân để giảm tốc thông thường.",
                Source = "M-095 mục 2.3.2.5 (tr. 2-6); 3.2, 3.4 (tr. 3-2); Ch.7 (tr. 7-2). Góc cần và hành trình nút trong \"Xem hoạt động\" là giá trị minh hoạ",
                Demos = new[] { ReleaseHandBrakeDemo(), ApplyHandBrakeDemo() },
            },
            new()
            {
                Id = "khoa_dien", Code = "F4D-QT-06", Title = "Ổ khóa điện & chìa khóa", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=Interior_Ignition", "=Interior_Key" } },
                Summary = "Ổ khóa điện: OFF → ON (cấp điện, đèn kiểm tra sáng, hâm nóng) → START (khởi động động cơ).",
                Specs = new[,] { { "Chờ hâm nóng", "5–10", "giây" }, { "Giữ START tối đa", "30", "giây" }, { "Chờ khởi động lại", "≥ 20", "giây" }, { "Đèn xông (hâm nóng)", "Cuộn dây, cạnh đồng hồ nhiên liệu", "" }, { "Vòng tua không tải", "~800 v/ph (minh hoạ)", "" } },
                Location = "Dưới bảng đồng hồ, bên trái trục lái.",
                Usage = "Cần số N, gài phanh tay → xoay ON, chờ đèn hâm nóng tắt → xoay START, nổ máy thì thả tay. Dừng xe: về N, kéo phanh tay, tắt khóa điện.",
                Inspection = "Bật ON: các đèn kiểm tra sáng; sau khi nổ máy, đèn cảnh báo tắt.",
                Safety = "Không giữ START quá 30 giây; hụt thì về OFF và chờ ít nhất 20 giây.",
                Source = "M-095 mục 3.1–3.2, 3.4 (tr. 3-1 – 3-2). Vòng tua, thời gian chờ rút gọn và độ rung trong \"Xem hoạt động\" là giá trị minh hoạ",
                Demos = new[] { StartEngineDemo(), StopEngineDemo() },
            },
            new()
            {
                Id = "ghe_lai", Code = "", Title = "Ghế lái & ghế phụ", Category = "Tiện nghi cabin", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=Interior_Seat_L" }, new[] { "=Interior_Seat_R", "=Body_Cabin_SeatBase" } },
                Summary = "Hai ghế trên bệ ghế trong cabin: ghế lái bên trái (sau vô-lăng) và ghế phụ bên phải.",
                Specs = new[,] { { "Ghế lái", "Bên trái", "" }, { "Ghế phụ", "Bên phải", "" } },
                Location = "Phía sau cabin, trên bệ ghế; cần số và phanh tay ở giữa hai ghế.",
                Usage = "Ngồi đúng tư thế để với tới bàn đạp, nhìn rõ phía trước và gương; thắt dây an toàn (đèn báo dây an toàn trên bảng).",
                Inspection = "Ghế chắc chắn, không rách, cơ cấu chỉnh và dây an toàn hoạt động.",
                Safety = "Không chở người quá số ghế.",
                Source = "Theo mô hình 3D — giáo trình M-095 chưa mô tả ghế; giảng viên bổ sung nếu cần",
            },
            new()
            {
                Id = "guong_trong", Code = "", Title = "Gương chiếu hậu trong cabin", Category = "Tầm nhìn", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Mirror_Interior*" } },
                Summary = "Gương nhỏ trên mép kính chắn gió để quan sát phía sau qua kính sau cabin.",
                Specs = new[,] { { "Vị trí", "Mép trên kính chắn gió", "" } },
                Location = "Giữa mép trên kính chắn gió.",
                Usage = "Chỉnh gương trước khi chạy; kết hợp gương ngoài và quan sát trực tiếp khi lùi.",
                Inspection = "Gương không vỡ, chân gương chắc.",
                Safety = "Gương chỉ hỗ trợ — luôn quan sát trực tiếp và theo hiệu lệnh khi lùi.",
                Source = "M-095 Ch.4: quan sát gương trước ca",
            },
            new()
            {
                Id = "quat_cabin", Code = "F4D-042", Title = "Quạt mát cabin", Category = "Tiện nghi cabin", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Equip_Fan_*" } },
                Demos = new[] { FanDemo() },
                Summary = "Quạt điện nhỏ ở góc nóc cabin để thông gió cho người lái; bật bằng công tắc vị trí 21.",
                Specs = new[,] { { "Công tắc", "Vị trí 21", "" }, { "Vị trí", "Góc phải phía sau nóc cabin", "" } },
                Location = "Góc phải phía sau, sát nóc cabin.",
                Usage = "Bật khi người lái cần làm mát; tắt khi xe tắt máy.",
                Inspection = "Quạt chạy đều, không kêu, không khét; lưới bảo vệ còn nguyên.",
                Safety = "Không để quạt chạy khi tắt máy lâu — làm cạn ắc-quy.",
                Source = "M-095 mục 2.4 vị trí 21 (tr. 2-10)",
            },
            new()
            {
                Id = "bang_dong_ho", Code = "F4D-022", Title = "Bảng đồng hồ", Category = "Đồng hồ & cảnh báo", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=Dash_Housing", "=Dash_Housing_Inner", "=Dash_Panel" } },
                Summary = "Bảng đồng hồ phía trước người lái gồm 22 vị trí: đồng hồ, đèn cảnh báo và đèn báo (1–15), các công tắc (16–22) ở hai cánh trái.",
                Specs = new[,] { { "1", "Đồng hồ nhiệt độ dầu hộp số", "" }, { "2–4, 10–13", "Đèn cảnh báo", "" }, { "5–9", "Đèn báo đèn xe, xi-nhan, số", "" }, { "14", "Đồng hồ mức nhiên liệu", "" }, { "15", "Màn hình thông số", "" }, { "16–22", "Công tắc", "" } },
                Location = "Trên táp-lô, giữa cabin, phía trước vô-lăng.",
                Usage = "Bật khóa điện: kiểm tra đèn sáng; sau khi nổ máy theo dõi đồng hồ và đèn cảnh báo suốt khi lái.",
                Inspection = "Kiểm tra đồng hồ, màn hình hiển thị sau khi bật điện; không còn đèn cảnh báo sau khởi động.",
                Safety = "Có cảnh báo khi xe hoạt động → dừng an toàn và báo kỹ thuật.",
                Source = "M-095 mục 2.4 (tr. 2-8 – 2-10)",
            },
            new()
            {
                Id = "dong_ho_nhiet_dau", Code = "F4D-022", Title = "Đồng hồ nhiệt độ dầu hộp số", Category = "Đồng hồ & cảnh báo", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Dash_TempGauge", "=Dash_Screen_L" } },
                Summary = "Đồng hồ kim (vị trí 1) cho người lái theo dõi nhiệt độ dầu truyền động của hộp số OKAMURA.",
                Specs = new[,] { { "Vị trí", "1", "" }, { "Thang", "40–120", "°C" } },
                Location = "Bên trái cụm đồng hồ.",
                Usage = "Quan sát khi xe vận hành, đặc biệt khi kéo tải nặng; so với hoạt động vào số và các cảnh báo khác.",
                Inspection = "Đồng hồ hiển thị sau khi bật điện.",
                Safety = "Nhiệt độ tăng bất thường → dừng và báo kỹ thuật (giáo trình không cho ngưỡng nhiệt).",
                Source = "M-095 mục 2.4 vị trí 1 (tr. 2-8)",
            },
            new()
            {
                Id = "dong_ho_nhien_lieu", Code = "F4D-035", Title = "Đồng hồ mức nhiên liệu", Category = "Đồng hồ & cảnh báo", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Dash_FuelGauge", "=Dash_Screen_R" } },
                Summary = "Đồng hồ kim (vị trí 14) hiển thị lượng nhiên liệu trong thùng.",
                Specs = new[,] { { "Vị trí", "14", "" }, { "Đèn liên quan", "Vị trí 11 — nhiên liệu thấp", "" } },
                Location = "Bên phải cụm đồng hồ.",
                Usage = "Đọc trước ca và khi nhận nhiệm vụ; đối chiếu đèn nhiên liệu thấp và kế hoạch di chuyển.",
                Inspection = "Đối chiếu với đèn cảnh báo nhiên liệu thấp.",
                Safety = "Không nhận nhiệm vụ khi nhiên liệu không đủ; tránh hết nhiên liệu trong khu vực phục vụ.",
                Source = "M-095 mục 2.4 vị trí 14 (tr. 2-9)",
            },
            new()
            {
                Id = "man_hinh", Code = "F4D-036", Title = "Màn hình thông số hoạt động", Category = "Đồng hồ & cảnh báo", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=Dash_LCD_Screen", "Dash_Icon_Display_*" } },
                Summary = "Màn hình LCD nhỏ (vị trí 15) giữa cụm đồng hồ, hiển thị thông số xe khi hoạt động.",
                Specs = new[,] { { "Vị trí", "15", "" } },
                Location = "Chính giữa cụm đồng hồ, giữa hai đồng hồ kim.",
                Usage = "Bật điện, đọc thông số/cảnh báo rồi theo dõi khi xe chạy.",
                Inspection = "Màn hình sáng, nội dung đọc được.",
                Safety = "Giáo trình không liệt kê mọi trường dữ liệu của màn hình — không tự suy ra chỉ số hay mã lỗi.",
                Source = "M-095 mục 2.4 vị trí 15 (tr. 2-9)",
            },
            new()
            {
                Id = "den_canh_bao", Code = "F4D-023", Title = "Đèn cảnh báo", Category = "Đồng hồ & cảnh báo", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Dash_Warn_*", "Dash_Icon_0*" } },
                Summary = "Các đèn đỏ/cam trên cụm đồng hồ báo sự cố: nhiệt độ nước làm mát cao, áp suất dầu thấp, ắc-quy không sạc, phanh/phanh tay, nhiên liệu thấp, nước trong lọc nhiên liệu, lọc gió nghẹt, dây an toàn.",
                Specs = new[,] { { "2", "Nhiệt độ nước làm mát cao", "" }, { "3", "Áp suất dầu động cơ thấp", "" }, { "4", "Ắc-quy không sạc", "" }, { "10", "Phanh hỏng / phanh tay đang gài", "" }, { "11", "Nhiên liệu thấp", "" }, { "12", "Nước trong lọc tách nước", "" }, { "13", "Lọc gió nghẹt", "" } },
                Location = "Quanh hai đồng hồ kim trên cụm đồng hồ.",
                Usage = "Bật khóa điện: đèn sáng để kiểm tra. Sau khi nổ máy các đèn phải tắt; đèn 10 tắt khi đã nhả phanh tay.",
                Inspection = "Kiểm tra đèn sáng khi bật điện; mức nước làm mát, dầu, cọc bình, dây đai máy phát trước ca.",
                Safety = "Đèn 2 hoặc 3 sáng khi máy chạy → dừng khai thác. Đèn 4 sáng → báo kỹ thuật. Đèn 10 vẫn sáng sau khi nhả phanh tay → dừng và kiểm tra phanh.",
                Source = "M-095 mục 2.4 vị trí 2–4, 10–13 (tr. 2-8 – 2-9)",
            },
            new()
            {
                Id = "den_bao", Code = "F4D-026", Title = "Đèn báo đèn xe, xi-nhan & số", Category = "Đồng hồ & cảnh báo", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Dash_Lamp_*", "Dash_Turn_*", "Dash_Gear_*" } },
                Summary = "Các đèn xanh/lam cho biết đèn kích thước, đèn cốt, đèn pha, xi-nhan đang bật và số đang chọn (L, D, N, R).",
                Specs = new[,] { { "5", "Đèn kích thước", "" }, { "6", "Đèn cốt", "" }, { "7", "Xi-nhan", "" }, { "8", "Số tự động", "" }, { "9", "Đèn pha", "" } },
                Location = "Hàng trên cùng của cụm đồng hồ.",
                Usage = "Xác nhận đèn báo số khớp vị trí cần số trước khi nhả phanh; quan sát đèn báo khi bật đèn xe, xi-nhan.",
                Inspection = "Bật lần lượt đèn xe, xi-nhan, chọn số: đèn báo tương ứng sáng, đèn ngoài cũng sáng.",
                Safety = "Đèn báo số không khớp cần số → không cho xe di chuyển. Bảng báo sáng mà đèn ngoài không sáng → báo lỗi.",
                Source = "M-095 mục 2.4 vị trí 5–9 (tr. 2-8 – 2-9); đèn báo số L thêm theo tấm số cần số (ảnh tr. 2-8 chỉ in D N R)",
            },
            new()
            {
                Id = "cong_tac_den", Code = "F4D-037", Title = "Công tắc đèn nhận biết, đèn làm việc, khẩn nguy", Category = "Công tắc", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Dash_Switch_AlarmLamp", "Dash_Switch_WorkingLamp", "Dash_Switch_EmergencyFlasher", "=Dash_SwitchPanel_01", "=Dash_Decal_AlarmLamp" } },
                Demos = new[] { HazardDemo() },
                Summary = "Cụm ba công tắc bập bênh bên trái táp-lô: đèn nhận biết (đèn xoay), đèn chiếu sáng/làm việc và đèn khẩn nguy.",
                Specs = new[,] { { "16", "Đèn nhận biết", "" }, { "17", "Đèn pha / chiếu sáng", "" }, { "18", "Đèn khẩn nguy", "" } },
                Location = "Cánh trái táp-lô, ngoài vô-lăng.",
                Usage = "Bật đèn nhận biết trước khi vào sân đỗ; bật đèn chiếu sáng theo điều kiện ánh sáng; bật khẩn nguy khi xe dừng sự cố, tắt sau khi xử lý.",
                Inspection = "Bật từng công tắc, kiểm tra đèn ngoài tương ứng.",
                Safety = "Không dùng đèn khẩn nguy thay xi-nhan khi rẽ. Không vận hành khi đèn nhận biết bắt buộc bị hỏng.",
                Source = "M-095 mục 2.4 vị trí 16–18 (tr. 2-10); nhãn công tắc trên mô hình 3D",
            },
            new()
            {
                Id = "cong_tac_gat_mua", Code = "F4D-040", Title = "Công tắc gạt mưa, rửa kính & quạt", Category = "Công tắc", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Dash_Switch_FrontWiper", "Dash_Switch_WasherSpray", "Dash_Switch_CabinFan", "Dash_Switch_RearWiper", "=Dash_SwitchPanel_02", "=Dash_Decal_Wiper" } },
                Demos = new[] { WasherDemo() },
                Summary = "Cụm bốn công tắc giữa táp-lô: gạt mưa kính trước, phun nước rửa kính, quạt mát cabin, gạt mưa kính sau.",
                Specs = new[,] { { "19", "Gạt mưa kính trước", "" }, { "20", "Phun nước rửa kính trước", "" }, { "21", "Quạt mát cabin", "" }, { "22", "Gạt mưa kính sau", "" } },
                Location = "Táp-lô, bên phải vô-lăng, trước cụm đồng hồ.",
                Usage = "Bật gạt mưa khi kính ướt; phun nước rồi gạt sạch kính; bật gạt kính sau trước khi lùi/nối moóc; bật quạt khi cần thông gió.",
                Inspection = "Thử từng công tắc: lưỡi gạt chạy hết hành trình, vòi phun có nước, quạt chạy đều.",
                Safety = "Không phun nước liên tục khi bình nước rửa cạn; không lùi khi không nhìn rõ phía sau.",
                Source = "M-095 mục 2.4 vị trí 19–22 (tr. 2-10)",
            },
            new()
            {
                Id = "cong_tac_nguon", Code = "F4D-014", Title = "Công tắc nguồn chính & hệ thống điện", Category = "Điện", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=Dash_MainSwitch", "=Dash_Decal_01", "=Dash_Decal_02" } },
                Summary = "Công tắc ngắt/cấp nguồn chính của hệ điện 12 V. Hệ điện gồm 1 ắc-quy chì 12 V – 40 Ah (khởi động) và máy phát xoay chiều gắn trên động cơ (nạp bình, cấp tải khi máy chạy).",
                Specs = new[,] { { "Điện áp", "12 V", "" }, { "Ắc-quy", "1 bình chì 12 V – 40 Ah", "" }, { "Máy phát", "Xoay chiều, dẫn động từ động cơ", "" }, { "Đèn báo không sạc", "Vị trí 4", "" }, { "Bật / tắt", "Xoay núm ¼ vòng (OFF ↔ ON)", "" } },
                Location = "Bên phải táp-lô, có nhãn MAIN POWER / ON-OFF.",
                Usage = "Đầu ca bật nguồn chính rồi mới bật khóa điện; cuối ca tắt máy, tắt khóa điện rồi ngắt nguồn chính. Tránh bật phụ tải lâu khi động cơ tắt.",
                Inspection = "Cọc bình chắc, sạch, không ô-xy hóa; dây đai máy phát; đèn không sạc tắt sau khi nổ máy.",
                Safety = "Tránh chập cực; chỉ bảo dưỡng điện đúng quy trình. Đèn không sạc sáng khi máy chạy → báo kỹ thuật.",
                Source = "M-095 mục 2.3.2.6 (tr. 2-7); 3.1, 3.4; nhãn công tắc trên mô hình 3D",
                Demos = new[] { StartEngineDemo(), StopEngineDemo() },
            },
            new()
            {
                Id = "tem_nhan", Code = "", Title = "Tem giấy phép & nhãn hướng dẫn", Category = "Giấy tờ", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Decal_Windshield_*" }, new[] { "=Dash_Decal_03", "=Dash_Decal_04" } },
                Summary = "Tem trên kính chắn gió (giấy phép nhiên liệu, giấy phép an ninh khu bay, sơ đồ bôi trơn) và nhãn quy định khai thác, sơ đồ bôi trơn trên táp-lô.",
                Specs = new[,] { { "Trên kính", "Giấy phép nhiên liệu, an ninh, sơ đồ bôi trơn", "" }, { "Trên táp-lô", "Quy định khai thác, sơ đồ bôi trơn", "" } },
                Location = "Góc phải kính chắn gió và cánh phải táp-lô.",
                Usage = "Kiểm tra giấy phép còn hạn trước khi đưa xe vào khu bay; tra sơ đồ bôi trơn khi bảo dưỡng.",
                Inspection = "Tem còn đủ, đọc được, còn hạn.",
                Safety = "Xe thiếu giấy phép hợp lệ không được hoạt động trong khu bay.",
                Source = "Theo mô hình 3D (nhãn dán) — giảng viên bổ sung quy định cụ thể",
            },
        };
    }
}
