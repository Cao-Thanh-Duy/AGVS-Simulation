using System.Linq;
using AGVS.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AGVS.Tests
{
    public sealed class UiAudioTests
    {
        [TestCase(0f, -80f)] [TestCase(1f, 0f)] [TestCase(.5f, -6.0206f)]
        public void Am_luong_tuyen_tinh_doi_sang_dB(float value, float expected)
            => Assert.That(UiAudioSettings.ToDecibels(value), Is.EqualTo(expected).Within(.01f));
        [Test]
        public void Tat_tieng_khong_mat_muc_am_luong()
        {
            var s = new UiAudioSettings { Volume = .42f, Muted = true };
            Assert.That(s.Decibels, Is.EqualTo(-80f));
            s.Muted = false; Assert.That(s.Volume, Is.EqualTo(.42f));
            s.Volume = 2; Assert.That(s.Volume, Is.EqualTo(1));
            s.Volume = -1; Assert.That(s.Volume, Is.Zero);
        }
        [Test]
        public void Tai_lai_dung_cai_dat_da_luu()
        {
            var before = UiAudioSettings.Load();
            try
            {
                new UiAudioSettings { Volume = .37f, Muted = true }.Save();
                var restored = UiAudioSettings.Load();
                Assert.That(restored.Volume, Is.EqualTo(.37f).Within(.001)); Assert.That(restored.Muted, Is.True);
            }
            finally { before.Save(); }
        }
        [Test]
        public void Mp3_giu_nguyen_byte_nguon_va_thoi_luong_khong_bi_cat()
        {
            const string report = "Assets/_AGVS/Audio/AUDIO_QA.csv";
            var lines = System.IO.File.ReadAllLines(report);
            Assert.That(lines.Length, Is.EqualTo(19));
            foreach (var row in lines.Skip(1))
            {
                var values = row.Split(',');
                var path = "Assets/_AGVS/Audio/UI/" + values[0];
                using var hash = System.Security.Cryptography.SHA256.Create();
                using var stream = System.IO.File.OpenRead(path);
                var actual = System.BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
                Assert.That(actual, Is.EqualTo(values[1]), path);
                Assert.That(values[1], Is.EqualTo(values[2]), path);
                Assert.That(values[3], Is.EqualTo("true"), path);
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                Assert.That(clip.samples, Is.EqualTo(int.Parse(values[5])), path);
                Assert.That(clip.length, Is.EqualTo(float.Parse(values[4], System.Globalization.CultureInfo.InvariantCulture)).Within(.001f), path);
            }
        }

        [Test]
        public void ID_cue_con_lai_giu_nguyen_khi_tinh_gon_bo_am()
        {
            Assert.That(System.Enum.GetValues(typeof(UiSound)).Cast<UiSound>().Select(sound => (int)sound),
                Is.EqualTo(new[] { 0, 1, 3, 4, 7, 12, 15, 16, 17, 18, 19 }));
        }

        [Test]
        public void Bo_am_du_11_su_kien_18_clip_va_import_dung()
        {
            var set = AssetDatabase.LoadAssetAtPath<UiSoundSet>("Assets/_AGVS/ScriptableObjects/Config/UiSoundSet.asset");
            Assert.That(set, Is.Not.Null); Assert.That(set.Cues.Length, Is.EqualTo(11));
            var count = 0;
            foreach (UiSound sound in System.Enum.GetValues(typeof(UiSound)))
            {
                var cue = set.Find(sound); Assert.That(cue, Is.Not.Null, sound.ToString());
                Assert.That(cue.Clips, Is.Not.Empty, sound.ToString());
                foreach (var clip in cue.Clips)
                {
                    count++; Assert.That(clip, Is.Not.Null);
                    var importer = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(clip));
                    Assert.That(importer.forceToMono, Is.True); Assert.That(importer.loadInBackground, Is.False);
                    var sample = importer.defaultSampleSettings;
                    Assert.That(sample.preloadAudioData, Is.True);
                    Assert.That(sample.loadType, Is.EqualTo(AudioClipLoadType.DecompressOnLoad));
                    Assert.That(sample.compressionFormat, Is.EqualTo(AudioCompressionFormat.PCM));
                    Assert.That(AssetDatabase.GetAssetPath(clip), Does.EndWith(".mp3"));
                }
            }
            Assert.That(count, Is.EqualTo(18));
            foreach (var group in new[] { "Master", "UI", "Vehicle", "Ambience" })
                Assert.That(set.Mixer.FindMatchingGroups(group), Is.Not.Empty, group);
            Assert.That(set.Mixer.GetFloat("UIVolume", out _), Is.True);
            Assert.That(set.Mixer.GetFloat("MasterVolume", out _), Is.True);
        }
    }
}
