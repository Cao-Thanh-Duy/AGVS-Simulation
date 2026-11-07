using AGVS.Training;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// "Xem hoạt động" — hệ thống đèn F16D (LVS-ANIM-F16D-06, #106). Nguồn: giáo trình VJC-VJAA-M-096 §2.4.1 (cần đa năng
    /// trên trụ lái, tr. 2-10), §2.4.12 (bảng công tắc 11–28, tr. 2-19 – 2-20), §7.1, 7.3 (kiểm tra đèn trước ca).
    /// Thứ tự mỗi demo: thao tác điều khiển (công tắc / cần) → đèn chấp hành sáng → chữ báo trên màn EDM.
    /// Công tắc bập bênh lật quanh X local (quy ước bảng điều khiển F16D); cần trên trụ lái và hướng chiếu đèn khai báo theo
    /// hệ xe rồi đổi sang local bằng <see cref="F16DModel"/> (object F16D giữ rotation của người dựng).
    /// Lưu ý: tất cả hằng dùng trong demo là property (=>), không phải static readonly — khởi tạo field giữa các file partial
    /// không có thứ tự, còn danh sách Entries (file chính) gọi các hàm demo ở đây ngay lúc khởi tạo.
    /// </summary>
    internal static partial class F16DExploreCatalog
    {
        private const string Illustrative = "giá trị minh hoạ";
        private const string SrcPanel = "M-096 §2.4.12, tr. 2-19 – 2-20";
        private const string SrcLever = "M-096 §2.4.1 vị trí 5 (1.1, 1.2), tr. 2-10";
        private const float TurnHz = 1.5f;                      // nhịp xi-nhan / khẩn nguy — giá trị minh hoạ
        private const float SwitchDeg = 12f;                    // góc lật công tắc bập bênh — giá trị minh hoạ

        private const string Edm = "Dash_EDM_Screen";
        private const string Lever = "Dash_ColumnLever_3";      // cần bên trái trụ lái (xi-nhan, nháy pha, gạt mưa; nút đầu cần = còi)
        // cả cụm cần trụ lái (Dash_ColumnLevers, gốc nằm ở trục lái) gạt quanh trục lái khi xi-nhan / nháy pha — không xoay riêng cần 3
        private const string Stalk = "Dash_ColumnLevers";
        private static string[] FrontLamps => new[] { "Light_Front_L", "Light_Front_R" };
        private static string[] TailLamps => new[] { "Light_Rear_L_Tail", "Light_Rear_R_Tail" };
        private static string[] TurnL => new[] { "Light_Front_L_Turn", "Light_Rear_L_Turn" };
        private static string[] TurnR => new[] { "Light_Front_R_Turn", "Light_Rear_R_Turn" };

        // camera (local gốc xe): ghế lái nhìn bảng công tắc / cần trụ lái; ngoài xe trước – trái, sau – trái
        private static Vector3 CamPanel => new(-0.48f, 1.45f, 1.55f);
        private static Vector3 CamPanelTarget => new(-0.27f, 1.05f, 2.02f);
        private static Vector3 CamLever => new(-1.0f, 1.45f, 1.55f);
        private static Vector3 CamLeverTarget => new(-0.85f, 1.2f, 2.03f);
        private static Vector3 CamFront => new(-2.6f, 1.9f, 6.2f);
        private static Vector3 CamFrontTarget => new(0f, 0.75f, 2.4f);
        private static Vector3 CamRear => new(-2.3f, 1.7f, -6.4f);
        private static Vector3 CamRearTarget => new(0f, 0.75f, -2.8f);

        // camera cận cảnh đèn (cho camera phụ PiP hoặc camera chính)
        private static Vector3 CamFrontTurnL => new(-1.6f, 1.15f, 3.9f);
        private static Vector3 CamFrontTurnLTarget => new(-0.75f, 0.8f, 2.45f);
        private static Vector3 CamFrontTurnR => new(1.6f, 1.15f, 3.9f);
        private static Vector3 CamFrontTurnRTarget => new(0.75f, 0.8f, 2.45f);
        private static Vector3 CamRearTurnL => new(-1.05f, 0.75f, -3.85f);
        private static Vector3 CamRearTurnLTarget => new(-0.81f, 0.62f, -2.78f);
        private static Vector3 CamRearTurnR => new(1.05f, 0.75f, -3.85f);
        private static Vector3 CamRearTurnRTarget => new(0.81f, 0.62f, -2.78f);
        // cận cảnh đít xe và đèn hậu / xi-nhan cho camera phụ PiP (chỉ thấy đít xe với đèn)
        private static Vector3 CamRearClose => new(0f, 0.75f, -4.60f);
        private static Vector3 CamRearCloseTarget => new(0f, 0.62f, -2.78f);
        private static Vector3 CamRearHazard => CamRearClose;
        private static Vector3 CamRearHazardTarget => CamRearCloseTarget;

        // màn EDM: tâm (-0,419; 1,08; 2,162), pháp tuyến hướng người lái (-0,031; 0,469; -0,882) — đo từ mô hình
        private static Vector3 EdmNormalV => new(-0.031f, 0.469f, -0.882f);
        private static Vector3 EdmUpV => Vector3.ProjectOnPlane(Vector3.up, EdmNormalV).normalized;
        private static MotionAction EdmText(string text, float delay = 0f) =>
            MotionAction.Display(Edm, F16DModel.LocalPoint(Edm, new Vector3(-0.419f, 1.08f, 2.162f) + EdmUpV * 0.012f),
                F16DModel.LocalDir(Edm, EdmNormalV), F16DModel.LocalDir(Edm, EdmUpV), text, 0f, 0f, 0.05f, delay,
                0.008f / F16DModel.Scale(Edm));

        private static MotionAction Rocker(string sw, float from, float to, float delay = 0.2f) =>
            MotionAction.Rotate(sw, Vector3.right, from, to, 0.2f, delay, note: Illustrative);

        private static MotionAction[] Lamps(string[] names, EmissionMode mode, float duration, float delay, float intensity,
            MotionRole role = MotionRole.Secondary)
        {
            var list = new MotionAction[names.Length];
            for (var i = 0; i < names.Length; i++) list[i] = MotionAction.Lamp(names[i], mode, duration, delay, TurnHz, role, intensity);
            return list;
        }

        private static MotionAction[] Cat(params MotionAction[][] parts)
        {
            var list = new System.Collections.Generic.List<MotionAction>();
            foreach (var p in parts) list.AddRange(p);
            return list.ToArray();
        }

        private static MotionAction[] One(params MotionAction[] a) => a;

        // cần trụ lái: gạt XUỐNG = xi-nhan trái, LÊN = phải (quay quanh trục dọc xe); kéo về người lái = nháy pha (quanh trục đứng)
        private static Color WorkWhite => new Color(1f, 0.97f, 0.9f) * 3f;

        private static Vector3 LeverTurnAxis => F16DModel.LocalDir(Stalk, Vector3.forward);
        private static Vector3 LeverPullAxis => F16DModel.LocalDir(Stalk, Vector3.up);

        /// <summary>Demo 1 — đèn cốt / dừng đỗ, công tắc 11 (3 vị trí: OFF – dừng đỗ – cốt).</summary>
        private static PartDemo LowBeamDemo()
        {
            const string sw = "Dash_Switch_LowBeam";
            return new PartDemo("Đèn dừng đỗ & đèn cốt (công tắc 11)", "M-096 mục 2.4.12 vị trí 11 (tr. 2-19); mục 7.3",
                new DemoStep("Bật công tắc 11 sang nấc 1 — đèn dừng đỗ.", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Rocker(sw, 0f, SwitchDeg))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 11: DỪNG ĐỖ"),
                new DemoStep("Đèn trước sáng yếu (dừng đỗ), đèn hậu đỏ sáng; màn EDM báo đèn đang bật.", SrcPanel)
                    .Camera(CamFront, CamFrontTarget)
                    .Add(Cat(Lamps(FrontLamps, EmissionMode.On, 0.2f, 0.2f, 0.8f, MotionRole.Primary), Lamps(TailLamps, EmissionMode.On, 0.2f, 0.2f, 1.2f),
                        One(EdmText("<color=#7CFC9A>ĐÈN DỪNG ĐỖ</color>", 0.2f))))
                    .Label("Light_Front_L", new Vector3(-0.25f, 0.25f, 0.2f), "Đèn dừng đỗ: SÁNG")
                    .AtLeast(2.5f),
                new DemoStep("Gạt tiếp công tắc 11 sang nấc 2 — đèn cốt.", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Rocker(sw, SwitchDeg, SwitchDeg * 2f))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 11: CỐT"),
                new DemoStep("Đèn cốt trắng chiếu xuống mặt sân gần trước xe.", SrcPanel)
                    .Camera(CamFront, CamFrontTarget)
                    .Add(Cat(Lamps(FrontLamps, EmissionMode.On, 0.2f, 0.2f, 2.2f, MotionRole.Primary),
                        One(MotionAction.Effect("Light_Front_L", F16DDemoAssets.LowBeam("Light_Front_L"), 3f, 0.2f),
                            MotionAction.Effect("Light_Front_R", F16DDemoAssets.LowBeam("Light_Front_R"), 3f, 0.2f),
                            EdmText("<color=#7CFC9A>ĐÈN CỐT</color>", 0.2f))))
                    .Label("Light_Front_L", new Vector3(-0.25f, 0.25f, 0.2f), "Đèn cốt: SÁNG")
                    .WithNote("Ban đêm bật đèn cốt và đèn nhận biết trước khi di chuyển trên sân đỗ.")
                    .AtLeast(3.4f),
                new DemoStep("Trả công tắc 11 về OFF — tắt đèn.", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Cat(One(Rocker(sw, SwitchDeg * 2f, 0f)), Lamps(FrontLamps, EmissionMode.Off, 0.2f, 0.3f, 1f, MotionRole.Primary),
                        Lamps(TailLamps, EmissionMode.Off, 0.2f, 0.3f, 1f)))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 11: OFF"))
                .WithNote("Góc lật công tắc (~12° mỗi nấc), độ sáng, tầm chiếu là giá trị minh hoạ. Mô hình F16D có 1 bóng tròn mỗi bên cho dừng đỗ / cốt / pha.");
        }

        /// <summary>Demo 2 — đèn pha (công tắc 14) + nháy pha bằng cần trên trụ lái (1.2).</summary>
        private static PartDemo HighBeamDemo()
        {
            const string sw = "Dash_Switch_Headlight";
            return new PartDemo("Đèn pha (công tắc 14) & nháy pha", "M-096 mục 2.4.12 vị trí 14 (tr. 2-19); 2.4.1 vị trí 1.2 (tr. 2-10)",
                new DemoStep("Bấm công tắc đèn pha (14).", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Rocker(sw, 0f, SwitchDeg))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 14: BẬT"),
                new DemoStep("Đèn pha sáng xa; màn EDM báo đèn pha.", SrcPanel)
                    .Camera(CamFront, CamFrontTarget)
                    .Add(Cat(Lamps(FrontLamps, EmissionMode.On, 0.2f, 0.2f, 3.2f, MotionRole.Primary),
                        One(MotionAction.Effect("Light_Front_L", F16DDemoAssets.HighBeam("Light_Front_L"), 3f, 0.2f),
                            MotionAction.Effect("Light_Front_R", F16DDemoAssets.HighBeam("Light_Front_R"), 3f, 0.2f),
                            EdmText("<color=#5AA9FF>ĐÈN PHA</color>", 0.2f))))
                    .Label("Light_Front_L", new Vector3(-0.25f, 0.25f, 0.2f), "Đèn pha: SÁNG")
                    .AtLeast(3.4f),
                new DemoStep("Tắt công tắc 14.", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Cat(One(Rocker(sw, SwitchDeg, 0f)), Lamps(FrontLamps, EmissionMode.Off, 0.2f, 0.3f, 1f, MotionRole.Primary)))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 14: TẮT"),
                new DemoStep("Kéo cần trên trụ lái về phía người lái — đèn pha nháy 2 lần, thả tay cần tự về.", SrcLever)
                    .Camera(CamLever, CamLeverTarget)
                    .Add(Cat(One(MotionAction.Rotate(Stalk, LeverPullAxis, 0f, -8f, 0.2f, 0.2f, note: Illustrative),
                            MotionAction.Rotate(Stalk, LeverPullAxis, -8f, 0f, 0.2f, 1.6f).NoArrow()),
                        Lamps(FrontLamps, EmissionMode.Blink, 1.33f, 0.3f, 3.2f)))
                    .Label(Lever, new Vector3(-0.05f, 0.06f, 0f), "Kéo cần: NHÁY PHA")
                    .WithNote("Nháy pha để cảnh báo người / phương tiện phía trước.")
                    .AtLeast(2.2f))
                .WithNote("Góc kéo cần (~8°), nhịp nháy và tầm chiếu đèn pha là giá trị minh hoạ.");
        }

        /// <summary>Demo 3 — xi-nhan trái / phải bằng cần trên trụ lái (1.1).</summary>
        private static PartDemo TurnSignalDemo()
        {
            const float beats = 4f / TurnHz;
            return new PartDemo("Xi-nhan trái / phải (cần trên trụ lái)", "M-096 mục 2.4.1 vị trí 5 — 1.1 (tr. 2-10)",
                new DemoStep("Gạt cần xuống — xi-nhan TRÁI trước + sau nháy, EDM báo rẽ trái.", SrcLever)
                    .Camera(CamLever, CamLeverTarget)
                    .Add(Cat(One(MotionAction.Rotate(Stalk, LeverTurnAxis, 0f, 10f, 0.2f, 0.2f, note: Illustrative)),
                        Lamps(TurnL, EmissionMode.Blink, beats, 0.4f, 2.5f), One(EdmText("<color=#7CFC9A>← XI-NHAN TRÁI</color>", 0.4f))))
                    .Label(Lever, new Vector3(-0.05f, 0.06f, 0f), "Cần: XUỐNG"),
                new DemoStep("Xi-nhan trái nháy ở đầu và đuôi xe.", SrcLever)
                    .Camera(CamFront, CamFrontTarget)
                    .Inset(CamRearClose, CamRearCloseTarget, "ĐUÔI XE — xi-nhan trái")
                    .Add(Lamps(TurnL, EmissionMode.Blink, beats, 0f, 2.5f, MotionRole.Primary))
                    .Label("Light_Front_L_Turn", new Vector3(-0.2f, 0.25f, 0.2f), "Xi-nhan TRÁI: nháy")
                    .WithNote("Báo rẽ trước khi chuyển hướng."),
                new DemoStep("Trả cần về giữa — tắt xi-nhan; gạt cần lên — xi-nhan PHẢI nháy.", SrcLever)
                    .Camera(CamLever, CamLeverTarget)
                    .Add(Cat(One(MotionAction.Rotate(Stalk, LeverTurnAxis, 10f, 0f, 0.2f, 0.1f).NoArrow(),
                            MotionAction.Rotate(Stalk, LeverTurnAxis, 0f, -10f, 0.2f, 0.6f, note: Illustrative)),
                        Lamps(TurnL, EmissionMode.Off, 0.1f, 0.1f, 1f),
                        Lamps(TurnR, EmissionMode.Blink, beats, 0.8f, 2.5f), One(EdmText("<color=#7CFC9A>XI-NHAN PHẢI →</color>", 0.8f))))
                    .Label(Lever, new Vector3(-0.05f, 0.06f, 0f), "Cần: LÊN"),
                new DemoStep("Xi-nhan phải nháy ở đầu và đuôi xe.", SrcLever)
                    .Camera(CamFront, CamFrontTarget)
                    .Inset(CamRearClose, CamRearCloseTarget, "ĐUÔI XE — xi-nhan phải")
                    .Add(Lamps(TurnR, EmissionMode.Blink, beats, 0f, 2.5f, MotionRole.Primary))
                    .Label("Light_Front_R_Turn", new Vector3(0.2f, 0.25f, 0.2f), "Xi-nhan PHẢI: nháy"),
                new DemoStep("Trả cần về giữa — tắt xi-nhan.", SrcLever)
                    .Camera(CamLever, CamLeverTarget)
                    .Add(Cat(One(MotionAction.Rotate(Stalk, LeverTurnAxis, -10f, 0f, 0.2f, 0.1f).NoArrow()),
                        Lamps(TurnR, EmissionMode.Off, 0.1f, 0.1f, 1f)))
                    .AtLeast(1f))
                .WithNote("Nhịp nháy 1,5 Hz, góc gạt cần ~10° và chiều gạt (xuống = trái) là giá trị minh hoạ.");
        }

        /// <summary>Demo 4 — khẩn nguy (công tắc 12): mọi xi-nhan nháy cùng nhịp.</summary>
        private static PartDemo HazardDemo()
        {
            const string sw = "Dash_Switch_Hazard";
            const float beats = 6f / TurnHz;
            return new PartDemo("Đèn khẩn nguy (công tắc 12)", "M-096 mục 2.4.12 vị trí 12 (tr. 2-19)",
                new DemoStep("Bấm công tắc khẩn nguy (12).", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Cat(One(Rocker(sw, 0f, SwitchDeg)), One(EdmText("<color=#FFB040>← KHẨN NGUY →</color>", 0.4f))))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 12: BẬT"),
                new DemoStep("Tất cả xi-nhan trước, sau nháy cùng nhịp.", SrcPanel)
                    .Camera(CamFront, CamFrontTarget)
                    .Inset(CamRearClose, CamRearCloseTarget, "ĐUÔI XE — khẩn nguy")
                    .Add(Cat(Lamps(TurnL, EmissionMode.Blink, beats, 0.1f, 2.5f, MotionRole.Primary), Lamps(TurnR, EmissionMode.Blink, beats, 0.1f, 2.5f, MotionRole.Primary)))
                    .Label("Light_Front_L_Turn", new Vector3(-0.2f, 0.25f, 0.2f), "Khẩn nguy: NHÁY")
                    .WithNote("Dùng khi dừng khẩn / sự cố trên sân đỗ."),
                new DemoStep("Tắt khẩn nguy.", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Cat(One(Rocker(sw, SwitchDeg, 0f)), Lamps(TurnL, EmissionMode.Off, 0.1f, 0.1f, 1f), Lamps(TurnR, EmissionMode.Off, 0.1f, 0.1f, 1f)))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 12: TẮT"))
                .WithNote("Nhịp nháy 1,5 Hz, góc lật công tắc ~12° là giá trị minh hoạ.");
        }

        /// <summary>Demo 5 — đèn nhận biết (công tắc 13): gương trong chóa quay, chóa sáng cam, vệt sáng quét quanh xe.</summary>
        private static PartDemo BeaconDemo()
        {
            const string sw = "Dash_Switch_Beacon", dome = "TopFront Light.003", refl = "Light_Beacon_Reflector";
            const float run = 4.5f;
            return new PartDemo("Đèn nhận biết (công tắc 13)", "M-096 mục 2.4.12 vị trí 13 (tr. 2-19); mục 7.1, 7.3",
                new DemoStep("Bấm công tắc đèn nhận biết (13).", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Rocker(sw, 0f, SwitchDeg))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 13: BẬT"),
                new DemoStep("Đèn trên nóc quay, sáng cam, ánh sáng quét quanh xe.", SrcPanel)
                    .Camera(new Vector3(-3.4f, 3.8f, 4.6f), new Vector3(0f, 1.9f, 1.4f))
                    .Add(MotionAction.Spin(refl, F16DModel.LocalDir(refl, Vector3.up), 450f, run, 0.2f, note: Illustrative),
                        MotionAction.Lamp(dome, EmissionMode.On, 0.2f, 0.2f, TurnHz, MotionRole.Secondary, 2.5f),
                        MotionAction.Lamp(refl, EmissionMode.On, 0.2f, 0.2f, TurnHz, MotionRole.Primary, 2f),
                        MotionAction.Effect(refl, F16DDemoAssets.BeaconSweep(refl), run, 0.2f))
                    .Label(dome, new Vector3(0f, 0.3f, 0f), "Đèn nhận biết: QUAY")
                    .WithNote("Bật suốt thời gian xe hoạt động trên sân đỗ (M-096 §7.1, 7.3)."),
                new DemoStep("Tắt đèn nhận biết.", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Rocker(sw, SwitchDeg, 0f),
                        MotionAction.Lamp(dome, EmissionMode.Off, 0.2f, 0f, TurnHz, MotionRole.Secondary),
                        MotionAction.Lamp(refl, EmissionMode.Off, 0.2f, 0f, TurnHz, MotionRole.Primary))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 13: TẮT"))
                .WithNote("Tốc độ quay (~1 vòng / 0,8 s) và độ sáng là giá trị minh hoạ.");
        }

        /// <summary>Demo 6 — đèn làm việc (15) + đèn chiếu sáng chốt kéo (16).</summary>
        private static PartDemo WorkLightDemo()
        {
            const string work = "Dash_Switch_WorkLight", hitch = "Dash_Switch_HitchLight";
            const string mid = "Small Circle Light Middle.001", front = "Small Circle Light Front.001", back = "Small Circle Light Back.001";
            return new PartDemo("Đèn làm việc (15) & đèn chiếu sáng chốt kéo (16)", "M-096 mục 2.4.12 vị trí 15, 16 (tr. 2-19)",
                new DemoStep("Bấm công tắc đèn làm việc (15).", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Rocker(work, 0f, SwitchDeg))
                    .Label(work, new Vector3(0f, 0.06f, 0f), "Công tắc 15: BẬT"),
                new DemoStep("Đèn làm việc trên nóc đuôi xe sáng, chiếu khu vực phía sau.", SrcPanel)
                    .Camera(new Vector3(-2.2f, 2.6f, -5.6f), new Vector3(0.2f, 1.0f, -2.4f))
                    .Add(MotionAction.Light(mid, EmissionMode.On, WorkWhite, 0.2f, TurnHz, 0.2f, MotionRole.Primary),
                        MotionAction.Effect(mid, F16DDemoAssets.WorkLight(mid, new Vector3(0f, -0.5f, -1f)), 2.6f, 0.2f))
                    .Label(mid, new Vector3(0.15f, 0.25f, -0.1f), "Đèn làm việc: SÁNG")
                    .AtLeast(2.6f),
                new DemoStep("Bấm công tắc đèn chiếu sáng chốt kéo (16).", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Rocker(hitch, 0f, SwitchDeg))
                    .Label(hitch, new Vector3(0f, 0.06f, 0f), "Công tắc 16: BẬT"),
                new DemoStep("Đèn cạnh móc kéo sau rồi móc kéo trước sáng, chiếu vào chốt kéo.", SrcPanel)
                    .Camera(new Vector3(-1.4f, 1.3f, -4.7f), new Vector3(0.15f, 0.55f, -2.9f))
                    .Add(MotionAction.Light(back, EmissionMode.On, WorkWhite, 0.2f, TurnHz, 0.2f, MotionRole.Primary),
                        MotionAction.Effect(back, F16DDemoAssets.WorkLight(back, new Vector3(-0.3f, -0.7f, -0.65f)), 2.4f, 0.2f),
                        MotionAction.Light(front, EmissionMode.On, WorkWhite, 0.2f, TurnHz, 1.2f, MotionRole.Primary),
                        MotionAction.Effect(front, F16DDemoAssets.WorkLight(front, new Vector3(-0.1f, -0.6f, 0.8f)), 1.4f, 1.2f))
                    .Label(back, new Vector3(0.15f, 0.2f, -0.15f), "Đèn chốt kéo: SÁNG")
                    .WithNote("Dùng khi đấu nối cần kéo ban đêm.")
                    .AtLeast(2.6f),
                new DemoStep("Tắt công tắc 15 và 16.", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Rocker(work, SwitchDeg, 0f), Rocker(hitch, SwitchDeg, 0f, 0.4f),
                        MotionAction.Light(mid, EmissionMode.Off, Color.black, 0.2f, TurnHz, 0f, MotionRole.Primary),
                        MotionAction.Light(back, EmissionMode.Off, Color.black, 0.2f, TurnHz, 0f, MotionRole.Primary),
                        MotionAction.Light(front, EmissionMode.Off, Color.black, 0.2f, TurnHz, 0f, MotionRole.Primary))
                    .Label(work, new Vector3(0f, 0.06f, 0f), "Công tắc 15, 16: TẮT"))
                .WithNote("Công tắc 16 là object mới (Dash_Switch_HitchLight) đặt vào ô trống hàng trên; hướng chiếu, độ sáng là giá trị minh hoạ.");
        }

        /// <summary>Demo 7 — đèn chống mù sau (công tắc 23).</summary>
        private static PartDemo RearFogDemo()
        {
            const string sw = "Dash_Switch_RearFog", fog = "Light_Rear_Fog";
            return new PartDemo("Đèn chống mù sau (công tắc 23)", "M-096 mục 2.4.12 vị trí 23 (tr. 2-20)",
                new DemoStep("Bấm công tắc đèn chống mù sau (23).", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Rocker(sw, 0f, SwitchDeg))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 23: BẬT"),
                new DemoStep("Đèn đỏ chống mù sau sáng mạnh.", SrcPanel)
                    .Camera(CamRear, CamRearTarget)
                    .Add(MotionAction.Lamp(fog, EmissionMode.On, 0.2f, 0.2f, TurnHz, MotionRole.Primary, 4f),
                        EdmText("<color=#FF6060>ĐÈN CHỐNG MÙ SAU</color>", 0.2f))
                    .Label(fog, new Vector3(-0.15f, 0.25f, -0.2f), "Chống mù sau: SÁNG")
                    .WithNote("Bật khi sương mù / tầm nhìn kém (kịch bản FOG).")
                    .AtLeast(2.6f),
                new DemoStep("Tắt công tắc 23.", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Rocker(sw, SwitchDeg, 0f), MotionAction.Lamp(fog, EmissionMode.Off, 0.2f, 0.1f, TurnHz, MotionRole.Primary))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 23: TẮT"))
                .WithNote("Đèn chống mù sau (Light_Rear_Fog) và công tắc 23 là object mới; vị trí, độ sáng là giá trị minh hoạ.");
        }
    }
}
