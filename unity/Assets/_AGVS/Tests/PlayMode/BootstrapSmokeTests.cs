using System.Collections;
using AGVS.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>Kiểm tra khói: mở cảnh Bootstrap → GameBootstrap sống sót qua chuyển cảnh và đã có cấu hình.</summary>
    public class BootstrapSmokeTests
    {
        [UnityTest]
        public IEnumerator Bootstrap_khoi_dong_va_chuyen_sang_canh_tiep_theo()
        {
            SceneManager.LoadScene(SceneNames.Bootstrap);
            yield return null; // Awake + Start
            yield return null; // cảnh tiếp theo nạp xong

            Assert.That(GameBootstrap.Instance, Is.Not.Null);
            Assert.That(GameBootstrap.Instance.Config, Is.Not.Null);
            Assert.That(GameBootstrap.Instance.ApiBaseUrl, Does.StartWith("http"));
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(GameBootstrap.Instance.Config.FirstSceneName));

            Object.Destroy(GameBootstrap.Instance.gameObject);
        }
    }
}
