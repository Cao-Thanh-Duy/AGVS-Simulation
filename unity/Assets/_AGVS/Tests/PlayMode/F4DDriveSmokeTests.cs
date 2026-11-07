using System.Collections;
using AGVS.Core;
using AGVS.Vehicles;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AGVS.Tests
{
    public sealed class F4DDriveSmokeTests
    {
        [UnityTest]
        public IEnumerator Chi_xuong_xe_khi_da_gai_phanh_tay_roi_len_lai_duoc()
        {
            yield return SceneManager.LoadSceneAsync(SceneNames.ApronF4DDrive);
            yield return null;
            var session = Object.FindAnyObjectByType<AGVS.Training.DriveSession>();
            var car = Object.FindAnyObjectByType<TractorController>();
            car.Model.ToggleParkingBrake();
            Assert.That(session.TryExit(), Is.False);
            car.Model.ToggleParkingBrake();
            Assert.That(session.TryExit(), Is.True);
            yield return null;
            Assert.That(session.OnFoot, Is.True);
            Assert.That(car.DriverPresent, Is.False);
            session.Enter();
            yield return null;
            Assert.That(session.OnFoot, Is.False);
            Assert.That(Camera.main.transform.parent, Is.Null);
        }

        [UnityTest]
        public IEnumerator Tam_dung_dung_thoi_gian_roi_chay_lai()
        {
            yield return SceneManager.LoadSceneAsync(SceneNames.ApronF4DDrive);
            yield return null;
            var session = Object.FindAnyObjectByType<AGVS.Training.DriveSession>();
            session.TogglePause();
            Assert.That(Time.timeScale, Is.EqualTo(0f));
            session.TogglePause();
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator Xe_nha_phanh_tay_vao_so_D_thi_chay_toi_va_cua_duoc()
        {
            yield return SceneManager.LoadSceneAsync(SceneNames.ApronF4DDrive);
            yield return null;
            var car = Object.FindAnyObjectByType<TractorController>();
            Assert.That(car, Is.Not.Null);
            var start = car.Position;
            var heading = car.HeadingDegrees;

            car.StartEngineNow();
            yield return new WaitForFixedUpdate();
            car.Model.ToggleParkingBrake();
            car.Model.TryShift(F4DGear.D);
            car.SetScriptedInput(1f, 0f, 0f);
            yield return new WaitForSeconds(3f);
            Assert.That(car.SpeedKmh, Is.GreaterThan(5f));
            Assert.That(Vector3.Dot(car.Position - start, Quaternion.Euler(0f, heading, 0f) * Vector3.forward), Is.GreaterThan(3f));
            Assert.That(car.Position.y, Is.EqualTo(start.y).Within(0.001f));

            car.SetScriptedInput(0.5f, 0f, 1f);
            yield return new WaitForSeconds(2f);
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(heading, car.HeadingDegrees)), Is.GreaterThan(10f));

            car.SetScriptedInput(0f, 1f, 0f);
            yield return new WaitForSeconds(3f);
            Assert.That(car.SpeedKmh, Is.EqualTo(0f));
        }
    }
}
