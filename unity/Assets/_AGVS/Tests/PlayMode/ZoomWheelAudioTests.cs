using System;
using System.Collections;
using System.Reflection;
using AGVS.Training;
using AGVS.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace AGVS.Tests
{
    public sealed class ZoomWheelAudioTests
    {
        [UnityTest]
        public IEnumerator Con_lan_van_zoom_nhung_im_lang_o_ngoai_that_cabin_va_tu_do()
        {
            SceneManager.LoadScene("F4D_Explore"); yield return null;
            yield return new WaitForSecondsRealtime(.3f);
            var controller = Object.FindAnyObjectByType<ExploreController>();
            var orbit = Object.FindAnyObjectByType<OrbitCameraController>();
            var audio = Object.FindAnyObjectByType<UiAudio>();
            var events = EventSystem.current;
            var eventsEnabled = events != null && events.enabled;
            var previousMouse = Mouse.current;
            var mouse = InputSystem.AddDevice<Mouse>();
            var volume = audio.Settings.Volume; var muted = audio.Settings.Muted;
            controller.enabled = false;
            if (events != null) events.enabled = false;
            audio.Settings.Volume = .7f; audio.Settings.Muted = false; audio.ApplySettings();
            try
            {
                orbit.BeginOrbit(Vector3.up, Vector3.forward, 5f, true);
                yield return Check(audio, mouse, 120f, () => orbit.Tick(true), false, "360 ngoại thất");
                orbit.BeginLook(Vector3.up, Vector3.forward, 150f, true);
                yield return Check(audio, mouse, 120f, () => orbit.Tick(true), false, "360 cabin");

                var flags = BindingFlags.NonPublic | BindingFlags.Instance;
                var range = (Vector2)typeof(OrbitCameraController).GetField("_distanceRange", flags).GetValue(orbit);
                orbit.BeginOrbit(Vector3.up, Vector3.forward, range.x, true);
                yield return Check(audio, mouse, 120f, () => orbit.Tick(true), false, "giới hạn gần nhất");
                orbit.BeginOrbit(Vector3.up, Vector3.forward, range.y, true);
                yield return Check(audio, mouse, -120f, () => orbit.Tick(true), false, "giới hạn xa nhất");
                orbit.BeginOrbit(Vector3.up, Vector3.forward, 5f, true);
                yield return Check(audio, mouse, 120f, () => orbit.Tick(false), false, "input bị chặn bởi UI");

                var freeWheel = typeof(ExploreController).GetMethod("UpdateFreeZoom", flags);
                controller.SetFreeZoom(1f);
                yield return Check(audio, mouse, 120f, () => freeWheel.Invoke(controller, null), false, "Khám phá tự do");
                Assert.That(controller.FreeZoomLevel, Is.EqualTo(1.5f));
                controller.SetFreeZoom(FreeZoom.Max);
                yield return Check(audio, mouse, 120f, () => freeWheel.Invoke(controller, null), false, "tối đa x4");
                controller.SetFreeZoom(FreeZoom.Min);
                yield return Check(audio, mouse, -120f, () => freeWheel.Invoke(controller, null), false, "tối thiểu x1");
            }
            finally
            {
                controller.enabled = true;
                if (events != null) events.enabled = eventsEnabled;
                audio.Settings.Volume = volume; audio.Settings.Muted = muted; audio.ApplySettings();
                InputSystem.RemoveDevice(mouse);
                if (previousMouse != null && previousMouse.added) previousMouse.MakeCurrent();
            }
        }

        private static IEnumerator Check(UiAudio audio, Mouse mouse, float scroll, Action action, bool audible, string label)
        {
            yield return new WaitForSecondsRealtime(.12f);
            var before = audio.PlayedCount;
            InputSystem.QueueDeltaStateEvent(mouse.scroll, new Vector2(0, scroll));
            InputSystem.Update(); mouse.MakeCurrent();
            action();
            InputSystem.QueueDeltaStateEvent(mouse.scroll, Vector2.zero); InputSystem.Update();
            yield return null; yield return null;
            Assert.That(audio.PlayedCount, Is.EqualTo(before + (audible ? 1 : 0)), label);
        }
    }
}
