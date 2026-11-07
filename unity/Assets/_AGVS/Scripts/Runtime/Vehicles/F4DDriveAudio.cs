using UnityEngine;
using UnityEngine.InputSystem;

namespace AGVS.Vehicles
{
    /// <summary>Adapter F4D: đọc logic cabin/powertrain thật; bộ phát chung không phụ thuộc lớp này.</summary>
    [DisallowMultipleComponent, RequireComponent(typeof(TractorController), typeof(VehicleAudio)), DefaultExecutionOrder(100)]
    public sealed class F4DDriveAudio : MonoBehaviour
    {
        [SerializeField] private InputActionAsset _actions;
        private TractorController _car;
        private VehicleAudio _audio;
        private InputAction _horn, _fan;
        private bool _fanWanted;
        public bool FanWanted => _fanWanted;

        public void Configure(InputActionAsset actions) => _actions = actions;
        private void Awake()
        {
            _car = GetComponent<TractorController>(); _audio = GetComponent<VehicleAudio>();
            var map = _actions != null ? _actions.FindActionMap("Vehicle") : null;
            _horn = map?.FindAction("Horn"); _fan = map?.FindAction("CabinFan");
        }
        private void OnEnable()
        {
            if (_car == null) _car = GetComponent<TractorController>();
            _car.Cabin.Applied += Applied;
        }
        private void OnDisable()
        {
            if (_car != null) _car.Cabin.Applied -= Applied;
            if (_audio != null) _audio.ResetPlayback();
        }
        private void Applied(CabinAction action)
        {
            switch (action)
            {
                case CabinAction.MainSwitchOn: _audio.Play(VehicleSound.SwitchOn); break;
                case CabinAction.MainSwitchOff: _audio.Play(VehicleSound.SwitchOff); break;
                case CabinAction.KeyOn: _audio.Play(VehicleSound.IgnitionOn); break;
                case CabinAction.KeyStartPress: _audio.Play(VehicleSound.IgnitionStart); break;
                case CabinAction.KeyOff: _audio.Play(VehicleSound.IgnitionOff); break;
            }
        }
        private void Update()
        {
            if (!_car.enabled || !_car.DriverPresent || Time.timeScale <= 0f) return;
            if (_horn != null && _horn.WasPressedThisFrame() && _car.Cabin.MainSwitch) _audio.Play(VehicleSound.Horn);
            if (_fan != null && _fan.WasPressedThisFrame()) ToggleFan();
        }
        public void ToggleFan()
        {
            if (!_car.DriverPresent || Time.timeScale <= 0f) return;
            _fanWanted = !_fanWanted;
            _audio.Play(_fanWanted ? VehicleSound.SwitchOn : VehicleSound.SwitchOff);
        }
        private void LateUpdate()
        {
            var phase = _car.Cabin.Engine switch
            {
                EngineState.Cranking => VehicleEnginePhase.Cranking, EngineState.Running => VehicleEnginePhase.Running,
                _ => VehicleEnginePhase.Off,
            };
            var p = _car.Model.Powertrain;
            _audio.SetState(new VehicleAudioState(phase, p.Rpm, p.Load, _car.Model.Gear == F4DGear.R,
                _fanWanted && _car.Cabin.Powered, _car.Model.SpeedKmh,
                _car.Model.Gear != F4DGear.N));
        }
    }
}
