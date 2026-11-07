using AGVS.Training;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// "Xem hoạt động" — thiết bị an toàn quanh xe F16D (LVS-ANIM-F16D-12, #112): bình cứu hoả (cùng bước với F4D-10), chèn
    /// bánh, nắp thùng nhiên liệu. Nguồn: M-096 §2.3.2.10 (thùng nhiên liệu 150 L ≈ 8 giờ), §7.1 (khung vỏ, thiết bị PCCC, mức
    /// nhiên liệu), §7.3, §9 (xử lý sự cố cháy). Trục / hướng khai báo theo hệ xe, đổi sang local bằng F16DModel.LocalAxis
    /// (chỉ phép quay — nắp nhiên liệu có tỉ lệ âm trong FBX).
    /// </summary>
    internal static partial class F16DExploreCatalog
    {
        private const string SrcSafety = "M-096 §7.1, 7.3; §9 xử lý sự cố";
        private const string Ext = "Equip_FireExtinguisher";
        private static Vector3 CamExt => new(-2.2f, 1.4f, -4.0f);
        private static Vector3 CamExtTarget => new(-1.1f, 1.15f, -2.85f);

        /// <summary>Demo bình cứu hoả: nhấc khỏi giá → rút chốt → hướng vòi → bóp cò (bột 2 s) → kiểm tra trước ca.</summary>
        private static PartDemo ExtinguisherDemo()
        {
            const string pin = Ext + "_Pin", hose = Ext + "_Hose", handle = Ext + "_Handle", nozzle = Ext + "_Nozzle";
            // nhấc bình THẲNG LÊN khỏi lồng giữ (đai/vòng giữ bao quanh thân, cao 0,72 → 1,12 m): thân bình cao 0,44 m nên nhấc 0,5 m mới thoát hẳn vòng trên
            var lift = F16DModel.LocalAxis(Ext, Vector3.up);
            const float liftM = 0.5f;
            var pinAxis = F16DModel.LocalAxis(pin, Vector3.forward);
            var swing = F16DModel.LocalAxis(hose, Vector3.forward);
            var squeeze = F16DModel.LocalAxis(handle, Vector3.forward);
            return new PartDemo("Dùng bình cứu hoả", "M-096 mục 9 (xử lý sự cố cháy); 7.1 thiết bị PCCC",
                new DemoStep("Mở đai giữ, nhấc bình ra khỏi giá.", SrcSafety)
                    .Camera(CamExt, CamExtTarget)
                    .Add(MotionAction.Translate(Ext, lift, 0f, liftM, 1.0f, 0.2f, note: Illustrative))
                    .Label(Ext, new Vector3(-0.2f, 0.55f, -0.3f), "Nhấc bình khỏi giá"),
                new DemoStep("Rút chốt an toàn.", SrcSafety)
                    .Camera(CamExt, CamExtTarget)
                    .Add(MotionAction.Translate(pin, pinAxis, 0f, 0.07f, 0.4f, 0.2f, note: Illustrative))
                    .Label(pin, new Vector3(0f, 0.12f, 0f), "Chốt: RÚT"),
                new DemoStep("Hướng loa phun vào gốc lửa, đứng đầu hướng gió.", SrcSafety)
                    .Camera(CamExt, CamExtTarget)
                    .Add(MotionAction.Rotate(hose, swing, 0f, 60f, 0.6f, 0.2f, note: Illustrative))
                    .Label(nozzle, new Vector3(-0.15f, 0.1f, 0f), "Vòi: HƯỚNG GỐC LỬA"),
                new DemoStep("Bóp cò — bột chữa cháy phun ra, quét qua lại gốc lửa.", SrcSafety)
                    .Camera(CamExt, CamExtTarget)
                    .Add(MotionAction.Rotate(handle, squeeze, 0f, 20f, 0.3f, 0.2f, note: Illustrative),
                        MotionAction.Effect(nozzle, F16DDemoAssets.ExtinguisherPowder(nozzle, new Vector3(-0.1f, -0.98f, -0.15f)), 2f, 0.4f))
                    .Label(handle, new Vector3(0f, 0.12f, 0f), "Cò: BÓP")
                    .WithNote("Khi cháy: tắt máy, ngắt công tắc cắt mát, dùng bình chữa cháy, báo cán bộ trực.")
                    .AtLeast(2.6f),
                new DemoStep("Kiểm tra trước ca: bình còn chốt, còn niêm phong, kim đồng hồ ở vùng xanh, giá giữ chắc.", "M-096 §7.1")
                    .Camera(CamExt, CamExtTarget)
                    .Add(MotionAction.Rotate(handle, squeeze, 20f, 0f, 0.3f, 0.1f).NoArrow(),
                        MotionAction.Translate(pin, pinAxis, 0.07f, 0f, 0.4f, 0.4f).NoArrow(),
                        MotionAction.Rotate(hose, swing, 60f, 0f, 0.5f, 0.4f).NoArrow(),
                        MotionAction.Translate(Ext, lift, liftM, 0f, 1.0f, 1.0f).NoArrow())
                    .Label(pin, new Vector3(0f, 0.12f, 0f), "Chốt: CẮM LẠI")
                    .AtLeast(2f))
                .WithNote("Khoảng nhấc bình (0,5 m thẳng lên), góc vòi (~60°), góc bóp cò (~20°), thời gian phun là giá trị minh hoạ. Mô hình chưa có đồng hồ áp suất.");
        }

        // chèn bánh: từ giá sau cabin xuống đất trước / sau bánh sau trái ("Wheel out B1": tâm z −1,946, bán kính 0,52 m)
        private static MotionAction[] ChockMove(string chock, Vector3 rest, Vector3 final, float delay)
        {
            var d = final - rest;
            return new[]
            {
                MotionAction.Rotate(chock, F16DModel.LocalAxis(chock, Vector3.right), 0f, -19f, 0.8f, delay, note: Illustrative),
                MotionAction.Translate(chock, F16DModel.LocalAxis(chock, d), 0f, d.magnitude, 1.2f, delay, note: Illustrative),
            };
        }

        /// <summary>Demo chèn bánh: lấy 2 chèn trên giá → đặt sát lốp (trước + sau bánh sau trái) → cất lại.</summary>
        private static PartDemo ChockDemo()
        {
            var r1 = new Vector3(-0.719f, 1.441f, 0.902f);
            var r2 = new Vector3(-0.816f, 1.464f, 0.91f);
            var f1 = new Vector3(-0.99f, 0.036f, -1.236f);     // trước bánh; cao pivot = khoảng pivot → đáy chèn khi dựng đứng
            var f2 = new Vector3(-0.99f, 0.06f, -2.656f);      // sau bánh
            var cam = new Vector3(-3.4f, 1.6f, -1.2f);
            var target = new Vector3(-0.99f, 0.4f, -1.95f);
            return new PartDemo("Chèn bánh khi đỗ xe / khi đấu nối", "M-096 mục 7.1; 8.3 – 8.4 (đấu nối cần kéo)",
                new DemoStep("Lấy 2 chèn bánh trên giá sau cabin.", SrcSafety)
                    .Camera(new Vector3(-2.2f, 2.6f, 1.6f), new Vector3(-0.77f, 1.45f, 0.9f))
                    .Add(MotionAction.Rotate("box_of_wheel_blocker", Vector3.right, 0f, 0f, 0.1f, 0f, MotionRole.Secondary).NoArrow(),
                        MotionAction.Rotate("Wheel locker", Vector3.right, 0f, 0f, 0.1f, 0f).NoArrow(),
                        MotionAction.Rotate("Wheel locker2", Vector3.right, 0f, 0f, 0.1f, 0f).NoArrow())
                    .Label("Wheel locker", new Vector3(-0.2f, 0.25f, 0f), "Chèn bánh trên giá")
                    .AtLeast(1.4f),
                new DemoStep("Đặt chèn sát lốp — một trước, một sau bánh.", SrcSafety)
                    .Camera(cam, target)
                    .Add(Cat(ChockMove("Wheel locker", r1, f1, 0.2f), ChockMove("Wheel locker2", r2, f2, 0.5f)))
                    .Label("Wheel out B1", new Vector3(-0.3f, 0.7f, 0f), "Chèn trước + sau bánh")
                    .WithNote("Chèn bánh khi đỗ xe / khi đấu nối; rút chèn trước khi chạy.")
                    .AtLeast(2.6f))
                .WithNote("Vị trí đặt chèn (bánh sau trái) và đường di chuyển là giá trị minh hoạ.");
        }

        /// <summary>Demo nắp thùng nhiên liệu: xoay mở 90° → nhấc ra → lưu ý → mức nhiên liệu trên EDM → đóng.</summary>
        private static PartDemo FuelCapDemo()
        {
            const string cap = "Fuel Cap";
            var axis = F16DModel.LocalAxis(cap, Vector3.left);           // nắp ở hông trái xe, mặt nắp hướng ra ngoài (−X)
            var cam = new Vector3(-2.0f, 1.6f, -0.2f);
            var target = new Vector3(-1.07f, 1.23f, -0.62f);
            return new PartDemo("Mở nắp thùng nhiên liệu", "M-096 mục 2.3.2.10 (tr. 2-6); 7.1",
                new DemoStep("Xoay nắp ngược chiều kim đồng hồ ~90°.", "M-096 §2.3.2.10, tr. 2-6")
                    .Camera(cam, target)
                    .Add(MotionAction.Rotate(cap, axis, 0f, 90f, 0.8f, 0.2f, note: Illustrative))
                    .Label(cap, new Vector3(-0.15f, 0.15f, 0f), "Nắp: XOAY MỞ"),
                new DemoStep("Nhấc nắp ra.", "M-096 §2.3.2.10, tr. 2-6")
                    .Camera(cam, target)
                    .Add(MotionAction.Translate(cap, axis, 0f, 0.06f, 0.5f, 0.1f, note: Illustrative))
                    .Label(cap, new Vector3(-0.15f, 0.15f, 0f), "Thùng 150 L diesel")
                    .WithNote("Chỉ đổ dầu khi đã tắt máy, không hút thuốc.")
                    .AtLeast(2f),
                new DemoStep("Kiểm tra mức nhiên liệu trên màn EDM (đủ ~8 giờ hoạt động khi đầy).", "M-096 §2.3.2.10; 2.4.5 vị trí 3.2")
                    .Camera(CamPanel, CamPanelTarget)
                    .Add(EdmText("<color=#7CFC9A>NHIÊN LIỆU: 3/4</color>", 0.2f),
                        MotionAction.Rotate(Edm, Vector3.forward, 0f, 0f, 0.1f, 0f, MotionRole.Secondary).NoArrow())
                    .Label(Edm, new Vector3(0f, 0.1f, 0f), "Mức nhiên liệu", MotionRole.Secondary)
                    .AtLeast(2f),
                new DemoStep("Đậy nắp, xoay khoá chặt.", "M-096 §2.3.2.10, tr. 2-6")
                    .Camera(cam, target)
                    .Add(MotionAction.Translate(cap, axis, 0.06f, 0f, 0.4f, 0.1f).NoArrow(),
                        MotionAction.Rotate(cap, axis, 90f, 0f, 0.6f, 0.6f).NoArrow())
                    .Label(cap, new Vector3(-0.15f, 0.15f, 0f), "Nắp: ĐÓNG"))
                .WithNote("Góc xoay, độ nhấc nắp và mức nhiên liệu hiển thị là giá trị minh hoạ.");
        }
    }
}
