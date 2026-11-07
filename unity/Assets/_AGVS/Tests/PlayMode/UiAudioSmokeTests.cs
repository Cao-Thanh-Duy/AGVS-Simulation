using System.Collections;
using System.Linq;
using AGVS.Training;
using AGVS.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace AGVS.Tests
{
    public sealed class UiAudioSmokeTests
    {
        private UiAudioSettings _before;
        [SetUp] public void Remember() => _before = UiAudioSettings.Load();
        [UnityTearDown] public IEnumerator Restore()
        {
            Time.timeScale = 1; _before.Save();
            var audio = Object.FindAnyObjectByType<UiAudio>();
            if (audio != null) { audio.Settings.Volume = _before.Volume; audio.Settings.Muted = _before.Muted; audio.ApplySettings(); }
            yield return null;
        }
        [UnityTest]
        public IEnumerator Mp3_phat_day_du_khong_bi_cat_o_moc_03_giay()
        {
            SceneManager.LoadScene("F4D_Explore"); yield return null;
            yield return new WaitForSecondsRealtime(.2f);
            var audio = Object.FindAnyObjectByType<UiAudio>();
            audio.Settings.Muted = false; audio.Settings.Volume = .7f; audio.ApplySettings();
            var clip = audio.SoundSet.Find(UiSound.DemoEnd).Clips[0];
            Assert.That(clip.length, Is.GreaterThan(1f), "Phải dùng toàn bộ MP3 gốc, không phải WAV 0,3 giây cũ");
            UiAudio.Play(UiSound.DemoEnd); yield return null; yield return null;
            var voice = audio.GetComponents<AudioSource>().First(source => source.isPlaying);
            Assert.That(audio.LastClip, Is.SameAs(clip));
            yield return new WaitForSecondsRealtime(.45f);
            Assert.That(voice.isPlaying, Is.True, "Âm phải tiếp tục sau giới hạn 0,3 giây cũ");
            yield return new WaitForSecondsRealtime(clip.length + .2f);
            Assert.That(voice.isPlaying, Is.False, "Âm kết thúc tự nhiên, không lặp");
        }

        [UnityTest]
        public IEnumerator Click_co_dinh_chi_phat_am_da_chon_ma_khong_xoa_list()
        {
            SceneManager.LoadScene("F4D_Explore"); yield return null;
            yield return new WaitForSecondsRealtime(.2f);
            var audio = Object.FindAnyObjectByType<UiAudio>();
            var original = audio.SoundSet;
            var temporary = Object.Instantiate(original);
            var cue = temporary.Find(UiSound.Click);
            var selected = cue.Clips[1];
            var count = cue.Clips.Length;
            cue.SetPlayback(UiClipPlayback.Fixed, selected);
            try
            {
                audio.Configure(temporary); audio.Settings.Muted = false; audio.Settings.Volume = .7f; audio.ApplySettings();
                for (var i = 0; i < 4; i++)
                {
                    yield return new WaitForSecondsRealtime(.1f);
                    var before = audio.PlayedCount;
                    UiAudio.Play(UiSound.Click); yield return null; yield return null;
                    Assert.That(audio.PlayedCount, Is.EqualTo(before + 1));
                    Assert.That(audio.LastClip, Is.SameAs(selected));
                    Assert.That(cue.Clips.Length, Is.EqualTo(count));
                }
            }
            finally { audio.Configure(original); Object.Destroy(temporary); }
        }

        [UnityTest]
        public IEnumerator Bon_canh_co_mixer_va_cai_dat_hoat_dong_khi_tam_dung()
        {
            foreach (var scene in new[] { "F4D_Explore", "F16D_Explore", "Towbar_Explore", "Dolly_Explore" })
            {
                SceneManager.LoadScene(scene); yield return null; yield return new WaitForSecondsRealtime(.2f);
                var audio = Object.FindAnyObjectByType<UiAudio>(); var ui = Object.FindAnyObjectByType<ExploreUI>();
                Assert.That(audio, Is.Not.Null, scene); Assert.That(audio.SoundSet, Is.Not.Null);
                Assert.That(Object.FindObjectsByType<UiAudio>().Length, Is.EqualTo(1));
                Assert.That(audio.GetComponents<AudioSource>().All(s => s.spatialBlend == 0 && s.ignoreListenerPause && s.outputAudioMixerGroup == audio.SoundSet.UiGroup), Is.True);
                ui.HideIntro(); ui.ShowPause(); Time.timeScale = 0;
                var slider = ui.GetComponentsInChildren<Slider>(true).First(s => s.name == "UiVolume");
                slider.value = 43; Assert.That(audio.Settings.Volume, Is.EqualTo(.43f).Within(.001));
                Assert.That(UiAudioSettings.Load().Volume, Is.EqualTo(.43f).Within(.001));
                audio.Settings.Muted = false; audio.ApplySettings();
                yield return new WaitForSecondsRealtime(.15f);
                var before = audio.PlayedCount;
                UiAudio.Play(UiSound.Click); UiAudio.Play(UiSound.CardOpen); UiAudio.Play(UiSound.Complete);
                yield return null; yield return null;
                Assert.That(audio.PlayedCount, Is.EqualTo(before + 1)); Assert.That(audio.LastPlayed, Is.EqualTo(UiSound.Complete));
                audio.Settings.Muted = true; audio.ApplySettings();
                yield return new WaitForSecondsRealtime(.1f); before = audio.PlayedCount;
                UiAudio.Play(UiSound.Click); yield return null; yield return null;
                Assert.That(audio.PlayedCount, Is.EqualTo(before));
                audio.Settings.Muted = false; audio.ApplySettings();
                Assert.That(audio.SoundSet.Mixer.GetFloat("UIVolume", out var db), Is.True);
                Assert.That(db, Is.EqualTo(UiAudioSettings.ToDecibels(.43f)).Within(.01));
                Time.timeScale = 1;
            }
        }
    }
}
