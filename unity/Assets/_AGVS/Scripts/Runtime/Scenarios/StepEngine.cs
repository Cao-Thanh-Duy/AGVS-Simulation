using System;
using System.Collections.Generic;

namespace AGVS.Scenarios
{
    /// <summary>Một bước của quy trình trong chế độ học: chữ hướng dẫn, bộ phận làm nổi bật, điều kiện xong.</summary>
    public sealed class LearnStep
    {
        public string Id { get; }
        public string Instruction { get; }
        public string Source { get; }
        /// <summary>Tên object cần làm nổi bật (bộ phận người học thao tác).</summary>
        public string[] Highlights { get; }
        /// <summary>Tên object phụ (đèn báo, kim) — sáng màu phụ để chỉ chỗ xem kết quả.</summary>
        public string[] Indicators { get; }
        public Func<bool> IsDone { get; }
        /// <summary>Dòng phụ dưới hướng dẫn (đếm ngược, giải thích), null = không có.</summary>
        public Func<string> Detail { get; }
        /// <summary>Bước cần người học trả lời câu hỏi thay vì thao tác (vd. "Xe vận hành được?").</summary>
        public LearnQuestion Question { get; }

        public LearnStep(string id, string instruction, string source, string[] highlights, string[] indicators, Func<bool> isDone,
            Func<string> detail = null, LearnQuestion question = null)
        {
            Id = id;
            Instruction = instruction;
            Source = source;
            Highlights = highlights ?? Array.Empty<string>();
            Indicators = indicators ?? Array.Empty<string>();
            IsDone = isDone;
            Detail = detail;
            Question = question;
        }

        /// <summary>Camera tự nhìn vào bộ phận khi bước bắt đầu (bị che, cần phóng to) — null = giữ hướng nhìn của người học.</summary>
        public LearnFocus FocusOn { get; private set; }

        /// <param name="eyeLocal">vị trí mắt theo toạ độ local của xe (người học nghiêng người để nhìn)</param>
        public LearnStep Focus(string target, UnityEngine.Vector3 eyeLocal, float fieldOfView)
        {
            FocusOn = new LearnFocus(target, eyeLocal, fieldOfView);
            return this;
        }
    }

    public sealed class LearnFocus
    {
        public string Target { get; }
        public UnityEngine.Vector3 EyeLocal { get; }
        public float FieldOfView { get; }

        public LearnFocus(string target, UnityEngine.Vector3 eyeLocal, float fieldOfView)
        {
            Target = target;
            EyeLocal = eyeLocal;
            FieldOfView = fieldOfView;
        }
    }

    /// <summary>Câu hỏi của bước; đáp án đúng và lời giải thích tính lúc trả lời (phụ thuộc trạng thái xe).</summary>
    public sealed class LearnQuestion
    {
        private readonly Func<int> _correct;
        private readonly Func<string> _wrong;

        public string Text { get; }
        public string[] Options { get; }
        public int CorrectIndex => _correct();
        public string WrongExplanation => _wrong();

        public LearnQuestion(string text, string[] options, Func<int> correctIndex, Func<string> wrongExplanation)
        {
            Text = text;
            Options = options;
            _correct = correctIndex;
            _wrong = wrongExplanation;
        }
    }

    /// <summary>Mức độ lỗi (BR-29): quyết định điểm trừ; lỗi nghiêm trọng còn làm lượt tập không đạt.</summary>
    public enum MistakeSeverity
    {
        Minor = 0,
        Major = 1,
        Critical = 2,
    }

    /// <summary>Lỗi trong lượt học: được giải thích ngay, bị trừ điểm theo mức độ (mọi lượt đều chấm — BR-29).</summary>
    [Serializable]
    public sealed class LearnMistake
    {
        public string stepId;
        public float t;
        public string message;
        public MistakeSeverity severity;
    }

    /// <summary>
    /// Chạy danh sách bước theo đúng thứ tự (BR-13): bước hiện tại xong thì sang bước kế; lỗi được ghi lại kèm lời giải
    /// thích. Logic thuần — MonoBehaviour gọi <see cref="Tick"/> mỗi khung hình.
    /// </summary>
    public sealed class StepEngine
    {
        private readonly List<LearnStep> _steps;
        private readonly List<float> _completedAt = new();
        private readonly List<LearnMistake> _mistakes = new();

        public IReadOnlyList<LearnStep> Steps => _steps;
        public IReadOnlyList<LearnMistake> Mistakes => _mistakes;
        /// <summary>Thời điểm (giây từ lúc bắt đầu) mỗi bước đã xong, theo thứ tự.</summary>
        public IReadOnlyList<float> CompletedAt => _completedAt;
        public int CurrentIndex { get; private set; }
        public LearnStep Current => CurrentIndex < _steps.Count ? _steps[CurrentIndex] : null;
        public bool Finished => CurrentIndex >= _steps.Count;
        public float Elapsed { get; private set; }

        public event Action<int> StepCompleted;
        public event Action<LearnMistake> MistakeMade;
        public event Action AllCompleted;

        public StepEngine(IEnumerable<LearnStep> steps) => _steps = new List<LearnStep>(steps);

        public void Tick(float dt)
        {
            if (Finished) return;
            Elapsed += dt;
            // nhiều bước có thể đã thoả cùng lúc (vd. học viên làm trước một bước) — vẫn tick lần lượt từng bước
            var guard = 0;
            while (!Finished && Current.Question == null && Current.IsDone() && guard++ < _steps.Count) Complete();
        }

        /// <summary>Trả lời câu hỏi của bước hiện tại; sai thì ghi lỗi + giải thích.</summary>
        public bool Answer(int option)
        {
            var q = Current?.Question;
            if (q == null) return false;
            if (option != q.CorrectIndex)
            {
                Mistake(q.WrongExplanation);
                return false;
            }
            Complete();
            return true;
        }

        public void Mistake(string message, MistakeSeverity severity = MistakeSeverity.Minor)
        {
            var m = new LearnMistake { stepId = Current?.Id ?? "-", t = Elapsed, message = message, severity = severity };
            _mistakes.Add(m);
            MistakeMade?.Invoke(m);
        }

        /// <summary>Quay lại một bước đã làm (vd. đề hỏng → làm lại từ bước xoay chìa ON).</summary>
        public void RewindTo(string stepId)
        {
            var i = _steps.FindIndex(s => s.Id == stepId);
            if (i < 0 || i >= CurrentIndex) return;
            CurrentIndex = i;
            _completedAt.RemoveRange(i, _completedAt.Count - i);
        }

        private void Complete()
        {
            _completedAt.Add(Elapsed);
            var done = CurrentIndex;
            CurrentIndex++;
            StepCompleted?.Invoke(done);
            if (Finished) AllCompleted?.Invoke();
        }

        /// <summary>Điểm trừ mỗi lỗi theo mức độ (giá trị mặc định; Backend chấm chính thức theo bảng quy tắc của bài).</summary>
        public static int Penalty(MistakeSeverity severity) => severity switch
        {
            MistakeSeverity.Critical => 25,
            MistakeSeverity.Major => 10,
            _ => 5,
        };

        /// <summary>Ngưỡng đạt mặc định (SRS: 80).</summary>
        public const int PassScore = 80;

        /// <summary>Điểm tham khảo: 100 trừ điểm phạt theo mức độ từng lỗi (BR-29, BR-17).</summary>
        public int Score
        {
            get
            {
                var s = 100;
                foreach (var m in _mistakes) s -= Penalty(m.severity);
                return Math.Max(0, s);
            }
        }

        /// <summary>Đạt khi xong mọi bước, điểm ≥ ngưỡng và không có lỗi nghiêm trọng.</summary>
        public bool Passed => Finished && Score >= PassScore && !_mistakes.Exists(m => m.severity == MistakeSeverity.Critical);
    }
}
