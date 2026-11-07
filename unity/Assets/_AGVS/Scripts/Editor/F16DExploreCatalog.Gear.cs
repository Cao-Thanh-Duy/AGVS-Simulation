using System.Collections.Generic;
using AGVS.Training;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// "Xem hoạt động" F16D — chuyển số hộp số Power Shift (cần số F16D-031): 4 số tiến, 3 số lùi (M-096 §2.3.2.5, §2.4.1–2.4.3,
    /// §2.5.3–2.5.5). Cần đi theo sơ đồ chữ Z in trên đế CLARK (Duy mô tả): từ N KÉO XUỐNG (về phía người lái), rồi gạt sang
    /// TRÁI để vào dãy số lùi hoặc sang PHẢI để vào dãy số tiến; sau đó ĐẨY LÊN lần lượt 1 → 2 → 3 (lùi) / 1 → 2 → 3 → 4 (tiến).
    /// Cần <c>Dash_GearSelector</c>: pivot ở chân cần; local X = X xe (xoay dương = đầu cần ngả ra PHÍA TRƯỚC), local Y = Z xe
    /// (xoay dương = đầu cần ngả sang TRÁI). Mọi góc dưới đây là GIÁ TRỊ MINH HOẠ (đo bằng mắt theo sơ đồ), không phải số đo.
    /// </summary>
    internal static partial class F16DExploreCatalog
    {
        private const float PullBack = -12f;   // kéo xuống (về phía người lái)
        private const float Lateral = 22f;     // gạt sang bên (≈ 4 cm ở đầu cần, bằng bề ngang sơ đồ chữ Z trên đế)
        private const float PushStep = 8f;     // mỗi nấc đẩy lên
        private static Vector3 GearLabel => new(0.05f, 0.14f, 0f);
        // camera demo chuyển số: sau-trái cụm cần số, thấy cả bảng SPICER (trên) lẫn cần số + sơ đồ CLARK (dưới phải); đo bằng ảnh dựng thử
        // (FOV 60); trong Play demo dùng FOV hẹp hơn nên đặt xa và cao hơn.
        private static Vector3 CamGear => new(-0.70f, 1.68f, 1.25f);
        private static Vector3 CamGearTarget => new(-0.14f, 1.04f, 1.88f);

        private static Texture SpicerGear(string code)
        {
            F16DSpicerPages.Ensure();
            return Page(F16DSpicerPages.PageName(code));
        }

        // ngả dọc (local X) từ → tới, đang nghiêng ngang sideDeg (local Y)
        private static MotionAction GearFwd(float from, float to, float sideDeg, float duration, float delay) =>
            MotionAction.Rotate(Gear, Vector3.right, from, to, duration, delay).WithBase(new Vector3(0f, sideDeg, 0f), true).WithEase(PrimeTween.Ease.InOutQuad);

        // ngả ngang (local Y) từ → tới, đang kéo xuống fwdDeg (local X)
        private static MotionAction GearSide(float from, float to, float fwdDeg, float duration, float delay) =>
            MotionAction.Rotate(Gear, Vector3.up, from, to, duration, delay).WithBase(new Vector3(fwdDeg, 0f, 0f)).WithEase(PrimeTween.Ease.InOutQuad);

        /// <summary>Đường vào số: N → kéo xuống → gạt sang bên (side = +Lateral trái / −Lateral phải) → số 1 (đã ở đáy).</summary>
        private static MotionAction[] EnterLane(float side, string pageCode, float t, out float end)
        {
            var list = new List<MotionAction>
            {
                GearFwd(0f, PullBack, 0f, 0.5f, t),
                GearSide(0f, side, PullBack, 0.55f, t + 0.7f),
                MotionAction.ScreenPage(Spicer, SpicerGear(pageCode), t + 1.0f),
            };
            end = t + 1.4f;
            return list.ToArray();
        }

        /// <summary>Đường về N từ nấc có độ nghiêng dọc fwdDeg, ngang side: kéo xuống đáy → về giữa → trả lên N.</summary>
        private static MotionAction[] ReturnToN(float fwdDeg, float side, float t, out float end)
        {
            var list = new List<MotionAction>();
            var at = t;
            if (!Mathf.Approximately(fwdDeg, PullBack))
            {
                list.Add(GearFwd(fwdDeg, PullBack, side, 0.5f, at));
                at += 0.6f;
            }
            list.Add(GearSide(side, 0f, PullBack, 0.55f, at));
            at += 0.65f;
            list.Add(GearFwd(PullBack, 0f, 0f, 0.5f, at));
            list.Add(MotionAction.ScreenPage(Spicer, Page("T_F16D_Screen_Spicer_N"), at + 0.25f));
            end = at + 0.6f;
            return list.ToArray();
        }

        private static PartDemo GearShiftDemo()
        {
            const string src = "M-096 §2.4.1–2.4.3, tr. 2-10 – 2-12; §2.5.3, tr. 2-21";
            const float hold = 1.4f;

            // trạng thái đầu: cần ở N, SPICER có điện hiện "N"
            var setup = new[]
            {
                MotionAction.Rotate(Gear, Vector3.right, 0f, 0f, 0.01f).Silent(),
                Screen(Spicer, EmissionMode.On, 0f), MotionAction.ScreenPage(Spicer, Page("T_F16D_Screen_Spicer_N"), 0f),
            };

            // ---- số tiến: kéo xuống → gạt PHẢI → đẩy lên 1 → 2 → 3 → 4
            var fwd = new DemoStep("Số tiến: kéo cần xuống (về phía người lái), gạt sang PHẢI, rồi đẩy lên lần lượt số 1 → 2 → 3 → 4. SPICER hiện F1…F4.", src)
                .Camera(CamGear, CamGearTarget)
                .Highlight(MotionRole.Secondary, Spicer);
            var fa = new List<MotionAction>(EnterLane(-Lateral, "F1", 0.3f, out var t));
            fwd.Label(Gear, GearLabel, "Kéo xuống", MotionRole.Primary, 0.3f, 0.8f)
               .Label(Gear, GearLabel, "Gạt phải: số tiến", MotionRole.Primary, 1.0f, 0.7f)
               .Label(Gear, GearLabel, "Số tiến 1", MotionRole.Primary, 1.7f, hold);
            for (var i = 2; i <= 4; i++)
            {
                var from = PullBack + PushStep * (i - 2);
                var at = t + (i - 2) * hold;
                fa.Add(GearFwd(from, from + PushStep, -Lateral, 0.5f, at));
                fa.Add(MotionAction.ScreenPage(Spicer, SpicerGear("F" + i), at + 0.25f));
                fwd.Label(Gear, GearLabel, "Số tiến " + i, MotionRole.Primary, at, hold);
            }
            var fwdEnd = t + 3 * hold + 0.3f;
            fwd.Add(fa.ToArray()).AtLeast(fwdEnd);

            // ---- về N từ số tiến 4
            var back1 = new DemoStep("Về N: kéo cần xuống, trả về giữa rồi đẩy lên N.", src)
                .Camera(CamGear, CamGearTarget)
                .Add(ReturnToN(PullBack + PushStep * 3f, -Lateral, 0.3f, out var e1))
                .Highlight(MotionRole.Secondary, Spicer)
                .Label(Gear, GearLabel, "Về N", MotionRole.Primary, 0.3f, 2f)
                .AtLeast(e1 + 0.8f);

            // ---- số lùi: kéo xuống → gạt TRÁI → đẩy lên 1 → 2 → 3
            var rev = new DemoStep("Số lùi: kéo cần xuống, gạt sang TRÁI, rồi đẩy lên lần lượt số 1 → 2 → 3. SPICER hiện r1…r3.", src)
                .Camera(CamGear, CamGearTarget)
                .Highlight(MotionRole.Secondary, Spicer);
            var ra = new List<MotionAction>(EnterLane(Lateral, "r1", 0.3f, out var tr));
            rev.Label(Gear, GearLabel, "Kéo xuống", MotionRole.Primary, 0.3f, 0.8f)
               .Label(Gear, GearLabel, "Gạt trái: số lùi", MotionRole.Primary, 1.0f, 0.7f)
               .Label(Gear, GearLabel, "Số lùi 1", MotionRole.Primary, 1.7f, hold);
            for (var i = 2; i <= 3; i++)
            {
                var from = PullBack + PushStep * (i - 2);
                var at = tr + (i - 2) * hold;
                ra.Add(GearFwd(from, from + PushStep, Lateral, 0.5f, at));
                ra.Add(MotionAction.ScreenPage(Spicer, SpicerGear("r" + i), at + 0.25f));
                rev.Label(Gear, GearLabel, "Số lùi " + i, MotionRole.Primary, at, hold);
            }
            rev.Add(ra.ToArray()).AtLeast(tr + 2 * hold + 0.3f);

            return new PartDemo("Chuyển số — 4 tiến, 3 lùi", "M-096 mục 2.4.1–2.4.3 (tr. 2-10 – 2-12); 2.5.3 (tr. 2-21)",
                new DemoStep("Cần số ở N: SPICER hiện N — chỉ nổ máy được khi ở N. Sơ đồ chữ Z in trên đế CLARK.", src)
                    .Camera(CamGear, CamGearTarget)
                    .Add(setup)
                    .Highlight(MotionRole.Primary, Gear)
                    .Highlight(MotionRole.Secondary, Spicer)
                    .Label(Gear, GearLabel, "Số N", MotionRole.Primary)
                    .AtLeast(2.6f),
                fwd,
                back1,
                rev,
                new DemoStep("Về N, rồi mới đổi chiều.", "M-096 §2.5.4, tr. 2-21; §7.4")
                    .Camera(CamGear, CamGearTarget)
                    .Add(ReturnToN(PullBack + PushStep, Lateral, 0.3f, out var e2))
                    .Highlight(MotionRole.Primary, Gear)
                    .Highlight(MotionRole.Secondary, Spicer)
                    .WithNote("Đạp phanh chân, chờ xe dừng hẳn rồi mới đổi giữa tiến và lùi; luôn kiểm tra SPICER hiện đúng số trước khi nhả phanh.")
                    .AtLeast(Mathf.Max(4.4f, e2 + 0.8f)))
                .WithNote("Hành trình từng nấc và chữ F / r trên SPICER là minh hoạ — giáo trình ghi 4 số tiến, 3 số lùi, không ghi số đo cần số.");
        }
    }
}
