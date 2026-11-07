using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using AGVS.Core;
using AGVS.Training;
using AGVS.UI;
using AGVS.Vehicles;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace AGVS.Tests
{
    public sealed class MainMenuAudioTests
    {
        private readonly Dictionary<string, (bool had, float value)> _floats = new();
        private readonly Dictionary<string, (bool had, int value)> _ints = new();
        private float _listenerVolume, _timeScale;
        private int _quality;
        private EventSystem _events;
        private bool _eventsEnabled;
        private MainMenuController _controller;
        private MainMenuUI _ui;
        private UiAudio _audio;

        [SetUp]
        public void RememberSettings()
        {
            _floats.Clear(); _ints.Clear();
            foreach (var k in new[] { MainMenuSettings.VolumeKey, MainMenuSettings.SensitivityKey, UiAudioSettings.VolumeKey })
                _floats[k] = (PlayerPrefs.HasKey(k), PlayerPrefs.GetFloat(k));
            foreach (var k in new[] { MainMenuSettings.QualityKey, UiAudioSettings.MuteKey })
                _ints[k] = (PlayerPrefs.HasKey(k), PlayerPrefs.GetInt(k));
            _listenerVolume = AudioListener.volume; _quality = QualitySettings.GetQualityLevel(); _timeScale = Time.timeScale;
        }

        [UnityTearDown]
        public IEnumerator RestoreSettings()
        {
            foreach (var p in _floats)
                if (p.Value.had) PlayerPrefs.SetFloat(p.Key, p.Value.value); else PlayerPrefs.DeleteKey(p.Key);
            foreach (var p in _ints)
                if (p.Value.had) PlayerPrefs.SetInt(p.Key, p.Value.value); else PlayerPrefs.DeleteKey(p.Key);
            PlayerPrefs.Save();
            AudioListener.volume = _listenerVolume; QualitySettings.SetQualityLevel(_quality, false); Time.timeScale = _timeScale;
            var audio = Object.FindAnyObjectByType<UiAudio>();
            if (audio != null)
            {
                var settings = UiAudioSettings.Load();
                audio.Settings.Volume = settings.Volume; audio.Settings.Muted = settings.Muted; audio.ApplySettings();
            }
            if (_events != null) _events.enabled = _eventsEnabled;
            if (_controller != null) _controller.enabled = true;
            yield return null;
        }

        private IEnumerator Open(bool configureAudio = true)
        {
            SceneManager.LoadScene(SceneNames.MainMenu);
            yield return null; yield return new WaitForSecondsRealtime(.2f);
            _controller = Object.FindAnyObjectByType<MainMenuController>();
            _ui = _controller.UI;
            _audio = Object.FindAnyObjectByType<UiAudio>();
            Assert.That(_audio, Is.Not.Null, "Main Menu phải lưu sẵn UiAudio trong scene");
            _controller.SetMockRole(MenuUserRole.Trainee);
            _controller.enabled = false; // không nhận bàn phím thật trong lúc test mô phỏng input
            _events = EventSystem.current; _eventsEnabled = _events != null && _events.enabled;
            if (_events != null) _events.enabled = false;
            if (configureAudio)
            {
                _audio.Settings.Volume = .7f; _audio.Settings.Muted = false; _audio.ApplySettings();
            }
            yield return Flush();
        }

        private static IEnumerator Flush()
        {
            yield return null; yield return null; yield return new WaitForSecondsRealtime(.09f);
        }
        private static PointerEventData Pointer() => new(EventSystem.current) { button = PointerEventData.InputButton.Left };
        private UiHoverFx FieldButton(string field) => (UiHoverFx)typeof(MainMenuUI)
            .GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(_ui);

        [UnityTest]
        public IEnumerator MainMenu_mot_service_dung_bank_va_Hover_Click_khong_trung_khi_mo_dong_panel()
        {
            yield return Open();
            Assert.That(Object.FindObjectsByType<UiAudio>().Length, Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<AudioListener>().Length, Is.EqualTo(1));
            Assert.That(_audio.gameObject, Is.SameAs(_ui.gameObject));
            Assert.That(_audio.SoundSet, Is.Not.Null);
            Assert.That(_audio.PlayedCount, Is.Zero, "Đồng bộ role/settings và fade vào cảnh không tự phát âm");
            Assert.That(_audio.GetComponents<AudioSource>().All(s => s.spatialBlend == 0 && s.ignoreListenerPause &&
                s.outputAudioMixerGroup == _audio.SoundSet.UiGroup), Is.True);
            var entry = _ui.GetComponentsInChildren<UiHoverFx>(true)
                .Single(b => b.transform.parent != null && b.transform.parent.parent != null && b.transform.parent.parent.name == "Entry_settings");
            entry.OnPointerEnter(Pointer()); yield return Flush();
            Assert.That(_audio.LastPlayed, Is.EqualTo(UiSound.Hover));
            var before = _audio.PlayedCount;
            entry.OnPointerEnter(Pointer()); yield return Flush();
            Assert.That(_audio.PlayedCount, Is.EqualTo(before), "Giữ chuột trên nút không lặp Hover");
            Assert.That(entry.PlayClickSound, Is.False, "Mở panel dùng cue tại callback trạng thái");
            entry.OnPointerClick(Pointer()); yield return Flush();
            Assert.That(_ui.IsSettingsOpen, Is.True);
            Assert.That(_audio.PlayedCount, Is.EqualTo(before + 1));
            Assert.That(_audio.LastPlayed, Is.EqualTo(UiSound.Click));
            before = _audio.PlayedCount;
            var settings = MainMenuSettings.Load();
            _ui.ShowSettingsModal(true, settings); _ui.RefreshSettingsValues(settings); yield return Flush();
            Assert.That(_audio.PlayedCount, Is.EqualTo(before), "Cập nhật dữ liệu không phát thêm Click");
            Time.timeScale = 0;
            FieldButton("_settingsCloseBtn").OnPointerClick(Pointer()); yield return Flush();
            Assert.That(_ui.IsSettingsOpen, Is.False);
            Assert.That(_audio.PlayedCount, Is.EqualTo(before + 1));
            Assert.That(_audio.LastPlayed, Is.EqualTo(UiSound.Click));
        }

        private IEnumerator KeyPress(Keyboard keyboard, Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key)); InputSystem.Update(); keyboard.MakeCurrent();
            typeof(MainMenuController).GetMethod("HandleKeyboardAndGamepad", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(_controller, null);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState()); InputSystem.Update();
            yield return Flush();
        }

        [UnityTest]
        public IEnumerator Ban_phim_dieu_huong_Enter_Esc_va_stepper_co_am_dung_ngu_canh()
        {
            yield return Open();
            var originalInput = InputSystem.settings;
            var originalInputFlags = originalInput.hideFlags;
            // InputManager tự huỷ settings tạm HideAndDontSave khi thay settings; giữ object gốc để phục hồi.
            if (originalInputFlags == HideFlags.HideAndDontSave) originalInput.hideFlags = HideFlags.DontSave;
            var testInput = Object.Instantiate(originalInput);
            testInput.hideFlags = HideFlags.HideAndDontSave;
            testInput.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            testInput.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            InputSystem.settings = testInput;
            var previous = Keyboard.current; var keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.EnableDevice(keyboard);
            try
            {
                var before = _audio.PlayedCount;
                yield return KeyPress(keyboard, Key.DownArrow);
                Assert.That(_ui.FocusedEntryIndex, Is.EqualTo(1));
                Assert.That(_audio.PlayedCount, Is.EqualTo(before + 1)); Assert.That(_audio.LastPlayed, Is.EqualTo(UiSound.Hover));
                yield return KeyPress(keyboard, Key.UpArrow);
                before = _audio.PlayedCount; yield return KeyPress(keyboard, Key.Enter);
                Assert.That(_ui.IsS02Open, Is.True);
                Assert.That(_audio.PlayedCount, Is.EqualTo(before + 1)); Assert.That(_audio.LastPlayed, Is.EqualTo(UiSound.Click));
                before = _audio.PlayedCount; yield return KeyPress(keyboard, Key.RightArrow);
                Assert.That(_ui.FocusedVehicle, Is.EqualTo(VehicleKind.TowbarTug));
                Assert.That(_audio.PlayedCount, Is.EqualTo(before + 1)); Assert.That(_audio.LastPlayed, Is.EqualTo(UiSound.Hover));
                yield return KeyPress(keyboard, Key.Escape); Assert.That(_ui.IsS02Open, Is.False);
                before = _audio.PlayedCount; yield return KeyPress(keyboard, Key.Escape);
                Assert.That(_ui.IsQuitOpen, Is.True); Assert.That(_audio.PlayedCount, Is.EqualTo(before + 1));
                before = _audio.PlayedCount; yield return KeyPress(keyboard, Key.Escape);
                Assert.That(_ui.IsQuitOpen, Is.False); Assert.That(_audio.PlayedCount, Is.EqualTo(before + 1));
                _controller.TriggerEntryById("settings"); yield return Flush();
                before = _audio.PlayedCount; yield return KeyPress(keyboard, Key.RightArrow);
                Assert.That(_audio.PlayedCount, Is.EqualTo(before + 1)); Assert.That(_audio.LastPlayed, Is.EqualTo(UiSound.Click));
                Assert.That(AudioListener.volume, Is.EqualTo(PlayerPrefs.GetFloat(MainMenuSettings.VolumeKey)).Within(.001));
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                if (previous != null && previous.added) previous.MakeCurrent();
                InputSystem.settings = originalInput; originalInput.hideFlags = originalInputFlags;
                if (testInput != null) Object.Destroy(testInput);
            }
        }

        [UnityTest]
        public IEnumerator Dung_cai_dat_UI_da_luu_Toast_dung_cue_va_am_luong_tong_van_dung_AudioListener()
        {
            PlayerPrefs.SetFloat(UiAudioSettings.VolumeKey, .43f); PlayerPrefs.SetInt(UiAudioSettings.MuteKey, 1); PlayerPrefs.Save();
            yield return Open(false);
            Assert.That(_audio.Settings.Volume, Is.EqualTo(.43f).Within(.001)); Assert.That(_audio.Settings.Muted, Is.True);
            var before = _audio.PlayedCount;
            _controller.TriggerEntryById("settings"); yield return Flush();
            Assert.That(_audio.PlayedCount, Is.EqualTo(before), "Mute dùng chung vẫn chặn âm Main Menu");
            _audio.Settings.Muted = false; _audio.ApplySettings();
            _ui.ShowSettingsModal(false, MainMenuSettings.Load()); yield return Flush();
            before = _audio.PlayedCount;
            UiAudio.Play(UiSound.Click); _ui.Toast("Chưa nối máy chủ", warning: true); yield return Flush();
            Assert.That(_audio.PlayedCount, Is.EqualTo(before + 1)); Assert.That(_audio.LastPlayed, Is.EqualTo(UiSound.ToastWarning));
            before = _audio.PlayedCount; _ui.Toast("Tính năng đang phát triển"); yield return Flush();
            Assert.That(_audio.PlayedCount, Is.EqualTo(before + 1)); Assert.That(_audio.LastPlayed, Is.EqualTo(UiSound.ToastInfo));
            var settings = MainMenuSettings.Load();
            while (settings.Volume > 0f) settings.StepVolume(-1);
            Assert.That(AudioListener.volume, Is.Zero);
            Assert.That(_audio.Settings.Volume, Is.EqualTo(.43f).Within(.001), "Âm lượng tổng không ghi đè âm lượng nhóm UI");
        }

        [UnityTest]
        public IEnumerator Chuyen_canh_co_Transition_va_ve_menu_khong_nhan_service_hay_giu_am_canh_cu()
        {
            yield return Open();
            var previous = _audio; var before = _audio.PlayedCount;
            _controller.SelectVehicleForExplore(VehicleKind.BaggageTractor);
            yield return null; yield return null;
            Assert.That(previous.LastPlayed, Is.EqualTo(UiSound.Transition));
            Assert.That(previous.PlayedCount, Is.EqualTo(before + 1));
            var deadline = Time.realtimeSinceStartup + 10f;
            while (SceneManager.GetActiveScene().name == SceneNames.MainMenu && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(SceneNames.F4DExplore));
            yield return null;
            Assert.That(previous == null, Is.True, "Chủ âm cũ bị huỷ khi scene Single bị unload");
            Assert.That(Object.FindObjectsByType<UiAudio>().Length, Is.EqualTo(1));
            SceneManager.LoadScene(SceneNames.MainMenu); yield return null; yield return new WaitForSecondsRealtime(.2f);
            Assert.That(Object.FindObjectsByType<UiAudio>().Length, Is.EqualTo(1));
            Assert.That(Object.FindAnyObjectByType<UiAudio>().PlayedCount, Is.Zero, "Vào lại menu không lặp âm chuyển từ cảnh cũ");
        }
    }
}
