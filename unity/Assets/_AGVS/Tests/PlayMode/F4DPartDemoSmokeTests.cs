using System.Collections;
using System.Linq;
using AGVS.Core;
using AGVS.Training;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// Kiểm thử khói LVS-ANIM-F4D-11 (#95): MỌI "Xem hoạt động" của F4D trong cảnh tìm hiểu xe — đủ danh sách demo, mỗi
    /// demo có nguồn giáo trình + chú thích từng bước, chạy hết ở tốc độ 4× (đủ bước theo thứ tự, transform / emission về
    /// như cũ, không còn hiệu ứng), và dừng giữa chừng (Esc) cũng trả mọi thứ về như cũ. Console có lỗi → test hỏng
    /// (Unity Test Framework tự bắt log Error / Exception).
    /// </summary>
    public class F4DPartDemoSmokeTests
    {
        // Bộ phận có demo của chính nó (Demos trong F4DExploreCatalog). Thêm demo mới cho F4D → thêm id vào đây (để biết demo
        // nào bị mất khi dựng lại cảnh). Bộ phận khác nhận thêm "demo liên quan" (ShareRelatedDemos) nên chỉ kiểm tra có đủ
        // các id này, không bắt danh sách khớp tuyệt đối.
        private static readonly string[] ExpectedDemos =
        {
            "vo_lang", "khoang_dong_co", "binh_cuu_hoa", "den_truoc", "can_xi_nhan", "cong_tac_den", "den_nhan_biet",
            "moc_keo_sau", "moc_keo_truoc", "gat_mua", "cong_tac_gat_mua", "quat_cabin",
            "khoa_dien", "cong_tac_nguon", "can_so", "phanh_tay", "ban_dap_ga", "ban_dap_phanh",
        };

        private static VehiclePart[] DemoParts() =>
            Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(p => p.HasDemo).OrderBy(p => p.Id).ToArray();

        private static IEnumerator LoadScene()
        {
            SceneManager.LoadScene(SceneNames.F4DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(0.5f);
        }

        [UnityTest]
        public IEnumerator Canh_F4D_co_du_demo_va_moi_demo_co_nguon_va_chu_thich_tung_buoc()
        {
            // Arrange
            yield return LoadScene();

            // Act
            var parts = DemoParts();

            // Assert
            Assert.That(parts.Select(p => p.Id), Is.SupersetOf(ExpectedDemos), "danh sách bộ phận có demo");
            foreach (var p in parts)
            {
                var d = p.Demo;
                Assert.That(d.Title, Is.Not.Empty, $"{p.Id}: thiếu tên demo");
                Assert.That(d.Source, Is.Not.Empty, $"{p.Id}: thiếu nguồn giáo trình");
                Assert.That(d.Steps.Count, Is.GreaterThan(0), $"{p.Id}: không có bước");
                for (var i = 0; i < d.Steps.Count; i++)
                    Assert.That(d.Steps[i].Caption, Is.Not.Empty, $"{p.Id} bước {i + 1}: thiếu chú thích");
                foreach (var a in d.AllActions())
                    Assert.That(a.Target, Is.Not.Null, $"{p.Id}: demo thiếu object {a.TargetName}");
            }
        }

        [UnityTest]
        public IEnumerator Moi_demo_F4D_chay_het_o_toc_do_4x_va_tra_moi_thu_ve_nhu_cu()
        {
            // Arrange
            yield return LoadScene();
            var ids = DemoParts().Select(p => p.Id).ToArray();
            Assert.That(ids, Is.Not.Empty);

            // Act + Assert (runner kiểm tra thứ tự bước, transform, emission, hiệu ứng sau mỗi demo)
            foreach (var id in ids)
                yield return new F4DDemoTestRunner().Play(id, 0, 4f, loadScene: false);
        }

        [UnityTest]
        public IEnumerator Dung_giua_chung_moi_demo_F4D_thi_moi_thu_ve_nhu_cu()
        {
            // Arrange
            yield return LoadScene();
            var player = Object.FindAnyObjectByType<PartDemoPlayer>();
            Assert.That(player, Is.Not.Null);

            foreach (var part in DemoParts())
            {
                var actions = part.Demo.AllActions().ToList();
                var moving = actions.Where(a => a.Kind is MotionKind.Rotate or MotionKind.Translate or MotionKind.Spin)
                    .Select(a => a.Target).Distinct().ToList();
                var rest = moving.ToDictionary(t => t, t => (t.localPosition, t.localRotation));
                var renderers = actions.Where(a => a.Kind == MotionKind.Emission)
                    .SelectMany(a => a.Target.GetComponentsInChildren<Renderer>()).Distinct().ToList();
                var emission = renderers.ToDictionary(r => r, F4DDemoTestRunner.EmissionOf);
                bool finished = false, completed = true;
                void OnFinish(bool c) { finished = true; completed = c; }
                player.Finished += OnFinish;
                Time.timeScale = 4f;
                try
                {
                    // Act — dừng khi đang ở giữa bước có cử động (bước 2 nếu có, không thì giữa bước 1)
                    player.Play(part);
                    var target = Mathf.Min(1, part.Demo.Steps.Count - 1);
                    var until = Time.realtimeSinceStartup + 5f;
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
                Assert.That(finished, Is.True, $"{part.Id}: dừng giữa chừng không kết thúc");
                Assert.That(completed, Is.False, $"{part.Id}: Finished(false) khi dừng giữa chừng");
                Assert.That(player.IsPlaying, Is.False, part.Id);
                foreach (var t in moving)
                {
                    Assert.That(Vector3.Distance(t.localPosition, rest[t].localPosition), Is.LessThan(1e-4f), $"{part.Id}: {t.name} chưa về vị trí gốc");
                    Assert.That(Quaternion.Angle(t.localRotation, rest[t].localRotation), Is.LessThan(0.05f), $"{part.Id}: {t.name} chưa về hướng gốc");
                }
                foreach (var kv in emission)
                    Assert.That(F4DDemoTestRunner.EmissionOf(kv.Key), Is.EqualTo(kv.Value).Within(1e-3f), $"{part.Id}: {kv.Key.name} chưa tắt phát sáng");
                Assert.That(F4DDemoTestRunner.CountVfx(), Is.EqualTo(0), $"{part.Id}: hiệu ứng chưa gỡ");
                yield return null;
            }
        }
    }
}
