using AGVS.Vehicles;

namespace AGVS.Training
{
    // Vị trí chìa khoá: dùng chung AGVS.Vehicles.KeyPosition với chế độ học (OFF → ON ¼ vòng → START lò xo, thả tay về ON).

    /// <summary>Công tắc đèn F4D: tắt → đèn kích thước (đèn hậu) → đèn cốt (pha trước + đèn hậu).</summary>
    public enum HeadlightMode { Off, Position, LowBeam }

    /// <summary>Đèn trên bảng đồng hồ F4D mà <see cref="F4DElectrics"/> điều khiển.</summary>
    public enum DashLamp
    {
        CoolantTemp, OilPressure, Battery, ParkingBrake, FuelLow, WaterInFuel, AirFilter, GlowPlug,
        Gear, TurnLeft, TurnRight, Position, LowBeam,
    }

    /// <summary>Kết quả khi người học xoay chìa.</summary>
    public enum KeyTurnResult { SwitchedOn, Cranking, WaitGlowPlug, SwitchedOff, Busy }

    /// <summary>
    /// Hệ điện xe F4D ở chế độ Khám phá tự do (logic thuần, test EditMode): chìa khoá, đèn xông, khởi động, nhịp xi-nhan,
    /// đèn nào sáng. Quy ước (không có trong giáo trình, chốt theo task):
    /// <list type="bullet">
    /// <item>Chìa ON: kiểm tra đèn — nhiệt độ nước làm mát, áp suất nhớt, sạc, phanh tay (đỏ); nhiên liệu thấp, nước trong
    /// lọc nhiên liệu, lọc gió tắc (vàng) sáng tới khi máy nổ; đèn xông sáng <see cref="GlowSeconds"/> giây rồi tự tắt.</item>
    /// <item>START khi đèn xông còn sáng → không đề, nhắc chờ. Đề <see cref="CrankSeconds"/> giây → máy nổ, chìa về ON,
    /// đèn cảnh báo tắt, chỉ còn đèn phanh tay (khi phanh tay gài) + đèn số.</item>
    /// <item>Xi-nhan / khẩn nguy nháy 1,5 Hz (sáng 1/3 s, tắt 1/3 s), bắt đầu bằng nhịp sáng.</item>
    /// <item>Đèn nhận biết chớp theo <see cref="BeaconFlash"/> (không xoay), bắt đầu bằng nhịp sáng.</item>
    /// <item>Chìa OFF (kể cả khi máy đang chạy → tắt máy): mọi đèn tắt; công tắc giữ nguyên vị trí.</item>
    /// </list>
    /// </summary>
    public sealed class F4DElectrics
    {
        public const float GlowSeconds = 6f;
        public const float CrankSeconds = 1.2f;
        public const float BlinkHalfPeriod = 1f / 3f;

        private float _crankLeft;
        private float _blinkTimer;
        private float _beaconClock;

        public KeyPosition Key { get; private set; } = KeyPosition.Off;
        public bool EngineRunning { get; private set; }
        public bool Powered => Key != KeyPosition.Off;
        public float GlowLeft { get; private set; }

        public bool ParkingBrake { get; set; } = true;
        /// <summary>Số đang chọn: 'L', 'D', 'N', 'R'.</summary>
        public char Gear { get; set; } = 'N';

        public bool TurnLeft { get; private set; }
        public bool TurnRight { get; private set; }
        public bool Hazard { get; private set; }
        public bool Beacon { get; private set; }
        public HeadlightMode Lights { get; private set; }

        /// <summary>Nhịp sáng của xi-nhan (chỉ có nghĩa khi đang bật xi-nhan / khẩn nguy).</summary>
        public bool BlinkOn { get; private set; }
        public bool Blinking => Powered && (TurnLeft || TurnRight || Hazard);

        /// <summary>Tăng mỗi lần đèn xi-nhan đổi nhịp (để phát tiếng tích tắc).</summary>
        public int BlinkEdges { get; private set; }

        public KeyTurnResult TurnKey()
        {
            switch (Key)
            {
                case KeyPosition.Off:
                    Key = KeyPosition.On;
                    GlowLeft = GlowSeconds;
                    RestartBlink();
                    return KeyTurnResult.SwitchedOn;
                case KeyPosition.Start:
                    return KeyTurnResult.Busy;
            }
            if (EngineRunning)
            {
                SwitchOff();
                return KeyTurnResult.SwitchedOff;
            }
            if (GlowLeft > 0f) return KeyTurnResult.WaitGlowPlug;
            Key = KeyPosition.Start;
            _crankLeft = CrankSeconds;
            return KeyTurnResult.Cranking;
        }

        /// <summary>Chìa về OFF ngay (tắt máy nếu đang chạy).</summary>
        public void SwitchOff()
        {
            Key = KeyPosition.Off;
            EngineRunning = false;
            GlowLeft = 0f;
            _crankLeft = 0f;
        }

        /// <summary>Về trạng thái lúc vào cảnh: chìa OFF, mọi công tắc tắt.</summary>
        public void Reset()
        {
            SwitchOff();
            TurnLeft = TurnRight = Hazard = Beacon = false;
            Lights = HeadlightMode.Off;
            BlinkOn = false;
        }

        public void ToggleTurnLeft()
        {
            TurnLeft = !TurnLeft;
            if (TurnLeft) TurnRight = false;
            RestartBlink();
        }

        public void ToggleTurnRight()
        {
            TurnRight = !TurnRight;
            if (TurnRight) TurnLeft = false;
            RestartBlink();
        }

        public void ToggleHazard()
        {
            Hazard = !Hazard;
            RestartBlink();
        }

        public void ToggleBeacon() => Beacon = !Beacon;

        public void CycleLights() => Lights = Lights == HeadlightMode.LowBeam ? HeadlightMode.Off : Lights + 1;

        private void RestartBlink()
        {
            _blinkTimer = 0f;
            var on = Blinking;
            if (on != BlinkOn) BlinkEdges++;
            BlinkOn = on;
        }

        public void Tick(float dt)
        {
            if (GlowLeft > 0f && !EngineRunning) GlowLeft = System.Math.Max(0f, GlowLeft - dt);
            if (Key == KeyPosition.Start)
            {
                _crankLeft -= dt;
                if (_crankLeft <= 0f)
                {
                    EngineRunning = true;
                    Key = KeyPosition.On;
                }
            }
            _beaconClock = BeaconOn ? _beaconClock + dt : 0f;
            if (!Blinking)
            {
                _blinkTimer = 0f;
                BlinkOn = false;
                return;
            }
            _blinkTimer += dt;
            while (_blinkTimer >= BlinkHalfPeriod)
            {
                _blinkTimer -= BlinkHalfPeriod;
                BlinkOn = !BlinkOn;
                BlinkEdges++;
            }
        }

        public bool IsOn(DashLamp lamp)
        {
            if (!Powered) return false;
            switch (lamp)
            {
                case DashLamp.CoolantTemp:
                case DashLamp.OilPressure:
                case DashLamp.Battery:
                case DashLamp.FuelLow:
                case DashLamp.WaterInFuel:
                case DashLamp.AirFilter:
                    return !EngineRunning;
                case DashLamp.ParkingBrake: return ParkingBrake;
                case DashLamp.GlowPlug: return GlowLeft > 0f && !EngineRunning;
                case DashLamp.Gear: return true;
                case DashLamp.TurnLeft: return BlinkOn && (TurnLeft || Hazard);
                case DashLamp.TurnRight: return BlinkOn && (TurnRight || Hazard);
                case DashLamp.Position: return Lights != HeadlightMode.Off;
                case DashLamp.LowBeam: return Lights == HeadlightMode.LowBeam;
                default: return false;
            }
        }

        // đèn ngoài xe
        public bool HeadlightsOn => Powered && Lights == HeadlightMode.LowBeam;
        public bool TailLightsOn => Powered && Lights != HeadlightMode.Off;
        public bool BeaconOn => Powered && Beacon;
        /// <summary>Đèn nhận biết đang ở nhịp sáng (<see cref="BeaconFlash"/>: 4 chớp + nghỉ, 1 giây / chu kỳ).</summary>
        public bool BeaconLit => BeaconOn && BeaconFlash.IsOn(_beaconClock);
        public bool LeftIndicatorOn => IsOn(DashLamp.TurnLeft);
        public bool RightIndicatorOn => IsOn(DashLamp.TurnRight);
    }
}
