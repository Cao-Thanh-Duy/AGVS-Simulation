using AGVS.Scenarios;
using NUnit.Framework;

namespace AGVS.Tests
{
    public class StepEngineScoringTests
    {
        private static StepEngine NewEngine() => new(new LearnStep[0]);

        [Test]
        public void Diem_tru_theo_muc_do_tung_loi()
        {
            var engine = NewEngine();
            engine.Mistake("nhẹ");
            engine.Mistake("nặng", MistakeSeverity.Major);

            Assert.That(engine.Score, Is.EqualTo(100 - 5 - 10));
        }

        [Test]
        public void Diem_khong_am()
        {
            var engine = NewEngine();
            for (var i = 0; i < 10; i++) engine.Mistake("nghiêm trọng", MistakeSeverity.Critical);

            Assert.That(engine.Score, Is.EqualTo(0));
        }

        [Test]
        public void Loi_nghiem_trong_lam_luot_tap_khong_dat_du_diem_van_tren_nguong()
        {
            var engine = NewEngine();
            Assert.That(engine.Finished, Is.True, "không có bước nào → đã xong");
            Assert.That(engine.Passed, Is.True);

            engine.Mistake("an toàn", MistakeSeverity.Critical);

            Assert.That(engine.Score, Is.GreaterThanOrEqualTo(StepEngine.PassScore - 5));
            Assert.That(engine.Passed, Is.False);
        }
    }
}
