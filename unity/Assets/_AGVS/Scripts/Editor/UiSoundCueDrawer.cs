using System.Linq;
using AGVS.UI;
using UnityEditor;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>Chọn một âm ngay trong danh sách; tham chiếu clip giữ nguyên khi người dùng đổi thứ tự list.</summary>
    [CustomPropertyDrawer(typeof(UiSoundSet.Cue))]
    public sealed class UiSoundCueDrawer : PropertyDrawer
    {
        private static float Line => EditorGUIUtility.singleLineHeight;
        private static float Gap => EditorGUIUtility.standardVerticalSpacing;
        private static readonly GUIContent ModeLabel = new("Cách phát", "Ngẫu nhiên: chọn trong danh sách; Cố định: chỉ phát âm được chọn.");
        private static readonly GUIContent[] Modes = { new("Ngẫu nhiên"), new("Cố định") };

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!property.isExpanded) return Line;
            var height = (Line + Gap) * 5 + EditorGUI.GetPropertyHeight(property.FindPropertyRelative("_clips"), true) + Gap;
            if (property.FindPropertyRelative("_playback").enumValueIndex == (int)UiClipPlayback.Fixed) height += Line + Gap;
            return height;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);
            var sound = property.FindPropertyRelative("_event");
            var line = new Rect(position.x, position.y, position.width, Line);
            var title = new GUIContent(sound.enumDisplayNames[sound.enumValueIndex]);
            property.isExpanded = EditorGUI.Foldout(line, property.isExpanded, title, true);
            if (property.isExpanded)
            {
                EditorGUI.indentLevel++;
                line.y += Line + Gap;
                EditorGUI.PropertyField(line, sound, new GUIContent("Sự kiện"));
                line.y += Line + Gap;
                var mode = property.FindPropertyRelative("_playback");
                var clips = property.FindPropertyRelative("_clips");
                var selected = property.FindPropertyRelative("_fixedClip");
                var options = Enumerable.Range(0, clips.arraySize)
                    .Select(i => clips.GetArrayElementAtIndex(i).objectReferenceValue as AudioClip)
                    .Where(clip => clip != null).Distinct().ToArray();
                EditorGUI.BeginChangeCheck();
                var next = EditorGUI.Popup(line, ModeLabel, mode.enumValueIndex, Modes);
                if (EditorGUI.EndChangeCheck())
                {
                    mode.enumValueIndex = next;
                    if (next == (int)UiClipPlayback.Fixed && !options.Contains(selected.objectReferenceValue as AudioClip))
                        selected.objectReferenceValue = options.FirstOrDefault();
                }
                line.y += Line + Gap;
                if (mode.enumValueIndex == (int)UiClipPlayback.Fixed)
                {
                    var index = System.Array.IndexOf(options, selected.objectReferenceValue as AudioClip);
                    var labels = options.Select(clip => new GUIContent(clip.name)).ToArray();
                    // Thiếu clip đã chọn: báo ngay trong ô; runtime dùng âm đầu tiên, không chuyển sang random.
                    var popup = new[] { new GUIContent(options.Length == 0 ? "Chưa có âm trong danh sách" : index < 0 ? "Chọn âm (tạm dùng âm đầu tiên)" : "Chọn âm") }.Concat(labels).ToArray();
                    var chosen = EditorGUI.Popup(line, new GUIContent("Âm cố định"), index + 1, popup);
                    if (chosen > 0) selected.objectReferenceValue = options[chosen - 1];
                    line.y += Line + Gap;
                }
                line.height = EditorGUI.GetPropertyHeight(clips, true);
                EditorGUI.PropertyField(line, clips, new GUIContent("Danh sách âm"), true);
                line.y += line.height + Gap; line.height = Line;
                EditorGUI.PropertyField(line, property.FindPropertyRelative("_volume"), new GUIContent("Âm lượng"));
                line.y += Line + Gap;
                EditorGUI.PropertyField(line, property.FindPropertyRelative("_pitchVariation"), new GUIContent("Dao động cao độ", "Đặt 0 để mỗi lần phát giữ nguyên cao độ."));
                EditorGUI.indentLevel--;
            }
            EditorGUI.EndProperty();
        }
    }
}
