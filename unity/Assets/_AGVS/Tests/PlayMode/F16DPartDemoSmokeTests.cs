using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AGVS.Core;
using AGVS.Training;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// Kiểm thử khói LVS-ANIM-F16D-13 (#113): MỌI "Xem hoạt động" của F16D trong cảnh tìm hiểu xe — có ít nhất các demo đã
    /// làm (danh sách dưới), mỗi demo có tên, nguồn, chú thích từng bước, tìm thấy mọi object; chạy hết từng demo ở 4× (đủ bước
    /// theo thứ tự, transform / emission về như cũ, không còn hiệu ứng / chữ màn hình); dừng giữa chừng (như Esc) cũng về như cũ.
    /// Console có lỗi → test hỏng (Unity Test Framework tự bắt log Error / Exception).
    /// </summary>
    public class F16DPartDemoSmokeTests
    {
        // (bộ phận, số demo tối thiểu) — thêm demo F16D mới thì cập nhật ở đây
        private static readonly (string id, int demos)[] Expected =
        {
            ("den_truoc", 3), ("den_hau", 2), ("den_nhan_biet", 1), ("den_lam_viec", 1), ("cong_tac_den", 6),
            ("cong_tac_truc_lai", 5), ("moc_keo_truoc", 2), ("moc_keo_sau", 2), ("gat_mua", 3),
            ("binh_cuu_hoa", 1), ("chen_banh", 1), ("thung_nhien_lieu", 1), ("khoang_dong_co", 1),
            ("cat_mat", 2), ("khoa_dien", 2),
        };

        private static VehiclePart[] DemoParts() =>
            Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include)
                .Where(p => p.HasDemo).OrderBy(p => p.Id).ToArray();

        [UnityTest]
        public IEnumerator Canh_F16D_co_du_demo_va_moi_demo_co_nguon_va_chu_thich()
        {
            // Arrange
            yield return VehicleDemoTestRunner.LoadScene(SceneNames.F16DExplore);

            // Act
            var parts = DemoParts().ToDictionary(p => p.Id);

            // Assert
            foreach (var (id, count) in Expected)
            {
                Assert.That(parts.ContainsKey(id), Is.True, $"{id} không có demo");
                Assert.That(parts[id].Demos.Count, Is.GreaterThanOrEqualTo(count), $"{id}: số demo");
            }
            foreach (var p in parts.Values)
            foreach (var d in p.Demos)
            {
                Assert.That(d.Title, Is.Not.Empty, $"{p.Id}: thiếu tên demo");
                Assert.That(d.Source, Is.Not.Empty, $"{p.Id}/{d.Title}: thiếu nguồn giáo trình");
                for (var i = 0; i < d.Steps.Count; i++)
                    Assert.That(d.Steps[i].Caption, Is.Not.Empty, $"{p.Id}/{d.Title} bước {i + 1}: thiếu chú thích");
                foreach (var a in d.AllActions())
                    Assert.That(a.Target, Is.Not.Null, $"{p.Id}/{d.Title}: thiếu object {a.TargetName}");
            }
        }

        // demo liên quan chạy lại ở mọi bộ phận tham gia (Đầu ca / Cuối ca: 6 bộ phận) → hơn 180 s mặc định của NUnit
        [UnityTest, Timeout(420000)]
        public IEnumerator Moi_demo_F16D_chay_het_o_toc_do_4x_va_tra_moi_thu_ve_nhu_cu()
        {
            // Arrange
            yield return VehicleDemoTestRunner.LoadScene(SceneNames.F16DExplore);
            var plan = DemoParts().SelectMany(p => Enumerable.Range(0, p.Demos.Count).Select(i => (p.Id, i))).ToList();
            Assert.That(plan.Count, Is.GreaterThanOrEqualTo(Expected.Sum(e => e.demos)));

            // Act + Assert (runner kiểm tra thứ tự bước, transform, emission, hiệu ứng sau mỗi demo)
            foreach (var (id, index) in plan)
                yield return new VehicleDemoTestRunner().Play(id, index);
        }

        [UnityTest]
        public IEnumerator Dung_giua_chung_moi_demo_F16D_thi_moi_thu_ve_nhu_cu()
        {
            // Arrange
            yield return VehicleDemoTestRunner.LoadScene(SceneNames.F16DExplore);
            var player = Object.FindAnyObjectByType<PartDemoPlayer>();
            Assert.That(player, Is.Not.Null);

            foreach (var part in DemoParts())
            foreach (var demo in part.Demos)
            {
                var actions = demo.AllActions().ToList();
                var moving = actions.Where(a => a.Kind is MotionKind.Rotate or MotionKind.Translate or MotionKind.Spin or MotionKind.Shake)
                    .Select(a => a.Target).Distinct().ToList();
                var rest = moving.ToDictionary(t => t, t => (t.localPosition, t.localRotation));
                var renderers = actions.Where(a => a.Kind == MotionKind.Emission)
                    .SelectMany(a => a.Target.GetComponentsInChildren<Renderer>()).Distinct().ToList();
                var emission = renderers.ToDictionary(r => r, VehicleDemoTestRunner.EmissionOf);
                var spawned = VehicleDemoTestRunner.CountSpawned();
                bool finished = false, completed = true;
                void OnFinish(bool c) { finished = true; completed = c; }
                player.Finished += OnFinish;
                Time.timeScale = 4f;
                try
                {
                    // Act — dừng khi đang ở bước 2 (hoặc giữa bước 1 nếu chỉ có 1 bước)
                    player.Play(part, demo);
                    var target = Mathf.Min(1, demo.Steps.Count - 1);
                    var until = Time.realtimeSinceStartup + 6f;
                    while (player.StepIndex < target && Time.realtimeSinceStartup < until) yield return null;
                    yield return new WaitForSeconds(0.4f);
                    player.Stop();
                    until = Time.realtimeSinceStartup + 3f;
                    while (!finished && Time.realtimeSinceStartup < until) yield return null;
                }
                finally
                {
                    Time.timeScale = 1f;
                    player.Finished -= OnFinish;
                }

                // Assert
                var tag = $"{part.Id}/{demo.Title}";
                Assert.That(finished && !completed, Is.True, $"{tag}: dừng giữa chừng phải kết thúc với Finished(false)");
                foreach (var t in moving)
                {
                    Assert.That(Vector3.Distance(t.localPosition, rest[t].localPosition), Is.LessThan(1e-4f), $"{tag}: {t.name} chưa về vị trí gốc");
                    Assert.That(Quaternion.Angle(t.localRotation, rest[t].localRotation), Is.LessThan(0.05f), $"{tag}: {t.name} chưa về hướng gốc");
                }
                foreach (var kv in emission)
                    Assert.That(VehicleDemoTestRunner.EmissionOf(kv.Key), Is.EqualTo(kv.Value).Within(1e-3f), $"{tag}: {kv.Key.name} chưa tắt phát sáng");
                Assert.That(VehicleDemoTestRunner.CountSpawned(), Is.EqualTo(spawned), $"{tag}: hiệu ứng / chữ màn hình chưa gỡ");
                yield return null;
            }
        }
    }
}
