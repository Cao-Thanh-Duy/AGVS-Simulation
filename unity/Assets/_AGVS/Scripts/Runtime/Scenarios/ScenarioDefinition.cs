using AGVS.Vehicles;
using UnityEngine;

namespace AGVS.Scenarios
{
    /// <summary>Khớp enum TimeOfDay / Weather của Backend.</summary>
    public enum TimeOfDay
    {
        Day,
        Night,
    }

    public enum Weather
    {
        Clear,
        Rain,
        Fog,
    }

    /// <summary>
    /// Mô tả một kịch bản định sẵn (asset trong ScriptableObjects/Scenarios; SRS v6.5 Table 26). <see cref="code"/> PHẢI
    /// trùng scenarios.code của Backend (T-01…T-10, G-01…G-09). Mỗi kịch bản có đúng một bài học LEARN (1 stage).
    /// </summary>
    [CreateAssetMenu(fileName = "Scenario", menuName = "AGVS/Scenario Definition")]
    public sealed class ScenarioDefinition : ScriptableObject
    {
        [SerializeField] private string code;
        [SerializeField] private string displayName;
        [SerializeField] private VehicleKind vehicle;
        [Tooltip("Giáo trình và mục tham chiếu, vd. M-095 §3.1")]
        [SerializeField] private string manualReference;
        [Tooltip("Tên cảnh trong Scenes/Apron chứa kịch bản này, vd. Apron_T02 (phải có trong Build Settings).")]
        [SerializeField] private string sceneName;
        [TextArea, SerializeField] private string description;

        public string Code => code;
        public string DisplayName => displayName;
        public VehicleKind Vehicle => vehicle;
        public string ManualReference => manualReference;
        public string SceneName => sceneName;
        public string Description => description;

        /// <summary>Gán dữ liệu khi builder tạo asset (Editor).</summary>
        public void Configure(string scenarioCode, string name, VehicleKind kind, string scene, string manual, string text)
        {
            code = scenarioCode;
            displayName = name;
            vehicle = kind;
            sceneName = scene;
            manualReference = manual;
            description = text;
        }
    }
}
