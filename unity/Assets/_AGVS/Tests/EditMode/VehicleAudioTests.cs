using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using AGVS.Vehicles;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AGVS.Tests
{
    public sealed class VehicleAudioTests
    {
        private const string AudioRoot = "Assets/_AGVS/Audio/Vehicles/";
        private const string Config = "Assets/_AGVS/ScriptableObjects/Config/Vehicles/";
        [Serializable] private sealed class Row { public string file, sha256; public int frames, sample_rate, channels; }
        [Serializable] private sealed class Manifest { public Row[] items; }

        [Test]
        public void Dung_19_WAV_da_chon_giu_hash_va_import_3D_PCM_khong_normalize()
        {
            var manifest = JsonUtility.FromJson<Manifest>("{\"items\":" + File.ReadAllText(AudioRoot + "VEHICLE_AUDIO_MANIFEST.json") + "}");
            Assert.That(manifest.items.Length, Is.EqualTo(19));
            Assert.That(AssetDatabase.FindAssets("t:AudioClip", new[] { AudioRoot.TrimEnd('/') }).Length, Is.EqualTo(19));
            foreach (var row in manifest.items)
            {
                var path = AudioRoot + row.file;
                using var sha = SHA256.Create();
                Assert.That(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant(), Is.EqualTo(row.sha256), row.file);
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                Assert.That(clip, Is.Not.Null, path);
                Assert.That(clip.samples, Is.EqualTo(row.frames), path);
                Assert.That(clip.frequency, Is.EqualTo(row.sample_rate), path);
                Assert.That(clip.channels, Is.EqualTo(1), "Clip 3D xuống mono lúc import, không sửa WAV nguồn");
                var importer = (AudioImporter)AssetImporter.GetAtPath(path);
                Assert.That(importer.forceToMono, Is.True);
                Assert.That(importer.loadInBackground, Is.False);
                Assert.That(importer.defaultSampleSettings.loadType, Is.EqualTo(AudioClipLoadType.DecompressOnLoad));
                Assert.That(importer.defaultSampleSettings.compressionFormat, Is.EqualTo(AudioCompressionFormat.PCM));
                Assert.That(importer.defaultSampleSettings.preloadAudioData, Is.True);
                Assert.That(new SerializedObject(importer).FindProperty("m_Normalize").boolValue, Is.False);
            }
        }

        [Test]
        public void Hai_bank_dung_nhom_Vehicle_F4D_giu_mot_nguon_may_F16D_khac_nguon_va_chua_gan_canh_lai()
        {
            var f4d = AssetDatabase.LoadAssetAtPath<VehicleSoundSet>(Config + "VS_F4D.asset");
            var f16d = AssetDatabase.LoadAssetAtPath<VehicleSoundSet>(Config + "VS_F16D.asset");
            foreach (var bank in new[] { f4d, f16d })
            {
                Assert.That(bank, Is.Not.Null);
                Assert.That(bank.Output.name, Is.EqualTo("Vehicle"));
                foreach (var clip in new[] { bank.EngineStart, bank.IdleLoop, bank.ForwardLoop, bank.ReverseLoop, bank.EngineStop, bank.ReverseBeep, bank.Horn })
                    Assert.That(clip, Is.Not.Null, bank.name);
            }
            Assert.That(f4d.ForwardLoop, Is.SameAs(f4d.IdleLoop));
            Assert.That(f4d.ReverseLoop, Is.SameAs(f4d.IdleLoop));
            Assert.That(f4d.EngineStart.length, Is.EqualTo(2.3f).Within(.001));
            Assert.That(f16d.EngineStart.length, Is.EqualTo(3.3f).Within(.001));
            Assert.That(f16d.IdleLoop, Is.Not.SameAs(f4d.IdleLoop));
            Assert.That(f16d.ForwardLoop, Is.Not.SameAs(f16d.IdleLoop));
            Assert.That(f16d.ReverseBeep, Is.SameAs(f4d.ReverseBeep));
            Assert.That(f16d.FanLoop, Is.Null, "Không tự lấy lựa chọn cabin F4D gán sang F16D");
            Assert.That(f4d.DoorOpen, Is.Null, "F4D không có cửa"); Assert.That(f4d.DoorClose, Is.Null);
            Assert.That(f16d.DoorOpen, Is.SameAs(AssetDatabase.LoadAssetAtPath<AudioClip>(AudioRoot + "F4D/SFX_F4D_Door_Open.wav")));
            Assert.That(f16d.DoorClose, Is.SameAs(AssetDatabase.LoadAssetAtPath<AudioClip>(AudioRoot + "F4D/SFX_F4D_Door_Close.wav")));
            Assert.That(f16d.DoorOpen, Is.Not.Null); Assert.That(f16d.DoorClose, Is.Not.Null);
            var dependencies = AssetDatabase.GetDependencies("Assets/_AGVS/Scenes/Apron/Drive/Apron_F4D_Drive.unity", true);
            Assert.That(dependencies, Does.Contain(Config + "VS_F4D.asset"));
            Assert.That(dependencies, Does.Not.Contain(Config + "VS_F16D.asset"));
        }

        [TestCase(VehicleEnginePhase.Off, 0, false)]
        [TestCase(VehicleEnginePhase.Cranking, 180, false)]
        [TestCase(VehicleEnginePhase.Running, 830, false)]
        [TestCase(VehicleEnginePhase.Running, 1800, false)]
        [TestCase(VehicleEnginePhase.Running, 2700, true)]
        [TestCase(VehicleEnginePhase.Running, float.NaN, false)]
        public void May_chua_no_khong_loop_va_ba_trong_so_khong_nhan_doi_muc_am(VehicleEnginePhase phase, float rpm, bool reverse)
        {
            var mix = VehicleEngineMix.Calculate(new VehicleAudioState(phase, rpm, .5f, reverse), 830);
            Assert.That(mix.Idle + mix.Forward + mix.Reverse, Is.EqualTo(phase == VehicleEnginePhase.Running ? 1f : 0f).Within(.0001));
            Assert.That(mix.Reverse, Is.EqualTo(phase == VehicleEnginePhase.Running && reverse ? 1f : 0f));
            Assert.That(mix.Idle, Is.InRange(0f, 1f)); Assert.That(mix.Forward, Is.InRange(0f, 1f));
        }

        [Test]
        public void Cao_do_theo_thang_0_den_28_kmh_khong_bi_RPM_cao_keo_len_muc_10()
        {
            var bank = AssetDatabase.LoadAssetAtPath<VehicleSoundSet>(Config + "VS_F4D.asset");
            VehicleEngineVoice Voice(float speed, bool reverse = false, float rpm = 3000) => VehicleEngineVoice.Calculate(
                new VehicleAudioState(VehicleEnginePhase.Running, rpm, 1, reverse, speedKmh: speed, inDrive: true), bank, 830);
            Assert.That(Voice(0).Pitch, Is.EqualTo(1).Within(.001), "Đứng yên không được lên tiếng máy mức 10 dù giữ ga");
            Assert.That(Voice(8, true).Pitch, Is.EqualTo(1.6f).Within(.001));
            Assert.That(Voice(20).Pitch, Is.EqualTo(2.5f).Within(.001));
            Assert.That(Voice(28).Pitch, Is.EqualTo(3.1f).Within(.001));
            Assert.That(Voice(8, true).Pitch, Is.EqualTo(Voice(8).Pitch), "Không chuẩn hoá theo số");
            Assert.That(Voice(-8, true).Pitch, Is.EqualTo(Voice(8, true).Pitch));
            Assert.That(Voice(8, true, 800).Pitch, Is.EqualTo(Voice(8, true, 3000).Pitch));
            Assert.That(Voice(50).Pitch, Is.EqualTo(bank.MaxEnginePitch));
            var previous = 0f;
            foreach (var speed in new[] { 0f, 2f, 4f, 6f, 8f, 12f, 16f, 20f, 24f, 28f })
            { Assert.That(Voice(speed).Pitch, Is.GreaterThan(previous)); previous = Voice(speed).Pitch; }
        }

        [Test]
        public void Khong_thay_clip_F16D_va_so_N_giu_cao_do_theo_RPM()
        {
            var bank = AssetDatabase.LoadAssetAtPath<VehicleSoundSet>(Config + "VS_F4D.asset");
            Assert.That(bank.ForwardLoop, Is.SameAs(bank.IdleLoop)); Assert.That(bank.ReverseLoop, Is.SameAs(bank.IdleLoop));
            var neutral = VehicleEngineVoice.Calculate(new VehicleAudioState(VehicleEnginePhase.Running, 2100, 1), bank, 830);
            Assert.That(neutral.Pitch, Is.EqualTo(2100f / 830).Within(.001));
            var f16d = AssetDatabase.LoadAssetAtPath<VehicleSoundSet>(Config + "VS_F16D.asset");
            Assert.That(f16d.PitchFollowsSpeed, Is.False);
            var voice = VehicleEngineVoice.Calculate(new VehicleAudioState(VehicleEnginePhase.Running, 1600,
                speedKmh: 8, inDrive: true), f16d, 800);
            Assert.That(voice.Pitch, Is.EqualTo(2).Within(.001));
        }

        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(float.NegativeInfinity)]
        public void State_am_bat_thuong_khong_truyen_NaN_vao_AudioSource(float invalid)
        {
            var bank = AssetDatabase.LoadAssetAtPath<VehicleSoundSet>(Config + "VS_F4D.asset");
            var voice = VehicleEngineVoice.Calculate(new VehicleAudioState(VehicleEnginePhase.Running,
                invalid, invalid, true, speedKmh: invalid, inDrive: true), bank, 830);
            Assert.That(voice.Pitch, Is.InRange(.8f, bank.MaxEnginePitch));
        }

        [Test]
        public void Coi_H_va_quat_G_nam_trong_action_map_Vehicle()
        {
            var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
            var map = actions.FindActionMap("Vehicle", true);
            foreach (var pair in new[] { (name: "Horn", key: "<Keyboard>/h"), (name: "CabinFan", key: "<Keyboard>/g") })
            {
                var action = map.FindAction(pair.name, true);
                Assert.That(action.type, Is.EqualTo(InputActionType.Button));
                Assert.That(action.bindings.Any(b => b.path == pair.key), Is.True);
            }
        }

        [Test]
        public void Setting_am_xe_luu_rieng_giu_volume_khi_mute_va_chi_bao_doi_khi_gia_tri_doi()
        {
            var hadVolume = PlayerPrefs.HasKey(VehicleAudioSettings.VolumeKey);
            var volume = PlayerPrefs.GetFloat(VehicleAudioSettings.VolumeKey);
            var hadMute = PlayerPrefs.HasKey(VehicleAudioSettings.MuteKey);
            var mute = PlayerPrefs.GetInt(VehicleAudioSettings.MuteKey);
            var ui = PlayerPrefs.GetFloat("agvs.audio.ui"); var uiMute = PlayerPrefs.GetInt("agvs.audio.mute");
            var count = 0; void Changed() => count++;
            try
            {
                VehicleAudioSettings.SetVolume(.37f); VehicleAudioSettings.SetMuted(false);
                VehicleAudioSettings.Changed += Changed;
                VehicleAudioSettings.SetMuted(true); VehicleAudioSettings.SetMuted(true);
                Assert.That(count, Is.EqualTo(1)); Assert.That(VehicleAudioSettings.Volume, Is.EqualTo(.37f).Within(.001));
                Assert.That(VehicleAudioSettings.Gain, Is.Zero);
                VehicleAudioSettings.SetVolume(2); Assert.That(VehicleAudioSettings.Volume, Is.EqualTo(1f));
                VehicleAudioSettings.SetVolume(float.NaN); Assert.That(VehicleAudioSettings.Volume, Is.Zero);
                Assert.That(PlayerPrefs.GetFloat("agvs.audio.ui"), Is.EqualTo(ui));
                Assert.That(PlayerPrefs.GetInt("agvs.audio.mute"), Is.EqualTo(uiMute));
            }
            finally
            {
                VehicleAudioSettings.Changed -= Changed;
                if (hadVolume) PlayerPrefs.SetFloat(VehicleAudioSettings.VolumeKey, volume); else PlayerPrefs.DeleteKey(VehicleAudioSettings.VolumeKey);
                if (hadMute) PlayerPrefs.SetInt(VehicleAudioSettings.MuteKey, mute); else PlayerPrefs.DeleteKey(VehicleAudioSettings.MuteKey);
                PlayerPrefs.Save(); VehicleAudioSettings.NotifyChanged();
            }
        }
    }
}
