using AGVS.Vehicles;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AGVS.Training
{
    /// <summary>
    /// Điều phối phiên lái: lên / xuống xe (F), tạm dừng (Esc), ẩn hiện HUD (Z), đồng bộ bảng điều khiển 3D theo xe.
    /// Xuống xe thì camera chuyển sang người đi bộ <see cref="FirstPersonController"/>.
    /// </summary>
    public sealed class DriveSession : MonoBehaviour
    {
        private const float ReachDistance = 3.5f;
        private const float StoppedKmh = 1f;
        // Chỗ đứng khi xuống xe: ngoài cửa trái, toạ độ local của xe
        private static readonly Vector3 ExitLocal = new(-1.6f, 0.05f, -0.3f);

        [SerializeField] private TractorController _car;
        [SerializeField] private DriveCamera _camera;
        [SerializeField] private FirstPersonController _walker;
        [SerializeField] private DriveHud _hud;
        [SerializeField] private F4DCabinView _view;
        [SerializeField] private InputActionAsset _actions;

        private InputAction _interact, _hudToggle, _pause;

        public bool OnFoot { get; private set; }
        public bool Paused { get; private set; }

        public void Setup(TractorController car, DriveCamera camera, FirstPersonController walker, DriveHud hud, F4DCabinView view, InputActionAsset actions)
        {
            _car = car;
            _camera = camera;
            _walker = walker;
            _hud = hud;
            _view = view;
            _actions = actions;
        }

        private void Awake()
        {
            var map = _actions.FindActionMap("Vehicle", true);
            _interact = map.FindAction("Interact", true);
            _hudToggle = map.FindAction("HudToggle", true);
            _pause = map.FindAction("Pause", true);
        }

        private void Start()
        {
            _view.Bind(_car.Cabin);
            _walker.gameObject.SetActive(false);
            _hud.Resumed += TogglePause;
            _hud.QuitRequested += TrainingUI.QuitApplication;
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
            if (_hud == null) return;
            _hud.Resumed -= TogglePause;
            _hud.QuitRequested -= TrainingUI.QuitApplication;
        }

        private void Update()
        {
            var power = _car.Model.Powertrain;
            _view.SetGauges(power.TransmissionOilC, _car.Model.FuelPercent);
            if (_pause.WasPressedThisFrame()) TogglePause();
            if (Paused) return;
            if (_hudToggle.WasPressedThisFrame()) _hud.ToggleDash();
            var near = OnFoot && Vector3.Distance(_walker.transform.position, _car.Position) < ReachDistance;
            _hud.SetPrompt(near ? "Bấm F để lên xe" : "");
            if (!_interact.WasPressedThisFrame()) return;
            if (near) Enter();
            else if (!OnFoot) TryExit();
        }

        /// <returns>false nếu xe chưa an toàn để xuống</returns>
        public bool TryExit()
        {
            if (OnFoot) return false;
            if (_car.SpeedKmh > StoppedKmh)
            {
                _hud.ShowNotice("Dừng hẳn xe trước khi xuống.");
                return false;
            }
            if (!_car.IsParkingBrakeOn)
            {
                _hud.ShowNotice("Gài phanh tay (Space) trước khi xuống xe.");
                return false;
            }
            OnFoot = true;
            _car.DriverPresent = false;
            _camera.enabled = false;
            var player = _walker.transform;
            player.SetPositionAndRotation(_car.transform.TransformPoint(ExitLocal), Quaternion.Euler(0f, _car.HeadingDegrees, 0f));
            _walker.gameObject.SetActive(true);
            _camera.transform.SetParent(player, false);
            _camera.transform.localPosition = Vector3.up * _walker.EyeHeight;
            _walker.LookAt(_car.Position + Vector3.up);
            _camera.SetCursorLocked();
            _hud.SetOnFoot(true, player);
            return true;
        }

        public void Enter()
        {
            if (!OnFoot) return;
            OnFoot = false;
            _camera.transform.SetParent(null, true);
            _walker.gameObject.SetActive(false);
            _car.DriverPresent = true;
            _camera.enabled = true;
            _camera.Apply(_camera.Current);
            _hud.SetOnFoot(false, _car.transform);
        }

        public void TogglePause()
        {
            Paused = !Paused;
            Time.timeScale = Paused ? 0f : 1f;
            _camera.Frozen = Paused;
            _walker.InputBlocked = Paused;
            _hud.ShowPause(Paused);
            if (Paused)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else _camera.SetCursorLocked();
        }
    }
}
