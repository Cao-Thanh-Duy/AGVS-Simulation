using System.Collections.Generic;
using AGVS.Training;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// "Xem hoạt động" F16D — nguồn điện & khởi động động cơ (LVS-ANIM-F16D-01, UC Learn Vehicle Structure L2-7): demo
    /// "Đầu ca — khởi động động cơ" và "Cuối ca — tắt máy" cho khoá điện (F16D-051) và công tắc cắt mát (F16D-053).
    /// Nguồn: M-096 §2.3.2.12–2.3.2.13 (tr. 2-9), §2.4.12 vị trí 17, 21 (tr. 2-19 – 2-20), §2.5.1 (tr. 2-20 – 2-21), §2.5.5 (tr. 2-22).
    /// Mọi trục / góc / vị trí ghi trong file này là của F16D.fbx (đo bằng Unity, local của object; gốc xe: mét, đầu xe +Z).
    /// Các giá trị dùng trong khai báo demo viết dạng property (không phải field) vì danh mục chia nhiều file partial: thứ tự khởi
    /// tạo field static giữa các file không xác định.
    /// </summary>
    internal static partial class F16DExploreCatalog
    {
        // ------------------------------------------------------------ đo từ model
        // Công tắc cắt mát: FBX riêng Src/F16D_BatteryIsolator.fbx (script AGVS_Model_3D/Vehicle/F16D/02_Blender/build_battery_isolator.py),
        // thay "Battery Isolatcor Main/Base" của F16D.fbx. Trục xoay qua tâm đế (0,991; 1,331; −0,131) — hông PHẢI thân xe, dưới nắp
        // khoang, không phải đuôi xe như mô tả task (giáo trình không có ảnh vị trí 21). Local +Z = pháp tuyến mặt công tắc hướng ra
        // ngoài. Unity xoay theo hệ tay trái: góc dương quanh trục = theo chiều kim đồng hồ khi nhìn từ đầu dương của trục (ở đây:
        // người đứng ngoài nhìn vào). Nhãn in cạnh công tắc (texture thân xe): OFF ở hướng 3 giờ (tay nằm ngang về đầu xe), ON ở hướng
        // 6 giờ (tay chúc xuống — tư thế model), mũi tên OFF → ON theo chiều kim đồng hồ → OFF = −90°, ON = 0°.
        private const string IsoKnob = "Body_BatteryIsolator_Knob", IsoBase = "Body_BatteryIsolator_Base";
        private const float IsoOff = -90f;

        // Khoá điện Dash_KeySwitch_Key: local +Z hướng VÀO bảng (ngược Dash_KeySwitch — chìa xoay 180° quanh Y so với ổ); người lái
        // nhìn từ đầu âm của trục → góc ÂM = theo chiều kim đồng hồ. Vạch in trên mặt ổ (T_F16D_Dash_Panel: OFF – ON – START) so với
        // tâm ổ: OFF 35° bên trái, ON thẳng đứng, START 32° bên phải; chìa trong model nghiêng 14° về phía OFF. Góc khai báo tính từ
        // tư thế model: OFF +21°, ON −14°, START −46° (OFF→ON 35°, ON→START 32° — task ghi 45°/90°, làm theo vạch in).
        private const string Key = "Dash_KeySwitch_Key";
        private const float KeyOff = 21f, KeyOnPos = -14f, KeyStartPos = -46f;

        // Edm, Illustrative: khai báo ở F16DExploreCatalog.Lights.cs
        private const string Spicer = "Dash_Spicer_Display", LedD = "Dash_Spicer_LED_D", LedF = "Dash_Spicer_LED_F";
        private const string ParkBrake = "Dash_Knob_ParkBrake", Gear = "Dash_GearSelector";
        private const string TexFolder = "Assets/_AGVS/Art/Models/Vehicles/F16D/Texture/";

        // Màn EDM: mặt phẳng 120 × 67,5 mm, UV (0,0) ở local (+0,06; −0,034), u tăng theo −X, v theo +Y, nhìn từ phía +Z.
        // Ô "rpm" vẽ sẵn trong trang LampTest / Run tại px (190, 618) / 1280 × 720 (make_screen_pages.py) → số vòng tua chồng lên.
        private static Vector3 EdmRpm => new(0.06f - 190f / 1280f * 0.12f, -0.03375f + (1f - 618f / 720f) * 0.0675f, 0f);

        // camera (local xe): ngoài hông phải nhìn vào công tắc cắt mát; sau lưng phải người lái nhìn cụm cần số – phanh tay – SPICER;
        // cạnh người lái nhìn ổ khoá + màn EDM
        private static Vector3 CamIso => new(2.15f, 1.6f, -0.55f);
        private static Vector3 CamIsoTarget => new(0.99f, 1.3f, -0.13f);
        private static Vector3 CamConsole => new(0.22f, 1.6f, 1.3f);
        private static Vector3 CamConsoleTarget => new(-0.17f, 1.02f, 1.86f);
        private static Vector3 CamDash => new(-0.08f, 1.5f, 1.42f);
        private static Vector3 CamDashTarget => new(-0.3f, 1.04f, 2.04f);
        private static Vector3 LabelUp => new(0f, 0.05f, -0.04f);
        private static Vector3 IsoLabel => new(0.08f, 0.1f, 0f);

        private static Texture Page(string name)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture>(TexFolder + name + ".png");
            if (tex == null) AGVS.Core.AgvsLog.Warn("Editor", $"Thiếu trang màn hình {name} — demo khởi động F16D sẽ không đổi trang");
            return tex;
        }

        private static MotionAction Screen(string target, EmissionMode mode, float delay) =>
            MotionAction.Lamp(target, mode, 0.05f, delay, intensity: 0.35f).Silent();

        private static MotionAction Rpm(float from, float to, float duration, float delay) =>
            MotionAction.Display(Edm, EdmRpm, Vector3.forward, Vector3.up, "{0:0}", from, to, duration, delay, 0.0035f, Illustrative);

        private static MotionAction KeyTo(float from, float to, float duration, float delay = 0.2f) =>
            MotionAction.Rotate(Key, Vector3.forward, from, to, duration, delay);

        /// <summary>
        /// Demo "Đầu ca — khởi động động cơ" (M-096 §2.5.1): đóng cắt mát → kiểm tra phanh tay ON, cần số N → khoá ON (logo EDM →
        /// trang chính, SPICER "N", đèn cảnh báo sáng thử) → START (vòng tua, thân xe rung) → thả tay, chìa về ON (đèn nhớt, sạc tắt)
        /// → lưu ý an toàn. Bắt đầu từ trạng thái nguồn tắt (cắt mát OFF, chìa OFF, màn hình tối); xong trả về trạng thái của cảnh.
        /// </summary>
        private static PartDemo StartEngineDemo()
        {
            const string src251 = "M-096 §2.5.1, tr. 2-20";
            var off = new List<MotionAction>
            {
                MotionAction.Rotate(IsoKnob, Vector3.forward, IsoOff, IsoOff, 0.01f).Silent(),
                KeyTo(KeyOff, KeyOff, 0.01f, 0f).Silent(),
                Screen(Edm, EmissionMode.Dark, 0f), Screen(Spicer, EmissionMode.Dark, 0f),
                Screen(LedD, EmissionMode.Dark, 0f), Screen(LedF, EmissionMode.Dark, 0f),
                MotionAction.Rotate(IsoKnob, Vector3.forward, IsoOff, 0f, 0.4f, 0.6f),
            };

            var on = new List<MotionAction>
            {
                KeyTo(KeyOff, KeyOnPos, 0.3f),
                Screen(Edm, EmissionMode.On, 0.5f), MotionAction.ScreenPage(Edm, Page("T_F16D_Screen_EDM_Boot"), 0.5f),
                // logo 0,8 s rồi vào trang chính, đèn cảnh báo sáng thử 1,5 s
                MotionAction.ScreenPage(Edm, Page("T_F16D_Screen_EDM_LampTest"), 1.3f), Rpm(0f, 0f, 0.05f, 1.3f),
                Screen(Spicer, EmissionMode.On, 0.5f), MotionAction.ScreenPage(Spicer, Page("T_F16D_Screen_Spicer_N"), 0.5f),
                MotionAction.Lamp(LedD, EmissionMode.On, 1.5f, 1.3f).Silent(), MotionAction.Lamp(LedF, EmissionMode.On, 1.5f, 1.3f).Silent(),
                Screen(LedD, EmissionMode.Dark, 2.8f), Screen(LedF, EmissionMode.Dark, 2.8f),
            };

            return new PartDemo("Đầu ca — khởi động động cơ", "M-096 mục 2.5.1 (tr. 2-20 – 2-21); 2.3.2.12–2.3.2.13 (tr. 2-9)",
                new DemoStep("Đóng công tắc cắt mát (khóa mát) ở hông phải thân xe: xoay theo chiều kim đồng hồ.",
                        "M-096 §2.3.2.12, tr. 2-9; §2.4.12 vị trí 21, tr. 2-20")
                    .Camera(CamIso, CamIsoTarget)
                    .Add(off.ToArray())
                    .Highlight(MotionRole.Secondary, IsoBase)
                    .Label(IsoKnob, IsoLabel, "24 V — ON", MotionRole.Primary, 0.9f)
                    .AtLeast(2.6f),
                new DemoStep("Kiểm tra: phanh tay ở ON, cần số ở N.", src251)
                    .Camera(CamConsole, CamConsoleTarget)
                    .Highlight(MotionRole.Secondary, ParkBrake, Gear, Spicer)
                    .Label(ParkBrake, LabelUp, "Phanh tay: ON", MotionRole.Secondary)
                    .Label(Gear, new Vector3(0.05f, 0.14f, 0f), "Cần số: N", MotionRole.Secondary)
                    .Label(Spicer, LabelUp, "SPICER: chưa có điện", MotionRole.Secondary)
                    .AtLeast(3f),
                new DemoStep("Xoay khoá điện sang ON: màn hình bật, một số đèn tín hiệu sáng để kiểm tra.", src251)
                    .Camera(CamDash, CamDashTarget)
                    .Add(on.ToArray())
                    .Highlight(MotionRole.Secondary, Edm, Spicer, LedD, LedF)
                    .Label(Key, LabelUp, "Khoá điện: ON")
                    .Label(Edm, new Vector3(0f, 0.06f, -0.03f), "EDM: logo → trang chính", MotionRole.Secondary, 0.5f, 0.8f)
                    .Label(Edm, new Vector3(0f, 0.06f, -0.03f), "Đèn nhớt, sạc, phanh tay: SÁNG", MotionRole.Secondary, 1.3f)
                    .Label(Spicer, LabelUp, "SPICER: N", MotionRole.Secondary, 0.5f)
                    .AtLeast(3f),
                new DemoStep("Xoay tiếp sang START; động cơ nổ thì thả tay (không giữ quá 30 giây).", "M-096 §2.5.1, tr. 2-20")
                    .Add(KeyTo(KeyOnPos, KeyStartPos, 0.3f),
                        Rpm(0f, 800f, 1.2f, 0.4f),
                        MotionAction.ShakeFor("F16D", 0.002f, 20f, 1.3f, 0.4f, Illustrative))
                    .Highlight(MotionRole.Secondary, Edm)
                    .Label(Key, LabelUp, "Khoá điện: START")
                    .Label(Edm, new Vector3(0f, 0.06f, -0.03f), "Vòng tua ~800 v/ph (minh hoạ)", MotionRole.Secondary, 0.4f)
                    .AtLeast(1.9f),
                new DemoStep("Thả tay — chìa tự về ON. Đèn áp suất nhớt và sạc tắt, còn đèn phanh tay.", "M-096 §2.5.1, tr. 2-20 – 2-21")
                    .Add(KeyTo(KeyStartPos, KeyOnPos, 0.2f, 0f).WithEase(PrimeTween.Ease.OutQuad),
                        MotionAction.ScreenPage(Edm, Page("T_F16D_Screen_EDM_Run"), 0.35f))
                    .Highlight(MotionRole.Secondary, Edm)
                    .Label(Key, LabelUp, "Khoá điện: ON")
                    .Label(Edm, new Vector3(0f, 0.06f, -0.03f), "Nhớt, sạc: TẮT — phanh tay: SÁNG", MotionRole.Secondary, 0.4f)
                    .AtLeast(2.6f),
                new DemoStep("An toàn khi khởi động.", "M-096 §2.3.2.13, tr. 2-9; §2.5.1, tr. 2-21")
                    .Highlight(MotionRole.Primary, Key)
                    .Highlight(MotionRole.Secondary, Gear)
                    .WithNote("Khoá khởi động: chỉ nổ máy được khi cần số ở N. Không nổ: xoay khoá về ON, chờ ít nhất 20 giây mới khởi động lại.")
                    .AtLeast(4.2f))
                .WithNote("Vòng tua ~800 v/ph, độ rung thân xe, thời gian logo / kiểm tra đèn và bộ đèn sáng thử là giá trị minh hoạ.");
        }

        /// <summary>
        /// Demo "Cuối ca — tắt máy" (M-096 §2.5.5): bắt đầu từ động cơ đang chạy (cắt mát ON, khoá ON, EDM trang chính 800 v/ph,
        /// SPICER "N") → về N + phanh tay ON → khoá về OFF (màn hình tắt) → ra hông xe tắt công tắc cắt mát.
        /// </summary>
        private static PartDemo StopEngineDemo()
        {
            const string src = "M-096 §2.5.5, tr. 2-22";
            return new PartDemo("Cuối ca — tắt máy", "M-096 mục 2.5.5 (tr. 2-22)",
                new DemoStep("Dừng xe, trả cần số về N, bật phanh tay sang ON.", src)
                    .Camera(CamConsole, CamConsoleTarget)
                    .Add(KeyTo(KeyOnPos, KeyOnPos, 0.01f, 0f).Silent(),
                        Screen(Edm, EmissionMode.On, 0f), MotionAction.ScreenPage(Edm, Page("T_F16D_Screen_EDM_Run"), 0f), Rpm(800f, 800f, 0.05f, 0f),
                        Screen(Spicer, EmissionMode.On, 0f), MotionAction.ScreenPage(Spicer, Page("T_F16D_Screen_Spicer_N"), 0f),
                        Screen(LedD, EmissionMode.Dark, 0f), Screen(LedF, EmissionMode.Dark, 0f))
                    .Highlight(MotionRole.Secondary, ParkBrake, Gear, Spicer)
                    .Label(Gear, new Vector3(0.05f, 0.14f, 0f), "Cần số: N", MotionRole.Secondary)
                    .Label(ParkBrake, LabelUp, "Phanh tay: ON", MotionRole.Secondary)
                    .AtLeast(3f),
                new DemoStep("Xoay khoá điện về vị trí tắt (OFF): động cơ dừng, màn EDM và SPICER tắt.", src)
                    .Camera(CamDash, CamDashTarget)
                    .Add(KeyTo(KeyOnPos, KeyOff, 0.4f),
                        Rpm(800f, 0f, 0.8f, 0.4f),
                        Screen(Edm, EmissionMode.Dark, 1.3f), Screen(Spicer, EmissionMode.Dark, 1.3f))
                    .Highlight(MotionRole.Secondary, Edm, Spicer)
                    .Label(Key, LabelUp, "Khoá điện: OFF")
                    .AtLeast(2.6f),
                new DemoStep("Ra hông phải thân xe, xoay công tắc cắt mát ngược chiều kim đồng hồ về OFF.", src)
                    .Camera(CamIso, CamIsoTarget)
                    .Add(MotionAction.Rotate(IsoKnob, Vector3.forward, 0f, IsoOff, 0.4f, 0.6f))
                    .Highlight(MotionRole.Secondary, IsoBase)
                    .Label(IsoKnob, IsoLabel, "24 V — OFF", MotionRole.Primary, 0.9f)
                    .WithNote("Chỉ tắt cắt mát sau khi khoá điện đã về OFF — không ngắt khi động cơ đang chạy.")
                    .AtLeast(3.4f));
        }
    }
}
