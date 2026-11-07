using System.Collections.Generic;
using AGVS.Core;
using AGVS.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AGVS.Training
{
    /// <summary>
    /// Điều phối cảnh tìm hiểu cấu tạo xe (UC Learn Vehicle Structure) với hai chế độ:
    /// <list type="bullet">
    /// <item>Khám phá tự do: đi bộ (FirstPersonController), tâm ngắm lia tới bộ phận nào thì bộ phận đó sáng lên kèm chấm
    /// + tên; E mở thẻ thông tin, R xem chi tiết, F vào/ra ghế lái để xem bộ phận trong cabin.</item>
    /// <item>Xem 360°: giữ chuột kéo xoay quanh xe (hoặc nhìn quanh trong cabin), rê chuột làm sáng, bấm để mở thẻ,
    /// camera bay tới bộ phận đã chọn.</item>
    /// </list>
    /// Một camera duy nhất (camera của Player) được chuyển qua lại giữa hai chế độ, có chuyển cảnh mượt.
    /// </summary>
    public sealed class ExploreController : MonoBehaviour
    {
        [Header("Tham chiếu (builder gán)")]
        [SerializeField] private Camera _camera;
        [SerializeField] private FirstPersonController _player;
        [SerializeField] private OrbitCameraController _orbit;
        [SerializeField] private PartHighlighter _highlighter;
        [SerializeField] private PartPreviewRenderer _preview;
        [SerializeField] private ExploreUI _ui;
        [SerializeField] private Transform _vehicleRoot;
        [SerializeField] private List<VehiclePart> _parts = new();
        [Tooltip("Vị trí mắt người lái (camera đặt tại đây khi ngồi, trục Z = hướng nhìn)")]
        [SerializeField] private Transform _seatAnchor;
        [Tooltip("Chỗ đứng khi ra khỏi cabin")]
        [SerializeField] private Transform _seatExit;
        [Tooltip("Chạy \"Xem hoạt động\" của bộ phận (để trống = không có tính năng này)")]
        [SerializeField] private PartDemoPlayer _demo;
        [Tooltip("Điều khiển xe khi ngồi ghế lái (chìa khoá, đèn…); để trống = tự tìm trên xe, không có thì bỏ qua")]
        [SerializeField] private ExploreVehicleControls _controls;

        [Header("Thông số")]
        [Tooltip("Tâm xe (local theo gốc xe) — chế độ 360° ngoại thất xoay quanh điểm này")]
        [SerializeField] private Vector3 _vehicleLocalCenter = new(0f, 1.05f, 0f);
        [Tooltip("Khoảng cách camera 360° khi nhìn toàn xe (m)")]
        [SerializeField] private float _orbitDistance = 8.5f;
        [Tooltip("Tầm với của tâm ngắm khi đi bộ (m)")]
        [SerializeField] private float _scanDistance = 4.5f;
        [Tooltip("Tầm với của tâm ngắm khi ngồi trong cabin (m)")]
        [SerializeField] private float _cabinScanDistance = 1.8f;
        [Tooltip("Chấm bộ phận hiện trong bán kính này khi đi bộ (m)")]
        [SerializeField] private float _markerRange = 6.5f;

        private readonly ExploreProgress _progress = new();
        private ExploreUI.ViewMode _mode = ExploreUI.ViewMode.Free;
        private PartZone _orbitZone = PartZone.Exterior;
        private PartZone _pickZone = (PartZone)(-1);
        private bool _started;
        private bool _paused;
        private bool _transitioning;
        private bool _showAllLabels;
        private VehiclePart _hover;
        private Interactable _hoverOther;
        private VehiclePart _selected;
        private PartInfo _selectedInfo;
        private Transform _cameraHome;
        private Vector3 _cameraHomeLocalPos;
        private Quaternion _cameraHomeLocalRot;
        private float _walkFov;
        private CharacterController _playerBody;
        private readonly RaycastHit[] _hits = new RaycastHit[24];
        // "Xem hoạt động": chế độ / khu vực trước khi xem để quay lại đúng chỗ
        private VehiclePart _demoPart;
        private PartDemo _demoRunning;
        private ExploreUI.ViewMode _demoReturnMode;
        private PartZone _demoReturnZone;
        private readonly List<Vector3> _arcWorld = new();
        private readonly List<Vector3> _arcScreen = new();
        // Khám phá tự do: giữ Alt hiện chuột; con lăn phóng to ×1–×4 (vào cảnh luôn ×1)
        private readonly FreeZoom _zoom = new();
        private bool _altCursor;
        private bool _vehicleStatusShown;
        // xe có cửa cabin mở được (F16D): vào / ra ghế lái bằng hoạt cảnh đi tới cửa + mở cửa thay vì màn tối
        private CabinDoors _doors;
        private int _doorSwingId;

        private bool DemoBusy => _demo != null && (_demo.IsPlaying || _demoPart != null);

        private PartZone CurrentZone => _mode == ExploreUI.ViewMode.Orbit ? _orbitZone : (Seated ? PartZone.Cabin : PartZone.Exterior);
        private bool Seated => _player != null && _player.Seated;
        /// <summary>Thiết bị (cần kéo đẩy, dolly) không có ghế lái → builder để trống SeatAnchor: bỏ chế độ cabin.</summary>
        private bool HasCabin => _seatAnchor != null;
        private Vector3 VehicleCenter => _vehicleRoot.TransformPoint(_vehicleLocalCenter);

        public void Setup(Camera cam, FirstPersonController player, OrbitCameraController orbit, PartHighlighter highlighter,
            PartPreviewRenderer preview, ExploreUI ui, Transform vehicleRoot, List<VehiclePart> parts, Transform seatAnchor, Transform seatExit)
        {
            _camera = cam;
            _player = player;
            _orbit = orbit;
            _highlighter = highlighter;
            _preview = preview;
            _ui = ui;
            _vehicleRoot = vehicleRoot;
            _parts = parts;
            _seatAnchor = seatAnchor;
            _seatExit = seatExit;
        }

        public void SetupDemo(PartDemoPlayer demo) => _demo = demo;

        // ------------------------------------------------------------------ điều khiển từ kịch bản / test
        public ExploreUI.ViewMode Mode => _mode;
        public bool IsSeated => Seated;
        public float FreeZoomLevel => _zoom.Level;

        /// <summary>Bắt đầu ngay một chế độ như bấm thẻ ở màn chọn chế độ.</summary>
        public void Begin(ExploreUI.ViewMode mode)
        {
            if (_started) return;
            _ui.HideIntro();
            OnStart(mode);
        }

        /// <summary>Ngồi vào ghế lái ngay, không chuyển cảnh (chỉ ở Khám phá tự do, xe có cabin).</summary>
        public void SitDown()
        {
            if (_mode != ExploreUI.ViewMode.Free || !HasCabin || Seated || _transitioning) return;
            ResetFreeZoom();
            _player.EnterSeat(_seatAnchor, _seatExit);
            ApplyPickZone();
        }

        /// <summary>Vào / ra ghế lái như bấm F ở Khám phá tự do (xe có cửa cabin thì có hoạt cảnh đi tới cửa + mở cửa).</summary>
        public void ToggleSeatLikeKey()
        {
            if (_mode != ExploreUI.ViewMode.Free || !HasCabin || _transitioning) return;
            ToggleSeat(!Seated);
        }

        public bool IsTransitioning => _transitioning;

        public bool IsDemoRunning => DemoBusy;

        /// <summary>Chọn bộ phận rồi chạy demo thứ index của nó, như bấm thẻ "Xem hoạt động" (cần đã bắt đầu một chế độ).</summary>
        public void PlayDemo(VehiclePart part, int index)
        {
            if (!_started || part == null || DemoBusy) return;
            Select(part, false);
            StartDemo(index);
        }

        /// <summary>Đặt mức phóng to (×1–×4, bội 0,5) như lăn chuột.</summary>
        public void SetFreeZoom(float level)
        {
            _zoom.Reset();
            _zoom.Step((level - FreeZoom.Min) / FreeZoom.StepSize);
            _ui.SetZoomLabel(_zoom.Level);
        }

        private void Start()
        {
            _walkFov = _camera.fieldOfView;
            _playerBody = _player.GetComponent<CharacterController>();
            foreach (var p in _parts) _progress.Register(p.Id, p.Zone);
            ExploreProgressStore.Restore(_ui.VehicleName, _progress); // bộ phận đã xem ở lần trước (chip S-02 đọc cùng chỗ)
            _ui.SetParts(_parts);
            _ui.SetProgress(_progress);
            _ui.SetZone(PartZone.Exterior);

            _ui.ModeRequested += m => { if (_started && !_transitioning && !DemoBusy) SwitchMode(m); };
            _ui.StartRequested += OnStart;
            _ui.ZoneRequested += z => { if (_mode == ExploreUI.ViewMode.Orbit && !_transitioning && HasCabin) SetOrbitZone(z, true); };
            _ui.PartRequested += p => { if (_mode == ExploreUI.ViewMode.Orbit && !_transitioning) Select(p, true); };
            _ui.CardCloseRequested += Deselect;
            _ui.DetailRequested += () => OpenDetail(0);
            _ui.DetailDemosRequested += () => OpenDetail(1);
            _ui.ResumeRequested += Resume;
            _ui.ChooseModeRequested += BackToIntro;
            _ui.ExitRequested += Quit;
            _ui.SettingsRequested += () => { Pause(); _ui.ShowSettings(); };

            // cài đặt chuột của chế độ 360° (menu Tạm dừng), lưu theo máy
            var settings = OrbitSettings.Load();
            _orbit.Settings = settings;
            _ui.SetCameraSettings(settings);
            _ui.InvertXToggled += () => { settings.InvertX = !settings.InvertX; UiAudio.Play(UiSound.Click); SaveCameraSettings(settings); };
            _ui.ZoomSpeedStepped += d => { settings.StepZoom(d); UiAudio.Play(UiSound.Click); SaveCameraSettings(settings); };

            _ui.DemoRequested += StartDemo;
            _ui.DemoStopRequested += StopDemo;
            _ui.DemoPauseToggled += ToggleDemoPause;
            _ui.DemoSpeedChanged += speed => { if (_demo != null) _demo.SetSpeed(speed); };
            if (_demo != null)
            {
                _demo.StepStarted += OnDemoStep;
                _demo.Finished += OnDemoFinished;
            }

            // một lần lúc vào cảnh (không tìm trong vòng lặp); F16D / thiết bị không có → null
            if (_controls == null && _vehicleRoot != null)
                _controls = _vehicleRoot.GetComponentInParent<ExploreVehicleControls>() ?? _vehicleRoot.GetComponentInChildren<ExploreVehicleControls>(true);
            if (_vehicleRoot != null) _doors = _vehicleRoot.GetComponentInChildren<CabinDoors>(true);
            if (_controls != null)
                _controls.Message += (text, warning) => _ui.Toast(text, warning ? UiFactory.Warn : UiFactory.Accent, warning ? 3f : 2.6f);

            // màn chọn chế độ: camera xoay chậm quanh xe làm nền
            DetachCamera();
            _orbit.BeginOrbit(VehicleCenter, Quaternion.Euler(14f, 150f, 0f) * Vector3.forward, _orbitDistance + 1.5f, true);
            _ui.ShowIntro();
            _ui.SetMode(ExploreUI.ViewMode.Orbit);
            _mode = ExploreUI.ViewMode.Orbit;
            ApplyPickZone();
            AgvsLog.Info("Training", $"Tìm hiểu xe: {_parts.Count} bộ phận ({_progress.TotalIn(PartZone.Exterior)} ngoại thất, {_progress.TotalIn(PartZone.Cabin)} cabin)");
        }

        /// <summary>Quay lại màn chọn chế độ: đưa camera về xoay quanh xe làm nền.</summary>
        private void BackToIntro()
        {
            Resume();
            if (_selected != null || _ui.IsCardOpen) Deselect();
            if (_controls != null) _controls.ResetState();
            if (_mode == ExploreUI.ViewMode.Free)
            {
                if (Seated) _player.ExitSeat();
                SwitchMode(ExploreUI.ViewMode.Orbit);
            }
            else if (_orbitZone == PartZone.Cabin) SetOrbitZone(PartZone.Exterior, false);
            _started = false;
            _ui.ShowIntro();
        }

        private void OnStart(ExploreUI.ViewMode mode)
        {
            UiAudio.Play(UiSound.ModeSelect);
            _ui.HideIntro();
            _started = true;
            if (mode == ExploreUI.ViewMode.Free) SwitchMode(ExploreUI.ViewMode.Free);
            else
            {
                _ui.SetMode(ExploreUI.ViewMode.Orbit);
                _orbit.BeginOrbit(VehicleCenter, Quaternion.Euler(16f, 145f, 0f) * Vector3.forward, _orbitDistance, false);
            }
        }

        // ================================================================== VÒNG LẶP
        private void Update()
        {
            var kb = Keyboard.current;
            var modal = _ui.IsModalOpen;

            if (!_started)
            {
                SetCursor(false);
                _player.InputBlocked = true;
                if (_mode == ExploreUI.ViewMode.Orbit) _orbit.Tick(false);
                SetHover(null, null);
                _ui.BeginMarkers();
                _ui.EndMarkers();
                return;
            }

            if (DemoBusy)
            {
                UpdateDemo(kb);
                return;
            }

            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                if (_ui.IsDetailOpen) _ui.HideDetail();
                else if (_paused) Resume();
                else if (_selected != null || _ui.IsCardOpen) Deselect();
                else Pause();
                modal = _ui.IsModalOpen;
            }

            // bảng chi tiết đang mở: V / B chạy demo (StartDemo tự đóng bảng)
            if (kb != null && !_paused && !_transitioning && _ui.IsDetailOpen)
            {
                if (kb.vKey.wasPressedThisFrame && _ui.IsDetailDemoAvailable(0)) { StartDemo(0); return; }
                if (kb.bKey.wasPressedThisFrame && _ui.IsDetailDemoAvailable(1)) { StartDemo(1); return; }
            }

            if (modal || _paused)
            {
                SetCursor(false);
                _player.InputBlocked = true;
                if (_mode == ExploreUI.ViewMode.Orbit) _orbit.Tick(false);
                SetHover(null, null);
                return;
            }

            if (kb != null && !_transitioning)
            {
                if (kb.tabKey.wasPressedThisFrame) SwitchMode(_mode == ExploreUI.ViewMode.Free ? ExploreUI.ViewMode.Orbit : ExploreUI.ViewMode.Free);
                else if (kb.rKey.wasPressedThisFrame && _selectedInfo != null) OpenDetail();
                else if (kb.vKey.wasPressedThisFrame && _ui.IsCardDemoAvailable(0)) StartDemo(0);
                else if (kb.bKey.wasPressedThisFrame && _ui.IsCardDemoAvailable(1)) StartDemo(1);
                else if (_mode == ExploreUI.ViewMode.Orbit && kb.hKey.wasPressedThisFrame)
                {
                    _showAllLabels = !_showAllLabels;
                    UiAudio.Play(UiSound.Click);
                    _ui.Toast(_showAllLabels ? "Hiện tên tất cả bộ phận" : "Chỉ hiện tên bộ phận đang chọn", UiFactory.Accent, 1.6f, playSound: false);
                }
                else if (_mode == ExploreUI.ViewMode.Orbit && HasCabin && kb.cKey.wasPressedThisFrame)
                    SetOrbitZone(_orbitZone == PartZone.Exterior ? PartZone.Cabin : PartZone.Exterior, true);
            }

            if (_mode == ExploreUI.ViewMode.Free) UpdateFree(kb);
            else UpdateOrbit();
            if (_mode == ExploreUI.ViewMode.Orbit) _ui.FillThumbnails(_preview.Get);
        }

        // Chấm + tên tính SAU khi mọi camera đã di chuyển trong khung hình (FirstPersonController xoay camera trong Update
        // của nó, có thể chạy sau Update này) — tính sớm thì chấm trễ một khung hình và lắc theo camera.
        private void LateUpdate()
        {
            // bảng điều khiển xe: chỉ khi ngồi ghế lái ở Khám phá tự do
            var showStatus = _controls != null && _started && !DemoBusy && _mode == ExploreUI.ViewMode.Free && Seated && !_transitioning;
            if (showStatus || _vehicleStatusShown) _ui.SetVehicleStatus(showStatus ? _controls.StatusText : null);
            _vehicleStatusShown = showStatus;
            if (!_started) return;
            if (DemoBusy)
            {
                _ui.BeginMarkers();
                _ui.EndMarkers();
                UpdateDemoOverlay();
            }
            else UpdateMarkers();
        }

        private void UpdateFree(Keyboard kb)
        {
            // giữ Alt: hiện + mở khoá con trỏ, đứng yên góc nhìn (vẫn đi được); thả ra khoá lại như cũ
            _altCursor = kb != null && (kb.leftAltKey.isPressed || kb.rightAltKey.isPressed);
            SetCursor(!_altCursor);
            _player.LookBlocked = _altCursor;
            _player.InputBlocked = _transitioning;
            ApplyPickZone();
            if (_transitioning) { SetHover(null, null); return; }
            UpdateFreeZoom();
            if (Seated && _controls != null) _controls.HandleInput(kb);

            var ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Pick(ray, Seated ? _cabinScanDistance : _scanDistance, out var part, out var other);
            SetHover(part, other);

            if (kb == null) return;
            if (kb.fKey.wasPressedThisFrame)
            {
                if (Seated) ToggleSeat(false);
                else if (_hover != null && _hover.EntersCabin) ToggleSeat(true);
            }
            else if (kb.eKey.wasPressedThisFrame)
            {
                if (_hover != null) Select(_hover, false);
                else if (_hoverOther is PartInfoInteractable board && board.Info != null) ShowInfoOnly(board.Info);
                else if (_hoverOther != null) _hoverOther.Interact();
                else if (_ui.IsCardOpen) Deselect();
            }
        }

        /// <summary>Con lăn: phóng to bằng FOV (×1–×4), độ nhạy chuột giảm theo để nhìn không bị giật khi phóng to.</summary>
        private void UpdateFreeZoom()
        {
            var mouse = Mouse.current;
            if (mouse != null && !(_altCursor && _ui.IsPointerOverUI) && _zoom.Step(FreeZoom.Notches(mouse.scroll.ReadValue().y)))
            {
                _ui.SetZoomLabel(_zoom.Level);
            }
            var target = FreeZoom.Fov(_walkFov, _zoom.Level);
            _camera.fieldOfView = Mathf.Abs(_camera.fieldOfView - target) < 0.01f ? target : Mathf.Lerp(_camera.fieldOfView, target, 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime));
            _player.LookScale = 1f / _zoom.Level;
        }

        /// <summary>Về ×1 ngay (rời Khám phá tự do, vào / ra ghế lái, về màn chọn chế độ).</summary>
        private void ResetFreeZoom()
        {
            if (!_zoom.IsZoomed && Mathf.Approximately(_player.LookScale, 1f)) return;
            _zoom.Reset();
            _player.LookScale = 1f;
            if (_cameraHome == null) _camera.fieldOfView = _walkFov;
            _ui.SetZoomLabel(_zoom.Level);
        }

        private void UpdateOrbit()
        {
            SetCursor(false);
            _player.InputBlocked = true;
            var overUi = _ui.IsPointerOverUI;
            _orbit.Tick(!overUi && !_transitioning);
            ApplyPickZone();
            if (_transitioning || _orbit.IsDragging || overUi || Mouse.current == null)
            {
                SetHover(null, null);
                return;
            }
            var ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Pick(ray, 40f, out var part, out _);
            SetHover(part, null);
            if (_orbit.WasClick)
            {
                if (part != null) Select(part, true);
                else if (_selected != null) Deselect();
            }
        }

        // ================================================================== BẮT TIA
        private void Pick(Ray ray, float maxDistance, out VehiclePart part, out Interactable other)
        {
            part = null;
            other = null;
            // mesh của FBX có mặt quay ngược / mặt đơn (kính, tấm mỏng) → bắt cả mặt sau cho chắc
            var backfaces = Physics.queriesHitBackfaces;
            Physics.queriesHitBackfaces = true;
            var n = Physics.RaycastNonAlloc(ray, _hits, maxDistance, ~0, QueryTriggerInteraction.Ignore);
            Physics.queriesHitBackfaces = backfaces;
            if (n == 0) return;
            System.Array.Sort(_hits, 0, n, HitComparer.Instance);
            var firstIndex = -1;
            for (var i = 0; i < n; i++)
            {
                if (_hits[i].collider == _playerBody) continue;
                firstIndex = i;
                break;
            }
            if (firstIndex < 0) return;
            var first = _hits[firstIndex];
            part = first.collider.GetComponentInParent<VehiclePart>();
            if (part != null && part.Zone != CurrentZone) part = null;
            if (part == null)
            {
                other = first.collider.GetComponentInParent<Interactable>();
                if (other != null && !(Seated ? other.AvailableFromCabin : other.AvailableOutside)) other = null;
                return;
            }
            // bộ phận nhỏ nằm sát trên / lõm dưới bề mặt bộ phận lớn (logo trên cửa khoang máy, công tắc cắt mát trong hốc
            // thân xe, công tắc trên bảng) → trong 20 cm sau điểm trúng đầu tiên, ưu tiên bộ phận nhỏ
            for (var i = firstIndex + 1; i < n; i++)
            {
                if (_hits[i].distance - first.distance > 0.2f) break;
                var p2 = _hits[i].collider.GetComponentInParent<VehiclePart>();
                if (p2 != null && p2 != part && p2.Zone == CurrentZone && p2.PickPriority > part.PickPriority) part = p2;
            }
        }

        private sealed class HitComparer : IComparer<RaycastHit>
        {
            public static readonly HitComparer Instance = new();
            public int Compare(RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance);
        }

        /// <summary>Chỉ collider của khu vực đang xem bắt tia (bộ phận trong cabin không bị bắt từ ngoài kính và ngược lại).</summary>
        private void ApplyPickZone()
        {
            var zone = CurrentZone;
            if (zone == _pickZone) return;
            _pickZone = zone;
            foreach (var p in _parts) p.SetPickable(p.Zone == zone);
        }

        private void SetHover(VehiclePart part, Interactable other)
        {
            _hover = part;
            _hoverOther = other;
            _highlighter.SetHover(part);
            if (_mode != ExploreUI.ViewMode.Free)
            {
                _ui.SetMarkerHint(_ui.IsCardOpen && part == _selected ? "" : _ui.Mouse(ExploreUI.IconLeft + "  Xem thông tin", "Bấm để xem thông tin"));
                return;
            }
            string hint = null;
            if (part != null)
            {
                hint = part.EntersCabin && !Seated ? "E  Xem thông tin     F  Vào ghế lái" : "E  Xem thông tin";
                if (part == _selected && _ui.IsCardOpen) hint = part.HasDemo ? "R  Thông tin     V  Xem hoạt động" + (part.GetDemo(1) != null ? $"     B  {part.GetDemo(1).Title}" : "") : "R  Thông tin";
            }
            else if (other != null) hint = $"E  {other.ActionHint}";
            _ui.SetMarkerHint(hint ?? "");
            _ui.SetCrosshair(part != null || other != null, other != null && part == null ? $"{other.DisplayName}  ·  {hint}" : "");
        }

        // ================================================================== CHẤM + TÊN
        private void UpdateMarkers()
        {
            _ui.BeginMarkers();
            if (_transitioning || _paused || !_started) { _ui.EndMarkers(); return; }
            var zone = CurrentZone;
            var camPos = _camera.transform.position;
            var free = _mode == ExploreUI.ViewMode.Free;
            var range = free ? (zone == PartZone.Cabin ? 2.6f : _markerRange) : 60f;
            foreach (var part in _parts)
            {
                if (part.Zone != zone) continue;
                var important = part == _hover || part == _selected;
                var anchor = part.NearestAnchor(camPos);
                var vp = _camera.WorldToViewportPoint(anchor);
                if (vp.z <= 0.05f) continue;
                var dist = Vector3.Distance(camPos, anchor);
                if (!important && dist > range) continue;
                var vis = important ? 1f : 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(range * 0.55f, range, dist));
                var edge = Mathf.Min(Mathf.Min(vp.x, 1f - vp.x), Mathf.Min(vp.y, 1f - vp.y));
                vis *= Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.06f, edge));
                if (vis <= 0.01f) continue;
                if (!important && Occluded(camPos, anchor, part)) continue;
                _ui.PushMarker(new ExploreUI.MarkerState
                {
                    Part = part,
                    ScreenPosition = _camera.ViewportToScreenPoint(vp),
                    Discovered = _progress.IsDiscovered(part.Id),
                    Hovered = part == _hover,
                    Selected = part == _selected && _ui.IsCardOpen,
                    ShowLabel = !free && _showAllLabels,
                    Visibility = vis,
                });
            }
            _ui.EndMarkers();
        }

        private bool Occluded(Vector3 from, Vector3 to, VehiclePart part)
        {
            var dir = to - from;
            var dist = dir.magnitude;
            if (!Physics.Raycast(from, dir / dist, out var hit, dist - 0.04f, ~0, QueryTriggerInteraction.Ignore)) return false;
            if (hit.collider == _playerBody) return false;
            return hit.collider.GetComponentInParent<VehiclePart>() != part;
        }

        // ================================================================== CHỌN BỘ PHẬN
        private void Select(VehiclePart part, bool focusCamera)
        {
            if (part == null) return;
            if (_mode == ExploreUI.ViewMode.Orbit && part.Zone != _orbitZone) SetOrbitZone(part.Zone, false);
            _selected = part;
            _selectedInfo = part.Info;
            _highlighter.SetSelected(part);
            var first = _progress.MarkDiscovered(part.Id);
            if (first) OnDiscovered(part);
            var preview = _preview.GetNow(part);
            _ui.ShowCard(part.Info, part.Zone, preview, _progress.IsDiscovered(part.Id), first, _mode == ExploreUI.ViewMode.Free);
            _ui.SetCardDemos(part.Demos, _mode == ExploreUI.ViewMode.Free);
            _ui.SetSelected(part);
            if (focusCamera && _mode == ExploreUI.ViewMode.Orbit)
            {
                if (part.Zone == PartZone.Cabin && part.HasViewPoint) _orbit.FocusFrom(part.ViewPoint, part.Center, part.Radius);
                else _orbit.Focus(part.Center, part.ViewDirection, part.Radius);
            }
        }

        /// <summary>Bảng thông tin trong xưởng (không phải bộ phận xe): chỉ mở thẻ.</summary>
        private void ShowInfoOnly(PartInfo info)
        {
            _selected = null;
            _selectedInfo = info;
            _highlighter.SetSelected(null);
            _ui.ShowCard(info, PartZone.Exterior, null, false, false, true);
            _ui.SetCardDemos(null, true);
            _ui.SetSelected(null);
        }

        private void Deselect()
        {
            _selected = null;
            _selectedInfo = null;
            _highlighter.SetSelected(null);
            _ui.HideCard();
            _ui.SetSelected(null);
            if (_mode != ExploreUI.ViewMode.Orbit) return;
            _orbit.GetTargetPose(out var pos, out var rot, out _);
            if (_orbitZone == PartZone.Exterior) _orbit.BeginOrbit(VehicleCenter, VehicleCenter - pos, _orbitDistance, false);
            else _orbit.BeginLook(_seatAnchor.position, rot * Vector3.forward, 150f, false);
        }

        private void OnDiscovered(VehiclePart part)
        {
            ExploreProgressStore.Save(_ui.VehicleName, _progress);
            if (_progress.IsComplete) UiAudio.Play(UiSound.Complete);
            _ui.SetProgress(_progress);
            if (_progress.IsComplete)
                _ui.Toast($"Hoàn thành! Bạn đã khám phá đủ {_progress.Total} bộ phận của {_ui.Noun}", UiFactory.Ok, 5f, playSound: false);
            else
                _ui.Toast($"Đã khám phá: {part.DisplayName}   ·   {_progress.DiscoveredCount}/{_progress.Total}", UiFactory.Ok, playSound: false);
        }

        /// <summary>Mở bảng Xem chi tiết ở tab cho trước (0 = Thông tin, 1 = Xem hoạt động — 2 nút ở chân thẻ).</summary>
        private void OpenDetail(int tab = 0)
        {
            if (_selectedInfo == null) return;
            _ui.SetDetailDemos(_selected != null ? _selected.Demos : null, _mode == ExploreUI.ViewMode.Free);
            _ui.ShowDetail(_selectedInfo, _selected != null ? _preview.GetNow(_selected) : null);
            if (tab != 0) _ui.SetDetailTab(tab, false);
        }

        // ================================================================== CHẾ ĐỘ / CAMERA
        private void SwitchMode(ExploreUI.ViewMode mode)
        {
            if (mode == ExploreUI.ViewMode.Orbit)
            {
                if (_mode == ExploreUI.ViewMode.Orbit) return;
                var zone = Seated ? PartZone.Cabin : PartZone.Exterior;
                _mode = ExploreUI.ViewMode.Orbit;
                _orbitZone = zone;
                ResetFreeZoom(); // trước DetachCamera: camera 360° lấy FOV gốc lúc gắn
                DetachCamera();
                if (zone == PartZone.Cabin) _orbit.BeginLook(_seatAnchor.position, _camera.transform.forward, 150f, true);
                else
                {
                    var center = VehicleCenter;
                    var camPos = _camera.transform.position;
                    // bắt đầu đúng tại chỗ camera đang đứng rồi lùi ra xa — không có cú nhảy hình
                    _orbit.BeginOrbit(center, center - camPos, Vector3.Distance(center, camPos), true);
                    var dir = center - camPos;
                    dir.y = 0f;
                    _orbit.BeginOrbit(center, Quaternion.AngleAxis(16f, Vector3.Cross(Vector3.up, dir.normalized)) * dir.normalized, _orbitDistance, false);
                }
                _ui.SetMode(ExploreUI.ViewMode.Orbit);
                _ui.SetZone(zone);
                if (_selected != null)
                {
                    _ui.ShowCard(_selected.Info, _selected.Zone, _preview.GetNow(_selected), true, false, false);
                    _ui.SetCardDemos(_selected.Demos, false);
                }
                return;
            }

            if (_mode == ExploreUI.ViewMode.Free) return;
            // 360° → tự do: nếu đang xem cabin thì ngồi vào ghế, ngoại thất thì đứng như cũ
            var wantSeat = _orbitZone == PartZone.Cabin;
            _mode = ExploreUI.ViewMode.Free;
            _ui.SetMode(ExploreUI.ViewMode.Free);
            if (_selected != null)
            {
                _ui.ShowCard(_selected.Info, _selected.Zone, _preview.GetNow(_selected), true, false, true);
                _ui.SetCardDemos(_selected.Demos, true);
            }
            if (wantSeat != Seated)
            {
                _transitioning = true;
                _ui.FadeThrough(() =>
                {
                    AttachCamera(true);
                    if (wantSeat) _player.EnterSeat(_seatAnchor, _seatExit);
                    else _player.ExitSeat();
                    _transitioning = false;
                }, 0.6f);
            }
            else BlendBackToPlayer();
        }

        private void SetOrbitZone(PartZone zone, bool animate)
        {
            if (zone == _orbitZone) return;
            if (_selected != null && _selected.Zone != zone) Deselect();
            void Apply()
            {
                _orbitZone = zone;
                if (zone == PartZone.Cabin) _orbit.BeginLook(_seatAnchor.position, _seatAnchor.forward, 150f, true);
                else _orbit.BeginOrbit(VehicleCenter, Quaternion.Euler(16f, 145f, 0f) * Vector3.forward, _orbitDistance, true);
                _ui.SetZone(zone);
                ApplyPickZone();
            }
            if (!animate) { Apply(); return; }
            _transitioning = true;
            _ui.FadeThrough(() => { Apply(); _transitioning = false; }, 0.55f);
        }

        private void ToggleSeat(bool enter)
        {
            if (_doors != null && _doors.HasDoors)
            {
                StartCoroutine(enter ? EnterThroughDoor() : ExitThroughDoor());
                return;
            }
            _transitioning = true;
            _ui.FadeThrough(() =>
            {
                ResetFreeZoom();
                if (enter)
                {
                    _player.EnterSeat(_seatAnchor, _seatExit);
                    _ui.Toast("Đã ngồi vào ghế lái — nhìn quanh để tìm hiểu bảng điều khiển. Bấm F để ra.", UiFactory.Accent, 3.5f);
                }
                else _player.ExitSeat();
                if (_selected != null && _selected.Zone != CurrentZone) Deselect();
                ApplyPickZone();
                _transitioning = false;
            }, 0.55f);
        }

        // ------------------------------------------------------------------ cửa cabin (F16D)
        private const float DoorOpenSeconds = 0.8f, DoorCloseSeconds = 0.7f, IntoSeatSeconds = 1.1f;
        private const string SeatedToast = "Đã ngồi vào ghế lái — nhìn quanh để tìm hiểu bảng điều khiển. Bấm F để ra.";

        /// <summary>
        /// Vào ghế lái qua cửa gần nhất: camera đi từ chỗ đang đứng tới trước cửa → cửa mở (bản lề sau, mép trước ra ngoài)
        /// → camera qua khe cửa vào ghế → cửa đóng lại. Không có màn tối.
        /// </summary>
        private System.Collections.IEnumerator EnterThroughDoor()
        {
            _transitioning = true;
            ResetFreeZoom();
            var cam = _camera.transform;
            // camera có thể chính là CameraPivot (cảnh tìm hiểu xe) hoặc con của nó: độ lệch so với pivot
            var camIsPivot = cam == _player.CameraPivot;
            var camLocalPos = camIsPivot ? Vector3.zero : cam.localPosition;
            var camLocalRot = camIsPivot ? Quaternion.identity : cam.localRotation;
            var door = _doors.Nearest(_player.transform.position);
            _player.enabled = false;
            var stand = _doors.StandPose(door, _player.transform.position.y, _player.EyeHeight);
            var standCam = CameraAt(stand, camLocalPos, camLocalRot);
            var walk = Mathf.Clamp(Vector3.Distance(cam.position, standCam.position) / 2.2f, 0.6f, 1.6f);
            yield return MoveCamera(cam, cam.position, cam.rotation, null, standCam, walk);
            yield return SwingDoor(door, 1f, DoorOpenSeconds);

            var seatPivot = new Pose(_seatAnchor.position, _seatAnchor.rotation * Quaternion.Euler(8f, 0f, 0f));
            var seatCam = CameraAt(seatPivot, camLocalPos, camLocalRot);
            var doorway = _doors.Doorway(door, seatCam.position.y) + door.Outward * 0.15f;
            yield return MoveCamera(cam, cam.position, cam.rotation, doorway, seatCam, IntoSeatSeconds);

            _player.EnterSeat(_seatAnchor, door.Exit);
            if (!camIsPivot)
            {
                cam.localPosition = camLocalPos;
                cam.localRotation = camLocalRot;
            }
            _player.enabled = true;
            _ui.Toast(SeatedToast, UiFactory.Accent, 3.5f);
            if (_selected != null && _selected.Zone != CurrentZone) Deselect();
            ApplyPickZone();
            _transitioning = false;
            yield return SwingDoor(door, 0f, DoorCloseSeconds);
        }

        /// <summary>Ra khỏi ghế lái: cửa gần ghế mở → camera qua khe cửa ra đứng trước cửa → cửa đóng.</summary>
        private System.Collections.IEnumerator ExitThroughDoor()
        {
            _transitioning = true;
            ResetFreeZoom();
            var cam = _camera.transform;
            // camera có thể chính là CameraPivot (cảnh tìm hiểu xe) hoặc con của nó: độ lệch so với pivot
            var camIsPivot = cam == _player.CameraPivot;
            var camLocalPos = camIsPivot ? Vector3.zero : cam.localPosition;
            var camLocalRot = camIsPivot ? Quaternion.identity : cam.localRotation;
            var door = _doors.Nearest(_seatAnchor.position);
            _player.enabled = false;
            var ground = _seatExit != null ? _seatExit.position.y : _player.transform.position.y;
            var stand = _doors.StandPose(door, ground, _player.EyeHeight);
            var standCam = CameraAt(stand, camLocalPos, camLocalRot);
            yield return SwingDoor(door, 1f, DoorOpenSeconds);
            var doorway = _doors.Doorway(door, cam.position.y) + door.Outward * 0.15f;
            yield return MoveCamera(cam, cam.position, cam.rotation, doorway, standCam, IntoSeatSeconds);

            _player.ExitSeat(door.Exit);
            _player.LookAt(stand.position + stand.rotation * Vector3.forward);
            if (!camIsPivot)
            {
                cam.localPosition = camLocalPos;
                cam.localRotation = camLocalRot;
            }
            _player.enabled = true;
            if (_selected != null && _selected.Zone != CurrentZone) Deselect();
            ApplyPickZone();
            _transitioning = false;
            yield return SwingDoor(door, 0f, DoorCloseSeconds);
        }

        private static Pose CameraAt(Pose pivot, Vector3 localPos, Quaternion localRot) =>
            new(pivot.position + pivot.rotation * localPos, pivot.rotation * localRot);

        /// <summary>Camera đi mượt (ease in-out) từ A tới B, qua điểm uốn <paramref name="via"/> nếu có (đường cong bậc 2).</summary>
        private static System.Collections.IEnumerator MoveCamera(Transform cam, Vector3 fromPos, Quaternion fromRot, Vector3? via, Pose to, float seconds)
        {
            for (var t = 0f; t < 1f;)
            {
                t = Mathf.Min(1f, t + Time.deltaTime / seconds);
                var k = t * t * (3f - 2f * t);
                var pos = via.HasValue
                    ? Vector3.Lerp(Vector3.Lerp(fromPos, via.Value, k), Vector3.Lerp(via.Value, to.position, k), k)
                    : Vector3.Lerp(fromPos, to.position, k);
                cam.SetPositionAndRotation(pos, Quaternion.Slerp(fromRot, to.rotation, k));
                yield return null;
            }
        }

        private System.Collections.IEnumerator SwingDoor(CabinDoors.Door door, float target, float seconds)
        {
            var from = door.Open;
            var id = ++_doorSwingId; // lần đóng / mở mới thay lần đang chạy (vd. bấm F ra khi cửa còn đang đóng)
            for (var t = 0f; t < 1f;)
            {
                if (id != _doorSwingId) yield break;
                t = Mathf.Min(1f, t + Time.deltaTime / seconds);
                // mở: nhanh rồi chậm dần tới hết góc; đóng: tăng tốc rồi đóng sập nhẹ
                var k = target > from ? 1f - (1f - t) * (1f - t) * (1f - t) : t * t;
                _doors.SetOpen(door, Mathf.Lerp(from, target, k));
                yield return null;
            }
        }

        /// <summary>Tách camera khỏi Player để camera 360° điều khiển (nhớ chỗ cũ để gắn lại).</summary>
        private void DetachCamera()
        {
            if (_cameraHome == null)
            {
                _cameraHome = _camera.transform.parent;
                _cameraHomeLocalPos = _camera.transform.localPosition;
                _cameraHomeLocalRot = _camera.transform.localRotation;
            }
            _player.enabled = false;
            _camera.transform.SetParent(null, true);
            _orbit.Bind(_camera);
        }

        /// <summary>Gắn camera về Player. instant = nhảy ngay (dùng khi màn hình đang tối).</summary>
        private void AttachCamera(bool instant)
        {
            if (_cameraHome == null) { _player.enabled = true; return; }
            _camera.transform.SetParent(_cameraHome, false);
            _camera.transform.localPosition = _cameraHomeLocalPos;
            _camera.transform.localRotation = _cameraHomeLocalRot;
            _camera.fieldOfView = _walkFov;
            _cameraHome = null;
            _player.enabled = true;
        }

        /// <summary>Bay camera từ góc 360° về mắt người đi bộ rồi trả quyền điều khiển.</summary>
        private void BlendBackToPlayer()
        {
            if (_cameraHome == null) { AttachCamera(true); return; }
            _transitioning = true;
            var t = _camera.transform;
            var fromPos = t.position;
            var fromRot = t.rotation;
            var fromFov = _camera.fieldOfView;
            var home = _cameraHome;
            var localPos = _cameraHomeLocalPos;
            var localRot = _cameraHomeLocalRot;
            UiTween.Value(this, "camera", 0.85f, UiTween.Ease.InOutCubic, k =>
            {
                t.SetPositionAndRotation(Vector3.Lerp(fromPos, home.TransformPoint(localPos), k), Quaternion.Slerp(fromRot, home.rotation * localRot, k));
                _camera.fieldOfView = Mathf.Lerp(fromFov, _walkFov, k);
            }, () =>
            {
                AttachCamera(true);
                _transitioning = false;
            });
        }

        // ================================================================== XEM HOẠT ĐỘNG
        /// <summary>
        /// Chạy demo của bộ phận đang chọn. Demo luôn xem bằng camera 360° ngoại thất (thấy được cả bộ phận trong cabin
        /// qua kính và bộ phận chạy theo bên ngoài, vd. vô-lăng + bánh trước); xong thì quay lại đúng chế độ / khu vực cũ
        /// và mở lại thẻ. Chỉ xem: không chấm điểm, không tạo phiên tập.
        /// </summary>
        private void StartDemo(int index)
        {
            if (_demo == null || _selected == null || _transitioning || DemoBusy || !_started) return;
            var part = _selected;
            var demo = part.GetDemo(index);
            if (demo == null) return;
            _demoRunning = demo;
            _demoPart = part;
            _demoReturnMode = _mode;
            _demoReturnZone = CurrentZone;
            if (_ui.IsDetailOpen) _ui.HideDetail();
            SetHover(null, null);
            _highlighter.SetSelected(null);
            _orbit.AutoSpin = false;
            _ui.ShowDemo(demo, _highlighter.PrimaryColor, _highlighter.SecondaryColor);
            _ui.SetDemoPlayback(false, _demo.Speed);

            // demo tự điều khiển chìa / đèn: tắt hết trước (demo lưu trạng thái lúc bắt đầu và trả lại khi xong)
            if (_controls != null)
            {
                _controls.ResetState();
                _controls.Suspended = true;
            }

            var wasCabin = CurrentZone == PartZone.Cabin;
            if (_mode == ExploreUI.ViewMode.Free)
            {
                _mode = ExploreUI.ViewMode.Orbit;
                ResetFreeZoom();
                DetachCamera();
                _ui.SetMode(ExploreUI.ViewMode.Orbit);
                if (!wasCabin)
                {
                    // bắt đầu đúng chỗ camera đang đứng, demo bay camera tới góc của bước 1 (không nhảy hình)
                    var center = VehicleCenter;
                    var camPos = _camera.transform.position;
                    _orbit.BeginOrbit(center, center - camPos, Vector3.Distance(center, camPos), true);
                }
            }
            if (wasCabin)
            {
                // từ trong cabin ra ngoài: chuyển cảnh mờ (bay camera xuyên vách cabin trông rất xấu)
                _transitioning = true;
                _ui.FadeThrough(() =>
                {
                    SetDemoZoneExterior(demo, true);
                    _demo.Play(part, demo);
                    _transitioning = false;
                }, 0.6f);
                return;
            }
            SetDemoZoneExterior(demo, false);
            _demo.Play(part, demo);
        }

        private void SetDemoZoneExterior(PartDemo demo, bool snap)
        {
            _orbitZone = PartZone.Exterior;
            _ui.SetZone(PartZone.Exterior);
            ApplyPickZone();
            var first = demo.Steps[0];
            if (first.HasCamera) PlaceStepCamera(first, snap);
            else _orbit.BeginOrbit(VehicleCenter, Quaternion.Euler(16f, 145f, 0f) * Vector3.forward, _orbitDistance, snap); // nhìn toàn xe
        }

        /// <summary>Camera 360° bay tới góc nhìn của bước (toạ độ local gốc xe).</summary>
        private void PlaceStepCamera(DemoStep step, bool snap)
        {
            var pos = _vehicleRoot.TransformPoint(step.CameraPosition);
            var target = _vehicleRoot.TransformPoint(step.CameraTarget);
            _orbit.BeginOrbit(target, target - pos, Vector3.Distance(target, pos), snap);
        }

        private void StopDemo()
        {
            if (_demo != null && _demo.IsPlaying && !_transitioning) _demo.Stop();
        }

        /// <summary>Nút ‖ / ▶ (hoặc Space) khi đang xem hoạt động: đứng hình tại chỗ, camera vẫn xoay / phóng to được.</summary>
        private void ToggleDemoPause()
        {
            if (_demo == null || !_demo.IsPlaying || _demo.IsRestoring || _transitioning) return;
            _demo.SetPaused(!_demo.IsPaused);
            _ui.SetDemoPlayback(_demo.IsPaused, _demo.Speed);
        }

        private void OnDemoStep(int index)
        {
            var demo = _demo.Demo;
            var step = demo.Steps[index];
            _ui.SetDemoStep(index, demo.Steps.Count, step, demo.Source);
            if (step.HasCamera) PlaceStepCamera(step, false);
            UpdateInset(step);
        }

        // camera phụ (khung nhỏ góc màn hình): xem hai nơi cùng lúc, vd. xi-nhan đầu xe + đuôi xe
        private Camera _insetCam;
        private RenderTexture _insetRt;

        private void UpdateInset(DemoStep step)
        {
            if (step == null || !step.HasInset)
            {
                HideInset();
                return;
            }
            if (_insetCam == null)
            {
                var go = new GameObject("DemoInsetCamera");
                _insetCam = go.AddComponent<Camera>();
                _insetCam.CopyFrom(_camera);
                _insetCam.fieldOfView = 32f;
                _insetCam.depth = _camera.depth - 1f;
                _insetRt = new RenderTexture(896, 504, 24) { name = "DemoInsetRT" };
                _insetCam.targetTexture = _insetRt;
            }
            var pos = _vehicleRoot.TransformPoint(step.InsetPosition);
            var target = _vehicleRoot.TransformPoint(step.InsetTarget);
            _insetCam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(target - pos, Vector3.up));
            _insetCam.enabled = true;
            _ui.SetDemoInset(_insetRt, true, step.InsetTitle);
        }

        private void HideInset()
        {
            if (_insetCam != null) _insetCam.enabled = false;
            _ui.SetDemoInset(null, false, null);
        }

        private void OnDemoFinished(bool completed)
        {
            UiAudio.Play(completed ? UiSound.DemoEnd : UiSound.Click);
            var part = _demoPart;
            HideInset();
            _ui.HideDemo();
            _orbit.AutoSpin = true;
            if (_controls != null) _controls.Suspended = false;
            if (completed && _demoRunning != null) _ui.Toast($"Đã xem hoạt động: {_demoRunning.Title}", UiFactory.Ok);

            void Return()
            {
                _demoPart = null;
                if (_demoReturnMode == ExploreUI.ViewMode.Free) SwitchMode(ExploreUI.ViewMode.Free);
                if (part != null) Select(part, _demoReturnMode == ExploreUI.ViewMode.Orbit);
            }
            if (_demoReturnZone == PartZone.Cabin && HasCabin)
            {
                _transitioning = true;
                _ui.FadeThrough(() =>
                {
                    _orbitZone = PartZone.Cabin;
                    _orbit.BeginLook(_seatAnchor.position, _seatAnchor.forward, 150f, true);
                    _ui.SetZone(PartZone.Cabin);
                    ApplyPickZone();
                    _transitioning = false;
                    Return();
                }, 0.6f);
            }
            else Return();
        }

        private void UpdateDemo(Keyboard kb)
        {
            SetCursor(false);
            _player.InputBlocked = true;
            SetHover(null, null);
            // vẫn cho kéo xoay / phóng to để nhìn kỹ; bước sau đặt lại góc camera của nó
            _orbit.Tick(!_ui.IsPointerOverUI && !_transitioning);
            if (kb != null && (kb.escapeKey.wasPressedThisFrame || kb.vKey.wasPressedThisFrame)) StopDemo();
            else if (kb != null && kb.spaceKey.wasPressedThisFrame) ToggleDemoPause();
            if (_demo.IsPlaying && _demo.StepIndex >= 0 && _demo.CurrentStep.Countdown > 0f)
                _ui.SetDemoCountdown(_demo.CurrentStep, MotionMath.CountdownLeft(_demo.CurrentStep, _demo.StepElapsed));
            if (_demo.IsPlaying && _demo.StepIndex >= 0)
                _ui.SetDemoProgress(_demo.StepIndex, _demo.StepDuration > 0f ? _demo.StepElapsed / _demo.StepDuration : 1f);
            else if (_demo.IsRestoring || !_demo.IsPlaying)
                _ui.SetDemoProgress(int.MaxValue, 1f);
        }

        /// <summary>Mũi tên chỉ hướng + nhãn 3D của bước hiện tại, chiếu ra màn hình sau khi camera đã di chuyển.</summary>
        private void UpdateDemoOverlay()
        {
            _ui.BeginDemoOverlay();
            var step = _demo.IsPlaying && !_demo.IsRestoring ? _demo.CurrentStep : null;
            if (step != null && !_transitioning)
            {
                var elapsed = _demo.StepElapsed;
                foreach (var a in step.Actions)
                {
                    if (!a.Arrow || a.Target == null) continue;
                    var alpha = MotionMath.ArrowAlpha(a, elapsed);
                    if (alpha <= 0f || !_demo.TryGetRestWorld(a.Target, out var pos, out var rot)) continue;
                    BuildArrow(a, pos, rot);
                    _arcScreen.Clear();
                    foreach (var p in _arcWorld) _arcScreen.Add(_camera.WorldToScreenPoint(p));
                    _ui.PushDemoArrow(_arcScreen, RoleColor(a.Role), alpha);
                }
                var duration = _demo.StepDuration;
                foreach (var l in step.Labels)
                {
                    if (l.Target == null) continue;
                    var anchor = l.Target.position;
                    var label = anchor + _vehicleRoot.TransformVector(l.Offset);
                    _ui.PushDemoLabel(_camera.WorldToScreenPoint(anchor), _camera.WorldToScreenPoint(label), l.Text, RoleColor(l.Role), MotionMath.LabelAlpha(l, elapsed, duration));
                }
            }
            _ui.EndDemoOverlay();
        }

        private Color RoleColor(MotionRole role) => role == MotionRole.Primary ? _highlighter.PrimaryColor : _highlighter.SecondaryColor;

        /// <summary>Đường mũi tên (thế giới) theo tư thế gốc của object: cung tròn quanh trục xoay, hoặc đoạn thẳng khi dời.</summary>
        private void BuildArrow(MotionAction a, Vector3 restPos, Quaternion restRot)
        {
            var center = restPos + restRot * a.Pivot;
            var axis = restRot * a.Axis;
            var r = a.Target.GetComponent<Renderer>();
            var size = r != null ? r.bounds.extents : Vector3.one * 0.15f;
            var radius = Mathf.Max(size.x, Mathf.Max(size.y, size.z)) * 1.12f;
            if (a.Kind == MotionKind.Translate)
            {
                _arcWorld.Clear();
                var d = a.To - a.From;
                _arcWorld.Add(center);
                _arcWorld.Add(center + axis * (Mathf.Sign(d) * Mathf.Max(Mathf.Abs(d), 0.15f)));
                return;
            }
            var delta = a.Kind == MotionKind.Spin ? Mathf.Sign(a.To) * 300f : a.To - a.From;
            var sign = delta < 0f ? -1f : 1f;
            var span = a.Kind == MotionKind.Spin ? 300f : Mathf.Clamp(Mathf.Abs(delta), 55f, 120f);
            // cung bắt đầu ở phía trên (vô-lăng: đỉnh vành lái); trục gần thẳng đứng (bánh xe lái) thì ở góc trước – ngoài
            // của bánh (phía người xem đứng chéo trước xe nhìn thấy, không nằm dưới gầm)
            var up = _vehicleRoot.up;
            var start = up;
            if (Mathf.Abs(Vector3.Dot(axis.normalized, up)) > 0.9f)
            {
                var outward = Vector3.ProjectOnPlane(center - VehicleCenter, up).normalized;
                start = (outward + _vehicleRoot.forward).normalized;
            }
            MotionMath.ArcPoints(center, axis, start, radius, -sign * span * 0.5f, sign * span * 0.5f, 14, _arcWorld);
        }

        // ================================================================== TẠM DỪNG / THOÁT
        private void Pause()
        {
            _paused = true;
            Time.timeScale = 0f;
            _ui.ShowPause();
        }

        private void SaveCameraSettings(OrbitSettings settings)
        {
            settings.Save();
            _ui.SetCameraSettings(settings);
        }

        private void Resume()
        {
            _paused = false;
            Time.timeScale = 1f;
            _ui.HidePause();
        }

        private static void Quit()
        {
            TrainingUI.QuitApplication();
        }

        private static void SetCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
            if (_insetCam != null) Destroy(_insetCam.gameObject);
            if (_insetRt != null) _insetRt.Release();
        }
    }
}
