using System.Text;
using AGVS.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace AGVS.Training
{
    /// <summary>
    /// Giao diện cảnh tìm hiểu xe, tự dựng bằng code khi chạy (không cần prefab UI):
    /// tâm ngắm, tên vật đang nhắm, thông báo, bảng thông tin, bảng điều khiển đèn, menu tạm dừng.
    /// Màu lấy từ UiTheme.
    /// </summary>
    public sealed class TrainingUI : MonoBehaviour
    {
        public static TrainingUI Instance { get; private set; }

        [Tooltip("Tiêu đề hiển thị ở góc màn hình")]
        [SerializeField] private string _sceneTitle = "Tìm hiểu xe đầu kéo BLISS-FOX F4D";

        private const float ToastSeconds = 4f;
        private Font _font;
        private Sprite _dot;
        private RectTransform _crosshair;
        private Image _crosshairImage;
        private Text _hoverText;
        private Text _toastText;
        private GameObject _toastRoot;
        private float _toastUntil;
        private GameObject _infoPanel;
        private Text _infoCategory;
        private Text _infoTitle;
        private Text _infoNote;
        private GameObject _infoNoteRoot;
        private Text _infoBody;
        private Image _infoImage;
        private ScrollRect _infoScroll;
        private GameObject _dashboardPanel;
        private Text _dashboardStatus;
        private PartInfo _dashboardInfo;
        private GameObject _pausePanel;
        private Text _statusText;
        private int _panelChangedFrame = -1;

        public bool IsBlockingInput => _infoPanel.activeSelf || _dashboardPanel.activeSelf || _pausePanel.activeSelf;
        /// <summary>Tránh cùng một lần bấm E vừa mở vừa đóng bảng.</summary>
        public bool PanelChangedThisFrame => _panelChangedFrame == Time.frameCount;

        private void Awake()
        {
            Instance = this;
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _dot = CreateCircleSprite(64);
            BuildCanvas();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            Time.timeScale = 1f;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && !PanelChangedThisFrame)
            {
                if (keyboard.escapeKey.wasPressedThisFrame)
                {
                    if (_infoPanel.activeSelf || _dashboardPanel.activeSelf) CloseAllPanels();
                    else SetPaused(!_pausePanel.activeSelf);
                }
                else if (keyboard.eKey.wasPressedThisFrame && (_infoPanel.activeSelf || _dashboardPanel.activeSelf))
                {
                    if (_infoPanel.activeSelf && _dashboardInfo != null && _dashboardReturn) ShowDashboard(_dashboardInfo);
                    else CloseAllPanels();
                }
            }

            var blocking = IsBlockingInput;
            Cursor.lockState = blocking ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = blocking;
            if (FirstPersonController.Instance != null) FirstPersonController.Instance.InputBlocked = blocking;
            _crosshair.gameObject.SetActive(!blocking);

            if (_toastRoot.activeSelf && Time.unscaledTime > _toastUntil) _toastRoot.SetActive(false);
            if (_dashboardPanel.activeSelf) RefreshDashboard();
            RefreshStatus();
        }

        // ---------------------------------------------------------------- API

        public void SetHover(Interactable target)
        {
            if (target == null)
            {
                _hoverText.text = string.Empty;
                _crosshair.sizeDelta = new Vector2(8, 8);
                _crosshairImage.color = UiTheme.Foreground;
                return;
            }
            _hoverText.text = $"{target.DisplayName}\n<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Accent)}>[E] {target.ActionHint}</color>";
            _crosshair.sizeDelta = new Vector2(16, 16);
            _crosshairImage.color = UiTheme.Accent;
        }

        public void Toast(string message, bool warning)
        {
            _toastText.text = message;
            _toastText.color = warning ? UiTheme.Warn : UiTheme.Foreground;
            _toastRoot.SetActive(true);
            _toastUntil = Time.unscaledTime + ToastSeconds;
        }

        private bool _dashboardReturn;

        public void ShowInfo(PartInfo info, string extraNote)
        {
            _dashboardReturn = _dashboardPanel.activeSelf;
            _dashboardPanel.SetActive(false);
            _infoCategory.text = info != null ? (info.Category ?? string.Empty).ToUpperInvariant() : string.Empty;
            _infoTitle.text = info != null ? info.Title : "Chưa gắn dữ liệu";

            var note = new StringBuilder();
            if (!string.IsNullOrEmpty(extraNote)) note.Append(extraNote);
            if (info != null && !string.IsNullOrEmpty(info.SafetyNote))
            {
                if (note.Length > 0) note.Append("\n\n");
                note.Append(info.SafetyNote);
            }
            _infoNote.text = note.ToString();
            _infoNoteRoot.SetActive(note.Length > 0);

            var body = new StringBuilder();
            if (info != null)
            {
                body.AppendLine(string.IsNullOrWhiteSpace(info.Summary) ? "<i>Nội dung đang được cập nhật.</i>" : info.Summary);
                if (info.Specs.Count > 0)
                {
                    body.AppendLine();
                    body.AppendLine($"<b><color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Accent)}>THÔNG SỐ</color></b>");
                    foreach (var s in info.Specs)
                    {
                        var value = string.IsNullOrWhiteSpace(s.Value) ? "—" : $"{s.Value} {s.Unit}".Trim();
                        body.AppendLine($"• {s.Label}: <b>{value}</b>");
                    }
                }
            }
            _infoBody.text = body.ToString();
            _infoImage.sprite = info != null ? info.Image : null;
            _infoImage.gameObject.SetActive(_infoImage.sprite != null);
            _infoPanel.SetActive(true);
            _infoScroll.verticalNormalizedPosition = 1f;
            _panelChangedFrame = Time.frameCount;
        }

        public void ShowDashboard(PartInfo dashboardInfo)
        {
            _dashboardInfo = dashboardInfo;
            _infoPanel.SetActive(false);
            _dashboardPanel.SetActive(true);
            RefreshDashboard();
            _panelChangedFrame = Time.frameCount;
        }

        public void CloseAllPanels()
        {
            _infoPanel.SetActive(false);
            _dashboardPanel.SetActive(false);
            _dashboardReturn = false;
            _panelChangedFrame = Time.frameCount;
        }

        public void SetPaused(bool paused)
        {
            _pausePanel.SetActive(paused);
            Time.timeScale = paused ? 0f : 1f;
            _panelChangedFrame = Time.frameCount;
        }

        public static void QuitApplication()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != Core.SceneNames.MainMenu &&
                Application.CanStreamedLevelBeLoaded(Core.SceneNames.MainMenu))
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(Core.SceneNames.MainMenu);
                return;
            }
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ---------------------------------------------------------------- dựng UI

        private void BuildCanvas()
        {
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                es.transform.SetParent(transform, false);
            }

            var canvasGo = new GameObject("TrainingCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            var root = canvasGo.transform;

            // Tâm ngắm: chấm trắng giữa màn hình, chuyển cam và to hơn khi nhắm trúng vật tương tác được.
            _crosshair = NewRect("Crosshair", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(8, 8));
            _crosshairImage = _crosshair.gameObject.AddComponent<Image>();
            _crosshairImage.sprite = _dot;
            _crosshairImage.color = UiTheme.Foreground;
            _crosshairImage.raycastTarget = false;
            AddShadow(_crosshair.gameObject);

            _hoverText = NewText("HoverText", root, 26, TextAnchor.UpperCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -60), new Vector2(900, 90));
            AddShadow(_hoverText.gameObject);

            // Tiêu đề + trạng thái xe góc trên trái
            var title = NewText("Title", root, 24, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -24), new Vector2(900, 40));
            title.text = $"<b>{_sceneTitle}</b>";
            AddShadow(title.gameObject);
            _statusText = NewText("Status", root, 20, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -62), new Vector2(900, 60));
            AddShadow(_statusText.gameObject);

            var help = NewText("Help", root, 18, TextAnchor.LowerLeft, new Vector2(0, 0), new Vector2(0, 0), new Vector2(30, 24), new Vector2(1400, 30));
            help.text = "WASD di chuyển   Shift đi nhanh   Chuột nhìn   E / Chuột trái tương tác   F ra khỏi cabin   Esc tạm dừng";
            help.color = new Color(UiTheme.Foreground.r, UiTheme.Foreground.g, UiTheme.Foreground.b, 0.8f);
            AddShadow(help.gameObject);

            // Thông báo ngắn
            _toastRoot = NewPanel("Toast", root, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -120), new Vector2(1000, 70), 0.85f).gameObject;
            _toastText = NewText("ToastText", _toastRoot.transform, 24, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Stretch(_toastText.rectTransform, 20);
            _toastRoot.SetActive(false);

            BuildInfoPanel(root);
            BuildDashboardPanel(root);
            BuildPausePanel(root);
        }

        private void BuildInfoPanel(Transform root)
        {
            var panel = NewPanel("InfoPanel", root, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-40, 0), new Vector2(720, 900), 0.92f);
            panel.pivot = new Vector2(1, 0.5f);
            _infoPanel = panel.gameObject;
            AddAccentBar(panel);

            _infoCategory = NewText("Category", panel, 20, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -30), new Vector2(-80, 30));
            _infoCategory.color = UiTheme.Accent;
            _infoTitle = NewText("Title", panel, 38, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -62), new Vector2(-80, 100));
            _infoTitle.fontStyle = FontStyle.Bold;

            // Vùng cuộn: ghi chú an toàn, ảnh, nội dung
            var scrollRt = NewRect("Scroll", panel, new Vector2(0, 0), new Vector2(1, 1), Vector2.zero, Vector2.zero);
            scrollRt.offsetMin = new Vector2(40, 100);
            scrollRt.offsetMax = new Vector2(-40, -170);
            _infoScroll = scrollRt.gameObject.AddComponent<ScrollRect>();
            _infoScroll.horizontal = false;
            _infoScroll.scrollSensitivity = 40f;
            scrollRt.gameObject.AddComponent<RectMask2D>();
            var content = NewRect("Content", scrollRt, new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, Vector2.zero);
            content.pivot = new Vector2(0.5f, 1);
            var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 18;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            _infoScroll.content = content;

            var noteRt = NewPanel("Note", content, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, 1f);
            noteRt.GetComponent<Image>().color = new Color(UiTheme.Warn.r, UiTheme.Warn.g, UiTheme.Warn.b, 0.15f);
            var noteLayout = noteRt.gameObject.AddComponent<VerticalLayoutGroup>();
            noteLayout.padding = new RectOffset(18, 18, 14, 14);
            noteLayout.childControlHeight = true;
            noteLayout.childControlWidth = true;
            _infoNoteRoot = noteRt.gameObject;
            _infoNote = NewText("NoteText", noteRt, 22, TextAnchor.UpperLeft, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            _infoNote.color = UiTheme.Warn;

            var imgRt = NewRect("Image", content, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            _infoImage = imgRt.gameObject.AddComponent<Image>();
            _infoImage.preserveAspect = true;
            imgRt.gameObject.AddComponent<LayoutElement>().preferredHeight = 320;

            _infoBody = NewText("Body", content, 24, TextAnchor.UpperLeft, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            _infoBody.lineSpacing = 1.15f;

            var close = NewButton("Close", panel, "Đóng  [E]", () =>
            {
                if (_dashboardReturn && _dashboardInfo != null) ShowDashboard(_dashboardInfo); else CloseAllPanels();
            });
            var crt = (RectTransform)close.transform;
            crt.anchorMin = crt.anchorMax = new Vector2(1, 0);
            crt.pivot = new Vector2(1, 0);
            crt.anchoredPosition = new Vector2(-40, 30);
            crt.sizeDelta = new Vector2(220, 52);
            _infoPanel.SetActive(false);
        }

        private void BuildDashboardPanel(Transform root)
        {
            var panel = NewPanel("DashboardPanel", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760, 640), 0.92f);
            _dashboardPanel = panel.gameObject;
            AddAccentBar(panel);
            var title = NewText("Title", panel, 34, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -30), new Vector2(-80, 50));
            title.text = "<b>Bảng điều khiển F4D</b>";
            _dashboardStatus = NewText("Status", panel, 22, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -90), new Vector2(-80, 80));

            var grid = NewRect("Buttons", panel, new Vector2(0, 0), new Vector2(1, 1), Vector2.zero, Vector2.zero);
            grid.offsetMin = new Vector2(40, 110);
            grid.offsetMax = new Vector2(-40, -190);
            var g = grid.gameObject.AddComponent<GridLayoutGroup>();
            g.cellSize = new Vector2(330, 64);
            g.spacing = new Vector2(20, 18);

            NewButton("Headlights", grid, "Đèn pha", () => Toggle(s => s.SetHeadlights(!s.Headlights)));
            NewButton("Beacon", grid, "Đèn xoay cảnh báo", () => Toggle(s => s.SetBeacon(!s.Beacon)));
            NewButton("Left", grid, "Xi nhan trái", () => Toggle(s => s.SetIndicatorLeft(!s.IndicatorLeft)));
            NewButton("Right", grid, "Xi nhan phải", () => Toggle(s => s.SetIndicatorRight(!s.IndicatorRight)));
            NewButton("Hazard", grid, "Đèn khẩn cấp", () => Toggle(s => s.SetHazard(!s.Hazard)));
            NewButton("Start", grid, "Khởi động động cơ", () => Toast("Chế độ tìm hiểu xe: không được khởi động động cơ.", true));

            var info = NewButton("Info", panel, "Thông tin bảng đồng hồ", () => ShowInfo(_dashboardInfo, null));
            var irt = (RectTransform)info.transform;
            irt.anchorMin = irt.anchorMax = new Vector2(0, 0);
            irt.pivot = new Vector2(0, 0);
            irt.anchoredPosition = new Vector2(40, 30);
            irt.sizeDelta = new Vector2(330, 52);
            var close = NewButton("Close", panel, "Đóng  [E]", CloseAllPanels);
            var crt = (RectTransform)close.transform;
            crt.anchorMin = crt.anchorMax = new Vector2(1, 0);
            crt.pivot = new Vector2(1, 0);
            crt.anchoredPosition = new Vector2(-40, 30);
            crt.sizeDelta = new Vector2(220, 52);
            _dashboardPanel.SetActive(false);
        }

        private void BuildPausePanel(Transform root)
        {
            var dim = NewPanel("PauseMenu", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 0.7f);
            _pausePanel = dim.gameObject;
            var box = NewPanel("Box", dim, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520, 420), 0.95f);
            AddAccentBar(box);
            var title = NewText("Title", box, 40, TextAnchor.UpperCenter, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -40), new Vector2(0, 60));
            title.text = "<b>Tạm dừng</b>";
            var list = NewRect("Buttons", box, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -30), new Vector2(380, 220));
            var v = list.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 20;
            v.childControlHeight = true;
            v.childControlWidth = true;
            v.childForceExpandHeight = true;
            NewButton("Resume", list, "Tiếp tục", () => SetPaused(false));
            NewButton("Quit", list, "Thoát", QuitApplication);
            _pausePanel.SetActive(false);
        }

        private void Toggle(System.Action<F4DVehicleState> action)
        {
            if (F4DVehicleState.Instance == null) return;
            action(F4DVehicleState.Instance);
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            var s = F4DVehicleState.Instance;
            if (s == null) return;
            _dashboardStatus.text =
                $"Bình điện: {OnOff(s.BatteryOn)}     Động cơ: <color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}>TẮT (khoá)</color>\n" +
                $"Đèn pha: {OnOff(s.Headlights)}   Đèn xoay: {OnOff(s.Beacon)}   Xi nhan: {(s.Hazard ? "KHẨN CẤP" : s.IndicatorLeft ? "TRÁI" : s.IndicatorRight ? "PHẢI" : "TẮT")}";
        }

        private void RefreshStatus()
        {
            var s = F4DVehicleState.Instance;
            if (s == null) { _statusText.text = string.Empty; return; }
            _statusText.text = $"Bình điện: {OnOff(s.BatteryOn)}   Động cơ: <color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Danger)}>TẮT (khoá khởi động)</color>";
        }

        private static string OnOff(bool on) => on
            ? $"<color=#{ColorUtility.ToHtmlStringRGB(UiTheme.Ok)}>BẬT</color>"
            : "TẮT";

        // ---------------------------------------------------------------- helper

        private static RectTransform NewRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private RectTransform NewPanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, float alpha)
        {
            var rt = NewRect(name, parent, anchorMin, anchorMax, pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(UiTheme.Ink.r, UiTheme.Ink.g, UiTheme.Ink.b, alpha);
            return rt;
        }

        private Text NewText(string name, Transform parent, int size, TextAnchor anchor, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 sizeDelta)
        {
            var rt = NewRect(name, parent, anchorMin, anchorMax, pos, sizeDelta);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = _font;
            t.fontSize = size;
            t.alignment = anchor;
            t.color = UiTheme.Foreground;
            t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        private Button NewButton(string name, Transform parent, string label, UnityEngine.Events.UnityAction onClick)
        {
            var rt = NewRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(300, 56));
            var img = rt.gameObject.AddComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0.08f);
            var btn = rt.gameObject.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = UiTheme.Accent;
            colors.pressedColor = UiTheme.Accent * 0.8f;
            colors.selectedColor = Color.white;
            btn.colors = colors;
            btn.onClick.AddListener(onClick);
            var t = NewText("Label", rt, 24, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            t.text = label;
            Stretch(t.rectTransform, 8);
            return btn;
        }

        private static void Stretch(RectTransform rt, float padding)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padding, padding);
            rt.offsetMax = new Vector2(-padding, -padding);
        }

        private static void AddAccentBar(RectTransform panel)
        {
            var bar = NewRect("Accent", panel, new Vector2(0, 1), new Vector2(1, 1), Vector2.zero, new Vector2(0, 6));
            bar.pivot = new Vector2(0.5f, 1);
            var img = bar.gameObject.AddComponent<Image>();
            img.color = UiTheme.Accent;
            img.raycastTarget = false;
        }

        private static void AddShadow(GameObject go)
        {
            var s = go.AddComponent<Shadow>();
            s.effectColor = new Color(0, 0, 0, 0.8f);
            s.effectDistance = new Vector2(1.5f, -1.5f);
        }

        private static Sprite CreateCircleSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            var r = size * 0.5f;
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(r - d)));
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }
    }
}
