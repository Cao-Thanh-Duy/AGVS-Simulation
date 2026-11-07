using System;

namespace AGVS.Vehicles
{
    public enum F4DGear
    {
        R,
        N,
        D,
        L,
    }

    public enum KeyPosition
    {
        Off,
        On,
        Start,
    }

    public enum EngineState
    {
        Off,
        Cranking,
        Running,
    }

    /// <summary>Thao tác người học làm trong cabin — đi qua <see cref="F4DCabinLogic.Guard"/> trước khi áp dụng.</summary>
    public enum CabinAction
    {
        GearR,
        GearN,
        GearD,
        GearL,
        ParkingBrakeOn,
        ParkingBrakeOff,
        MainSwitchOn,
        MainSwitchOff,
        KeyOff,
        KeyOn,
        KeyStartPress,
        KeyStartRelease,
    }

    /// <summary>
    /// Trạng thái cabin F4D cho quy trình khởi động / tắt máy (M-095 §3.1, §3.4) — logic thuần, test EditMode được.
    /// Khởi động: nguồn chính + chìa ON → đèn xông sáng một lúc → giữ chìa ở START → đề đủ lâu thì máy nổ; thả tay
    /// thì chìa tự về ON. Đề quá <see cref="MaxCrankSeconds"/> là đề hỏng: chìa phải về OFF và chờ hết thời gian nghỉ.
    /// Thời gian chờ đèn xông / nghỉ sau đề hỏng rút gọn so với thực tế (giáo trình: 5–10 s và ≥ 20 s) — có ghi trong UI.
    /// </summary>
    public sealed class F4DCabinLogic
    {
        public const float MaxCrankSeconds = 30f;

        /// <summary>Thời gian đèn xông sáng sau khi xoay chìa ON (rút gọn, thực tế 5–10 s).</summary>
        public float GlowSeconds { get; set; } = 3f;
        /// <summary>Thời gian đề cần để máy nổ (giá trị minh hoạ).</summary>
        public float CrankToStartSeconds { get; set; } = 1.2f;
        /// <summary>Thời gian nghỉ sau đề hỏng trước khi được đề lại (rút gọn, thực tế ≥ 20 s).</summary>
        public float CrankCooldownSeconds { get; set; } = 5f;

        public F4DGear Gear { get; private set; } = F4DGear.D;
        public bool ParkingBrake { get; private set; }
        public bool MainSwitch { get; private set; }
        public KeyPosition Key { get; private set; } = KeyPosition.Off;
        public EngineState Engine { get; private set; } = EngineState.Off;
        public float GlowRemaining { get; private set; }
        public float CrankElapsed { get; private set; }
        public float CooldownRemaining { get; private set; }
        public float Rpm { get; private set; }

        public bool Powered => MainSwitch && Key != KeyPosition.Off;
        public bool GlowLampOn => Powered && GlowRemaining > 0f;
        /// <summary>Đèn áp suất nhớt và sạc: sáng khi có điện mà máy chưa chạy.</summary>
        public bool OilAndChargeLampsOn => Powered && Engine != EngineState.Running;
        public bool ParkingBrakeLampOn => Powered && ParkingBrake;

        /// <summary>Kiểm tra trước khi áp dụng: trả về lời giải thích nếu thao tác bị từ chối (chế độ học), null = cho phép.</summary>
        public Func<CabinAction, string> Guard;

        /// <summary>Thao tác đã áp dụng.</summary>
        public event Action<CabinAction> Applied;
        /// <summary>Thao tác bị từ chối kèm lời giải thích.</summary>
        public event Action<CabinAction, string> Rejected;
        /// <summary>Đề quá 30 giây (đề hỏng).</summary>
        public event Action OverCranked;
        /// <summary>Thả chìa khi máy chưa nổ.</summary>
        public event Action CrankAborted;
        public event Action EngineStarted;
        /// <summary>Bất kỳ trạng thái nào đổi (để cập nhật hình ảnh).</summary>
        public event Action Changed;

        public bool TryDo(CabinAction action)
        {
            if (!IsPhysicallyPossible(action)) return false;
            var reason = Guard?.Invoke(action);
            if (reason != null)
            {
                Rejected?.Invoke(action, reason);
                return false;
            }
            Apply(action);
            Applied?.Invoke(action);
            Changed?.Invoke();
            return true;
        }

        /// <summary>Thao tác không đổi gì (vd. đưa cần số về N khi đang ở N) thì bỏ qua, không hỏi Guard.</summary>
        public bool IsPhysicallyPossible(CabinAction action) => action switch
        {
            CabinAction.GearR => Gear != F4DGear.R,
            CabinAction.GearN => Gear != F4DGear.N,
            CabinAction.GearD => Gear != F4DGear.D,
            CabinAction.GearL => Gear != F4DGear.L,
            CabinAction.ParkingBrakeOn => !ParkingBrake,
            CabinAction.ParkingBrakeOff => ParkingBrake,
            CabinAction.MainSwitchOn => !MainSwitch,
            CabinAction.MainSwitchOff => MainSwitch,
            CabinAction.KeyOff => Key != KeyPosition.Off,
            CabinAction.KeyOn => Key == KeyPosition.Off,
            CabinAction.KeyStartPress => Key == KeyPosition.On,
            CabinAction.KeyStartRelease => Key == KeyPosition.Start,
            _ => false,
        };

        private void Apply(CabinAction action)
        {
            switch (action)
            {
                case CabinAction.GearR: Gear = F4DGear.R; break;
                case CabinAction.GearN: Gear = F4DGear.N; break;
                case CabinAction.GearD: Gear = F4DGear.D; break;
                case CabinAction.GearL: Gear = F4DGear.L; break;
                case CabinAction.ParkingBrakeOn: ParkingBrake = true; break;
                case CabinAction.ParkingBrakeOff: ParkingBrake = false; break;
                case CabinAction.MainSwitchOn:
                    MainSwitch = true;
                    if (Key == KeyPosition.On) GlowRemaining = GlowSeconds;
                    break;
                case CabinAction.MainSwitchOff:
                    MainSwitch = false;
                    StopEngine();
                    break;
                case CabinAction.KeyOff:
                    Key = KeyPosition.Off;
                    StopEngine();
                    break;
                case CabinAction.KeyOn:
                    Key = KeyPosition.On;
                    if (MainSwitch) GlowRemaining = GlowSeconds;
                    break;
                case CabinAction.KeyStartPress:
                    Key = KeyPosition.Start;
                    CrankElapsed = 0f;
                    // khoá an toàn số N + còn nghỉ sau đề hỏng → mô-tơ đề không quay
                    if (Engine == EngineState.Off && MainSwitch && Gear == F4DGear.N && CooldownRemaining <= 0f)
                        Engine = EngineState.Cranking;
                    break;
                case CabinAction.KeyStartRelease:
                    Key = KeyPosition.On;
                    if (Engine == EngineState.Cranking)
                    {
                        Engine = EngineState.Off;
                        Rpm = 0f;
                        CrankAborted?.Invoke();
                    }
                    break;
            }
        }

        public void Tick(float dt)
        {
            if (dt <= 0f) return;
            var changed = false;
            if (CooldownRemaining > 0f)
            {
                CooldownRemaining = Math.Max(0f, CooldownRemaining - dt);
                changed = true;
            }
            if (GlowRemaining > 0f && Powered)
            {
                GlowRemaining = Math.Max(0f, GlowRemaining - dt);
                changed = true;
            }
            if (Key == KeyPosition.Start)
            {
                CrankElapsed += dt;
                changed = true;
                if (Engine == EngineState.Cranking)
                {
                    Rpm = 180f;
                    // đèn xông còn sáng = máy chưa đủ nóng → đề mãi không nổ
                    if (GlowRemaining <= 0f && CrankElapsed >= CrankToStartSeconds)
                    {
                        Engine = EngineState.Running;
                        Rpm = 800f;
                        EngineStarted?.Invoke();
                    }
                }
                if (CrankElapsed > MaxCrankSeconds)
                {
                    // đề hỏng: học viên phải thả tay, chìa về OFF, chờ nghỉ
                    Key = KeyPosition.Off;
                    if (Engine == EngineState.Cranking) Engine = EngineState.Off;
                    Rpm = Engine == EngineState.Running ? 800f : 0f;
                    CooldownRemaining = CrankCooldownSeconds;
                    OverCranked?.Invoke();
                }
            }
            if (changed) Changed?.Invoke();
        }

        private void StopEngine()
        {
            Engine = EngineState.Off;
            Rpm = 0f;
            GlowRemaining = 0f;
        }
    }
}
