using System.Collections;
using AGVS.Core;
using AGVS.Training;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>
    /// Kiểm tra khói cảnh tìm hiểu thiết bị kết nối (cần kéo đẩy, dolly): chạy 1 giây không lỗi, đủ 12 bộ phận có PartInfo
    /// + mesh, không có bộ phận cabin và không có ghế lái.
    /// </summary>
    public class EquipmentExploreSmokeTests
    {
        [UnityTest]
        public IEnumerator Canh_tim_hieu_can_keo_day_chay_khong_loi_va_du_bo_phan() => Run(SceneNames.TowbarExplore);

        [UnityTest]
        public IEnumerator Canh_tim_hieu_dolly_chay_khong_loi_va_du_bo_phan() => Run(SceneNames.DollyExplore);

        private static IEnumerator Run(string scene)
        {
            SceneManager.LoadScene(scene);
            yield return null;
            yield return new WaitForSecondsRealtime(1f);

            Assert.That(Object.FindAnyObjectByType<ExploreController>(), Is.Not.Null);
            var parts = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include);
            Assert.That(parts.Length, Is.EqualTo(12));
            foreach (var part in parts)
            {
                Assert.That(part.Info, Is.Not.Null, $"{part.name} chưa gắn PartInfo");
                Assert.That(part.Renderers.Count, Is.GreaterThan(0), $"{part.name} không có mesh");
                Assert.That(part.Zone, Is.EqualTo(PartZone.Exterior), $"{part.name}: thiết bị không có cabin");
            }
            // thiết bị là con duy nhất của nhóm Vehicle; tên trong cảnh có thể khác mã (vd. dolly đặt tên Dolly5Feet)
            var group = GameObject.Find("/Vehicle");
            Assert.That(group, Is.Not.Null, "không thấy nhóm Vehicle");
            Assert.That(group.transform.childCount, Is.EqualTo(1), "nhóm Vehicle phải có đúng 1 thiết bị");
            Assert.That(group.transform.GetChild(0).Find("[Explore]/SeatAnchor"), Is.Null, "thiết bị không có ghế lái");
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }
    }
}
