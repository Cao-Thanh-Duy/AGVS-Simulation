using System;
using System.Collections.Generic;
using System.IO;
using AGVS.Core;
using AGVS.Scenarios;
using AGVS.UI;
using AGVS.Vehicles;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace AGVS.Training
{
    /// <summary>
    /// Điều phối Main Menu (S-01), Chọn phương tiện (S-02), Học quy trình (S-09 tạm), Tham gia lớp (P-15), Cài đặt (S-08) và Thoát.
    /// Điều khiển camera nền 3D xoay chậm quanh hai xe trong nhà xưởng (~60 s/vòng), hoặc bay tới xe tương ứng khi ở S-02.
    /// Hỗ trợ điều khiển hoàn toàn bằng Chuột, Bàn phím (↑/↓/←/→/Enter/Esc).
    /// Mã Gamepad (D-pad/Stick/A/B) bên dưới giữ lại để dành, KHÔNG nằm trong phạm vi hỗ trợ (NFR-03: chỉ bàn phím + chuột).
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Vai trò Mock (chế độ Dev khi không có vé Launcher)")]
        [Tooltip("Đổi vai trò trong Inspector để kiểm tra cả bộ menu Học viên (8 mục) và Giảng viên / Quản lý đào tạo (5 mục)")]
        [SerializeField] private MenuUserRole _mockRole = MenuUserRole.Trainee;

        [Header("Tham chiếu (builder gán)")]
        [SerializeField] private MainMenuUI _ui;
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _vehicleF4D;
        [SerializeField] private Transform _vehicleF16D;

        [Header("Thông số Camera nền 3D")]
        [Tooltip("Tâm xoay khi ở S-01 (giữa hai xe F4D và F16D)")]
        [SerializeField] private Vector3 _orbitCenter = new(24f, 1.15f, 15f);
        [SerializeField] private float _orbitRadius = 9.2f;
        [SerializeField] private float _orbitHeight = 2.75f;
        [Tooltip("Thời gian bay 1 vòng quanh hai xe (giây)")]
        [SerializeField] private float _orbitPeriodSeconds = 60f;
        [Tooltip("Tốc độ xoay xem trước 3D khi chọn xe ở S-02 (độ/giây)")]
        [SerializeField] private float _vehiclePreviewSpinSpeed = 14f;

        private MenuUserRole _appliedRole = (MenuUserRole)(-1);
        private List<MenuEntry> _activeEntries = new();
        private LearnSessionRecord _latestRecord;
        private MainMenuSettings _settings;
        private float _orbitAngleDeg = 28f;
        private float _previewYawF4D;
        private float _previewYawF16D;
        private Quaternion _baseRotF4D;
        private Quaternion _baseRotF16D;
        private bool _transitioning;
        private float _nextGamepadNavTime;

        public MenuUserRole CurrentRole => _mockRole;
        public IReadOnlyList<MenuEntry> ActiveEntries => _activeEntries;
        public MainMenuUI UI => _ui;

        public void Setup(MainMenuUI ui, Camera cam, Transform f4d, Transform f16d, Vector3 orbitCenter)
        {
            _ui = ui;
            _camera = cam;
            _vehicleF4D = f4d;
            _vehicleF16D = f16d;
            _orbitCenter = orbitCenter;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (_vehicleF4D != null) _baseRotF4D = _vehicleF4D.rotation;
            if (_vehicleF16D != null) _baseRotF16D = _vehicleF16D.rotation;

            _settings = MainMenuSettings.Load();
            _latestRecord = LearnSessionRecord.LoadLatest();

            if (_ui != null)
            {
                _ui.Wire();
                _ui.EntrySubmitted += OnEntrySubmitted;
                _ui.ContinueRequested += OnContinueRequested;
                _ui.VehicleCardFocused += OnVehicleCardFocused;
                _ui.VehicleExploreRequested += kind => SelectVehicleForExplore(kind);
                _ui.S02BackRequested += CloseS02;
                _ui.ScenarioSubmitted += OnScenarioSubmitted;
                _ui.S09BackRequested += CloseS09;
                _ui.JoinClassSubmitted += OnJoinClassSubmitted;
                _ui.JoinClassClosed += () => _ui.ShowJoinClassModal(false);
                _ui.VolumeStepped += d => { _settings.StepVolume(d); _ui.RefreshSettingsValues(_settings); };
                _ui.QualityStepped += d => { _settings.StepQuality(d); _ui.RefreshSettingsValues(_settings); };
                _ui.SensitivityStepped += d => { _settings.StepSensitivity(d); _ui.RefreshSettingsValues(_settings); };
                _ui.SettingsClosed += () => _ui.ShowSettingsModal(false, _settings);
                _ui.QuitConfirmed += PerformQuit;
                _ui.QuitCancelled += () => _ui.ShowQuitModal(false);

                ApplyRole(_mockRole, true);
                _ui.SetContinueCard(_latestRecord);
                var hasTicket = GameBootstrap.Instance != null && GameBootstrap.Instance.Args != null && GameBootstrap.Instance.Args.HasTicket;
                _ui.SetStatusBar(hasTicket, Application.version);
                _ui.FadeFromBlack(0.45f);
            }

            WriteClientStatus("MAIN_MENU");
            PlaceCameraImmediate();
            AgvsLog.Info("Menu", $"Vào Main Menu (vai trò: {_mockRole}, {_activeEntries.Count} mục)");
        }

        /// <summary>Đổi vai trò (từ code/test hoặc khi chỉnh ô Mock Role trên Inspector).</summary>
        public void SetMockRole(MenuUserRole role, bool animateStagger = false)
        {
            _mockRole = role;
            ApplyRole(role, animateStagger);
        }

        private void ApplyRole(MenuUserRole role, bool animateStagger)
        {
            _appliedRole = role;
            _activeEntries = MainMenuCatalog.GetEntriesForRole(role);
            if (_ui == null) return;
            var info = MainMenuCatalog.GetMockUserInfo(role);
            _ui.SetAccountInfo(info.initials, info.fullName, info.roleLabel, info.classLabel);
            _ui.PopulateEntries(_activeEntries, animateStagger);
        }

        private void Update()
        {
            // Cho phép đổi vai trò mock trực tiếp trên Inspector khi đang Play
            if (_appliedRole != _mockRole) ApplyRole(_mockRole, false);

            UpdateCameraAndVehicles(Time.unscaledDeltaTime);
            if (!_transitioning) HandleKeyboardAndGamepad();
        }

        // ================================================================== CAMERA 3D & XE
        private void UpdateCameraAndVehicles(float dt)
        {
            if (_camera == null) return;

            var inS02 = _ui != null && _ui.IsS02Open;
            if (!inS02)
            {
                // S-01: trả góc xe về gốc, camera bay vòng rất chậm quanh 2 xe (~60 giây/vòng)
                if (_vehicleF4D != null) _vehicleF4D.rotation = Quaternion.Slerp(_vehicleF4D.rotation, _baseRotF4D, 1f - Mathf.Exp(-4f * dt));
                if (_vehicleF16D != null) _vehicleF16D.rotation = Quaternion.Slerp(_vehicleF16D.rotation, _baseRotF16D, 1f - Mathf.Exp(-4f * dt));
                _previewYawF4D = 0f;
                _previewYawF16D = 0f;

                var speedDeg = 360f / Mathf.Max(10f, _orbitPeriodSeconds);
                _orbitAngleDeg = (_orbitAngleDeg + speedDeg * dt) % 360f;
                var rad = _orbitAngleDeg * Mathf.Deg2Rad;
                // Dịch tâm nhìn hơi sang trái thế giới để 2 xe nằm gọn ở nửa phải màn hình (nhường cột trái 520px)
                var pos = _orbitCenter + new Vector3(Mathf.Sin(rad) * _orbitRadius, _orbitHeight, Mathf.Cos(rad) * _orbitRadius);
                var lookDir = (_orbitCenter - pos).normalized;
                var rightOffset = Vector3.Cross(Vector3.up, lookDir).normalized * -1.4f;
                var targetRot = Quaternion.LookRotation(_orbitCenter + rightOffset - pos, Vector3.up);

                var k = 1f - Mathf.Exp(-3.5f * dt);
                _camera.transform.position = Vector3.Lerp(_camera.transform.position, pos, k);
                _camera.transform.rotation = Quaternion.Slerp(_camera.transform.rotation, targetRot, k);
            }
            else
            {
                // S-02: bay tới xe đang chọn và xoay xe chậm để xem trước 3D
                var isF4D = _ui.FocusedVehicle == VehicleKind.BaggageTractor;
                var targetVehicle = isF4D ? _vehicleF4D : _vehicleF16D;
                if (isF4D && _vehicleF4D != null)
                {
                    _previewYawF4D = (_previewYawF4D + _vehiclePreviewSpinSpeed * dt) % 360f;
                    _vehicleF4D.rotation = _baseRotF4D * Quaternion.Euler(0f, _previewYawF4D, 0f);
                    if (_vehicleF16D != null) _vehicleF16D.rotation = Quaternion.Slerp(_vehicleF16D.rotation, _baseRotF16D, 1f - Mathf.Exp(-4f * dt));
                }
                else if (!isF4D && _vehicleF16D != null)
                {
                    _previewYawF16D = (_previewYawF16D + _vehiclePreviewSpinSpeed * dt) % 360f;
                    _vehicleF16D.rotation = _baseRotF16D * Quaternion.Euler(0f, _previewYawF16D, 0f);
                    if (_vehicleF4D != null) _vehicleF4D.rotation = Quaternion.Slerp(_vehicleF4D.rotation, _baseRotF4D, 1f - Mathf.Exp(-4f * dt));
                }

                if (targetVehicle != null)
                {
                    var vCenter = targetVehicle.position + new Vector3(0f, isF4D ? 1.0f : 1.15f, 0f);
                    var dist = isF4D ? 5.2f : 7.4f;
                    var camOffset = new Vector3(isF4D ? 2.8f : -3.6f, isF4D ? 1.15f : 1.45f, dist * 0.82f);
                    var goalPos = vCenter + camOffset;
                    // Đặt xe lệch sang nửa phải màn hình (nhường cột thẻ S-02 bên trái)
                    var toVehicle = (vCenter - goalPos).normalized;
                    var camRight = Vector3.Cross(Vector3.up, toVehicle).normalized;
                    var lookTarget = vCenter - camRight * (isF4D ? 1.15f : 1.65f);
                    var goalRot = Quaternion.LookRotation(lookTarget - goalPos, Vector3.up);

                    var k = 1f - Mathf.Exp(-4.5f * dt);
                    _camera.transform.position = Vector3.Lerp(_camera.transform.position, goalPos, k);
                    _camera.transform.rotation = Quaternion.Slerp(_camera.transform.rotation, goalRot, k);
                }
            }
        }

        private void PlaceCameraImmediate()
        {
            if (_camera == null) return;
            var rad = _orbitAngleDeg * Mathf.Deg2Rad;
            var pos = _orbitCenter + new Vector3(Mathf.Sin(rad) * _orbitRadius, _orbitHeight, Mathf.Cos(rad) * _orbitRadius);
            var lookDir = (_orbitCenter - pos).normalized;
            var rightOffset = Vector3.Cross(Vector3.up, lookDir).normalized * -1.4f;
            _camera.transform.position = pos;
            _camera.transform.rotation = Quaternion.LookRotation(_orbitCenter + rightOffset - pos, Vector3.up);
        }

        // ================================================================== ĐIỀU KHIỂN BÀN PHÍM & TAY CẦM
        private void HandleKeyboardAndGamepad()
        {
            if (_ui == null) return;
            var kb = Keyboard.current;
            var gp = Gamepad.current;

            var up = (kb != null && (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame)) || GamepadDirPressed(gp, Vector2.up);
            var down = (kb != null && (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame)) || GamepadDirPressed(gp, Vector2.down);
            var left = (kb != null && (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame)) || GamepadDirPressed(gp, Vector2.left);
            var right = (kb != null && (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame)) || GamepadDirPressed(gp, Vector2.right);
            var submit = (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)) ||
                         (gp != null && gp.buttonSouth.wasPressedThisFrame);
            var cancel = (kb != null && kb.escapeKey.wasPressedThisFrame) ||
                         (gp != null && gp.buttonEast.wasPressedThisFrame);

            // 1. Đang mở hộp xác nhận thoát
            if (_ui.IsQuitOpen)
            {
                if (cancel) _ui.ShowQuitModal(false);
                else if (submit) PerformQuit();
                return;
            }

            // 2. Đang mở hộp Tham gia lớp P-15
            if (_ui.IsJoinClassOpen)
            {
                if (cancel) _ui.ShowJoinClassModal(false);
                else if (submit) OnJoinClassSubmitted("");
                return;
            }

            // 3. Đang mở hộp Cài đặt S-08
            if (_ui.IsSettingsOpen)
            {
                if (cancel || submit) _ui.ShowSettingsModal(false, _settings);
                else if (left) { _settings.StepVolume(-1); _ui.RefreshSettingsValues(_settings); UiAudio.Play(UiSound.Click); }
                else if (right) { _settings.StepVolume(1); _ui.RefreshSettingsValues(_settings); UiAudio.Play(UiSound.Click); }
                return;
            }

            // 4. Đang ở S-09 Học quy trình
            if (_ui.IsS09Open)
            {
                if (cancel) CloseS09();
                else if (up) { _ui.SetFocusedScenario(_ui.FocusedScenarioIndex - 1); UiAudio.Play(UiSound.Hover); }
                else if (down) { _ui.SetFocusedScenario(_ui.FocusedScenarioIndex + 1); UiAudio.Play(UiSound.Hover); }
                else if (submit)
                {
                    var sc = _ui.GetFocusedScenario();
                    if (sc != null) OnScenarioSubmitted(sc);
                }
                return;
            }

            // 5. Đang ở S-02 Chọn phương tiện
            if (_ui.IsS02Open)
            {
                if (cancel) CloseS02();
                else if (up || down || left || right)
                {
                    var next = _ui.FocusedVehicle == VehicleKind.BaggageTractor ? VehicleKind.TowbarTug : VehicleKind.BaggageTractor;
                    _ui.SetFocusedVehicle(next);
                    UiAudio.Play(UiSound.Hover);
                }
                else if (submit)
                {
                    SelectVehicleForExplore(_ui.FocusedVehicle);
                }
                return;
            }

            // 6. Đang ở S-01 Menu chính
            if (up) { _ui.SetFocusedEntry(_ui.FocusedEntryIndex - 1, true); UiAudio.Play(UiSound.Hover); }
            else if (down) { _ui.SetFocusedEntry(_ui.FocusedEntryIndex + 1, true); UiAudio.Play(UiSound.Hover); }
            else if (submit)
            {
                var entry = _ui.GetFocusedEntry();
                if (entry != null) OnEntrySubmitted(entry);
            }
            else if (cancel)
            {
                _ui.ShowQuitModal(true);
            }
        }

        private bool GamepadDirPressed(Gamepad gp, Vector2 dir)
        {
            if (gp == null) return false;
            if (dir == Vector2.up && gp.dpad.up.wasPressedThisFrame) return true;
            if (dir == Vector2.down && gp.dpad.down.wasPressedThisFrame) return true;
            if (dir == Vector2.left && gp.dpad.left.wasPressedThisFrame) return true;
            if (dir == Vector2.right && gp.dpad.right.wasPressedThisFrame) return true;

            if (Time.unscaledTime < _nextGamepadNavTime) return false;
            var stick = gp.leftStick.ReadValue();
            if (Vector2.Dot(stick, dir) > 0.65f)
            {
                _nextGamepadNavTime = Time.unscaledTime + 0.22f;
                return true;
            }
            return false;
        }

        // ================================================================== ĐIỀU HƯỚNG CÁC MỤC
        public void TriggerEntryById(string entryId)
        {
            foreach (var e in _activeEntries)
                if (e.Id == entryId) { OnEntrySubmitted(e); return; }
        }

        private void OnEntrySubmitted(MenuEntry entry)
        {
            if (entry == null || _transitioning) return;
            switch (entry.Action)
            {
                case MenuActionKind.VehicleSelection:
                    OpenS02();
                    break;
                case MenuActionKind.LearnCatalog:
                    OpenS09();
                    break;
                case MenuActionKind.JoinClass:
                    _ui.ShowJoinClassModal(true);
                    break;
                case MenuActionKind.Settings:
                    _ui.ShowSettingsModal(true, _settings);
                    break;
                case MenuActionKind.Quit:
                    _ui.ShowQuitModal(true);
                    break;
                default:
                    _ui.Toast("Tính năng đang phát triển");
                    break;
            }
        }

        private void OnContinueRequested()
        {
            if (_transitioning) return;
            if (_latestRecord != null && _latestRecord.scenarioCode == "T-02")
                TransitionToScene(SceneNames.ApronT02);
            else
                OpenS02();
        }

        public void OpenS02()
        {
            if (_ui == null) return;
            _ui.ShowS02(true);
        }

        public void CloseS02()
        {
            if (_ui == null) return;
            _ui.ShowS02(false);
        }

        private void OnVehicleCardFocused(VehicleKind kind)
        {
            // Camera tự động bay tới xe tương ứng trong UpdateCameraAndVehicles
        }

        /// <summary>Chọn phương tiện trong S-02 để mở cảnh tìm hiểu xe tương ứng (<c>F4D_Explore</c> hoặc <c>F16D_Explore</c>).</summary>
        public void SelectVehicleForExplore(VehicleKind kind, bool immediateForTest = false)
        {
            var scene = kind == VehicleKind.BaggageTractor ? SceneNames.F4DExplore : SceneNames.F16DExplore;
            if (immediateForTest)
            {
                SceneManager.LoadScene(scene);
                return;
            }
            TransitionToScene(scene);
        }

        public void OpenS09()
        {
            if (_ui == null) return;
            _ui.ShowS09(true, MainMenuCatalog.Scenarios);
        }

        public void CloseS09()
        {
            if (_ui == null) return;
            _ui.ShowS09(false, null);
        }

        private void OnScenarioSubmitted(LearnScenarioItem item)
        {
            if (item == null || _transitioning) return;
            if (item.Available && !string.IsNullOrEmpty(item.SceneName))
                TransitionToScene(item.SceneName);
            else
                _ui.Toast($"Kịch bản {item.Code} ({item.Title}): Tính năng đang phát triển");
        }

        private void OnJoinClassSubmitted(string code)
        {
            if (_ui == null) return;
            _ui.SetJoinClassFeedback("Chưa nối máy chủ — vui lòng thử lại khi có kết nối Backend.", UiTheme.Warn);
            _ui.Toast("Chưa nối máy chủ", warning: true);
        }

        private void TransitionToScene(string sceneName)
        {
            if (_transitioning || string.IsNullOrEmpty(sceneName)) return;
            _transitioning = true;
            AgvsLog.Info("Menu", $"Chuyển sang cảnh {sceneName}...");
            if (_ui != null)
            {
                _ui.FadeToBlack(0.28f, () => SceneManager.LoadScene(sceneName));
            }
            else
            {
                SceneManager.LoadScene(sceneName);
            }
        }

        private static void PerformQuit()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ================================================================== GHI TRẠNG THÁI CHO LAUNCHER (BR-42)
        [Serializable]
        private sealed class ClientStatusPayload
        {
            public string screen;
            public string updatedAt;
            public string version;
        }

        /// <summary>
        /// Ghi <c>%LOCALAPPDATA%\AGVS\client-status.json</c> với <c>screen = "MAIN_MENU"</c> để Launcher hiển thị (BR-42).
        /// TODO(#6): dùng chung helper trạng thái phiên khi task #6 hợp nhất.
        /// </summary>
        public static void WriteClientStatus(string screen)
        {
            try
            {
                var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AGVS");
                Directory.CreateDirectory(folder);
                var path = Path.Combine(folder, "client-status.json");
                var payload = new ClientStatusPayload
                {
                    screen = screen,
                    updatedAt = DateTime.UtcNow.ToString("o"),
                    version = Application.version,
                };
                File.WriteAllText(path, JsonUtility.ToJson(payload, true));
            }
            catch (Exception e)
            {
                AgvsLog.Warn("Menu", "Không ghi được client-status.json: " + e.Message);
            }
        }
    }
}
