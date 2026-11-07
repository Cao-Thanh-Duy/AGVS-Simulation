using UnityEngine;

namespace AGVS.Vehicles
{
    /// <summary>Khớp enum VehicleKind của Backend: F16D = TowbarTug, F4D = BaggageTractor.</summary>
    public enum VehicleKind
    {
        TowbarTug,
        BaggageTractor,
    }

    /// <summary>
    /// Thông tin xe mà kịch bản, HUD và telemetry cần đọc — mọi bộ điều khiển xe (F16D, F4D) phải cài interface này
    /// để module khác không phụ thuộc vào class xe cụ thể.
    /// </summary>
    public interface IDrivableVehicle
    {
        VehicleKind Kind { get; }
        float SpeedKmh { get; }
        Vector3 Position { get; }
        /// <summary>Độ, 0–360, 0 = hướng +Z.</summary>
        float HeadingDegrees { get; }
        bool IsParkingBrakeOn { get; }
    }
}
