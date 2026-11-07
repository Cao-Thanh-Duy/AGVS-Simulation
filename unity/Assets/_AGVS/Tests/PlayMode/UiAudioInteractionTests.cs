using System.Collections;
using System.Linq;
using AGVS.Training;
using AGVS.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AGVS.Tests
{
    public sealed class UiAudioInteractionTests
    {
        private UiAudioSettings _settingsBefore;
        private OrbitSettings _orbitBefore;
        private const string ExploreKey = "agvs.explore.BLISS-FOX_F4D";
        private bool _hadExplore, _hadExploreTotal;
        private string _exploreBefore;
        private int _exploreTotalBefore;
        [SetUp] public void Remember()
        {
            _settingsBefore = UiAudioSettings.Load(); _orbitBefore = OrbitSettings.Load();
            // Develop lưu tiến độ qua các lần mở cảnh; cô lập test và phục hồi dữ liệu người dùng.
            _hadExplore = PlayerPrefs.HasKey(ExploreKey);
            _hadExploreTotal = PlayerPrefs.HasKey(ExploreKey + ".total");
            _exploreBefore = PlayerPrefs.GetString(ExploreKey);
            _exploreTotalBefore = PlayerPrefs.GetInt(ExploreKey + ".total");
            PlayerPrefs.DeleteKey(ExploreKey); PlayerPrefs.DeleteKey(ExploreKey + ".total");
            PlayerPrefs.Save();
        }
        [UnityTearDown] public IEnumerator Restore()
        {
            Time.timeScale = 1; _settingsBefore.Save(); _orbitBefore.Save();
            if (_hadExplore) PlayerPrefs.SetString(ExploreKey, _exploreBefore); else PlayerPrefs.DeleteKey(ExploreKey);
            if (_hadExploreTotal) PlayerPrefs.SetInt(ExploreKey + ".total", _exploreTotalBefore); else PlayerPrefs.DeleteKey(ExploreKey + ".total");
            PlayerPrefs.Save();
            var audio = Object.FindAnyObjectByType<UiAudio>();
            if (audio != null)
            {
                audio.Settings.Volume = _settingsBefore.Volume; audio.Settings.Muted = _settingsBefore.Muted;
                audio.ApplySettings();
            }
            yield return null;
        }

        private static IEnumerator Open(string scene = "F4D_Explore")
        {
            SceneManager.LoadScene(scene); yield return null; yield return Resources.UnloadUnusedAssets(); yield return new WaitForSecondsRealtime(.15f);
            Object.FindAnyObjectByType<ExploreController>().enabled = false;
            var audio = Object.FindAnyObjectByType<UiAudio>();
            audio.Settings.Volume = .7f; audio.Settings.Muted = false; audio.ApplySettings();
        }
        private static PointerEventData Pointer() => new(EventSystem.current) { button = PointerEventData.InputButton.Left };
        // Màn giới thiệu và menu Pause đều có nút Settings; test thao tác đúng nút trong menu Pause.
        private static UiHoverFx Button(ExploreUI ui, string name) => ui.GetComponentsInChildren<UiHoverFx>(true).Single(b =>
            (b.name == name || (name == "InvertX" && b.name == "InvertY")) &&
            (name != "Settings" || b.transform.parent.name == "Menu"));
        private static IEnumerator Flush() { yield return null; yield return null; yield return new WaitForSecondsRealtime(.07f); }

        [UnityTest]
        public IEnumerator Nut_co_the_tat_rieng_Hover_Click_va_van_nhan_thao_tac()
        {
            yield return Open();
            var ui = Object.FindAnyObjectByType<ExploreUI>(); var audio = Object.FindAnyObjectByType<UiAudio>();
            var button = UiFactory.Button(ui.transform, "AudioTestButton", "Test", Color.white, Color.gray, Color.black,
                playHoverSound: false, playClickSound: false);
            var clicked = 0; button.Clicked += () => clicked++;
            var before = audio.PlayedCount;
            button.OnPointerEnter(Pointer()); button.OnPointerClick(Pointer()); yield return Flush();
            Assert.That(audio.PlayedCount, Is.EqualTo(before)); Assert.That(clicked, Is.EqualTo(1));
            button.PlayHoverSound = true;
            button.OnPointerExit(Pointer()); button.OnPointerEnter(Pointer()); yield return Flush();
            Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Hover));
            before = audio.PlayedCount;
            button.OnPointerEnter(Pointer()); yield return Flush();
            Assert.That(audio.PlayedCount, Is.EqualTo(before), "Giữ con trỏ trên nút không phát Hover mỗi frame");
            button.PlayClickSound = true; button.OnPointerClick(Pointer()); yield return Flush();
            Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Click)); Assert.That(clicked, Is.EqualTo(2));
            Object.Destroy(button.gameObject);
        }

        [UnityTest]
        public IEnumerator Bon_canh_toggle_mute_va_slider_chi_phat_khi_doi_gia_tri()
        {
            foreach (var scene in new[] { "F4D_Explore", "F16D_Explore", "Towbar_Explore", "Dolly_Explore" })
            {
                yield return Open(scene);
                var ui = Object.FindAnyObjectByType<ExploreUI>(); var audio = Object.FindAnyObjectByType<UiAudio>();
                // Các callback camera của controller đã nối ở Start, chỉ tắt vòng Update để test không nhận chuột thật.
                ui.HideIntro(); ui.ShowPause(); yield return Flush();
                Button(ui, "Settings").OnPointerClick(Pointer()); yield return Flush(); Time.timeScale = 0;
                Assert.That(Button(ui, "Resume").PlayClickSound, Is.True, scene);
                Assert.That(Button(ui, "UiMute").PlayClickSound, Is.False, scene);
                Assert.That(Button(ui, "InvertX").PlayClickSound, Is.False, scene);
                Button(ui, "InvertX").OnPointerClick(Pointer()); yield return Flush();
                Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Click), scene);
                var mute = Button(ui, "UiMute"); var before = audio.PlayedCount;
                mute.OnPointerClick(Pointer()); yield return Flush();
                Assert.That(audio.Settings.Muted, Is.True); Assert.That(UiAudioSettings.Load().Muted, Is.True);
                Assert.That(audio.PlayedCount, Is.EqualTo(before), "Bật mute phải im ngay");
                Assert.That(audio.GetComponents<AudioSource>().Any(s => s.isPlaying), Is.False);
                mute.OnPointerClick(Pointer()); yield return Flush();
                Assert.That(audio.Settings.Muted, Is.False); Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Click));
                var volume = ui.GetComponentsInChildren<Slider>(true).Single(s => s.name == "UiVolume");
                volume.value = 43; yield return Flush();
                Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Click));
                Assert.That(UiAudioSettings.Load().Volume, Is.EqualTo(.43f).Within(.001));
                before = audio.PlayedCount; volume.value = 43; yield return Flush();
                Assert.That(audio.PlayedCount, Is.EqualTo(before));
                // DS v8 thay slider tốc độ demo bằng bốn nút; giữ hợp đồng chỉ Click khi đổi nấc.
                ui.SetDemoPlayback(false, 1f); yield return Flush();
                var notch = Button(ui, "Speed3"); before = audio.PlayedCount;
                notch.OnPointerClick(Pointer()); yield return Flush();
                Assert.That(audio.PlayedCount, Is.EqualTo(before + 1)); Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Click));
                before = audio.PlayedCount; notch.OnPointerClick(Pointer()); yield return Flush();
                Assert.That(audio.PlayedCount, Is.EqualTo(before), "Bấm lại nấc đang chọn không phát Click thừa");
                before = audio.PlayedCount; ui.SetDemoPlayback(false, 1f); yield return Flush();
                Assert.That(audio.PlayedCount, Is.EqualTo(before), "Đồng bộ UI không phát Click");
                Button(ui, "Speed0").OnPointerClick(Pointer()); yield return Flush();
                Assert.That(audio.PlayedCount, Is.EqualTo(before + 1)); Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Click));
                var zoom = Button(ui, "ZoomPlus");
                zoom.OnPointerClick(Pointer()); yield return Flush();
                Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Click));
                for (var i = 0; i < 8; i++) zoom.OnPointerClick(Pointer());
                yield return Flush();
                before = audio.PlayedCount;
                zoom.OnPointerClick(Pointer()); yield return Flush();
                Assert.That(audio.PlayedCount, Is.EqualTo(before + 1), "Nút +/- chạm giới hạn vẫn là thao tác Click");
                Button(ui, "ZoomMinus").OnPointerClick(Pointer()); yield return Flush();
                Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Click));
                before = audio.PlayedCount;
                ui.HidePause(); yield return Flush();
                Assert.That(audio.PlayedCount, Is.EqualTo(before + 1));
                Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Click));
                Time.timeScale = 1;
            }
        }

        [UnityTest]
        public IEnumerator Am_dai_khong_bi_cat_khi_phat_nhieu_cue_va_pitch_doc_lap()
        {
            yield return Open();
            var audio = Object.FindAnyObjectByType<UiAudio>();
            // Cố định pitch trên bản sao để test nguồn chính, không phụ thuộc tuning người dùng.
            var original = audio.SoundSet;
            var temporary = Object.Instantiate(original);
            var cue = temporary.Find(UiSound.DemoEnd);
            // MP3 thật dài 1,83 s có thể đã hết tự nhiên sau 6 Flush ở FPS thấp. Dùng bản PCM
            // kéo dài chỉ trong test để luôn kiểm tra đủ 6 cue chồng, không sửa clip/tuning dự án.
            var seed = cue.Clips[0]; var pcm = new float[seed.samples * seed.channels];
            Assert.That(seed.GetData(pcm, 0), Is.True);
            var extended = new float[pcm.Length * 16];
            for (var i = 0; i < 16; i++) System.Array.Copy(pcm, 0, extended, i * pcm.Length, pcm.Length);
            var longClip = AudioClip.Create("Test_LongCue_Only", seed.samples * 16, seed.channels, seed.frequency, false);
            Assert.That(longClip.SetData(extended, 0), Is.True);
            var stable = new UiSoundSet.Cue(UiSound.DemoEnd, new[] { longClip }, cue.Volume, 0f);
            temporary.Configure(temporary.Mixer, temporary.UiGroup,
                temporary.Cues.Select(c => c.Event == UiSound.DemoEnd ? stable : c).ToArray());
            audio.Configure(temporary);
            try
            {
                UiAudio.Play(UiSound.DemoEnd); yield return null; yield return null;
                var main = audio.GetComponent<AudioSource>();
                Assert.That(main.isPlaying, Is.True); Assert.That(main.pitch, Is.EqualTo(1f));
                // Sáu yêu cầu liên tiếp từng làm quay vòng 4 nguồn và Stop đuôi MP3 trước đó.
                for (var i = 0; i < 6; i++)
                {
                    UiAudio.Play(i % 2 == 0 ? UiSound.Hover : UiSound.Click);
                    yield return Flush();
                    Assert.That(main.isPlaying, Is.True, "Âm dài phải tiếp tục sau cả 6 cue, không bị Stop khi tái dùng nguồn");
                    Assert.That(main.pitch, Is.EqualTo(1f), "Hover/Click không đổi cao độ âm đang chạy");
                }
                var sources = audio.GetComponents<AudioSource>();
                Assert.That(sources.Length, Is.GreaterThan(1));
                Assert.That(sources.All(s => s.spatialBlend == 0 && s.ignoreListenerPause && s.outputAudioMixerGroup == audio.SoundSet.UiGroup), Is.True);
                audio.enabled = false; yield return null;
                Assert.That(sources.Any(s => s.isPlaying), Is.False, "Disable dừng mọi nguồn, không để đuôi sang cảnh khác");
            }
            finally { audio.enabled = false; audio.Configure(original); Object.Destroy(temporary); Object.Destroy(longClip); }
        }
        [UnityTest]
        public IEnumerator Hover_bo_phan_xe_khong_phat_am_nhung_nut_UI_van_co_Hover()
        {
            yield return Open();
            var controller = Object.FindAnyObjectByType<ExploreController>();
            var audio = Object.FindAnyObjectByType<UiAudio>();
            var parts = Object.FindObjectsByType<VehiclePart>().Take(2).ToArray();
            Assert.That(parts.Length, Is.EqualTo(2));
            var setHover = typeof(ExploreController).GetMethod("SetHover", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            var before = audio.PlayedCount;
            setHover.Invoke(controller, new object[] { parts[0], null }); yield return Flush();
            setHover.Invoke(controller, new object[] { parts[1], null }); yield return Flush();
            Assert.That(audio.PlayedCount, Is.EqualTo(before), "Đổi bộ phận dưới con trỏ/tâm ngắm phải im lặng");
            var ui = Object.FindAnyObjectByType<ExploreUI>();
            Button(ui, "Resume").OnPointerEnter(Pointer()); yield return Flush();
            Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Hover));
        }

        [UnityTest]
        public IEnumerator Toast_Info_02_phat_duoc_va_thong_bao_toggle_khong_che_Click()
        {
            yield return Open();
            var audio = Object.FindAnyObjectByType<UiAudio>();
            var ui = Object.FindAnyObjectByType<ExploreUI>();
            var original = audio.SoundSet; var temporary = Object.Instantiate(original);
            var cue = temporary.Find(UiSound.ToastInfo);
            var clip = cue.Clips.Single(c => c.name == "SFX_UI_Toast_Info_02");
            cue.SetPlayback(UiClipPlayback.Fixed, clip);
            try
            {
                audio.Configure(temporary);
                ui.Toast("Kiểm tra Toast Info mới"); yield return Flush();
                Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.ToastInfo));
                Assert.That(audio.LastClip, Is.SameAs(clip));
                var before = audio.PlayedCount;
                UiAudio.Play(UiSound.Click);
                ui.Toast("Đổi chế độ nhãn bằng phím H", playSound: false); yield return Flush();
                Assert.That(audio.PlayedCount, Is.EqualTo(before + 1));
                Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Click));
            }
            finally { audio.Configure(original); Object.Destroy(temporary); }
        }

        [UnityTest]
        public IEnumerator Demo_bat_dau_va_chuyen_buoc_deu_im_lang()
        {
            yield return Open();
            var audio = Object.FindAnyObjectByType<UiAudio>();
            var player = Object.FindAnyObjectByType<PartDemoPlayer>();
            var part = Object.FindObjectsByType<VehiclePart>().First(p => p.HasDemo && p.GetDemo(0).Steps.Count >= 2);
            Time.timeScale = 4;
            try
            {
                var before = audio.PlayedCount;
                player.Play(part, part.GetDemo(0)); yield return null; yield return null;
                Assert.That(audio.PlayedCount, Is.EqualTo(before), "Bắt đầu demo không phát âm riêng");
                var timeout = Time.realtimeSinceStartup + 8f;
                while (player.StepIndex < 1 && Time.realtimeSinceStartup < timeout) yield return null;
                Assert.That(player.StepIndex, Is.GreaterThanOrEqualTo(1));
                yield return null; yield return null;
                Assert.That(audio.PlayedCount, Is.EqualTo(before), "Đổi bước chỉ đổi UI, không phát âm demo step");
            }
            finally { player.Stop(); Time.timeScale = 1; }
        }

        [UnityTest]
        public IEnumerator Xem_bo_phan_moi_khong_co_ToastInfo_va_van_giu_Complete()
        {
            yield return Open();
            var controller = Object.FindAnyObjectByType<ExploreController>();
            var audio = Object.FindAnyObjectByType<UiAudio>();
            var parts = Object.FindObjectsByType<VehiclePart>(FindObjectsInactive.Include);
            var first = parts.First(p => p.Zone == PartZone.Exterior);
            var last = parts.First(p => p != first);
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            var select = typeof(ExploreController).GetMethod("Select", flags);
            var progress = (ExploreProgress)typeof(ExploreController).GetField("_progress", flags).GetValue(controller);
            select.Invoke(controller, new object[] { first, false }); yield return Flush();
            Assert.That(progress.IsDiscovered(first.Id), Is.True);
            Assert.That(audio.LastPlayed, Is.Not.EqualTo(UiSound.ToastInfo), "Thông báo lần đầu chỉ hiện chữ");
            var before = audio.PlayedCount;
            select.Invoke(controller, new object[] { first, false }); yield return Flush();
            Assert.That(audio.PlayedCount, Is.EqualTo(before), "Mở lại cùng bộ phận không phát thông báo mới");
            foreach (var part in parts) if (part != last) progress.MarkDiscovered(part.Id);
            Assert.That(progress.DiscoveredCount, Is.EqualTo(progress.Total - 1));
            select.Invoke(controller, new object[] { last, false }); yield return Flush();
            Assert.That(progress.IsComplete, Is.True);
            Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Complete), "Đủ N/N vẫn có âm hoàn thành");
        }

    }
}
