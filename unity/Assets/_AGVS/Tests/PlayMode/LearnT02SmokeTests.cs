using System.Collections;
using AGVS.Core;
using AGVS.Training;
using AGVS.Vehicles;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    /// <summary>Học quy trình T-02 (LRN-T02): mở cảnh Apron_T02, chạy đúng đường bằng code tới màn kết quả, chìa khoá cử động.</summary>
    public class LearnT02SmokeTests
    {
        [UnityTest]
        public IEnumerator Chay_dung_duong_toi_ket_qua_va_ghi_ban_ghi()
        {
            SceneManager.LoadScene(SceneNames.ApronT02);
            yield return null;
            yield return new WaitForSecondsRealtime(0.3f);

            var lc = Object.FindAnyObjectByType<LearnController>();
            Assert.That(lc, Is.Not.Null);
            lc.MouseLookEnabled = false;
            lc.SkipCountdown();
            var cabin = lc.Cabin;
            var view = Object.FindAnyObjectByType<F4DCabinView>();
            var key = view.Find("Interior_Key");
            var keyRest = key.localRotation;

            Assert.That(lc.Lesson.Engine.Answer(1), Is.True);
            cabin.TryDo(CabinAction.GearN);
            cabin.TryDo(CabinAction.ParkingBrakeOn);
            cabin.TryDo(CabinAction.MainSwitchOn);
            cabin.TryDo(CabinAction.KeyOn);
            yield return new WaitForSeconds(cabin.GlowSeconds + 0.4f);
            Assert.That(Quaternion.Angle(keyRest, key.localRotation), Is.GreaterThan(45f), "chìa khoá phải xoay sang ON");

            cabin.TryDo(CabinAction.KeyStartPress);
            yield return new WaitForSeconds(cabin.CrankToStartSeconds + 0.4f);
            Assert.That(cabin.Engine, Is.EqualTo(EngineState.Running));
            cabin.TryDo(CabinAction.KeyStartRelease);
            yield return new WaitForSeconds(3f);

            lc.Lesson.Engine.Answer(0);
            yield return null;
            Assert.That(lc.Lesson.Engine.Finished, Is.True);
            Assert.That(lc.LastRecord, Is.Not.Null);
            Assert.That(lc.LastRecord.outcome, Is.EqualTo("COMPLETED"));
            Assert.That(lc.LastRecord.score, Is.EqualTo(100));
        }
    }
}
