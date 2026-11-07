using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AGVS.Vehicles
{
    /// <summary>
    /// Bộ điều khiển xe đầu kéo F4D: đọc action map "Vehicle", chạy logic khởi động <see cref="F4DCabinLogic"/>, logic lái
    /// <see cref="TractorDriveModel"/> và phuộc <see cref="LeafSuspensionModel"/>, rồi đặt vận tốc cho Rigidbody để va
    /// chạm do PhysX xử lý. Bánh, vô-lăng và thân treo chỉ cử động hình ảnh, không có WheelCollider.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class TractorController : MonoBehaviour, IDrivableVehicle
    {
        private const float SteeringWheelTurnDegrees = 360f;
        private const float OuterWheelRatio = 30f / 35f;
        private const float MinImpactMs = 0.3f;
        private const string WheelGroup = "Wheels";
        // Trục cột lái đo từ mesh, xem F4DExploreCatalog.SteeringAxis
        private static readonly Vector3 SteeringAxis = new(0.046f, 0.628f, -0.777f);
        // Tâm dao động của thân treo, local gốc xe: giữa hai trục, ngang khung
        private static readonly Vector3 SprungPivot = new(0f, 0.7f, 0f);

        [SerializeField] private InputActionAsset _actions;
        [SerializeField] private Transform _wheelFL, _wheelFR, _wheelRL, _wheelRR, _steeringWheel;
        [Tooltip("Khoảng cách từ gốc xe tới trục sau, mét")]
        [SerializeField] private float _rearAxleOffset = 0.807f;

        private Rigidbody _body;
        private InputAction _throttle, _brake, _steer, _gearUp, _gearDown, _parkingBrake, _mainSwitch, _key;
        private float _throttleValue, _brakeValue, _steerValue, _spin;
        private bool _scripted;
        private Quaternion _steeringWheelRest = Quaternion.identity;
        private readonly List<Transform> _sprung = new();

        public TractorDriveModel Model { get; } = new();
        public F4DCabinLogic Cabin { get; } = new();
        public LeafSuspensionModel Suspension { get; } = new();
        /// <summary>Có người ngồi ghế lái; xuống xe thì bỏ qua phím điều khiển, giữ phanh.</summary>
        public bool DriverPresent { get; set; } = true;
        public VehicleKind Kind => VehicleKind.BaggageTractor;
        public float SpeedKmh => Model.SpeedKmh;
        public Vector3 Position => transform.position;
        public float HeadingDegrees => transform.eulerAngles.y;
        public bool IsParkingBrakeOn => Model.ParkingBrake;

        /// <summary>Xe va vào vật cản, kèm vật bị va.</summary>
        public event Action<Collision> Collided;
        /// <summary>Thông báo cho người lái khi khởi động sai.</summary>
        public event Action<string> Notice;

        public void Setup(InputActionAsset actions, Transform wheelFL, Transform wheelFR, Transform wheelRL, Transform wheelRR, Transform steeringWheel)
        {
            _actions = actions;
            _wheelFL = wheelFL;
            _wheelFR = wheelFR;
            _wheelRL = wheelRL;
            _wheelRR = wheelRR;
            _steeringWheel = steeringWheel;
        }

        /// <summary>Lái bằng code (test, kịch bản dẫn đường) thay cho bàn phím.</summary>
        public void SetScriptedInput(float throttle, float brake, float steer)
        {
            _scripted = true;
            _throttleValue = throttle;
            _brakeValue = brake;
            _steerValue = steer;
        }

        /// <summary>Nổ máy ngay, bỏ qua trình tự đầu ca (test, kịch bản bắt đầu khi máy đã chạy).</summary>
        public void StartEngineNow()
        {
            var glow = Cabin.GlowSeconds;
            Cabin.GlowSeconds = 0f;
            Cabin.TryDo(CabinAction.GearN);
            Cabin.TryDo(CabinAction.MainSwitchOn);
            Cabin.TryDo(CabinAction.KeyOn);
            Cabin.TryDo(CabinAction.KeyStartPress);
            Cabin.Tick(Cabin.CrankToStartSeconds + 0.1f);
            Cabin.TryDo(CabinAction.KeyStartRelease);
            Cabin.GlowSeconds = glow;
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            _body.useGravity = false;
            _body.interpolation = RigidbodyInterpolation.Interpolate;
            _body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            // sân đỗ phẳng, không có collider mặt đất: giữ xe trên mặt phẳng, chỉ quay quanh trục đứng
            _body.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            if (_steeringWheel != null) _steeringWheelRest = _steeringWheel.localRotation;
            foreach (Transform child in transform)
                if (child.name != WheelGroup) _sprung.Add(child);

            Cabin.TryDo(CabinAction.GearN);
            Cabin.TryDo(CabinAction.ParkingBrakeOn);
            Cabin.EngineStarted += () => Notice?.Invoke("Động cơ đã nổ.");
            Cabin.OverCranked += () => Notice?.Invoke("Đề quá 30 giây. Chìa về OFF, chờ nghỉ rồi đề lại.");
            if (_actions == null) return;
            var map = _actions.FindActionMap("Vehicle", true);
            _throttle = map.FindAction("Throttle", true);
            _brake = map.FindAction("Brake", true);
            _steer = map.FindAction("Steer", true);
            _gearUp = map.FindAction("GearUp", true);
            _gearDown = map.FindAction("GearDown", true);
            _parkingBrake = map.FindAction("ParkingBrake", true);
            _mainSwitch = map.FindAction("MainSwitch", true);
            _key = map.FindAction("Key", true);
        }

        private void OnEnable() => _actions?.FindActionMap("Vehicle", true).Enable();

        private void OnDisable() => _actions?.FindActionMap("Vehicle", true).Disable();

        private void Update()
        {
            Cabin.Tick(Time.deltaTime);
            if (_scripted || _throttle == null) return;
            if (!DriverPresent)
            {
                _throttleValue = _steerValue = 0f;
                _brakeValue = 1f;
                return;
            }
            _throttleValue = _throttle.ReadValue<float>();
            _brakeValue = _brake.ReadValue<float>();
            _steerValue = _steer.ReadValue<float>();
            if (_gearUp.WasPressedThisFrame()) Model.ShiftUp();
            if (_gearDown.WasPressedThisFrame()) Model.ShiftDown();
            if (_parkingBrake.WasPressedThisFrame()) Model.ToggleParkingBrake();
            if (_mainSwitch.WasPressedThisFrame()) Cabin.TryDo(Cabin.MainSwitch ? CabinAction.MainSwitchOff : CabinAction.MainSwitchOn);
            if (_key.WasPressedThisFrame()) PressKey();
            if (_key.WasReleasedThisFrame()) Cabin.TryDo(CabinAction.KeyStartRelease);
        }

        // K lần lượt: OFF → ON; giữ K để đề; máy đang chạy thì K tắt máy
        private void PressKey()
        {
            if (Cabin.Key == KeyPosition.Off)
            {
                Cabin.TryDo(CabinAction.KeyOn);
                if (!Cabin.MainSwitch) Notice?.Invoke("Chưa bật nguồn chính (B).");
                return;
            }
            if (Cabin.Engine == EngineState.Running)
            {
                Cabin.TryDo(CabinAction.KeyOff);
                return;
            }
            if (Model.Gear != F4DGear.N) Notice?.Invoke("Về số N mới đề được.");
            else if (Cabin.GlowLampOn) Notice?.Invoke("Chờ đèn xông tắt rồi hãy đề.");
            Cabin.TryDo(CabinAction.KeyStartPress);
        }

        private void FixedUpdate()
        {
            SyncCabinGear();
            Model.EngineRunning = Cabin.Engine == EngineState.Running;
            Model.CrankRpm = Cabin.Rpm;
            Model.Step(_throttleValue, _brakeValue, _steerValue, Time.fixedDeltaTime);
            Suspension.Step(Model.Acceleration, Model.LateralAcceleration, Model.Speed, Model.Powertrain.Rpm, Time.fixedDeltaTime);
            var yawRadians = Model.YawRateDegrees * Mathf.Deg2Rad;
            // gốc xe nằm trước trục sau nên khi quay thân xe gốc xe trượt ngang theo tâm quay ở trục sau
            _body.linearVelocity = transform.forward * Model.Speed + transform.right * (yawRadians * _rearAxleOffset);
            _body.angularVelocity = new Vector3(0f, yawRadians, 0f);
        }

        private void SyncCabinGear()
        {
            Cabin.TryDo(Model.Gear switch
            {
                F4DGear.R => CabinAction.GearR,
                F4DGear.D => CabinAction.GearD,
                F4DGear.L => CabinAction.GearL,
                _ => CabinAction.GearN,
            });
            Cabin.TryDo(Model.ParkingBrake ? CabinAction.ParkingBrakeOn : CabinAction.ParkingBrakeOff);
        }

        private void LateUpdate()
        {
            _spin = Mathf.Repeat(_spin + Model.Speed / F4DPowertrain.WheelRadius * Mathf.Rad2Deg * Time.deltaTime, 360f);
            var steer = Model.SteerAngle;
            var left = steer < 0f ? steer : steer * OuterWheelRatio; // bánh phía trong cua đánh góc lớn hơn
            var right = steer > 0f ? steer : steer * OuterWheelRatio;
            SetWheel(_wheelFL, left);
            SetWheel(_wheelFR, right);
            SetWheel(_wheelRL, 0f);
            SetWheel(_wheelRR, 0f);
            if (_steeringWheel != null)
                _steeringWheel.localRotation = _steeringWheelRest *
                    Quaternion.AngleAxis(steer / TractorDriveModel.MaxSteerDegrees * SteeringWheelTurnDegrees, SteeringAxis);

            var rotation = Quaternion.Euler(Suspension.Pitch, 0f, Suspension.Roll);
            var offset = SprungPivot - rotation * SprungPivot + Vector3.up * (Suspension.Heave + Suspension.EngineShake);
            foreach (var part in _sprung) part.SetLocalPositionAndRotation(offset, rotation);
        }

        private void SetWheel(Transform wheel, float steer)
        {
            if (wheel != null) wheel.localRotation = Quaternion.Euler(0f, steer, 0f) * Quaternion.Euler(_spin, 0f, 0f);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.relativeVelocity.magnitude < MinImpactMs) return;
            Suspension.Kick(Model.Speed);
            Model.Stop();
            Collided?.Invoke(collision);
        }
    }
}
