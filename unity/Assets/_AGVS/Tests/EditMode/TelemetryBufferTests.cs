using AGVS.Telemetry;
using NUnit.Framework;

namespace AGVS.Tests
{
    public class TelemetryBufferTests
    {
        private static TelemetrySample Sample(double t) => new(t, 1, 2, 90, 3.2);

        [Test]
        public void Du_batchSize_thi_dong_lo_voi_sequence_tang_dan()
        {
            var buffer = new TelemetryBuffer("ses-1", batchSize: 2);
            for (var i = 0; i < 5; i++) buffer.Add(Sample(i));

            Assert.That(buffer.PendingCount, Is.EqualTo(2), "5 mẫu / lô 2 → 2 lô đầy, 1 mẫu còn dở");
            Assert.That(buffer.TryDequeue(out var first), Is.True);
            Assert.That(first.sequence, Is.EqualTo(0));
            Assert.That(first.samples.Length, Is.EqualTo(2));
            Assert.That(first.sessionId, Is.EqualTo("ses-1"));
            Assert.That(buffer.TryDequeue(out var second), Is.True);
            Assert.That(second.sequence, Is.EqualTo(1));
        }

        [Test]
        public void Flush_dong_phan_con_do()
        {
            var buffer = new TelemetryBuffer("ses-1", batchSize: 10);
            buffer.Add(Sample(0));
            buffer.Add(Sample(1));

            buffer.Flush();

            Assert.That(buffer.TryDequeue(out var batch), Is.True);
            Assert.That(batch.samples.Length, Is.EqualTo(2));
        }

        [Test]
        public void Requeue_giu_nguyen_sequence_de_backend_bo_qua_lo_trung()
        {
            var buffer = new TelemetryBuffer("ses-1", batchSize: 1);
            buffer.Add(Sample(0));
            buffer.TryDequeue(out var batch);

            buffer.Requeue(batch);

            Assert.That(buffer.TryDequeue(out var again), Is.True);
            Assert.That(again.sequence, Is.EqualTo(batch.sequence));
        }

        [Test]
        public void BatchSize_nho_hon_1_bao_loi()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => _ = new TelemetryBuffer("ses-1", 0));
        }
    }
}
