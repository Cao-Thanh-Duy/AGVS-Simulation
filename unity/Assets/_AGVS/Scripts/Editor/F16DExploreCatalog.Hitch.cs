using AGVS.Training;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// "Xem hoạt động" — móc kéo trước / sau F16D + nối cần kéo đẩy (LVS-ANIM-F16D-08, #108). Nguồn: M-096 §2.3.2.3 (tr. 2-4:
    /// móc một tầng, chốt trụ đứng có tay nắm, giữ bằng xích), §8.3.2 (xe tiếp cận vòng móc cần kéo: nhân viên thông thoại nâng
    /// vòng móc ngang chốt, xe tiến / lùi rất chậm &lt; 5 km/h cho vòng móc lọt vào, cài chốt và khoá), §8.4 (tháo).
    /// Móc F16D có 3 tấm (2 họng); vòng móc cần kéo (cao ≈ 0,55 m) vào họng trên → chốt phải nhấc ~0,26 m mới hở họng trên
    /// (đo từ mô hình; issue ghi ~120 mm chỉ hở họng dưới). Bản mờ cần kéo gắn vào gốc xe (hệ xe), trượt bằng DemoSlideIn.
    /// </summary>
    internal static partial class F16DExploreCatalog
    {
        private const string SrcHitch = "M-096 §8.3.2, tr. 8-19; §2.3.2.3, tr. 2-4";
        private const float PinLift = 0.26f;                     // nhấc chốt hở họng trên — giá trị minh hoạ (đo từ mô hình)
        private const string VehicleRoot = "F16D";

        private static PartDemo HitchDemo(bool rear)
        {
            var pin = rear ? "Rear Tow Hook Lock" : "Front Tow Hook Lock";
            var hook = rear ? "Rear Tow Hook" : "Front Tow Hook";
            var lamp = rear ? "Small Circle Light Back.001" : "Small Circle Light Front.001";
            var outward = rear ? new Vector3(0f, 0f, -1f) : new Vector3(0f, 0f, 1f);
            // tâm vòng móc = trục chốt, ngang giữa họng trên (sau 0,565 m, trước 0,534 m — đo từ mô hình)
            var eye = rear ? new Vector3(0f, 0.565f, -2.925f) : new Vector3(-0.237f, 0.534f, 2.783f);
            var side = rear ? "sau" : "trước";
            var tag = rear ? "Rear" : "Front";
            var cam = rear ? new Vector3(-1.3f, 1.35f, -4.6f) : new Vector3(-1.4f, 1.3f, 4.6f);
            var camTarget = eye + new Vector3(0f, -0.05f, 0f);
            var pinAxis = F16DModel.LocalDir(pin, Vector3.up);
            var lampDir = rear ? new Vector3(-0.3f, -0.7f, -0.65f) : new Vector3(-0.1f, -0.6f, 0.8f);
            var approach = rear ? "lùi" : "tiến tới";

            return new PartDemo($"Nối cần kéo đẩy vào móc {side}", "M-096 mục 8.3.2 (tr. 8-19); 2.3.2.3 (tr. 2-4); 8.4",
                new DemoStep("Xe đã dừng hẳn, cần số N, phanh tay ON.", "M-096 §2.5.5, tr. 2-22")
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(MotionAction.Rotate("Dash_GearSelector", Vector3.right, 0f, 0f, 0.1f, 0f, MotionRole.Secondary).NoArrow(),
                        MotionAction.Rotate("Dash_Knob_ParkBrake", Vector3.right, 0f, 0f, 0.1f, 0f, MotionRole.Secondary).NoArrow())
                    .Label("Dash_GearSelector", new Vector3(0f, 0.08f, 0f), "Số N · phanh tay ON", MotionRole.Secondary)
                    .WithNote("Không ai đứng giữa xe và cần kéo khi xe di chuyển.")
                    .AtLeast(2f),
                new DemoStep("Ban đêm: bật đèn chiếu sáng chốt kéo (công tắc 16).", SrcPanel)
                    .Camera(cam, camTarget)
                    .Add(Rocker("Dash_Switch_HitchLight", 0f, SwitchDeg, 0f),
                        MotionAction.Light(lamp, EmissionMode.On, WorkWhite, 0.2f, TurnHz, 0.2f, MotionRole.Secondary),
                        MotionAction.Effect(lamp, F16DDemoAssets.WorkLight(lamp, lampDir), 9f, 0.2f))
                    .Label(lamp, new Vector3(0.12f, 0.2f, 0f), "Đèn chốt kéo: SÁNG", MotionRole.Secondary),
                new DemoStep("Rút chốt kéo lên khỏi họng móc.", SrcHitch)
                    .Camera(cam, camTarget)
                    .Add(MotionAction.Translate(pin, pinAxis, 0f, PinLift, 0.6f, 0.2f, note: Illustrative))
                    .Label(pin, new Vector3(0f, 0.45f, 0f), "Chốt: RÚT LÊN"),
                new DemoStep($"Nhân viên thông thoại nâng vòng móc cần kéo ngang chốt; xe {approach} rất chậm (< 5 km/h) cho vòng móc lọt vào họng móc.", SrcHitch)
                    .Camera(cam, camTarget)
                    .Add(MotionAction.Effect(VehicleRoot, F16DDemoAssets.TowbarGhost($"PF_VFX_F16D_TowbarGhost_{tag}_Slide", eye, outward, outward * 0.7f, 1.4f, 0f), 2.2f, 0f),
                        MotionAction.Rotate(hook, Vector3.right, 0f, 0f, 0.1f, 0f, MotionRole.Secondary).NoArrow())
                    .Label(hook, new Vector3(0f, 0.3f, 0f), "Vòng móc vào họng", MotionRole.Secondary)
                    .AtLeast(2.2f),
                new DemoStep("Cắm chốt xuống hết, khoá lại; lắc nhẹ cần kéo để kiểm tra.", SrcHitch)
                    .Camera(cam, camTarget)
                    .Add(MotionAction.Translate(pin, pinAxis, PinLift, 0f, 0.6f, 0.1f).NoArrow(),
                        MotionAction.Effect(VehicleRoot, F16DDemoAssets.TowbarGhost($"PF_VFX_F16D_TowbarGhost_{tag}_Engaged", eye, outward, Vector3.zero, 0.6f, 0.012f), 2.4f, 0f))
                    .Label(pin, new Vector3(0f, 0.35f, 0f), "Đã khoá")
                    .WithNote("Chỉ di chuyển khi chốt đã cắm hết và khoá.")
                    .AtLeast(2.4f),
                new DemoStep("Tháo: làm ngược lại — tháo cần kéo khỏi xe trước, rồi mới tháo khỏi tàu bay (tàu bay đã đỗ, chèn bánh, gài phanh).", "M-096 §8.4, tr. 8-19 – 8-20")
                    .Camera(cam, camTarget)
                    .Add(Rocker("Dash_Switch_HitchLight", SwitchDeg, 0f, 0.6f),
                        MotionAction.Light(lamp, EmissionMode.Off, Color.black, 0.2f, TurnHz, 0.6f, MotionRole.Secondary))
                    .WithNote("Không đứng giữa xe và cần kéo khi tháo.")
                    .AtLeast(2.2f))
                .WithNote("Độ nhấc chốt (0,26 m), tốc độ trượt vào của bản mờ cần kéo, độ lắc là giá trị minh hoạ.");
        }

        private static PartDemo RearHitchDemo() => HitchDemo(true);
        private static PartDemo FrontHitchDemo() => HitchDemo(false);

        /// <summary>Demo ngắn: chỉ rút – cắm chốt (móc trước / sau).</summary>
        private static PartDemo PinOnlyDemo(bool rear)
        {
            var pin = rear ? "Rear Tow Hook Lock" : "Front Tow Hook Lock";
            var eye = rear ? new Vector3(0f, 0.565f, -2.925f) : new Vector3(-0.237f, 0.534f, 2.783f);
            var cam = rear ? new Vector3(-1.3f, 1.35f, -4.6f) : new Vector3(-1.4f, 1.3f, 4.6f);
            var axis = F16DModel.LocalDir(pin, Vector3.up);
            return new PartDemo($"Rút – cắm chốt kéo {(rear ? "sau" : "trước")}", "M-096 mục 2.3.2.3 (tr. 2-4); 8.3.2",
                new DemoStep("Rút chốt kéo lên (chốt nối với móc bằng xích, không để rơi).", SrcHitch)
                    .Camera(cam, eye)
                    .Add(MotionAction.Translate(pin, axis, 0f, PinLift, 0.6f, 0.2f, note: Illustrative))
                    .Label(pin, new Vector3(0f, 0.45f, 0f), "Chốt: RÚT LÊN")
                    .AtLeast(1.4f),
                new DemoStep("Cắm chốt xuống hết hành trình.", SrcHitch)
                    .Camera(cam, eye)
                    .Add(MotionAction.Translate(pin, axis, PinLift, 0f, 0.6f, 0.2f).NoArrow())
                    .Label(pin, new Vector3(0f, 0.35f, 0f), "Chốt: CẮM HẾT")
                    .WithNote(rear ? "Móc sau dùng khi đẩy lùi tàu bay." : "Dùng khi đẩy / kéo từ phía trước (xe tiến tới tiếp cận vòng móc — M-096 §8.3.2).")
                    .AtLeast(1.4f))
                .WithNote("Độ nhấc chốt (0,26 m) là giá trị minh hoạ.");
        }
    }
}
