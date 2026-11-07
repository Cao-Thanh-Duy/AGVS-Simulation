using AGVS.Training;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// "Xem hoạt động" — gạt mưa, rửa kính, còi F16D (LVS-ANIM-F16D-07, #107). Nguồn: M-096 §2.4.1 vị trí 5 (tr. 2-10: cần
    /// đa năng trái trụ lái — 1.3 còi, 1.4 gạt mưa, 1.5 rửa kính), §2.4.12 vị trí 24 (gạt nước kính sau, tr. 2-20), §7.1, 7.3.
    /// Cần trái trụ lái = Dash_ColumnLever_3 (nút đầu cần Dash_ColumnLever_3_Button = còi): gạt mưa = xoay vòng núm quanh trục
    /// cần, rửa kính = đẩy cần về phía trụ lái (ảnh M-096 tr. 2-10). Hai cần gạt trước "Wiper L/R" xoay quanh pháp tuyến kính
    /// trước (0; 0,373; 0,928) — đo từ mô hình; gạt kính sau mới (Wiper_Rear_Arm) quay quanh trục dọc xe.
    /// </summary>
    internal static partial class F16DExploreCatalog
    {
        private const float FrontSweep = 80f;                   // cung quét gạt trước — giá trị minh hoạ (đo theo kính trước)
        private const float RearSweep = 160f;                   // cung quét gạt sau (cần giữa mép dưới kính sau) — minh hoạ
        private static Vector3 FrontGlassNormal => new(0f, 0.373f, 0.928f);
        // trục dọc cần trái trụ lái (từ gốc ở trụ lái ra đầu cần), đo từ mô hình
        private static Vector3 LeverLongV => new Vector3(-0.97f, 0.19f, -0.2f).normalized;
        private static Vector3 CamWindshield => new(-1.3f, 2.3f, 5.0f);
        private static Vector3 CamWindshieldTarget => new(-0.2f, 1.3f, 2.3f);
        private static Vector3 CamRearGlass => new(1.1f, 2.6f, -0.9f);
        private static Vector3 CamRearGlassTarget => new(0f, 1.75f, 1.18f);

        /// <summary>Hai cần gạt trước quét đi – về <paramref name="beats"/> nhịp, mỗi nhịp <paramref name="beat"/> giây.</summary>
        private static MotionAction[] FrontWipe(int beats, float beat, float delay)
        {
            var list = new System.Collections.Generic.List<MotionAction>();
            foreach (var w in new[] { "Wiper L", "Wiper R" })
            {
                var axis = F16DModel.LocalDir(w, FrontGlassNormal);
                for (var i = 0; i < beats; i++)
                {
                    var t = delay + i * beat;
                    list.Add(MotionAction.Rotate(w, axis, 0f, FrontSweep, beat / 2f, t, note: Illustrative));
                    list.Add(MotionAction.Rotate(w, axis, FrontSweep, 0f, beat / 2f, t + beat / 2f).NoArrow());
                }
            }
            return list.ToArray();
        }

        private static MotionAction LeverTwist(float from, float to, float delay = 0.2f) =>
            MotionAction.Rotate(Lever, F16DModel.LocalDir(Lever, LeverLongV), from, to, 0.25f, delay, note: Illustrative);

        /// <summary>Demo 1 — gạt mưa trước: nấc chậm (1 nhịp / 1,4 s) rồi nấc nhanh (1 nhịp / 0,8 s), tắt về nghỉ.</summary>
        private static PartDemo FrontWiperDemo()
        {
            return new PartDemo("Gạt mưa kính trước (cần trái trụ lái)", "M-096 mục 2.4.1 vị trí 5 — 1.4 (tr. 2-10); 7.3",
                new DemoStep("Xoay núm cần trái trụ lái sang nấc gạt chậm.", SrcLever)
                    .Camera(CamLever, CamLeverTarget)
                    .Add(LeverTwist(0f, 20f))
                    .Label(Lever, new Vector3(-0.05f, 0.06f, 0f), "Gạt mưa: CHẬM"),
                new DemoStep("Hai cần gạt quét kính trước — chậm, ~1,4 giây một nhịp.", SrcLever)
                    .Camera(CamWindshield, CamWindshieldTarget)
                    .Add(FrontWipe(2, 1.4f, 0.1f))
                    .Label("Wiper L", new Vector3(0.3f, 0.25f, 0.1f), "Gạt chậm: 2 nhịp"),
                new DemoStep("Xoay tiếp sang nấc nhanh.", SrcLever)
                    .Camera(CamLever, CamLeverTarget)
                    .Add(LeverTwist(20f, 40f))
                    .Label(Lever, new Vector3(-0.05f, 0.06f, 0f), "Gạt mưa: NHANH"),
                new DemoStep("Cần gạt quét nhanh hơn — ~0,8 giây một nhịp.", SrcLever)
                    .Camera(CamWindshield, CamWindshieldTarget)
                    .Add(FrontWipe(2, 0.8f, 0.1f))
                    .Label("Wiper L", new Vector3(0.3f, 0.25f, 0.1f), "Gạt nhanh: 2 nhịp"),
                new DemoStep("Xoay núm về OFF — cần gạt dừng ở vị trí nghỉ sát mép dưới kính.", SrcLever)
                    .Camera(CamLever, CamLeverTarget)
                    .Add(LeverTwist(40f, 0f, 0.1f))
                    .Label(Lever, new Vector3(-0.05f, 0.06f, 0f), "Gạt mưa: TẮT")
                    .AtLeast(1.2f))
                .WithNote("Góc xoay núm (~20° mỗi nấc), cung quét ~80° và nhịp gạt là giá trị minh hoạ.");
        }

        /// <summary>Demo 2 — rửa kính: đẩy cần (giữ ~1 s) → 2 tia nước lên kính → gạt tự quét 2 nhịp.</summary>
        private static PartDemo WasherDemo()
        {
            var push = F16DModel.LocalDir(Lever, -LeverLongV);
            return new PartDemo("Rửa kính trước (cần trái trụ lái)", "M-096 mục 2.4.1 vị trí 5 — 1.5 (tr. 2-10); 7.1",
                new DemoStep("Đẩy cần trái trụ lái về phía trụ lái và giữ ~1 giây.", SrcLever)
                    .Camera(CamLever, CamLeverTarget)
                    .Add(MotionAction.Translate(Lever, push, 0f, 0.006f, 0.2f, 0.2f, note: Illustrative),
                        MotionAction.Translate(Lever, push, 0.006f, 0f, 0.2f, 1.4f).NoArrow())
                    .Label(Lever, new Vector3(-0.05f, 0.06f, 0f), "Rửa kính: GIỮ")
                    .AtLeast(1.8f),
                new DemoStep("Hai vòi dưới chân kính phun nước lên kính; cần gạt tự quét 2 nhịp.", SrcLever)
                    .Camera(CamWindshield, CamWindshieldTarget)
                    .Add(Cat(One(MotionAction.Effect("Body_Washer_Nozzle_L", F16DDemoAssets.WasherJet(), 1.4f, 0.1f),
                            MotionAction.Effect("Body_Washer_Nozzle_R", F16DDemoAssets.WasherJet(), 1.4f, 0.1f),
                            MotionAction.Rotate("Body_Washer_Nozzle_L", Vector3.right, 0f, 0f, 0.1f, 0f, MotionRole.Secondary).NoArrow(),
                            MotionAction.Rotate("Body_Washer_Nozzle_R", Vector3.right, 0f, 0f, 0.1f, 0f, MotionRole.Secondary).NoArrow()),
                        FrontWipe(2, 1.2f, 0.6f)))
                    .Label("Body_Washer_Nozzle_L", new Vector3(-0.15f, 0.15f, 0.2f), "Vòi phun nước", MotionRole.Secondary)
                    .WithNote("Kiểm tra bình nước rửa kính trước ca.")
                    .AtLeast(3.2f))
                .WithNote("Thời gian phun, hành trình đẩy cần (~6 mm) và nhịp gạt là giá trị minh hoạ.");
        }

        /// <summary>Demo 3 — gạt kính sau (công tắc 24): cần gạt sau quét 3 nhịp.</summary>
        private static PartDemo RearWiperDemo()
        {
            const string sw = "Dash_Switch_RearWiper", arm = "Wiper_Rear_Arm";
            var axis = F16DModel.LocalDir(arm, Vector3.forward);
            var wipes = new System.Collections.Generic.List<MotionAction>();
            for (var i = 0; i < 3; i++)
            {
                wipes.Add(MotionAction.Rotate(arm, axis, 0f, RearSweep, 0.7f, 0.2f + i * 1.4f, note: Illustrative));
                wipes.Add(MotionAction.Rotate(arm, axis, RearSweep, 0f, 0.7f, 0.9f + i * 1.4f).NoArrow());
            }
            return new PartDemo("Gạt kính sau cabin (công tắc 24)", "M-096 mục 2.4.12 vị trí 24 (tr. 2-20)",
                new DemoStep("Bấm công tắc gạt nước kính sau (24).", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Rocker(sw, 0f, SwitchDeg))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 24: BẬT"),
                new DemoStep("Cần gạt kính sau cabin quét đi – về 3 nhịp.", SrcPanel)
                    .Camera(CamRearGlass, CamRearGlassTarget)
                    .Add(wipes.ToArray())
                    .Label(arm, new Vector3(0.1f, 0.2f, -0.1f), "Gạt kính sau: 3 nhịp")
                    .WithNote("Giữ kính sau sạch để quan sát cần kéo và tàu bay khi đẩy lùi."),
                new DemoStep("Tắt công tắc 24 — cần gạt về vị trí nghỉ.", SrcPanel)
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(Rocker(sw, SwitchDeg, 0f))
                    .Label(sw, new Vector3(0f, 0.06f, 0f), "Công tắc 24: TẮT"))
                .WithNote("Cần gạt kính sau là object mới (mô hình chưa có); cung quét ~160°, nhịp 1,4 s là giá trị minh hoạ.");
        }

        /// <summary>Demo 4 — còi: ấn nút đầu cần trái trụ lái → sóng âm toả ra từ còi ở đầu xe.</summary>
        private static PartDemo HornDemo()
        {
            const string btn = "Dash_ColumnLever_3_Button";
            var press = F16DModel.LocalDir(btn, -LeverLongV);
            return new PartDemo("Còi (nút đầu cần trái trụ lái)", "M-096 mục 2.4.1 vị trí 5 — 1.3 (tr. 2-10); 7.1, 7.3",
                new DemoStep("Ấn nút còi ở đầu cần trái trụ lái.", SrcLever)
                    .Camera(CamLever, CamLeverTarget)
                    .Add(MotionAction.Translate(btn, press, 0f, 0.003f, 0.1f, 0.2f, note: Illustrative),
                        MotionAction.Translate(btn, press, 0.003f, 0f, 0.1f, 1.2f).NoArrow())
                    .Label(btn, new Vector3(-0.05f, 0.05f, 0f), "Còi: ẤN")
                    .AtLeast(1.4f),
                new DemoStep("Còi kêu ở đầu xe.", SrcLever)
                    .Camera(CamFront, CamFrontTarget)
                    .Add(MotionAction.Effect("Body_Horn", F16DDemoAssets.HornWaves(), 1.6f, 0.1f))
                    .Label("Body_Horn", new Vector3(0f, 0.35f, 0.2f), "Còi: KÊU", MotionRole.Secondary)
                    .WithNote("Dùng còi để cảnh báo người / phương tiện. (Chưa có âm thanh — sẽ gắn khi có bộ âm thanh UI.)")
                    .AtLeast(2f))
                .WithNote("Vị trí còi (sau mặt nạ trước) và hành trình nút (~3 mm) là giá trị minh hoạ.");
        }
    }
}
