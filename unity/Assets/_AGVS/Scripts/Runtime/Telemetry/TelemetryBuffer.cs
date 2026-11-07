using System;
using System.Collections.Generic;

namespace AGVS.Telemetry
{
    /// <summary>Một mẫu — khớp TelemetrySample của Backend (PostgreSQL jsonb, bảng telemetry của phiên tập).</summary>
    [Serializable]
    public struct TelemetrySample
    {
        /// <summary>Giây kể từ lúc bắt đầu lượt tập.</summary>
        public double t;
        /// <summary>Toạ độ sân đỗ (mét): x = Unity X, z = Unity Z.</summary>
        public double x;
        public double z;
        /// <summary>Hướng xe, độ (0–360, 0 = +Z).</summary>
        public double heading;
        public double speedKmh;

        public TelemetrySample(double t, double x, double z, double heading, double speedKmh)
        {
            this.t = t;
            this.x = x;
            this.z = z;
            this.heading = heading;
            this.speedKmh = speedKmh;
        }
    }

    /// <summary>Lô gửi lên POST /sessions/{id}/telemetry. sequence tăng dần → Backend bỏ qua lô gửi trùng.</summary>
    [Serializable]
    public sealed class TelemetryBatch
    {
        public string sessionId;
        public int sequence;
        public TelemetrySample[] samples;
    }

    /// <summary>
    /// Gom mẫu telemetry thành lô theo kích thước cố định (C# thuần, không phụ thuộc Unity → test EditMode được).
    /// Lô chưa gửi được (mất mạng) giữ lại ở hàng đợi để gửi bù khi kết thúc lượt tập.
    /// </summary>
    public sealed class TelemetryBuffer
    {
        private readonly int _batchSize;
        private readonly List<TelemetrySample> _current;
        private readonly Queue<TelemetryBatch> _pending = new();
        private int _nextSequence;

        public TelemetryBuffer(string sessionId, int batchSize)
        {
            if (batchSize < 1) throw new ArgumentOutOfRangeException(nameof(batchSize), "batchSize phải ≥ 1");
            SessionId = sessionId;
            _batchSize = batchSize;
            _current = new List<TelemetrySample>(batchSize);
        }

        public string SessionId { get; }

        /// <summary>Số lô đã đóng nhưng chưa được lấy đi gửi.</summary>
        public int PendingCount => _pending.Count;

        /// <summary>Thêm một mẫu; đủ batchSize thì đóng lô vào hàng đợi.</summary>
        public void Add(TelemetrySample sample)
        {
            _current.Add(sample);
            if (_current.Count >= _batchSize) CloseBatch();
        }

        /// <summary>Đóng phần còn dở (gọi khi kết thúc lượt tập).</summary>
        public void Flush()
        {
            if (_current.Count > 0) CloseBatch();
        }

        public bool TryDequeue(out TelemetryBatch batch) => _pending.TryDequeue(out batch);

        /// <summary>Gửi thất bại → đưa lô về lại hàng đợi (giữ nguyên sequence).</summary>
        public void Requeue(TelemetryBatch batch) => _pending.Enqueue(batch);

        private void CloseBatch()
        {
            _pending.Enqueue(new TelemetryBatch
            {
                sessionId = SessionId,
                sequence = _nextSequence++,
                samples = _current.ToArray(),
            });
            _current.Clear();
        }
    }
}
