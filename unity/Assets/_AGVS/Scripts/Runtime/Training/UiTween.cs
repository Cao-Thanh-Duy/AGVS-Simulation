using System;
using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Tween nhỏ cho UI (không thêm package): mờ dần, trượt, phóng to, giá trị tuỳ ý. Chạy theo thời gian thực
    /// (unscaled) để vẫn mượt khi tạm dừng. Mỗi (đối tượng, kênh) chỉ có một tween — gọi tween mới thì tween cũ dừng
    /// tại chỗ và chạy tiếp từ giá trị hiện tại, nên bấm liên tục không bị giật.
    /// </summary>
    public static class UiTween
    {
        public enum Ease { Linear, OutCubic, InOutCubic, OutBack, OutQuint }

        private sealed class Job
        {
            public object Key;
            public float Start;
            public float Duration;
            public Ease Ease;
            public Action<float> Apply;
            public Action Done;
        }

        private sealed class Runner : MonoBehaviour
        {
            public readonly List<Job> Jobs = new();
            private readonly List<Job> _finished = new();

            private void Update()
            {
                var now = Time.unscaledTime;
                for (var i = 0; i < Jobs.Count; i++)
                {
                    var j = Jobs[i];
                    var t = j.Duration <= 0f ? 1f : Mathf.Clamp01((now - j.Start) / j.Duration);
                    try { j.Apply(Evaluate(j.Ease, t)); }
                    catch (MissingReferenceException) { t = 1f; j.Done = null; }
                    if (t >= 1f) _finished.Add(j);
                }
                foreach (var j in _finished)
                {
                    Jobs.Remove(j);
                    j.Done?.Invoke();
                }
                _finished.Clear();
            }
        }

        private static Runner _runner;

        private static Runner GetRunner()
        {
            if (_runner != null) return _runner;
            var go = new GameObject("[UiTween]") { hideFlags = HideFlags.HideAndDontSave };
            UnityEngine.Object.DontDestroyOnLoad(go);
            _runner = go.AddComponent<Runner>();
            return _runner;
        }

        public static float Evaluate(Ease ease, float t)
        {
            switch (ease)
            {
                case Ease.OutCubic: return 1f - Mathf.Pow(1f - t, 3f);
                case Ease.OutQuint: return 1f - Mathf.Pow(1f - t, 5f);
                case Ease.InOutCubic: return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
                case Ease.OutBack:
                    const float c1 = 1.70158f, c3 = c1 + 1f;
                    return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
                default: return t;
            }
        }

        /// <summary>Dừng mọi tween của đối tượng (mọi kênh).</summary>
        public static void Kill(UnityEngine.Object target)
        {
            if (_runner == null) return;
            _runner.Jobs.RemoveAll(j => j.Key is (UnityEngine.Object o, string _) && o == target);
        }

        public static void Value(UnityEngine.Object target, string channel, float duration, Ease ease, Action<float> apply, Action done = null)
        {
            var runner = GetRunner();
            var key = (target, channel);
            runner.Jobs.RemoveAll(j => Equals(j.Key, key));
            runner.Jobs.Add(new Job { Key = key, Start = Time.unscaledTime, Duration = duration, Ease = ease, Apply = apply, Done = done });
        }

        public static void Fade(CanvasGroup group, float to, float duration, Ease ease = Ease.OutCubic, Action done = null)
        {
            var from = group.alpha;
            Value(group, "alpha", duration, ease, t => group.alpha = Mathf.LerpUnclamped(from, to, t), done);
        }

        public static void Move(RectTransform rt, Vector2 to, float duration, Ease ease = Ease.OutCubic, Action done = null)
        {
            var from = rt.anchoredPosition;
            Value(rt, "pos", duration, ease, t => rt.anchoredPosition = Vector2.LerpUnclamped(from, to, t), done);
        }

        public static void Scale(Transform tr, Vector3 to, float duration, Ease ease = Ease.OutBack, Action done = null)
        {
            var from = tr.localScale;
            Value(tr, "scale", duration, ease, t => tr.localScale = Vector3.LerpUnclamped(from, to, t), done);
        }

        public static void Size(RectTransform rt, Vector2 to, float duration, Ease ease = Ease.OutCubic, Action done = null)
        {
            var from = rt.sizeDelta;
            Value(rt, "size", duration, ease, t => rt.sizeDelta = Vector2.LerpUnclamped(from, to, t), done);
        }

        public static void Color(UnityEngine.UI.Graphic g, Color to, float duration, Ease ease = Ease.OutCubic)
        {
            var from = g.color;
            Value(g, "color", duration, ease, t => g.color = UnityEngine.Color.LerpUnclamped(from, to, t));
        }

        /// <summary>Hiện bảng: bật object, mờ dần từ alpha hiện tại lên 1, trượt từ vị trí lệch về vị trí gốc.</summary>
        public static void Show(CanvasGroup group, Vector2 home, Vector2 offset, float duration = 0.32f)
        {
            var rt = (RectTransform)group.transform;
            if (!group.gameObject.activeSelf)
            {
                group.gameObject.SetActive(true);
                group.alpha = 0f;
                rt.anchoredPosition = home + offset;
            }
            group.blocksRaycasts = true;
            group.interactable = true;
            Fade(group, 1f, duration * 0.8f);
            Move(rt, home, duration, Ease.OutQuint);
        }

        /// <summary>Ẩn bảng: mờ dần + trượt ra, xong thì tắt object.</summary>
        public static void Hide(CanvasGroup group, Vector2 home, Vector2 offset, float duration = 0.22f)
        {
            if (!group.gameObject.activeSelf) return;
            var rt = (RectTransform)group.transform;
            group.blocksRaycasts = false;
            group.interactable = false;
            Move(rt, home + offset, duration, Ease.InOutCubic);
            Fade(group, 0f, duration, Ease.InOutCubic, () => group.gameObject.SetActive(false));
        }
    }
}
