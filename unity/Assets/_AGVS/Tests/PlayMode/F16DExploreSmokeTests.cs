using System.Collections;
using AGVS.Core;
using AGVS.Training;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>Kiểm tra khói: mở cảnh tìm hiểu xe F16D → hệ thống tìm hiểu xe chạy 1 giây không lỗi, đủ bộ phận.</summary>
    public class F16DExploreSmokeTests
    {
        [UnityTest]
        public IEnumerator Canh_tim_hieu_F16D_chay_khong_loi_va_du_bo_phan()
        {
            SceneManager.LoadScene(SceneNames.F16DExplore);
            yield return null;
            yield return new WaitForSecondsRealtime(1f); // màn chọn chế độ + camera xoay nền + chụp ảnh bộ phận

            Assert.That(Object.FindAnyObjectByType<ExploreController>(), Is.Not.Null);
            var parts = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include);
            Assert.That(parts.Length, Is.GreaterThanOrEqualTo(30));
            foreach (var part in parts)
            {
                Assert.That(part.Info, Is.Not.Null, $"{part.name} chưa gắn PartInfo");
                Assert.That(part.Renderers.Count, Is.GreaterThan(0), $"{part.name} không có mesh");
            }
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }
    }
}
