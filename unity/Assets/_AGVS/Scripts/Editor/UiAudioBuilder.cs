using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using AGVS.Core;
using AGVS.Training;
using AGVS.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;

namespace AGVS.Editor
{
    public static class UiAudioBuilder
    {
        public const string MixerPath = "Assets/_AGVS/Audio/AGVS_Mixer.mixer";
        public const string SetPath = "Assets/_AGVS/ScriptableObjects/Config/UiSoundSet.asset";
        private static readonly Dictionary<UiSound, string> ClipCodes = new()
        {
            [UiSound.Hover] = "Hover", [UiSound.Click] = "Click",
            [UiSound.CardOpen] = "Card_Open", [UiSound.CardClose] = "Card_Close",
            [UiSound.ModeSelect] = "Mode_Select",
            [UiSound.Complete] = "Complete", [UiSound.DemoEnd] = "Demo_End",
            [UiSound.ToastInfo] = "Toast_Info", [UiSound.ToastWarning] = "Toast_Warning",
            [UiSound.Error] = "Error", [UiSound.Transition] = "Transition"
        };
        // Chỉ nhập cue còn dùng: bộ nguồn có thể vẫn giữ các MP3 đã được người dùng yêu cầu gỡ.
        private static bool IsActiveAudioFile(string path) => ClipCodes.Values.Any(code =>
            Path.GetFileName(path).StartsWith("SFX_UI_" + code + "_", StringComparison.Ordinal));
        private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
        private static readonly string[] ScenePaths = { "F4D_Explore", "F16D_Explore", "Towbar_Explore", "Dolly_Explore" };

        [MenuItem("AGVS/Âm thanh UI/Nhập bộ âm thanh và dựng mixer")]
        private static void ImportMenu()
        {
            var folder = EditorUtility.OpenFolderPanel("Chọn thư mục âm thanh UI", "", "");
            if (!string.IsNullOrEmpty(folder)) Import(folder);
        }

        public static void Import(string folder)
        {
            const string dest = "Assets/_AGVS/Audio/UI";
            var files = Directory.GetFiles(folder, "SFX_UI_*.mp3").Where(IsActiveAudioFile).OrderBy(path => path).ToArray();
            if (files.Length == 0) throw new InvalidOperationException("Không tìm thấy MP3 UI trong thư mục đã chọn.");
            Directory.CreateDirectory(dest);
            foreach (var file in files)
            {
                var target = dest + "/" + Path.GetFileName(file);
                var oldWav = Path.ChangeExtension(target, ".wav");
                if (File.Exists(oldWav) && File.Exists(target))
                    throw new InvalidOperationException("Có cả WAV và MP3 cùng tên, cần đối chiếu trước: " + target);
            }
            // Đổi tên bằng AssetDatabase để giữ GUID, gồm các lựa chọn Âm cố định trong UiSoundSet.
            // Chỉ sao chép byte MP3 gốc: không ghi WAV, không cắt, fade, giới hạn thời lượng hay đổi gain.
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var file in files)
                {
                    var target = dest + "/" + Path.GetFileName(file);
                    var oldWav = Path.ChangeExtension(target, ".wav");
                    if (File.Exists(oldWav))
                    {
                        var error = AssetDatabase.MoveAsset(oldWav, target);
                        if (!string.IsNullOrEmpty(error)) throw new InvalidOperationException(error);
                    }
                    if (!string.Equals(Path.GetFullPath(file), Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase))
                        File.Copy(file, target, true);
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            var report = new List<string> { "file,source_sha256,project_sha256,bytes_identical,seconds,samples,sample_rate_hz,channels" };
            foreach (var file in files)
            {
                var path = dest + "/" + Path.GetFileName(file);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                SetImport((AudioImporter)AssetImporter.GetAtPath(path));
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                var sourceHash = Sha256(file); var projectHash = Sha256(path);
                if (sourceHash != projectHash) throw new InvalidOperationException("MP3 không trùng nguồn: " + path);
                report.Add(FormattableString.Invariant($"{Path.GetFileName(path)},{sourceHash},{projectHash},true,{clip.length:F6},{clip.samples},{clip.frequency},{clip.channels}"));
            }
            File.WriteAllLines("Assets/_AGVS/Audio/AUDIO_QA.csv", report);
            BuildAssets(); AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
            AgvsLog.Info("Editor", $"UI-SFX-03: nhập {files.Length} MP3 nguyên bản, giữ GUID và cấu hình sự kiện.");
        }

        private static string Sha256(string path)
        {
            using var hash = System.Security.Cryptography.SHA256.Create();
            using var stream = File.OpenRead(path);
            return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
        }

        private static void SetImport(AudioImporter importer)
        {
            importer.forceToMono = true; importer.loadInBackground = false;
            var settings = importer.defaultSampleSettings;
            settings.preloadAudioData = true;
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.PCM; // UI ngắn: không nén mất dữ liệu thêm.
            importer.defaultSampleSettings = settings;
            // Normalize chỉ được serialize trong importer của Unity 6, không có property C# public.
            var serialized = new SerializedObject(importer);
            var normalize = serialized.FindProperty("m_Normalize");
            if (normalize != null) { normalize.boolValue = false; serialized.ApplyModifiedPropertiesWithoutUndo(); }
            importer.SaveAndReimport();
        }
        public static void BuildAssets()
        {
            var type = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.Audio.AudioMixerController", true);
            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
            if (mixer == null) mixer = (AudioMixer)type.GetMethod("CreateMixerControllerAtPath", Flags).Invoke(null, new object[] { MixerPath });
            var master = mixer.FindMatchingGroups("Master").First(g => g.name == "Master");
            foreach (var name in new[] { "UI", "Vehicle", "Ambience" })
            {
                if (mixer.FindMatchingGroups(name).Any(g => g.name == name)) continue;
                var group = (AudioMixerGroup)type.GetMethod("CreateNewGroup", Flags).Invoke(mixer, new object[] { name, false });
                type.GetMethod("AddChildToParent", Flags).Invoke(mixer, new object[] { group, master });
            }
            var ui = mixer.FindMatchingGroups("UI").First(g => g.name == "UI");
            // API Editor nội bộ đã đối chiếu bằng reflection trên đúng Unity 6000.6.5f1.
            var exposed = type.GetProperty("exposedParameters", Flags);
            var elementType = exposed.PropertyType.GetElementType();
            var array = Array.CreateInstance(elementType, 2);
            var groups = new[] { master, ui }; var names = new[] { "MasterVolume", "UIVolume" };
            for (var i = 0; i < groups.Length; i++)
            {
                var entry = Activator.CreateInstance(elementType);
                elementType.GetField("guid").SetValue(entry, groups[i].GetType().GetMethod("GetGUIDForVolume", Flags).Invoke(groups[i], null));
                elementType.GetField("name").SetValue(entry, names[i]); array.SetValue(entry, i);
            }
            exposed.SetValue(mixer, array); EditorUtility.SetDirty(mixer);
            var set = AssetDatabase.LoadAssetAtPath<UiSoundSet>(SetPath);
            if (set == null) { set = ScriptableObject.CreateInstance<UiSoundSet>(); AssetDatabase.CreateAsset(set, SetPath); }
            var cues = new List<UiSoundSet.Cue>();
            foreach (UiSound sound in Enum.GetValues(typeof(UiSound)))
            {
                var files = Directory.GetFiles("Assets/_AGVS/Audio/UI", "SFX_UI_" + ClipCodes[sound] + "_*.mp3").OrderBy(p => p);
                var clips = files.Select(p => AssetDatabase.LoadAssetAtPath<AudioClip>(p.Replace('\\', '/'))).ToArray();
                if (clips.Length == 0 || clips.Any(c => c == null)) throw new InvalidOperationException("Thiếu âm: " + sound);
                var existing = set.Find(sound);
                if (existing != null)
                {
                    existing.UpdateClips(clips); // Giữ mode, âm cố định, gain và cao độ đã tinh chỉnh.
                    cues.Add(existing);
                }
                else cues.Add(new UiSoundSet.Cue(sound, clips, sound == UiSound.Hover ? .16f : .35f,
                    sound == UiSound.Hover || sound == UiSound.Click ? .03f : 0f));
            }
            set.Configure(mixer, ui, cues.ToArray()); EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssets();
        }

        /// <summary>Hoàn tất asset bằng Unity batchmode khi Editor/MCP chưa kết nối lại.</summary>
        public static void FinalizeAssets()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/_AGVS/Audio/UI" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                SetImport((AudioImporter)AssetImporter.GetAtPath(path));
            }
            InstallScenes();
            ProjectStructureValidator.Validate();
            AssetDatabase.SaveAssets();
            AgvsLog.Info("Editor", "UI-SFX-03: FINALIZE_OK");
        }

        /// <summary>Gắn bank có sẵn vào chủ UI Main Menu, không dựng lại giao diện hoặc thay tuning.</summary>
        public static void ConfigureMainMenu(MainMenuUI ui)
        {
            if (ui == null) throw new InvalidOperationException("Thiếu MainMenuUI.");
            var set = AssetDatabase.LoadAssetAtPath<UiSoundSet>(SetPath);
            if (set == null) throw new InvalidOperationException("Chưa có UiSoundSet để gắn vào Main Menu.");
            foreach (var candidate in UnityEngine.Object.FindObjectsByType<UiAudio>(FindObjectsInactive.Include))
                if (candidate.gameObject.scene == ui.gameObject.scene && candidate.gameObject != ui.gameObject)
                    throw new InvalidOperationException("Main Menu đã có chủ UiAudio khác; cần đối chiếu trước khi gắn.");
            var audio = ui.GetComponent<UiAudio>();
            if (audio != null && audio.SoundSet != null && audio.SoundSet != set)
                throw new InvalidOperationException("Main Menu đang dùng bank âm riêng.");
            if (audio == null) audio = ui.gameObject.AddComponent<UiAudio>();
            audio.Configure(set);
            ui.PrepareAudioControls();
            EditorUtility.SetDirty(audio);
            foreach (var button in ui.GetComponentsInChildren<UiHoverFx>(true)) EditorUtility.SetDirty(button);
        }

        [MenuItem("AGVS/Âm thanh UI/Gắn vào Main Menu")]
        public static void InstallMainMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorSceneManager.GetActiveScene().isDirty)
                throw new InvalidOperationException("Thoát Play và lưu cảnh đang sửa trước khi gắn âm Main Menu.");
            var previous = EditorSceneManager.GetActiveScene().path;
            var scene = previous == MainMenuSceneBuilder.ScenePath ? EditorSceneManager.GetActiveScene() :
                EditorSceneManager.OpenScene(MainMenuSceneBuilder.ScenePath);
            var ui = UnityEngine.Object.FindAnyObjectByType<MainMenuUI>(FindObjectsInactive.Include);
            ConfigureMainMenu(ui);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Không lưu được Main Menu.");
            if (!string.IsNullOrEmpty(previous) && previous != scene.path) EditorSceneManager.OpenScene(previous);
            AgvsLog.Info("Editor", "UI-SFX-03: đã gắn bank âm UI vào Main Menu.");
        }

        [MenuItem("AGVS/Âm thanh UI/Gắn vào bốn cảnh tìm hiểu")]
        public static void InstallScenes()
        {
            var previous = EditorSceneManager.GetActiveScene().path;
            if (EditorSceneManager.GetActiveScene().isDirty) throw new InvalidOperationException("Lưu cảnh đang sửa trước khi gắn âm thanh.");
            var set = AssetDatabase.LoadAssetAtPath<UiSoundSet>(SetPath);
            if (set == null) throw new InvalidOperationException("Chưa nhập bộ âm thanh.");
            foreach (var name in ScenePaths)
            {
                var scene = EditorSceneManager.OpenScene("Assets/_AGVS/Scenes/Training/" + name + ".unity");
                var ui = UnityEngine.Object.FindAnyObjectByType<ExploreUI>();
                if (ui == null) throw new InvalidOperationException("Thiếu ExploreUI: " + name);
                var audio = ui.GetComponent<UiAudio>();
                if (audio == null) audio = ui.gameObject.AddComponent<UiAudio>();
                audio.Configure(set);
                UiSprites.Persist = VehicleExploreBuilder.PersistSprite;
                try
                {
                    ui.BuildAudioSettings();
                    ui.PrepareAudioSprites();
                    ui.PrepareAudioControls();
                }
                finally { UiSprites.Persist = null; }
                EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            }
            if (!string.IsNullOrEmpty(previous)) EditorSceneManager.OpenScene(previous);
            AgvsLog.Info("Editor", "UI-SFX-03: đã gắn âm thanh và cài đặt vào 4 cảnh.");
        }
    }
}
