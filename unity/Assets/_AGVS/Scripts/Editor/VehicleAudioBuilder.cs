using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using AGVS.Core;
using AGVS.Training;
using AGVS.UI;
using AGVS.Vehicles;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

namespace AGVS.Editor
{
    /// <summary>Cài bank/adapter độc lập với builder cảnh: không dựng lại xe, sân đỗ hoặc HUD.</summary>
    public static class VehicleAudioBuilder
    {
        public const string AudioRoot = "Assets/_AGVS/Audio/Vehicles";
        public const string ConfigRoot = "Assets/_AGVS/ScriptableObjects/Config/Vehicles";
        public const string F4DSetPath = ConfigRoot + "/VS_F4D.asset", F16DSetPath = ConfigRoot + "/VS_F16D.asset";
        private const string ActionsPath = "Assets/InputSystem_Actions.inputactions";
        private const string PrefabPath = "Assets/_AGVS/Prefabs/Vehicles/F4D_Drive.prefab";
        private const string ScenePath = "Assets/_AGVS/Scenes/Apron/Drive/Apron_F4D_Drive.unity";

        [MenuItem("AGVS/Âm thanh xe/Dựng bank từ WAV đã nhập")]
        public static void BuildSoundSets()
        {
            var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>("Assets/_AGVS/Audio/AGVS_Mixer.mixer");
            if (mixer == null) throw new InvalidOperationException("Thiếu mixer AGVS.");
            var group = mixer.FindMatchingGroups("Vehicle").Single(g => g.name == "Vehicle");
            Directory.CreateDirectory(ConfigRoot); AssetDatabase.Refresh();
            BuildSet(F4DSetPath, "F4D", group, true);
            BuildSet(F16DSetPath, "F16D", group, false);
            AssetDatabase.SaveAssets();
            AgvsLog.Info("Audio", "Đã dựng bank F4D/F16D; giữ clip/tuning của bank đã tồn tại.");
        }

        private static void BuildSet(string path, string vehicle, AudioMixerGroup group, bool extras)
        {
            var set = AssetDatabase.LoadAssetAtPath<VehicleSoundSet>(path);
            var created = set == null;
            if (created) { set = ScriptableObject.CreateInstance<VehicleSoundSet>(); AssetDatabase.CreateAsset(set, path); }
            var so = new SerializedObject(set);
            void Reference(string field, UnityEngine.Object value)
            {
                var p = so.FindProperty(field);
                if (p.objectReferenceValue == null) p.objectReferenceValue = value;
            }
            AudioClip Clip(string name)
            {
                var clipPath = AudioRoot + "/" + vehicle + "/SFX_" + vehicle + "_" + name + ".wav";
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);
                if (clip == null) throw new InvalidOperationException("Thiếu clip: " + clipPath);
                return clip;
            }
            Reference("_output", group);
            Reference("_engineStart", Clip("Engine_Start")); Reference("_idleLoop", Clip("Engine_Idle_Loop"));
            Reference("_engineStop", Clip("Engine_Stop")); Reference("_horn", Clip("Horn"));
            Reference("_forwardLoop", Clip(extras ? "Engine_Idle_Loop" : "Engine_Forward_Loop"));
            Reference("_reverseLoop", Clip(extras ? "Engine_Idle_Loop" : "Reverse_Engine_Loop"));
            var beep = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioRoot + "/Shared/SFX_Vehicle_Reverse_Beep_Loop.wav");
            if (beep == null) throw new InvalidOperationException("Thiếu bíp lùi dùng chung.");
            Reference("_reverseBeep", beep);
            if (extras)
            {
                Reference("_switchOn", Clip("Switch_On")); Reference("_switchOff", Clip("Switch_Off"));
                Reference("_ignitionOn", Clip("Ignition_On")); Reference("_ignitionStart", Clip("Ignition_Start"));
                Reference("_ignitionOff", Clip("Ignition_Off")); Reference("_fanLoop", Clip("Fan_Loop"));
                // F4D không có cửa cabin; dựng lại bank cũng không được gắn âm cửa trở lại.
                so.FindProperty("_doorOpen").objectReferenceValue = null;
                so.FindProperty("_doorClose").objectReferenceValue = null;
            }
            else
            {
                // Giữ nguyên file/GUID cũ để không mất nguồn/hash; hai clip nay dành cho F16D.
                AudioClip Door(string cue) => AssetDatabase.LoadAssetAtPath<AudioClip>(
                    AudioRoot + "/F4D/SFX_F4D_Door_" + cue + ".wav")
                    ?? throw new InvalidOperationException("Thiếu âm cửa F16D đã giữ lại: " + cue);
                Reference("_doorOpen", Door("Open")); Reference("_doorClose", Door("Close"));
            }
            if (created && extras)
            {
                so.FindProperty("_pitchFollowsSpeed").boolValue = true;
                so.FindProperty("_speedReferenceKmh").floatValue = 28f;
            }
            else if (created)
            {
                so.FindProperty("_idleReferenceRpm").floatValue = 800f;
                so.FindProperty("_forwardReferenceRpm").floatValue = 944f;
                so.FindProperty("_reverseReferenceRpm").floatValue = 899.35f;
            }
            so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(set);
        }

        public static void ConfigureF4D(GameObject owner)
        {
            var set = AssetDatabase.LoadAssetAtPath<VehicleSoundSet>(F4DSetPath);
            if (set == null) throw new InvalidOperationException("Dựng bank âm xe trước khi gắn F4D.");
            if (owner.GetComponent<TractorController>() == null) throw new InvalidOperationException("Thiếu TractorController.");
            var audio = owner.GetComponent<VehicleAudio>();
            if (audio != null && audio.SoundSet != null && audio.SoundSet != set)
                throw new InvalidOperationException("Xe đang có bank riêng, không ghi đè.");
            if (audio == null) audio = owner.AddComponent<VehicleAudio>();
            audio.Configure(set);
            var adapter = owner.GetComponent<F4DDriveAudio>();
            if (adapter == null) adapter = owner.AddComponent<F4DDriveAudio>();
            adapter.Configure(AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath));
            EditorUtility.SetDirty(audio); EditorUtility.SetDirty(adapter);
        }

        public static void ConfigureDriveUi(DriveHud hud)
        {
            var existing = UnityEngine.Object.FindObjectsByType<UiAudio>(FindObjectsInactive.Include)
                .Where(a => a.gameObject.scene == hud.gameObject.scene).ToArray();
            if (existing.Length > 1) throw new InvalidOperationException("Scene có nhiều chủ âm UI.");
            if (existing.Length == 0)
            {
                var set = AssetDatabase.LoadAssetAtPath<UiSoundSet>(UiAudioBuilder.SetPath);
                if (set == null) throw new InvalidOperationException("Thiếu bank UI để phát âm nút cài đặt.");
                var audio = hud.gameObject.AddComponent<UiAudio>(); audio.Configure(set); EditorUtility.SetDirty(audio);
            }
            var previousPersist = UiSprites.Persist;
            UiSprites.Persist = VehicleExploreBuilder.PersistSprite;
            try { hud.BuildVehicleAudioSettings(); }
            finally { UiSprites.Persist = previousPersist; }
            EditorUtility.SetDirty(hud);
        }

        private static void EnsureActions()
        {
            var originalText = File.ReadAllText(ActionsPath);
            // Editor/Input System có thể đang bật action UI. Sửa bản sao dữ liệu, không đổi trạng thái input sống.
            var asset = InputActionAsset.FromJson(originalText);
            try
            {
                var map = asset.FindActionMap("Vehicle", true);
                var changed = false;
                foreach (var item in new[] { (name: "Horn", key: "<Keyboard>/h"), (name: "CabinFan", key: "<Keyboard>/g") })
                    if (map.FindAction(item.name) == null)
                    {
                        var action = map.AddAction(item.name, InputActionType.Button, expectedControlLayout: "Button");
                        action.AddBinding(item.key).WithGroup("Keyboard&Mouse");
                        var actionJson = JsonUtility.ToJson(new AddedAction { name = item.name, id = action.id.ToString() }, true);
                        var bindingJson = JsonUtility.ToJson(new AddedBinding {
                            id = action.bindings[0].id.ToString(), path = item.key, action = item.name }, true);
                        originalText = AppendVehicleArray(originalText, "actions", actionJson);
                        originalText = AppendVehicleArray(originalText, "bindings", bindingJson);
                        changed = true;
                    }
                // ToJson toàn bộ asset tự chuẩn hoá initialStateCheck của action Value và thêm trường mới.
                // Chỉ nối hai mục mới, giữ nguyên mọi trường/ID/binding đã có trong file.
                if (changed)
                {
                    var check = InputActionAsset.FromJson(originalText);
                    try { check.FindAction("Vehicle/Horn", true); check.FindAction("Vehicle/CabinFan", true); }
                    finally { UnityEngine.Object.DestroyImmediate(check); }
                    File.WriteAllText(ActionsPath, originalText); AssetDatabase.ImportAsset(ActionsPath);
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(asset); }
        }

        [Serializable] private sealed class AddedAction
        {
            public string name, type = "Button", id, expectedControlType = "Button", processors = "", interactions = "";
            public bool initialStateCheck = false;
        }
        [Serializable] private sealed class AddedBinding
        {
            public string name = "", id, path, interactions = "", processors = "", groups = "Keyboard&Mouse", action;
            public bool isComposite = false, isPartOfComposite = false;
        }
        private static string AppendVehicleArray(string json, string key, string item)
        {
            var map = Regex.Match(json, "\"name\"\\s*:\\s*\"Vehicle\"");
            if (!map.Success) throw new InvalidOperationException("Thiếu action map Vehicle.");
            var array = Regex.Match(json.Substring(map.Index), "\"" + key + "\"\\s*:\\s*\\[");
            if (!array.Success) throw new InvalidOperationException("Thiếu mảng " + key);
            var begin = map.Index + array.Index + array.Length;
            var depth = 1; var quoted = false; var escaped = false;
            for (var i = begin; i < json.Length; i++)
            {
                var c = json[i];
                if (quoted)
                {
                    if (escaped) escaped = false;
                    else if (c == '\\') escaped = true;
                    else if (c == '"') quoted = false;
                    continue;
                }
                if (c == '"') quoted = true;
                else if (c == '[') depth++;
                else if (c == ']' && --depth == 0)
                {
                    var prefix = json.Substring(0, i).TrimEnd();
                    var comma = json.Substring(begin, i - begin).Trim().Length == 0 ? "" : ",";
                    var body = string.Join("\n", item.Split('\n').Select(line => "                " + line));
                    return prefix + comma + "\n" + body + "\n            " + json.Substring(i);
                }
            }
            throw new InvalidOperationException("Mảng input chưa kết thúc: " + key);
        }

        [MenuItem("AGVS/Âm thanh xe/Gắn vào prefab và cảnh lái F4D")]
        public static void InstallF4DDrive()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Thoát Play trước khi gắn âm.");
            for (var i = 0; i < EditorSceneManager.sceneCount; i++)
                if (EditorSceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Lưu scene đang sửa trước khi gắn âm.");
            EnsureActions();
            var previous = EditorSceneManager.GetActiveScene().path;
            var prefab = PrefabUtility.LoadPrefabContents(PrefabPath);
            try { ConfigureF4D(prefab); PrefabUtility.SaveAsPrefabAsset(prefab, PrefabPath); }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var car = UnityEngine.Object.FindAnyObjectByType<TractorController>();
            if (car == null || car.GetComponent<VehicleAudio>() == null) throw new InvalidOperationException("Cảnh không nhận cấu hình prefab F4D.");
            ConfigureDriveUi(UnityEngine.Object.FindAnyObjectByType<DriveHud>(FindObjectsInactive.Include));
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Không lưu được scene lái F4D.");
            if (!string.IsNullOrEmpty(previous) && previous != ScenePath) EditorSceneManager.OpenScene(previous);
            AgvsLog.Info("Audio", "Đã gắn âm F4D; bank F16D chỉ lưu sẵn, chưa gắn vào scene/prefab.");
        }
    }
}
