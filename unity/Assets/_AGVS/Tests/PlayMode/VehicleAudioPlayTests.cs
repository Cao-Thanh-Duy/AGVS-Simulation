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
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AGVS.Tests
{
    public sealed class VehicleAudioPlayTests
    {
        private readonly Dictionary<string, (bool had, float value)> _floats = new();
        private readonly Dictionary<string, (bool had, int value)> _ints = new();
        private readonly List<GameObject> _created = new();
        private float _timeScale, _listener;
        private TractorController _car;
        private VehicleAudio _audio;
        private F4DDriveAudio _adapter;
        private DriveSession _session;

        [SetUp]
        public void Remember()
        {
            _created.Clear(); _floats.Clear(); _ints.Clear();
            foreach (var key in new[] { VehicleAudioSettings.VolumeKey, UiAudioSettings.VolumeKey })
                _floats[key] = (PlayerPrefs.HasKey(key), PlayerPrefs.GetFloat(key));
            foreach (var key in new[] { VehicleAudioSettings.MuteKey, UiAudioSettings.MuteKey })
                _ints[key] = (PlayerPrefs.HasKey(key), PlayerPrefs.GetInt(key));
            _timeScale = Time.timeScale; _listener = AudioListener.volume;
            Time.timeScale = 1f; AudioListener.volume = 1f;
            VehicleAudioSettings.SetVolume(.7f); VehicleAudioSettings.SetMuted(false);
            PlayerPrefs.SetFloat(UiAudioSettings.VolumeKey, .7f); PlayerPrefs.SetInt(UiAudioSettings.MuteKey, 0);
        }

        [UnityTearDown]
        public IEnumerator Restore()
        {
            foreach (var go in _created) if (go != null) Object.Destroy(go);
            foreach (var pair in _floats)
                if (pair.Value.had) PlayerPrefs.SetFloat(pair.Key, pair.Value.value); else PlayerPrefs.DeleteKey(pair.Key);
            foreach (var pair in _ints)
                if (pair.Value.had) PlayerPrefs.SetInt(pair.Key, pair.Value.value); else PlayerPrefs.DeleteKey(pair.Key);
            PlayerPrefs.Save(); VehicleAudioSettings.NotifyChanged();
            foreach (var audio in Object.FindObjectsByType<UiAudio>())
            {
                var saved = UiAudioSettings.Load(); audio.Settings.Volume = saved.Volume; audio.Settings.Muted = saved.Muted; audio.ApplySettings();
            }
            if (_session != null && _session.Paused) _session.TogglePause();
            Time.timeScale = _timeScale; AudioListener.volume = _listener;
            yield return null;
        }

        private IEnumerator Open()
        {
            yield return SceneManager.LoadSceneAsync(SceneNames.ApronF4DDrive);
            yield return null; yield return new WaitForSecondsRealtime(.15f);
            _car = Object.FindAnyObjectByType<TractorController>();
            _audio = _car.GetComponent<VehicleAudio>(); _adapter = _car.GetComponent<F4DDriveAudio>();
            _session = Object.FindAnyObjectByType<DriveSession>();
            Assert.That(_audio, Is.Not.Null); Assert.That(_adapter, Is.Not.Null);
            _car.SetScriptedInput(0, 0, 0);
        }
        private AudioSource Voice(AudioClip clip) => _audio.GetComponents<AudioSource>().Single(s => s.clip == clip);
        private static IEnumerator Flush() { yield return null; yield return null; yield return new WaitForSecondsRealtime(.09f); }

        [UnityTest]
        public IEnumerator Canh_lai_luu_bank_F4D_mot_adapter_mot_listener_va_khoi_dong_im_lang()
        {
            yield return Open();
            Assert.That(Object.FindObjectsByType<VehicleAudio>().Length, Is.EqualTo(1));
            Assert.That(_audio.SoundSet.name, Is.EqualTo("VS_F4D"));
            Assert.That(Object.FindObjectsByType<AudioListener>().Length, Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<UiAudio>().Length, Is.EqualTo(1));
            Assert.That(_car.GetComponents<F4DDriveAudio>().Length, Is.EqualTo(1));
            Assert.That(_audio.StartCount, Is.Zero); Assert.That(_audio.CueCount, Is.Zero);
            Assert.That(_audio.GetComponents<AudioSource>().All(s => !s.isPlaying && !s.playOnAwake && s.spatialBlend == 1f &&
                s.dopplerLevel == 0f && s.outputAudioMixerGroup == _audio.SoundSet.Output), Is.True);
            Assert.That(_audio.GetComponents<AudioSource>().Count(s => s.clip == _audio.SoundSet.IdleLoop), Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator De_idle_tang_RPM_lui_bip_pitch_1_va_tat_may_theo_logic_xe()
        {
            yield return Open();
            _car.StartEngineNow(); yield return Flush();
            Assert.That(_audio.StartCount, Is.EqualTo(1));
            yield return new WaitForSecondsRealtime(2.5f);
            var idle = Voice(_audio.SoundSet.IdleLoop);
            Assert.That(idle.isPlaying, Is.True); Assert.That(idle.volume, Is.GreaterThan(0));
            _car.SetScriptedInput(1, 0, 0); yield return new WaitForSecondsRealtime(1f);
            Assert.That(idle.pitch, Is.GreaterThan(1.3f));
            _car.Model.Stop(); _car.SetScriptedInput(0, 1, 0);
            Assert.That(_car.Model.TryShift(F4DGear.R), Is.True);
            yield return Flush();
            var beep = Voice(_audio.SoundSet.ReverseBeep);
            Assert.That(beep.isPlaying, Is.True); Assert.That(beep.pitch, Is.EqualTo(1));
            _car.SetScriptedInput(1, 1, 0); yield return new WaitForSecondsRealtime(.4f);
            Assert.That(beep.pitch, Is.EqualTo(1));
            _car.Model.Stop(); _car.Model.TryShift(F4DGear.N); yield return Flush();
            Assert.That(beep.isPlaying, Is.False);
            _car.Cabin.TryDo(CabinAction.KeyOff); yield return Flush();
            Assert.That(_audio.StopCount, Is.EqualTo(1)); Assert.That(Voice(_audio.SoundSet.EngineStop).isPlaying, Is.True);
            yield return new WaitForSecondsRealtime(.3f);
            Assert.That(idle.isPlaying, Is.False); Assert.That(_audio.StartCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator Adapter_doc_toc_do_that_va_am_tang_qua_5_10_15_20_kmh_khi_RPM_giu_nguyen()
        {
            yield return Open(); _car.StartEngineNow(); yield return Flush();
            yield return new WaitForSecondsRealtime(2.5f);
            // Chạy model thật bằng bước cố định tại chỗ để không phụ thuộc vật cản của scene.
            _car.enabled = false; _car.Model.EngineRunning = true;
            _car.Model.TryShift(F4DGear.D); _car.Model.ToggleParkingBrake();
            var engine = Voice(_audio.SoundSet.IdleLoop); var previous = 0f;
            foreach (var speed in new[] { 5f, 10f, 15f, 20f })
            {
                for (var i = 0; i < 500 && _car.SpeedKmh < speed; i++) _car.Model.Step(1, 0, 0, .02f);
                Assert.That(_car.SpeedKmh, Is.GreaterThanOrEqualTo(speed));
                yield return new WaitForSecondsRealtime(.7f);
                Assert.That(_audio.State.SpeedKmh, Is.EqualTo(_car.SpeedKmh).Within(.01));
                Assert.That(_audio.State.InDrive, Is.True);
                Assert.That(_audio.State.Rpm, Is.EqualTo(2100).Within(.01));
                Assert.That(engine.pitch, Is.GreaterThan(previous + .15f), $"{speed} km/h");
                Assert.That(engine.volume, Is.EqualTo(.7f * _audio.SoundSet.EngineGain).Within(.001), "Không dùng volume giả tiếng máy thấp");
                previous = engine.pitch;
            }
        }

        [UnityTest]
        public IEnumerator Giu_ga_RPM_cao_nhung_tieng_may_len_dan_theo_toc_do_R_chi_toi_muc_3_6_volume_giu_nguyen()
        {
            yield return Open(); _adapter.enabled = false;
            var engine = Voice(_audio.SoundSet.IdleLoop); var beep = Voice(_audio.SoundSet.ReverseBeep);
            var sourceCount = _audio.GetComponents<AudioSource>().Length;
            var previous = 0f;
            // Cố tình RPM/tải luôn tối đa: tiếng máy vẫn phải đi từ thấp lên, không được nhảy mức 10.
            foreach (var speed in new[] { 0f, 2f, 4f, 6f, 8f, 12f, 20f, 28f })
            {
                var reverse = speed <= 8;
                _audio.SetState(new VehicleAudioState(VehicleEnginePhase.Running, 3000, 1,
                    reverse, speedKmh: speed, inDrive: true));
                yield return new WaitForSecondsRealtime(.8f);
                var targetPitch = 1f + 2.1f * speed / 28;
                Assert.That(engine.pitch, Is.EqualTo(targetPitch).Within(.05), $"{speed} km/h");
                Assert.That(engine.pitch, Is.GreaterThan(previous + .1f)); previous = engine.pitch;
                Assert.That(engine.volume, Is.EqualTo(.7f * _audio.SoundSet.EngineGain).Within(.001));
                Assert.That(engine.clip, Is.SameAs(_audio.SoundSet.IdleLoop)); Assert.That(engine.isPlaying, Is.True);
                Assert.That(_audio.GetComponents<AudioSource>().Length, Is.EqualTo(sourceCount));
                Assert.That(beep.isPlaying, Is.EqualTo(reverse)); Assert.That(beep.pitch, Is.EqualTo(1));
            }
            // Nhả ga/phanh giảm tốc: cao độ phải hạ dần; âm lượng vẫn không đổi.
            _audio.SetState(new VehicleAudioState(VehicleEnginePhase.Running, 3000, 1,
                reverse: true, speedKmh: 8, inDrive: true));
            yield return new WaitForSecondsRealtime(.8f);
            Assert.That(engine.pitch, Is.EqualTo(1.6f).Within(.05));
            _audio.SetState(new VehicleAudioState(VehicleEnginePhase.Running, 3000, 1, inDrive: true));
            yield return new WaitForSecondsRealtime(.8f);
            Assert.That(engine.pitch, Is.EqualTo(1f).Within(.05));
            Assert.That(engine.volume, Is.EqualTo(.7f * _audio.SoundSet.EngineGain).Within(.001));
            _session.TogglePause(); yield return Flush(); Assert.That(engine.isPlaying, Is.False);
            _session.TogglePause(); yield return Flush(); Assert.That(engine.isPlaying, Is.True);
            VehicleAudioSettings.SetMuted(true); yield return Flush(); Assert.That(engine.isPlaying, Is.False);
            VehicleAudioSettings.SetMuted(false); yield return Flush(); Assert.That(engine.isPlaying, Is.True);
            _audio.SetState(new VehicleAudioState(VehicleEnginePhase.Off, 0));
            yield return new WaitForSecondsRealtime(.3f); Assert.That(engine.isPlaying, Is.False);
        }

        [UnityTest]
        public IEnumerator Nha_chia_som_huy_de_khong_no_may_khong_tu_loop_hay_phat_tieng_tat()
        {
            yield return Open();
            _car.Cabin.GlowSeconds = 0;
            _car.Cabin.TryDo(CabinAction.MainSwitchOn); _car.Cabin.TryDo(CabinAction.KeyOn);
            _car.Cabin.TryDo(CabinAction.KeyStartPress); yield return Flush();
            Assert.That(_audio.StartCount, Is.EqualTo(1));
            _car.Cabin.TryDo(CabinAction.KeyStartRelease); yield return Flush();
            Assert.That(_car.Cabin.Engine, Is.EqualTo(EngineState.Off));
            Assert.That(_audio.StopCount, Is.Zero);
            Assert.That(Voice(_audio.SoundSet.EngineStart).isPlaying, Is.False);
            Assert.That(Voice(_audio.SoundSet.IdleLoop).isPlaying, Is.False);
        }

        [UnityTest]
        public IEnumerator Pause_giu_tieng_de_va_huy_lich_idle_cho_resume_UI_van_phat_khi_timescale_0()
        {
            yield return Open();
            _car.StartEngineNow(); yield return new WaitForSecondsRealtime(.2f);
            var intro = Voice(_audio.SoundSet.EngineStart);
            _session.TogglePause(); yield return Flush();
            Assert.That(_audio.Paused, Is.True);
            var sample = intro.timeSamples;
            var ui = Object.FindAnyObjectByType<UiAudio>(); var count = ui.PlayedCount;
            UiAudio.Play(UiSound.Click); yield return new WaitForSecondsRealtime(.3f);
            Assert.That(ui.PlayedCount, Is.EqualTo(count + 1));
            Assert.That(intro.timeSamples, Is.EqualTo(sample).Within(256));
            Assert.That(Voice(_audio.SoundSet.IdleLoop).isPlaying, Is.False);
            _session.TogglePause(); yield return new WaitForSecondsRealtime(2.5f);
            Assert.That(_audio.Paused, Is.False); Assert.That(_audio.StartCount, Is.EqualTo(1));
            Assert.That(Voice(_audio.SoundSet.IdleLoop).isPlaying, Is.True);
        }

        [UnityTest]
        public IEnumerator Setting_doi_ngay_cho_hai_bo_phat_mute_dung_het_unmute_khong_phat_bu_de_coi()
        {
            yield return Open(); _car.StartEngineNow(); yield return new WaitForSecondsRealtime(2.5f);
            var go = new GameObject("TestSecondVehicleAudio"); _created.Add(go);
            var other = go.AddComponent<VehicleAudio>(); other.Configure(_audio.SoundSet);
            other.SetState(new VehicleAudioState(VehicleEnginePhase.Running, 830)); yield return Flush();
            Assert.That(other.StartCount, Is.Zero);
            var firstVoice = Voice(_audio.SoundSet.IdleLoop);
            var secondVoice = other.GetComponents<AudioSource>().Single(s => s.clip == other.SoundSet.IdleLoop);
            var firstVolume = firstVoice.volume; var secondVolume = secondVoice.volume;
            Assert.That(firstVolume, Is.GreaterThan(0)); Assert.That(secondVolume, Is.GreaterThan(0));
            // 0,7 → 0,35 phải giảm đúng nửa ngay trong callback, độc lập mức tải của từng xe.
            VehicleAudioSettings.SetVolume(.35f);
            Assert.That(firstVoice.volume, Is.EqualTo(firstVolume * .5f).Within(.001));
            Assert.That(secondVoice.volume, Is.EqualTo(secondVolume * .5f).Within(.001));
            yield return Flush();
            var start = _audio.StartCount;
            VehicleAudioSettings.SetMuted(true); yield return Flush();
            Assert.That(_audio.GetComponents<AudioSource>().All(s => !s.isPlaying), Is.True);
            Assert.That(other.GetComponents<AudioSource>().All(s => !s.isPlaying), Is.True);
            Assert.That(_audio.Play(VehicleSound.Horn), Is.False);
            VehicleAudioSettings.SetMuted(false); yield return Flush();
            Assert.That(Voice(_audio.SoundSet.IdleLoop).isPlaying, Is.True); Assert.That(_audio.StartCount, Is.EqualTo(start));
            VehicleAudioSettings.SetVolume(0); yield return Flush();
            Assert.That(_audio.GetComponents<AudioSource>().All(s => !s.isPlaying), Is.True);
            Assert.That(Object.FindAnyObjectByType<UiAudio>().Settings.Muted, Is.False);
        }

        [UnityTest]
        public IEnumerator Control_trong_Pause_luu_setting_dung_cue_UI_va_dong_bo_khong_click_them()
        {
            yield return Open(); _session.TogglePause(); yield return Flush();
            var panel = Object.FindAnyObjectByType<VehicleAudioSettingsUI>();
            Assert.That(panel, Is.Not.Null);
            var slider = panel.GetComponentInChildren<Slider>();
            var ui = Object.FindAnyObjectByType<UiAudio>(); var before = ui.PlayedCount;
            slider.value = 32; yield return Flush();
            Assert.That(VehicleAudioSettings.Volume, Is.EqualTo(.32f).Within(.001));
            Assert.That(PlayerPrefs.GetFloat(VehicleAudioSettings.VolumeKey), Is.EqualTo(.32f).Within(.001));
            Assert.That(ui.PlayedCount, Is.EqualTo(before + 1)); Assert.That(ui.LastPlayed, Is.EqualTo(UiSound.Click));
            before = ui.PlayedCount; slider.value = 32; yield return Flush();
            Assert.That(ui.PlayedCount, Is.EqualTo(before));
            var mute = panel.GetComponentInChildren<UiHoverFx>();
            mute.OnPointerClick(new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left }); yield return Flush();
            Assert.That(VehicleAudioSettings.Muted, Is.True); Assert.That(ui.PlayedCount, Is.EqualTo(before + 1));
            before = ui.PlayedCount; panel.gameObject.SetActive(false); panel.gameObject.SetActive(true); yield return Flush();
            Assert.That(ui.PlayedCount, Is.EqualTo(before), "Refresh setting không tự phát Click");
        }

        private IEnumerator Key(Keyboard keyboard, UnityEngine.InputSystem.Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key)); InputSystem.Update(); keyboard.MakeCurrent();
            typeof(F4DDriveAudio).GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(_adapter, null);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState()); InputSystem.Update();
            yield return Flush();
        }

        [UnityTest]
        public IEnumerator Coi_can_nguon_quat_can_dien_len_xuong_F4D_khong_phat_am_cua()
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
                var before = _audio.CueCount;
                yield return Key(keyboard, UnityEngine.InputSystem.Key.H);
                Assert.That(_audio.CueCount, Is.EqualTo(before), "Tắt nguồn chính không có còi");
                _car.Cabin.TryDo(CabinAction.MainSwitchOn); yield return Flush(); before = _audio.CueCount;
                yield return Key(keyboard, UnityEngine.InputSystem.Key.H);
                Assert.That(_audio.CueCount, Is.EqualTo(before + 1)); Assert.That(_audio.LastCue, Is.EqualTo(VehicleSound.Horn));
                yield return Key(keyboard, UnityEngine.InputSystem.Key.G); Assert.That(_adapter.FanWanted, Is.True);
                Assert.That(Voice(_audio.SoundSet.FanLoop).isPlaying, Is.False);
                _car.Cabin.TryDo(CabinAction.KeyOn); yield return Flush(); Assert.That(Voice(_audio.SoundSet.FanLoop).isPlaying, Is.True);
                _car.Cabin.TryDo(CabinAction.KeyOff); yield return Flush(); Assert.That(Voice(_audio.SoundSet.FanLoop).isPlaying, Is.False);
                _car.Model.ToggleParkingBrake(); before = _audio.CueCount;
                Assert.That(_session.TryExit(), Is.False); yield return Flush(); Assert.That(_audio.CueCount, Is.EqualTo(before));
                _car.Model.ToggleParkingBrake(); Assert.That(_session.TryExit(), Is.True); yield return Flush();
                Assert.That(_audio.CueCount, Is.EqualTo(before), "Xuống F4D không có tiếng cửa");
                yield return new WaitForSecondsRealtime(1.8f);
                Assert.That(_audio.CueCount, Is.EqualTo(before), "Không còn tiếng đóng cửa hẹn trễ");
                _session.Enter(); yield return Flush();
                Assert.That(_audio.CueCount, Is.EqualTo(before), "Lên F4D không có tiếng cửa");
                Assert.That(_audio.Play(VehicleSound.DoorOpen), Is.False);
                Assert.That(_audio.Play(VehicleSound.DoorClose), Is.False);
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard); if (previous != null && previous.added) previous.MakeCurrent();
                InputSystem.settings = originalInput; originalInput.hideFlags = originalInputFlags;
                if (testInput != null) Object.Destroy(testInput);
            }
        }

        [UnityTest]
        public IEnumerator Unload_xoa_nguon_xe_ve_menu_khong_au_to_play_va_vao_lai_khong_nhan_component()
        {
            yield return Open(); _car.StartEngineNow(); yield return Flush(); var previous = _audio;
            yield return SceneManager.LoadSceneAsync(SceneNames.MainMenu); yield return Flush();
            Assert.That(previous == null, Is.True);
            Assert.That(Object.FindObjectsByType<VehicleAudio>().Length, Is.Zero);
            yield return SceneManager.LoadSceneAsync(SceneNames.ApronF4DDrive); yield return Flush();
            var current = Object.FindAnyObjectByType<VehicleAudio>();
            Assert.That(Object.FindObjectsByType<VehicleAudio>().Length, Is.EqualTo(1));
            Assert.That(current.StartCount, Is.Zero); Assert.That(current.GetComponents<F4DDriveAudio>().Length, Is.EqualTo(1));
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator Bank_F16D_chay_duoc_voi_bo_phat_chung_ma_khong_can_scene_F16D()
        {
            yield return Open();
            var bank = UnityEditor.AssetDatabase.LoadAssetAtPath<VehicleSoundSet>(
                "Assets/_AGVS/ScriptableObjects/Config/Vehicles/VS_F16D.asset");
            var go = new GameObject("TestF16DStandalone"); _created.Add(go);
            var audio = go.AddComponent<VehicleAudio>(); audio.Configure(bank);
            audio.SetState(new VehicleAudioState(VehicleEnginePhase.Off, 0));
            audio.SetState(new VehicleAudioState(VehicleEnginePhase.Running, 800));
            yield return new WaitForSecondsRealtime(3.6f);
            Assert.That(audio.StartCount, Is.EqualTo(1));
            AudioSource Get(AudioClip clip) => audio.GetComponents<AudioSource>().Single(s => s.clip == clip);
            Assert.That(Get(bank.IdleLoop).isPlaying, Is.True); Assert.That(Get(bank.IdleLoop).volume, Is.GreaterThan(0));
            audio.SetState(new VehicleAudioState(VehicleEnginePhase.Running, 1600, 1)); yield return new WaitForSecondsRealtime(.4f);
            Assert.That(Get(bank.ForwardLoop).volume, Is.GreaterThan(0)); Assert.That(Get(bank.IdleLoop).volume, Is.Zero);
            audio.SetState(new VehicleAudioState(VehicleEnginePhase.Running, 1600, .5f, true)); yield return new WaitForSecondsRealtime(.4f);
            Assert.That(Get(bank.ReverseLoop).volume, Is.GreaterThan(0)); Assert.That(Get(bank.ReverseBeep).pitch, Is.EqualTo(1));
            var beforeDoors = audio.CueCount;
            Assert.That(audio.Play(VehicleSound.DoorOpen), Is.True); yield return Flush();
            Assert.That(audio.LastCue, Is.EqualTo(VehicleSound.DoorOpen));
            Assert.That(audio.Play(VehicleSound.DoorClose), Is.True); yield return Flush();
            Assert.That(audio.LastCue, Is.EqualTo(VehicleSound.DoorClose));
            Assert.That(audio.CueCount, Is.EqualTo(beforeDoors + 2), "Giữ hai âm cửa để F16D dùng được");
            Assert.That(_audio.StartCount, Is.Zero, "Bank F16D không tự làm xe F4D nổ máy");
        }
#endif
    }
}
