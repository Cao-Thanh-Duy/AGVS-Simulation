using System;
using System.Collections.Generic;
using AGVS.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>
    /// Giao diện chế độ học (S-05 biểu ngữ "Học quy trình", panel bước, thẻ bước hiện tại, tâm ngắm, toast giải thích,
    /// câu hỏi, tạm dừng, kết quả S-06). <see cref="Build"/> dựng sẵn vào cảnh trong Editor (01 §4); dòng bước, dòng kết
    /// quả tạo lúc chạy theo dữ liệu. Sự kiện nút nối ở <see cref="Wire"/>.
    /// </summary>
    public sealed class LearnUI : MonoBehaviour
    {
        [SerializeField] private TMP_FontAsset _fontRegular, _fontSemibold, _fontBold;
        [SerializeField] private TMP_SpriteAsset _icons;
        [SerializeField] private Sprite _logo;

        [SerializeField, HideInInspector] private TextMeshProUGUI _title, _timer, _mistakes, _stepCaption, _instruction, _detail, _source,
            _hoverName, _hoverHint, _toastText, _questionText, _questionCaption, _resultScore, _resultSummary, _countdownText, _countdownHint;
        [SerializeField, HideInInspector] private RectTransform _stepList, _questionOptions, _resultSteps;
        [SerializeField, HideInInspector] private Image _crosshair;
        [SerializeField, HideInInspector] private CanvasGroup _toast, _question, _pause, _result, _hud, _countdown;
        [SerializeField, HideInInspector] private UiHoverFx _resume, _restartPause, _quitPause, _restartResult, _quitResult;

        private readonly List<(Image dot, TextMeshProUGUI num, TextMeshProUGUI text)> _rows = new();
        private float _toastUntil;
        private Action<int> _answer;

        public event Action ResumeRequested, RestartRequested, QuitRequested;

        public bool ModalOpen => Visible(_question) || Visible(_pause) || Visible(_result);
        public bool PauseOpen => Visible(_pause);
        private static bool Visible(CanvasGroup g) => g != null && g.gameObject.activeSelf;

        public void SetAssets(TMP_FontAsset regular, TMP_FontAsset semibold, TMP_FontAsset bold, TMP_SpriteAsset icons, Sprite logo)
        {
            _fontRegular = regular;
            _fontSemibold = semibold;
            _fontBold = bold;
            _icons = icons;
            _logo = logo;
        }

        // ------------------------------------------------------------------ dựng
        public void Build(string title)
        {
            for (var i = transform.childCount - 1; i >= 0; i--) DestroyImmediate(transform.GetChild(i).gameObject);
            UiFactory.UseFonts(_fontRegular, _fontSemibold, _fontBold);
            UiFactory.UseIcons(_icons);

            var canvas = GetComponent<Canvas>();
            if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = GetComponent<CanvasScaler>();
            if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            if (GetComponent<GraphicRaycaster>() == null) gameObject.AddComponent<GraphicRaycaster>();

            var hud = UiFactory.Rect(transform, "HUD").Stretch();
            _hud = UiFactory.Group(hud);
            BuildBanner(hud, title);
            BuildStepPanel(hud);
            BuildStepCard(hud);
            BuildCrosshair(hud);
            BuildToast(hud);
            BuildKeys(hud);

            var modals = UiFactory.Rect(transform, "Modals").Stretch();
            _question = BuildQuestion(modals);
            _pause = BuildPause(modals);
            _result = BuildResult(modals);
            BuildCountdown(modals);
            _question.gameObject.SetActive(false);
            _pause.gameObject.SetActive(false);
            _result.gameObject.SetActive(false);
        }

        private void BuildBanner(Transform hud, string title)
        {
            var bar = UiFactory.Panel(hud, "Banner", UiFactory.PanelRadius, UiFactory.GlassDeep, false);
            bar.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -20), new Vector2(980, 64));
            if (_logo != null)
            {
                var logo = UiFactory.Image(bar.transform, "Logo", _logo, Color.white, false);
                logo.preserveAspect = true;
                logo.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(22, 0), new Vector2(92, 34));
            }
            UiFactory.Chip(bar.transform, "Mode", "HỌC QUY TRÌNH", UiFactory.AccentTint, UiFactory.Accent, out var chip, 13);
            chip.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(132, 0), new Vector2(150, 30));
            _title = UiFactory.Label(bar.transform, "Title", title, 20, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.MiddleLeft, false);
            _title.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(300, 0), new Vector2(430, 40));
            _mistakes = UiFactory.Label(bar.transform, "Mistakes", "0 lỗi đã giải thích", 15, UiFactory.TextSecondary, null, TextAnchor.MiddleRight, false);
            _mistakes.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-120, 0), new Vector2(200, 40));
            _timer = UiFactory.Label(bar.transform, "Timer", "00:00", 22, UiFactory.TextPrimary, UiFactory.Bold, TextAnchor.MiddleRight, false);
            _timer.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-24, 0), new Vector2(90, 40));
        }

        private void BuildStepPanel(Transform hud)
        {
            var panel = UiFactory.Panel(hud, "Steps", UiFactory.PanelRadius, UiFactory.GlassDeep, false);
            panel.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(28, 40), new Vector2(430, 590));
            var cap = UiFactory.Caption(panel.transform, "Các bước · T-02");
            cap.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -22), new Vector2(380, 20));
            var col = UiFactory.Column(panel.transform, "List", 4, new RectOffset(0, 0, 0, 0));
            _stepList = (RectTransform)col.transform;
            _stepList.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(16, -56), new Vector2(398, 470));
            _source = UiFactory.Label(panel.transform, "Source", "Nguồn: M-095 §3.1", 13, UiFactory.TextMuted, null, TextAnchor.LowerLeft);
            _source.rectTransform.Place(new Vector2(0, 0), new Vector2(0, 0), new Vector2(24, 18), new Vector2(380, 40));
        }

        private void BuildStepCard(Transform hud)
        {
            var card = UiFactory.Panel(hud, "StepCard", UiFactory.PanelRadius, UiFactory.GlassDeep, false);
            card.rectTransform.Place(new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 96), new Vector2(820, 132));
            _stepCaption = UiFactory.Caption(card.transform, "Bước 1 / 7", UiFactory.Accent);
            _stepCaption.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(28, -18), new Vector2(760, 20));
            _instruction = UiFactory.Label(card.transform, "Instruction", "", 26, UiFactory.TextPrimary, UiFactory.Bold, TextAnchor.UpperLeft);
            _instruction.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(28, -44), new Vector2(770, 40));
            _detail = UiFactory.Label(card.transform, "Detail", "", 16, UiFactory.TextSecondary, null, TextAnchor.UpperLeft);
            _detail.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(28, -88), new Vector2(770, 30));
        }

        private void BuildCrosshair(Transform hud)
        {
            _crosshair = UiFactory.Image(hud, "Crosshair", UiSprites.Circle(), new Color(1, 1, 1, 0.85f), false);
            _crosshair.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(8, 8));
            _hoverName = UiFactory.Label(hud, "HoverName", "", 18, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.UpperCenter, false);
            _hoverName.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0, -18), new Vector2(600, 26));
            _hoverHint = UiFactory.Label(hud, "HoverHint", "", 15, UiFactory.TextSecondary, null, TextAnchor.UpperCenter, false);
            _hoverHint.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(0, -46), new Vector2(700, 24));
        }

        private void BuildToast(Transform hud)
        {
            var bg = UiFactory.Panel(hud, "Toast", UiFactory.PanelRadius, new Color(0.20f, 0.14f, 0.03f, 0.94f), false);
            bg.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -104), new Vector2(820, 76));
            var icon = UiFactory.Label(bg.transform, "Icon", "!", 26, UiTheme.Warn, UiFactory.Bold, TextAnchor.MiddleCenter, false);
            icon.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(36, 40));
            _toastText = UiFactory.Label(bg.transform, "Text", "", 17, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.MiddleLeft);
            _toastText.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(60, 0), new Vector2(740, 68));
            _toast = UiFactory.Group(bg);
            _toast.alpha = 0f;
        }

        /// <summary>Đếm ngược trước khi bắt đầu lượt học: số lớn giữa màn hình trên nền tối nhẹ.</summary>
        private void BuildCountdown(Transform modals)
        {
            var dim = UiFactory.Image(modals, "Countdown", null, new Color(0, 0, 0, 0.45f));
            dim.rectTransform.Stretch();
            dim.raycastTarget = true;
            var cap = UiFactory.Caption(dim.transform, "Học quy trình · bắt đầu sau", UiFactory.Accent);
            cap.alignment = TMPro.TextAlignmentOptions.Center;
            cap.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 130), new Vector2(600, 24));
            _countdownText = UiFactory.Label(dim.transform, "Number", "3", 160, UiFactory.TextPrimary, UiFactory.Bold, TextAnchor.MiddleCenter, false);
            _countdownText.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(400, 200));
            _countdownHint = UiFactory.Label(dim.transform, "Hint", "", 18, UiFactory.TextSecondary, null, TextAnchor.MiddleCenter, false);
            _countdownHint.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -110), new Vector2(900, 30));
            _countdown = UiFactory.Group(dim);
        }

        /// <param name="seconds">số giây còn lại (làm tròn lên); 0 = ẩn</param>
        public void ShowCountdown(int seconds, string hint)
        {
            if (_countdown == null) return;
            var on = seconds > 0;
            if (_countdown.gameObject.activeSelf != on) _countdown.gameObject.SetActive(on);
            if (!on) return;
            var text = seconds.ToString();
            if (_countdownText.text == text) return;
            _countdownText.text = text;
            _countdownHint.text = hint;
            _countdownText.transform.localScale = Vector3.one * 1.35f;
            UiTween.Scale(_countdownText.transform, Vector3.one, 0.35f, UiTween.Ease.OutCubic);
        }

        private void BuildKeys(Transform hud)
        {
            var row = UiFactory.Row(hud, "Keys", 10, TextAnchor.MiddleRight);
            ((RectTransform)row.transform).Place(new Vector2(1, 0), new Vector2(1, 0), new Vector2(-28, 28), new Vector2(900, 30));
            UiFactory.Label(row.transform, "Look", "Rê chuột " + ExploreUI.IconMove + " nhìn quanh", 14, UiFactory.TextSecondary, null, TextAnchor.MiddleLeft, false);
            UiFactory.Label(row.transform, "Use", "  Bấm " + ExploreUI.IconLeft + " / E thao tác", 14, UiFactory.TextSecondary, null, TextAnchor.MiddleLeft, false);
            UiFactory.Label(row.transform, "Back", "  " + ExploreUI.IconRight + " thao tác ngược", 14, UiFactory.TextSecondary, null, TextAnchor.MiddleLeft, false);
            UiFactory.KeyCap(row.transform, "Esc");
            UiFactory.Label(row.transform, "Pause", "Tạm dừng", 14, UiFactory.TextSecondary, null, TextAnchor.MiddleLeft, false);
        }

        private static (CanvasGroup group, Image card) Modal(Transform modals, string name, Vector2 size)
        {
            var dim = UiFactory.Image(modals, name, null, new Color(0, 0, 0, 0.55f));
            dim.rectTransform.Stretch();
            dim.raycastTarget = true;
            var card = UiFactory.Panel(dim.transform, "Card", UiFactory.PanelRadius, UiFactory.GlassDialog);
            card.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
            return (UiFactory.Group(dim), card);
        }

        private CanvasGroup BuildQuestion(Transform modals)
        {
            var (group, card) = Modal(modals, "Question", new Vector2(640, 260));
            // câu hỏi bước kiểm tra: người học vẫn phải nhìn được đồng hồ → nền gần trong suốt, thẻ dạt sang phải
            group.GetComponent<Image>().color = new Color(0, 0, 0, 0.12f);
            card.rectTransform.Place(new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40, 250), new Vector2(640, 260));
            var cap = UiFactory.Caption(card.transform, "Câu hỏi", UiFactory.Accent);
            _questionCaption = cap;
            cap.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(32, -28), new Vector2(560, 20));
            _questionText = UiFactory.Label(card.transform, "Text", "", 24, UiFactory.TextPrimary, UiFactory.Bold);
            _questionText.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(32, -58), new Vector2(576, 70));
            var row = UiFactory.Row(card.transform, "Options", 12, TextAnchor.MiddleLeft);
            _questionOptions = (RectTransform)row.transform;
            _questionOptions.Place(new Vector2(0, 0), new Vector2(0, 0), new Vector2(32, 32), new Vector2(576, 52));
            return group;
        }

        private CanvasGroup BuildPause(Transform modals)
        {
            var (group, card) = Modal(modals, "Pause", new Vector2(440, 330));
            var t = UiFactory.Label(card.transform, "Title", "Tạm dừng", 26, UiFactory.TextPrimary, UiFactory.Bold, TextAnchor.UpperCenter);
            t.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -32), new Vector2(380, 40));
            _resume = ModalButton(card.transform, "Resume", "Tiếp tục", new Vector2(0, -100), true);
            _restartPause = ModalButton(card.transform, "Restart", "Làm lại từ đầu", new Vector2(0, -170), false);
            _quitPause = ModalButton(card.transform, "Quit", "Thoát (lượt học bị huỷ)", new Vector2(0, -240), false);
            return group;
        }

        private CanvasGroup BuildResult(Transform modals)
        {
            var (group, card) = Modal(modals, "Result", new Vector2(760, 680));
            var cap = UiFactory.Caption(card.transform, "Kết quả lượt học · T-02", UiFactory.Accent);
            cap.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(36, -30), new Vector2(680, 20));
            var title = UiFactory.Label(card.transform, "Title", "Đã học xong kịch bản", 28, UiFactory.TextPrimary, UiFactory.Bold);
            title.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(36, -58), new Vector2(520, 44));
            _resultScore = UiFactory.Label(card.transform, "Score", "100", 56, UiFactory.Ok, UiFactory.Bold, TextAnchor.UpperRight, false);
            _resultScore.rectTransform.Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-36, -36), new Vector2(200, 70));
            var scoreCap = UiFactory.Label(card.transform, "ScoreCaption", "điểm", 13, UiFactory.TextMuted, null, TextAnchor.UpperRight, false);
            scoreCap.rectTransform.Place(new Vector2(1, 1), new Vector2(1, 1), new Vector2(-36, -104), new Vector2(200, 20));
            _resultSummary = UiFactory.Label(card.transform, "Summary", "", 15, UiFactory.TextSecondary);
            _resultSummary.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(36, -108), new Vector2(500, 44));
            // danh sách bước + lỗi có thể dài → cuộn trong khung cố định, không tràn xuống nút
            var viewport = UiFactory.Image(card.transform, "Viewport", null, new Color(0, 0, 0, 0f));
            viewport.raycastTarget = true;
            viewport.rectTransform.Place(new Vector2(0, 1), new Vector2(0, 1), new Vector2(36, -166), new Vector2(688, 400));
            viewport.gameObject.AddComponent<RectMask2D>();
            var col = UiFactory.Column(viewport.transform, "Lines", 6);
            _resultSteps = (RectTransform)col.transform;
            _resultSteps.anchorMin = new Vector2(0, 1);
            _resultSteps.anchorMax = new Vector2(1, 1);
            _resultSteps.pivot = new Vector2(0.5f, 1);
            _resultSteps.anchoredPosition = Vector2.zero;
            _resultSteps.sizeDelta = new Vector2(-14, 0);
            col.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.content = _resultSteps;
            scroll.viewport = viewport.rectTransform;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 30f;
            _restartResult = ModalButton(card.transform, "Restart", "Làm lại", new Vector2(-130, 0), false, new Vector2(0.5f, 0f), 36);
            _quitResult = ModalButton(card.transform, "Quit", "Thoát", new Vector2(130, 0), true, new Vector2(0.5f, 0f), 36);
            return group;
        }

        private static UiHoverFx ModalButton(Transform parent, string name, string text, Vector2 pos, bool primary, Vector2? anchor = null, float y = 0f)
        {
            var bg = primary ? UiFactory.Accent : UiFactory.Fill2;
            var hover = primary ? Color.Lerp(UiFactory.Accent, Color.white, 0.15f) : UiFactory.Fill3;
            var fx = UiFactory.Button(parent, name, text, bg, hover, primary ? UiFactory.OnAccent : UiFactory.TextPrimary, 17);
            var a = anchor ?? new Vector2(0.5f, 1f);
            ((RectTransform)fx.transform).Place(a, new Vector2(0.5f, a.y), new Vector2(pos.x, pos.y + y), new Vector2(240, 52));
            return fx;
        }

        // ------------------------------------------------------------------ chạy
        public void Wire()
        {
            UiFactory.UseFonts(_fontRegular, _fontSemibold, _fontBold);
            UiFactory.UseIcons(_icons);
            _resume.Clicked += () => ResumeRequested?.Invoke();
            _restartPause.Clicked += () => RestartRequested?.Invoke();
            _restartResult.Clicked += () => RestartRequested?.Invoke();
            _quitPause.Clicked += () => QuitRequested?.Invoke();
            _quitResult.Clicked += () => QuitRequested?.Invoke();
        }

        public void SetSteps(IReadOnlyList<string> steps, string source)
        {
            for (var i = _stepList.childCount - 1; i >= 0; i--) Destroy(_stepList.GetChild(i).gameObject);
            _rows.Clear();
            for (var i = 0; i < steps.Count; i++)
            {
                var row = UiFactory.Image(_stepList, "Step_" + (i + 1), UiSprites.Rounded(UiFactory.ControlRadius), new Color(1, 1, 1, 0f));
                UiFactory.Fixed(row, -1, 50);
                var dot = UiFactory.Image(row.transform, "Dot", UiSprites.Circle(), new Color(1, 1, 1, 0.1f), false);
                dot.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(10, 0), new Vector2(30, 30));
                var num = UiFactory.Label(dot.transform, "Num", (i + 1).ToString(), 14, UiFactory.TextSecondary, UiFactory.Bold, TextAnchor.MiddleCenter, false);
                num.rectTransform.Stretch();
                var text = UiFactory.Label(row.transform, "Text", steps[i], 15, UiFactory.TextSecondary, null, TextAnchor.MiddleLeft);
                text.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(52, 0), new Vector2(336, 46));
                _rows.Add((dot, num, text));
            }
            _source.text = "Nguồn: " + source;
        }

        public void ShowStep(int current, int total, string instruction, string source)
        {
            for (var i = 0; i < _rows.Count; i++)
            {
                var (dot, num, text) = _rows[i];
                var done = i < current;
                var now = i == current;
                dot.color = done ? UiFactory.Ok : now ? UiFactory.Accent : new Color(1, 1, 1, 0.1f);
                num.text = (i + 1).ToString();
                num.color = done || now ? UiFactory.OnAccent : UiFactory.TextSecondary;
                text.color = now ? UiFactory.TextPrimary : done ? UiFactory.TextMuted : UiFactory.TextSecondary;
                text.font = now ? UiFactory.Semibold : UiFactory.Regular;
                ((Image)text.transform.parent.GetComponent<Image>()).color = now ? UiFactory.AccentTint : new Color(1, 1, 1, 0f);
            }
            _stepCaption.text = $"BƯỚC {Mathf.Min(current + 1, total)} / {total}";
            _instruction.text = instruction;
            _source.text = "Nguồn: " + source;
            UiTween.Kill(_instruction);
            _instruction.alpha = 0f;
            UiTween.Value(_instruction, "a", 0.3f, UiTween.Ease.OutCubic, v => _instruction.alpha = v);
        }

        public void SetDetail(string detail) => _detail.text = detail ?? "";

        public void SetStatus(float seconds, int mistakes)
        {
            var s = Mathf.FloorToInt(seconds);
            _timer.text = $"{s / 60:00}:{s % 60:00}";
            _mistakes.text = mistakes == 0 ? "Chưa có lỗi" : $"{mistakes} lỗi đã giải thích";
            _mistakes.color = mistakes == 0 ? UiFactory.TextSecondary : UiTheme.Warn;
        }

        public void SetHover(string name, string hint, bool isStepTarget)
        {
            _hoverName.text = name ?? "";
            _hoverHint.text = hint ?? "";
            _crosshair.color = string.IsNullOrEmpty(name) ? new Color(1, 1, 1, 0.85f) : isStepTarget ? UiFactory.Accent : Color.white;
            _crosshair.rectTransform.sizeDelta = Vector2.one * (string.IsNullOrEmpty(name) ? 8 : 14);
        }

        public void SetCrosshairVisible(bool on) => _crosshair.enabled = on;

        public void Toast(string message)
        {
            _toastText.text = message;
            _toastUntil = Time.unscaledTime + 5f;
            UiTween.Fade(_toast, 1f, 0.2f);
        }

        private void Update()
        {
            if (_toast != null && _toast.alpha > 0f && Time.unscaledTime > _toastUntil) UiTween.Fade(_toast, 0f, 0.4f);
        }

        public void ShowQuestion(string caption, string text, IReadOnlyList<string> options, Action<int> answer)
        {
            _answer = answer;
            _questionCaption.text = caption.ToUpperInvariant();
            _questionText.text = text;
            for (var i = _questionOptions.childCount - 1; i >= 0; i--) Destroy(_questionOptions.GetChild(i).gameObject);
            for (var i = 0; i < options.Count; i++)
            {
                var index = i;
                var fx = UiFactory.Button(_questionOptions, "Option_" + i, options[i], UiFactory.Fill2,
                    UiFactory.Fill3, UiFactory.TextPrimary, 17);
                UiFactory.Fixed(fx, 282, 52);
                fx.Clicked += () => _answer?.Invoke(index);
            }
            Open(_question, true);
        }

        public void HideQuestion() => Open(_question, false);
        public void ShowPause(bool on) => Open(_pause, on);

        /// <param name="mistakes">lỗi đã gom theo nội dung: dòng cha = nội dung + tổng số lần, bấm để sổ ra các lần (thời điểm)</param>
        public void ShowResult(int score, string summary, IEnumerable<string> steps, IEnumerable<(string message, IReadOnlyList<string> times)> mistakes)
        {
            UiTween.Fade(_hud, 0f, 0.3f);
            _resultScore.text = score.ToString();
            _resultScore.color = score >= 80 ? UiFactory.Ok : UiTheme.Warn;
            _resultSummary.text = summary;
            for (var i = _resultSteps.childCount - 1; i >= 0; i--) Destroy(_resultSteps.GetChild(i).gameObject);
            foreach (var text in steps)
            {
                var l = UiFactory.Label(_resultSteps, "Step", "<color=#2EE59D>+</color>  " + text, 15, UiFactory.TextSecondary);
                UiFactory.Fixed(l, -1, 24);
            }
            var first = true;
            foreach (var (message, times) in mistakes)
            {
                if (first)
                {
                    var cap = UiFactory.Caption(_resultSteps, "Lỗi đã được giải thích", UiTheme.Warn);
                    UiFactory.Fixed(cap, -1, 30);
                    first = false;
                }
                MistakeGroup(message, times);
            }
            Open(_result, true);
        }

        /// <summary>Dòng cha (bấm được) + các dòng con ẩn — mỗi dòng con là một lần mắc lỗi.</summary>
        private void MistakeGroup(string message, IReadOnlyList<string> times)
        {
            var head = UiFactory.Image(_resultSteps, "Mistake", UiSprites.Rounded(UiFactory.ControlRadius), new Color(1, 1, 1, 0.05f));
            head.raycastTarget = true;
            UiFactory.Fixed(head, -1, 46);
            var arrow = UiFactory.Label(head.transform, "Arrow", "+", 17, UiTheme.Warn, UiFactory.Bold, TextAnchor.MiddleCenter, false);
            arrow.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(6, 0), new Vector2(20, 40));
            var text = UiFactory.Label(head.transform, "Text", message, 15, UiFactory.TextPrimary, UiFactory.Semibold, TextAnchor.MiddleLeft);
            text.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(30, 0), new Vector2(560, 44));
            UiFactory.Chip(head.transform, "Count", $"{times.Count} lần", new Color(1f, 0.78f, 0.17f, 0.2f), UiTheme.Warn, out var chip, 13);
            chip.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-10, 0), new Vector2(64, 26));

            var children = new List<GameObject>();
            foreach (var t in times)
            {
                var line = UiFactory.Label(_resultSteps, "Time", $"      lần lúc {t}", 14, UiFactory.TextMuted);
                UiFactory.Fixed(line, -1, 20);
                line.gameObject.SetActive(false);
                children.Add(line.gameObject);
            }
            var open = false;
            var fx = head.gameObject.AddComponent<UiHoverFx>();
            fx.Setup(head, new Color(1, 1, 1, 0.05f), new Color(1, 1, 1, 0.1f), new Color(1, 1, 1, 0.1f), 1f);
            fx.Clicked += () =>
            {
                open = !open;
                arrow.text = open ? "-" : "+";
                foreach (var c in children) c.SetActive(open);
            };
        }

        private void Open(CanvasGroup g, bool on)
        {
            if (g == null) return;
            g.gameObject.SetActive(on);
            if (!on) return;
            g.alpha = 0f;
            UiTween.Fade(g, 1f, 0.25f);
        }
    }
}
