using AGVS.Vehicles;

namespace AGVS.Scenarios
{
    /// <summary>
    /// Bài học LEARN của kịch bản T-02 "Khởi động động cơ" (SRS Table 26; M-095 §3.1, tr. 3-1 – 3-2): 8 bước (quan sát cần số + 7 bước quy trình) + luật
    /// thao tác sai. Chế độ học chặn thao tác sai và giải thích (BR-29, MSG-12); lỗi vẫn bị trừ điểm theo mức độ (mọi lượt đều chấm).
    /// Trạng thái đầu: cần số D, phanh tay nhả, nguồn chính tắt, chìa OFF.
    /// </summary>
    public sealed class F4DEngineStartLesson
    {
        public const string ScenarioCode = "T-02";
        public const string Title = "Khởi động động cơ";
        private const string Src = "M-095 §3.1, tr. 3-1";
        private const string Src2 = "M-095 §3.1, tr. 3-1 – 3-2";

        public const string GearLever = "Interior_GearLever", HandBrake = "Interior_HandBrake_Lever", MainSwitch = "Dash_MainSwitch",
            Key = "Interior_Key", LampN = "Dash_Gear_N", LampPark = "Dash_Warn_ParkingBrake", LampOil = "Dash_Warn_OilPressure",
            LampBattery = "Dash_Warn_Battery", LampGlow = "Dash_Icon_01", Lcd = "Dash_LCD_Screen", TempNeedle = "Dash_TempGauge_Needle",
            FuelNeedle = "Dash_FuelGauge_Needle";

        /// <summary>Mắt người học nghiêng sang phải, cúi xuống để nhìn chìa khoá qua khe vô-lăng (toạ độ local của xe).</summary>
        private static readonly UnityEngine.Vector3 KeyEye = new(-0.03f, 1.38f, -0.56f);

        public const string StepLookGear = "look-gear", StepGear = "gear-n", StepBrake = "parking-brake", StepPower = "main-switch", StepKeyOn = "key-on",
            StepGlow = "wait-glow", StepStart = "start", StepCheck = "check";

        public F4DCabinLogic Cabin { get; }
        public StepEngine Engine { get; }

        /// <summary>Lời nhắn giải thích cuối cùng (đề hỏng, thả chìa sớm) để UI hiện thành toast.</summary>
        public event System.Action<string> Explained;

        public F4DEngineStartLesson(F4DCabinLogic cabin)
        {
            Cabin = cabin;
            Engine = new StepEngine(new[]
            {
                // mới vào: người học phải tự nhìn cần số trước khi làm gì (đọc chữ R/N/D trên đế cần)
                new LearnStep(StepLookGear, "Quan sát cần số", Src, new string[0], new[] { GearLever }, () => false,
                    () => "Nhìn chữ R · N · D trên đế cần số",
                    new LearnQuestion("Cần số đang ở N không?", new[] { "Có, đang ở N", "Không, chưa ở N" },
                        () => cabin.Gear == F4DGear.N ? 0 : 1,
                        () => $"Nhìn lại đế cần số: cần đang ở {cabin.Gear}. Trước khi khởi động, cần số phải ở N.")
                ).Focus(GearLever, new UnityEngine.Vector3(-0.2f, 1.45f, -0.66f), 40f),
                new LearnStep(StepGear, "Đưa cần số về N", Src, new[] { GearLever }, new[] { LampN },
                    () => cabin.Gear == F4DGear.N).Focus(GearLever, new UnityEngine.Vector3(-0.2f, 1.45f, -0.66f), 40f),
                new LearnStep(StepBrake, "Kéo phanh tay", Src, new[] { HandBrake }, new[] { LampPark },
                    () => cabin.ParkingBrake),
                new LearnStep(StepPower, "Bật công tắc nguồn chính", Src, new[] { MainSwitch }, new[] { FuelNeedle, Lcd },
                    () => cabin.MainSwitch),
                new LearnStep(StepKeyOn, "Xoay chìa khoá ¼ vòng sang ON", Src, new[] { Key }, new[] { LampOil, LampBattery, LampPark, LampGlow },
                    () => cabin.Key != KeyPosition.Off && cabin.MainSwitch,
                    () => cabin.CooldownRemaining > 0f ? $"Đề hỏng: chờ {System.Math.Ceiling(cabin.CooldownRemaining):0} giây trước khi khởi động lại" : null)
                    .Focus(Key, KeyEye, 42f),
                new LearnStep(StepGlow, "Chờ đèn xông tắt", Src, new string[0], new[] { LampGlow },
                    () => cabin.Powered && !cabin.GlowLampOn,
                    () => cabin.GlowLampOn ? $"Đèn xông đang sáng · còn {System.Math.Ceiling(cabin.GlowRemaining):0} giây (thực tế 5–10 giây)" : null),
                new LearnStep(StepStart, "Xoay chìa sang START, giữ đến khi máy nổ (không quá 30 giây)", Src2, new[] { Key }, new[] { Lcd },
                    () => cabin.Engine == EngineState.Running && cabin.Key == KeyPosition.On,
                    () => cabin.Key == KeyPosition.Start ? $"Đang đề {cabin.CrankElapsed:0.0} / 30 giây" :
                        cabin.Engine == EngineState.Running ? "Máy đã nổ — thả tay, chìa tự về ON" : "Giữ chuột trái (hoặc E) trên chìa khoá")
                    .Focus(Key, KeyEye, 42f),
                new LearnStep(StepCheck, "Kiểm tra đèn báo và đồng hồ", "M-095 §2.4 (tr. 2-8 – 2-10); §3.1",
                    new string[0], new[] { LampOil, LampBattery, TempNeedle, Lcd }, () => false,
                    () => "Đèn áp suất nhớt và sạc đã tắt, kim nhiệt độ lên, vòng tua khoảng 800 v/ph",
                    new LearnQuestion("Xe có vận hành được không?", new[] { "Có — đèn báo bình thường", "Không" }, () => 0,
                        () => "Đèn áp suất nhớt và sạc đã tắt sau khi nổ máy, kim nhiệt độ lên dần: xe vận hành được. " +
                              "Nếu đèn nhớt còn sáng thì phải tắt máy và báo kỹ thuật.")
                ).Focus(Lcd, new UnityEngine.Vector3(-0.12f, 1.42f, -0.62f), 24f),
            });

            cabin.Guard = GuardAction;
            cabin.Rejected += (_, reason) => Engine.Mistake(reason);
            cabin.OverCranked += () =>
            {
                const string msg = "Đề quá 30 giây. Xoay chìa về OFF, chờ ít nhất 20 giây rồi mới khởi động lại (bài học rút gọn còn 5 giây).";
                Engine.Mistake(msg);
                Engine.RewindTo(StepKeyOn);
                Explained?.Invoke(msg);
            };
            cabin.CrankAborted += () =>
            {
                const string msg = "Thả chìa khi máy chưa nổ. Giữ chìa ở START đến khi động cơ nổ rồi mới thả tay.";
                Engine.Mistake(msg);
                Explained?.Invoke(msg);
            };
        }

        /// <summary>Luật của bài học: thao tác sai thứ tự bị chặn kèm lời giải thích (MSG-12).</summary>
        private string GuardAction(CabinAction a)
        {
            var step = Engine.Current?.Id;
            var gearAndBrakeReady = Cabin.Gear == F4DGear.N && Cabin.ParkingBrake;
            switch (a)
            {
                case CabinAction.GearR:
                case CabinAction.GearD:
                    return step == StepGear ? "Khởi động phải để cần số ở N." : "Giữ cần số ở N trong khi khởi động động cơ.";
                case CabinAction.GearN:
                    return null;
                case CabinAction.ParkingBrakeOff:
                    return "Giữ phanh tay gài trong khi khởi động động cơ.";
                case CabinAction.ParkingBrakeOn:
                    return null;
                case CabinAction.MainSwitchOn:
                    return gearAndBrakeReady ? null : "Đưa cần số về N và kéo phanh tay trước khi bật nguồn.";
                case CabinAction.MainSwitchOff:
                    return "Không tắt nguồn chính khi đang khởi động.";
                case CabinAction.KeyOn:
                    if (!gearAndBrakeReady) return "Đưa cần số về N và kéo phanh tay trước khi xoay chìa.";
                    if (!Cabin.MainSwitch) return "Bật công tắc nguồn chính trước khi xoay chìa khoá.";
                    if (Cabin.CooldownRemaining > 0f) return "Vừa đề hỏng: chờ hết thời gian nghỉ rồi mới xoay chìa.";
                    return null;
                case CabinAction.KeyStartPress:
                    if (Cabin.Engine == EngineState.Running) return "Động cơ đang chạy — không đề tiếp (hỏng mô-tơ đề).";
                    if (Cabin.GlowLampOn) return "Chờ đèn xông tắt rồi mới xoay chìa sang START.";
                    return null;
                case CabinAction.KeyOff:
                    return step == StepCheck || Cabin.Engine == EngineState.Running ? "Không tắt máy — bước tiếp theo là kiểm tra đèn báo." : null;
                default:
                    return null;
            }
        }

        public void Tick(float dt)
        {
            Cabin.Tick(dt);
            Engine.Tick(dt);
        }
    }
}
