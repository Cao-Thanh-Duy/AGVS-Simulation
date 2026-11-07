using AGVS.Scenarios;
using AGVS.Vehicles;
using NUnit.Framework;

namespace AGVS.Tests
{
    /// <summary>Logic cabin F4D + bài học T-02 (LRN-T02): đường đúng, từng tình huống sai, đề hỏng quay lại bước 4.</summary>
    public class F4DEngineStartLessonTests
    {
        private F4DCabinLogic _cabin;
        private F4DEngineStartLesson _lesson;
        private StepEngine Engine => _lesson.Engine;

        [SetUp]
        public void SetUp()
        {
            _cabin = new F4DCabinLogic { GlowSeconds = 3f, CrankToStartSeconds = 1f, CrankCooldownSeconds = 5f };
            _lesson = new F4DEngineStartLesson(_cabin);
        }

        private void Run(float seconds, float dt = 0.1f)
        {
            for (var t = 0f; t < seconds; t += dt) _lesson.Tick(dt);
        }

        private void DoFirstFourSteps()
        {
            Assert.That(Engine.Answer(1), Is.True, "cần đang ở D → trả lời Không");
            Assert.That(_cabin.TryDo(CabinAction.GearN));
            Assert.That(_cabin.TryDo(CabinAction.ParkingBrakeOn));
            Assert.That(_cabin.TryDo(CabinAction.MainSwitchOn));
            Assert.That(_cabin.TryDo(CabinAction.KeyOn));
            _lesson.Tick(0.01f);
        }

        [Test]
        public void Trang_thai_dau_la_so_D_phanh_nha_nguon_tat()
        {
            Assert.That(_cabin.Gear, Is.EqualTo(F4DGear.D));
            Assert.That(_cabin.ParkingBrake, Is.False);
            Assert.That(_cabin.MainSwitch, Is.False);
            Assert.That(_cabin.Key, Is.EqualTo(KeyPosition.Off));
            Assert.That(Engine.Current.Id, Is.EqualTo(F4DEngineStartLesson.StepLookGear));
            Assert.That(Engine.Steps.Count, Is.EqualTo(8));
        }

        [Test]
        public void Lam_dung_thu_tu_thi_qua_du_7_buoc_khong_loi()
        {
            DoFirstFourSteps();
            Assert.That(Engine.Current.Id, Is.EqualTo(F4DEngineStartLesson.StepGlow));
            Assert.That(_cabin.GlowLampOn, Is.True);
            Run(3.2f);
            Assert.That(Engine.Current.Id, Is.EqualTo(F4DEngineStartLesson.StepStart));
            Assert.That(_cabin.TryDo(CabinAction.KeyStartPress));
            Run(1.2f);
            Assert.That(_cabin.Engine, Is.EqualTo(EngineState.Running));
            Assert.That(_cabin.TryDo(CabinAction.KeyStartRelease));
            _lesson.Tick(0.01f);
            Assert.That(_cabin.Key, Is.EqualTo(KeyPosition.On));
            Assert.That(_cabin.OilAndChargeLampsOn, Is.False);
            Assert.That(Engine.Current.Id, Is.EqualTo(F4DEngineStartLesson.StepCheck));
            Assert.That(Engine.Answer(0), Is.True);
            Assert.That(Engine.Finished, Is.True);
            Assert.That(Engine.Mistakes, Is.Empty);
            Assert.That(Engine.Score, Is.EqualTo(100));
        }

        [Test]
        public void Bat_nguon_khi_chua_ve_N_bi_chan_va_ghi_loi()
        {
            Assert.That(_cabin.TryDo(CabinAction.MainSwitchOn), Is.False);
            Assert.That(_cabin.MainSwitch, Is.False);
            Assert.That(Engine.Mistakes.Count, Is.EqualTo(1));
            Assert.That(Engine.Current.Id, Is.EqualTo(F4DEngineStartLesson.StepLookGear));
        }

        [Test]
        public void Xoay_chia_khi_chua_bat_nguon_bi_chan()
        {
            _cabin.TryDo(CabinAction.GearN);
            _cabin.TryDo(CabinAction.ParkingBrakeOn);
            Assert.That(_cabin.TryDo(CabinAction.KeyOn), Is.False);
            StringAssert.Contains("nguồn chính", Engine.Mistakes[0].message);
        }

        [Test]
        public void De_khi_den_xong_con_sang_bi_chan()
        {
            DoFirstFourSteps();
            Assert.That(_cabin.TryDo(CabinAction.KeyStartPress), Is.False);
            StringAssert.Contains("đèn xông", Engine.Mistakes[0].message);
            Assert.That(_cabin.Engine, Is.EqualTo(EngineState.Off));
        }

        [Test]
        public void Tha_chia_khi_may_chua_no_ghi_loi_nhung_khong_lui_buoc()
        {
            DoFirstFourSteps();
            Run(3.2f);
            _cabin.TryDo(CabinAction.KeyStartPress);
            Run(0.3f);
            _cabin.TryDo(CabinAction.KeyStartRelease);
            Assert.That(_cabin.Engine, Is.EqualTo(EngineState.Off));
            Assert.That(Engine.Mistakes.Count, Is.EqualTo(1));
            Assert.That(Engine.Current.Id, Is.EqualTo(F4DEngineStartLesson.StepStart));
        }

        [Test]
        public void De_qua_30_giay_quay_lai_buoc_xoay_chia_va_phai_nghi()
        {
            DoFirstFourSteps();
            Run(3.2f);
            // giả lập máy không chịu nổ: thời gian cần để nổ rất dài
            _cabin.CrankToStartSeconds = 999f;
            _cabin.TryDo(CabinAction.KeyStartPress);
            Run(30.5f);
            Assert.That(_cabin.Key, Is.EqualTo(KeyPosition.Off));
            Assert.That(_cabin.CooldownRemaining, Is.GreaterThan(0f));
            Assert.That(Engine.Current.Id, Is.EqualTo(F4DEngineStartLesson.StepKeyOn));
            Assert.That(_cabin.TryDo(CabinAction.KeyOn), Is.False, "còn trong thời gian nghỉ");
            Run(5.1f);
            Assert.That(_cabin.TryDo(CabinAction.KeyOn), Is.True);
        }

        [Test]
        public void Tra_loi_sai_cau_hoi_ghi_loi_va_van_o_buoc_kiem_tra()
        {
            DoFirstFourSteps();
            Run(3.2f);
            _cabin.TryDo(CabinAction.KeyStartPress);
            Run(1.2f);
            _cabin.TryDo(CabinAction.KeyStartRelease);
            _lesson.Tick(0.01f);
            Assert.That(Engine.Answer(1), Is.False);
            Assert.That(Engine.Current.Id, Is.EqualTo(F4DEngineStartLesson.StepCheck));
            Assert.That(Engine.Score, Is.EqualTo(95));
        }

        [Test]
        public void Ban_ghi_phien_co_du_buoc_va_outcome_completed()
        {
            DoFirstFourSteps();
            Run(3.2f);
            _cabin.TryDo(CabinAction.KeyStartPress);
            Run(1.2f);
            _cabin.TryDo(CabinAction.KeyStartRelease);
            _lesson.Tick(0.01f);
            Engine.Answer(0);
            var r = LearnSessionRecord.From(Engine, F4DEngineStartLesson.ScenarioCode, System.DateTime.UtcNow);
            Assert.That(r.mode, Is.EqualTo("LEARN"));
            Assert.That(r.outcome, Is.EqualTo("COMPLETED"));
            Assert.That(r.steps.Count, Is.EqualTo(8));
            Assert.That(r.scenarioCode, Is.EqualTo("T-02"));
            Assert.That(System.Guid.TryParse(r.sessionId, out _), Is.True);
        }
    }
}
