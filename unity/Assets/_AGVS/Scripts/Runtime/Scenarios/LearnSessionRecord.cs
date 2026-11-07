using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AGVS.Scenarios
{
    [Serializable]
    public sealed class LearnStepProgress
    {
        public string stepId;
        public string instruction;
        public float completedAt;
    }

    /// <summary>
    /// Bản ghi một lượt học (mode LEARN) lưu cục bộ trong khi Backend chưa có <c>/sessions/*</c> (task 2.4). Field camelCase
    /// đặt gần với SessionRecord của hợp đồng contract.4; khi có API thì gửi bằng <c>POST /sessions</c>.
    /// </summary>
    [Serializable]
    public sealed class LearnSessionRecord
    {
        public string sessionId;
        public string mode = "LEARN";
        public string scenarioCode;
        /// <summary>Phiên bản bài học LEARN của kịch bản — mock cho tới khi có <c>/client/exercises</c>.</summary>
        public string exerciseVersionId;
        public string startedAt;
        public string endedAt;
        public string outcome;
        public int score;
        public float durationSeconds;
        public List<LearnStepProgress> steps = new();
        public List<LearnMistake> mistakes = new();

        public static LearnSessionRecord From(StepEngine engine, string scenarioCode, DateTime startedUtc)
        {
            var r = new LearnSessionRecord
            {
                sessionId = Guid.NewGuid().ToString(),
                scenarioCode = scenarioCode,
                exerciseVersionId = $"mock-learn-{scenarioCode}-v1",
                startedAt = startedUtc.ToString("o"),
                endedAt = DateTime.UtcNow.ToString("o"),
                outcome = engine.Finished ? "COMPLETED" : "ABORTED",
                score = engine.Finished ? engine.Score : 0,
                durationSeconds = engine.Elapsed,
                mistakes = new List<LearnMistake>(engine.Mistakes),
            };
            for (var i = 0; i < engine.CompletedAt.Count; i++)
                r.steps.Add(new LearnStepProgress { stepId = engine.Steps[i].Id, instruction = engine.Steps[i].Instruction, completedAt = engine.CompletedAt[i] });
            return r;
        }

        /// <summary>Thư mục <c>%LOCALAPPDATA%\AGVS\sessions</c> (cùng chỗ với file trạng thái cho Launcher).</summary>
        public static string Folder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AGVS", "sessions");

        public string Save()
        {
            Directory.CreateDirectory(Folder);
            var path = Path.Combine(Folder, sessionId + ".json");
            File.WriteAllText(path, JsonUtility.ToJson(this, true));
            if (outcome == "COMPLETED") PlayerPrefs.SetInt(LearnedKey(scenarioCode), 1);
            return path;
        }

        public static string LearnedKey(string scenarioCode) => "agvs.learned." + scenarioCode;
        public static bool IsLearned(string scenarioCode) => PlayerPrefs.GetInt(LearnedKey(scenarioCode), 0) == 1;

        /// <summary>Đọc bản ghi phiên LEARN cục bộ mới nhất trong <see cref="Folder"/> để hiển thị trên thẻ "Tiếp tục" (S-01 Main Menu).</summary>
        public static LearnSessionRecord LoadLatest()
        {
            try
            {
                if (!Directory.Exists(Folder)) return null;
                LearnSessionRecord best = null;
                var bestTime = DateTime.MinValue;
                foreach (var file in Directory.GetFiles(Folder, "*.json"))
                {
                    try
                    {
                        var r = JsonUtility.FromJson<LearnSessionRecord>(File.ReadAllText(file));
                        if (r == null || string.IsNullOrEmpty(r.scenarioCode)) continue;
                        var t = File.GetLastWriteTimeUtc(file);
                        if (!string.IsNullOrEmpty(r.endedAt) && DateTime.TryParse(r.endedAt, null, System.Globalization.DateTimeStyles.RoundtripKind, out var parsed))
                            t = parsed.ToUniversalTime();
                        if (best == null || t > bestTime)
                        {
                            best = r;
                            bestTime = t;
                        }
                    }
                    catch { /* bỏ qua file lỗi */ }
                }
                return best;
            }
            catch
            {
                return null;
            }
        }
    }
}
