using System.Collections.Generic;
using AGVS.Training;
using NUnit.Framework;
using UnityEngine;

namespace AGVS.Tests
{
    /// <summary>Phép tính thuần của "Xem hoạt động" (MotionMath, thời lượng bước).</summary>
    public class PartDemoTests
    {
        [Test]
        public void Xoay_quanh_truc_local_tinh_tu_tu_the_goc()
        {
            var rest = Quaternion.Euler(0f, 90f, 0f);
            var q = MotionMath.Rotation(rest, Vector3.up, -35f);
            Assert.That(Quaternion.Angle(q, Quaternion.Euler(0f, 55f, 0f)), Is.LessThan(0.01f));
        }

        [Test]
        public void Xoay_quanh_tam_khac_pivot_thi_doi_vi_tri_tam_dung_yen()
        {
            var restPos = new Vector3(1f, 0f, 0f);
            var pivot = new Vector3(0f, 0f, 0.5f); // tâm xoay nằm trước pivot 0,5 m
            var pos = MotionMath.RotatedPosition(restPos, Quaternion.identity, Vector3.up, pivot, 180f);
            Assert.That(Vector3.Distance(pos, new Vector3(1f, 0f, 1f)), Is.LessThan(1e-4f));
            // tâm xoay (thế giới) không đổi
            var centerAfter = pos + Quaternion.AngleAxis(180f, Vector3.up) * pivot;
            Assert.That(Vector3.Distance(centerAfter, restPos + pivot), Is.LessThan(1e-4f));
        }

        [Test]
        public void Tam_xoay_bang_0_thi_vi_tri_khong_doi()
        {
            var restPos = new Vector3(-0.336f, 1.276f, -0.401f);
            var pos = MotionMath.RotatedPosition(restPos, Quaternion.identity, new Vector3(0.046f, 0.628f, -0.777f), Vector3.zero, -360f);
            Assert.That(Vector3.Distance(pos, restPos), Is.LessThan(1e-5f));
        }

        [Test]
        public void Doi_theo_truc_local_cua_tu_the_goc()
        {
            var pos = MotionMath.TranslatedPosition(Vector3.zero, Quaternion.Euler(0f, 90f, 0f), Vector3.forward, 0.2f);
            Assert.That(Vector3.Distance(pos, new Vector3(0.2f, 0f, 0f)), Is.LessThan(1e-5f));
        }

        [Test]
        public void Nhay_den_sang_nua_dau_moi_chu_ky()
        {
            Assert.That(MotionMath.BlinkOn(0.2f), Is.True);
            Assert.That(MotionMath.BlinkOn(0.7f), Is.False);
            Assert.That(MotionMath.BlinkOn(3.1f), Is.True);
        }

        [Test]
        public void Buoc_keo_dai_toi_chuyen_dong_cuoi_cong_thoi_gian_dung()
        {
            var step = new DemoStep("Đánh lái sang trái.", "M-095")
                .Add(MotionAction.Rotate("A", Vector3.up, 0f, -35f, 1.5f, 0.3f), MotionAction.Rotate("B", Vector3.up, 0f, -30f, 1f))
                .HoldFor(0.8f);
            Assert.That(MotionMath.StepDuration(step), Is.EqualTo(2.6f).Within(1e-4f));
        }

        [Test]
        public void Buoc_chi_co_chu_thich_dai_toi_thieu_AtLeast()
        {
            var step = new DemoStep("Ghi chú.", "M-095").AtLeast(3.8f);
            Assert.That(MotionMath.StepDuration(step), Is.EqualTo(3.8f).Within(1e-4f));
        }

        [Test]
        public void Tim_buoc_theo_thoi_diem_va_het_demo_tra_ve_am_1()
        {
            var demo = new PartDemo("Thử", "M-095",
                new DemoStep("1", "").Add(MotionAction.Rotate("A", Vector3.up, 0f, 10f, 1f)).HoldFor(0f).AtLeast(0f),
                new DemoStep("2", "").AtLeast(2f));
            Assert.That(demo.TotalDuration, Is.EqualTo(3f).Within(1e-4f));
            Assert.That(MotionMath.StepAt(demo, 0.5f, out var e0), Is.EqualTo(0));
            Assert.That(e0, Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(MotionMath.StepAt(demo, 1.5f, out var e1), Is.EqualTo(1));
            Assert.That(e1, Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(MotionMath.StepAt(demo, 3.5f, out _), Is.EqualTo(-1));
        }

        [Test]
        public void Cung_mui_ten_bat_dau_vuong_goc_truc_va_dung_ban_kinh()
        {
            var pts = new List<Vector3>();
            MotionMath.ArcPoints(Vector3.zero, Vector3.up, Vector3.forward, 0.3f, -30f, 30f, 6, pts);
            Assert.That(pts.Count, Is.EqualTo(7));
            foreach (var p in pts)
            {
                Assert.That(p.magnitude, Is.EqualTo(0.3f).Within(1e-4f));
                Assert.That(p.y, Is.EqualTo(0f).Within(1e-5f));
            }
            // điểm giữa = hướng bắt đầu
            Assert.That(Vector3.Distance(pts[3], new Vector3(0f, 0f, 0.3f)), Is.LessThan(1e-4f));
        }

        [Test]
        public void Mui_ten_chi_hien_quanh_thoi_gian_chuyen_dong()
        {
            var a = MotionAction.Rotate("A", Vector3.up, 0f, -35f, 1.5f, 0.3f);
            Assert.That(MotionMath.ArrowAlpha(a, 0f), Is.EqualTo(0f));
            Assert.That(MotionMath.ArrowAlpha(a, 1f), Is.EqualTo(1f));
            Assert.That(MotionMath.ArrowAlpha(a, 3f), Is.EqualTo(0f));
        }

        [Test]
        public void Nhan_hien_trong_khoang_delay_duration_cua_no()
        {
            var step = new DemoStep("Kiểm tra", "").Label("A", Vector3.up, "Đồng hồ", MotionRole.Secondary, 1.5f, 1.5f).AtLeast(6f);
            var l = step.Labels[0];
            Assert.That(MotionMath.LabelAlpha(l, 1f, 6f), Is.EqualTo(0f));
            Assert.That(MotionMath.LabelAlpha(l, 2.2f, 6f), Is.EqualTo(1f));
            Assert.That(MotionMath.LabelAlpha(l, 3.2f, 6f), Is.EqualTo(0f));
        }

        [Test]
        public void Dem_nguoc_lam_tron_len_va_keo_dai_buoc()
        {
            var step = new DemoStep("Chờ đèn xông tắt", "").CountDown(3f, "Còn {0} giây");
            Assert.That(MotionMath.CountdownLeft(step, 0.2f), Is.EqualTo(3));
            Assert.That(MotionMath.CountdownLeft(step, 2.5f), Is.EqualTo(1));
            Assert.That(MotionMath.CountdownLeft(step, 4f), Is.EqualTo(0));
            Assert.That(MotionMath.StepDuration(step), Is.GreaterThanOrEqualTo(3f));
        }

        [Test]
        public void Hanh_dong_chi_dat_trang_thai_khong_to_sang_khong_mui_ten()
        {
            var a = MotionAction.Rotate("Dash_MainSwitch", Vector3.forward, -90f, -90f, 0.01f).Silent();
            Assert.That(a.Highlights, Is.False);
            Assert.That(a.Arrow, Is.False);
            Assert.That(MotionAction.ShakeFor("F4D", 0.0015f, 22f, 1f).Highlights, Is.False);
            Assert.That(MotionAction.Display("LCD", Vector3.zero, Vector3.back, Vector3.up, "{0:0}", 0f, 800f, 1f).Highlights, Is.False);
        }

        [Test]
        public void Den_va_doi_mesh_khong_ve_mui_ten()
        {
            Assert.That(MotionAction.Light("L", EmissionMode.Blink, Color.yellow, 2f).Arrow, Is.False);
            Assert.That(MotionAction.Rotate("A", Vector3.up, 0f, 10f, 1f).NoArrow().Arrow, Is.False);
            Assert.That(MotionAction.Translate("A", Vector3.up, 0f, 0.1f, 1f).Arrow, Is.True);
        }
    }
}
