using System.Collections.Generic;
using AGVS.Scenarios.Apron;
using UnityEngine;

namespace AGVS.Editor.Apron
{
    /// <summary>
    /// Bố cục "Sân đỗ TSN – nhà ga quốc nội T1", đo theo OpenStreetMap (AGVS_Material/Map_TSN/T1_DoiChieu_ThucTe.md): 6 stand
    /// có ống lồng 17–22 cách nhau 64–88 m, stand xa 23–24, hàng 29–32 bên kia đường lăn, đường công vụ sát nhà ga đi dưới
    /// ống lồng + đường công vụ sau đuôi, đường lăn cách mặt nhà ga 150 m. Toạ độ OSM quy đổi: x = 300 − bắc, z = 330 + đông,
    /// mặt nhà ga nắn thẳng. Chỗ OSM không có (bãi GSE, chỗ cắt X1, khu hành lý) vẫn là bố cục mô phỏng phục vụ kịch bản.
    /// </summary>
    internal static class ApronLayoutDefaults
    {
        // mặt bằng (m): nhà ga z = 330; đường sát nhà ga z = 322; mũi tàu z = 300; đuôi z ≈ 262; đường công vụ z = 235;
        // đường lăn sân đỗ z = 180; bãi GSE z 95–155; đường lăn chính z = 40; đường CHC 25L xa z = -320
        private const float NoseZ = 300f, HeadZ = 322f, ServiceZ = 235f, TaxilaneZ = 180f, TaxiwayZ = 40f, RunwayZ = -320f;
        private const float RemoteNoseZ = 100f, EastRoadX = 592f, BaggageRoadX = 632f, CrossingX = 45f;
        private static readonly float[] ContactX = { 65f, 153f, 217f, 294f, 370f, 442f }; // stand 17–22

        public static void Fill(ApronLayout l)
        {
            l.displayName = "Sân đỗ TSN – nhà ga quốc nội T1";
            l.notes = "Vẽ lại 02/11/2026 theo OpenStreetMap, xem AGVS_Material/Map_TSN/T1_DoiChieu_ThucTe.md. " +
                      "Tốc độ: đường công vụ sát T1 20 km/h (M-095 tr. 5-8: 20–25), ERA 5 km/h, bãi GSE 10 km/h (prototype), " +
                      "khu hành lý 5 km/h. Điểm chờ 7,5 m trước mũi (M-096 §8.2.2). Chưa đối chiếu AIP AD 2 VVTS.";
            l.layoutVersion = CurrentVersion;
            l.parkingRows = DefaultParking();
            l.terminalFrontZ = 330f;
            l.props = DefaultProps();
            l.waitPointDistance = 7.5f;
            l.eraSpeedKmh = 5f;
            l.aircraft = new List<AircraftSpec> { new() };

            l.stands = new List<StandDef>();
            for (var i = 0; i < ContactX.Length; i++)
                l.stands.Add(new StandDef
                {
                    id = (17 + i).ToString(),
                    nose = new Vector2(ContactX[i], NoseZ),
                    headingDeg = 0f,
                    contact = true,
                    occupied = i != 3, // stand 20 để trống: kịch bản nối towbar / đẩy tàu tự đặt tàu bay
                });
            for (var i = 0; i < 2; i++)
                l.stands.Add(new StandDef { id = (23 + i).ToString(), nose = new Vector2(517f + i * 45f, NoseZ), headingDeg = 0f, occupied = true });
            for (var i = 0; i < 4; i++)
                l.stands.Add(new StandDef { id = (29 + i).ToString(), nose = new Vector2(150f + i * 72f, RemoteNoseZ), headingDeg = 180f, occupied = i % 2 == 0 });

            l.roads = new List<RoadDef>
            {
                new() { id = "SVC-1", kind = RoadKind.ServiceRoad, width = 12f, lanes = 2, speedLimitKmh = 20f,
                    points = new List<Vector2> { new(-35f, ServiceZ), new(BaggageRoadX, ServiceZ) } },
                new() { id = "SVC-C1", kind = RoadKind.Connector, width = 10f, lanes = 2, speedLimitKmh = 20f,
                    points = new List<Vector2> { new(CrossingX, ServiceZ), new(CrossingX, 155f) } },
                new() { id = "SVC-2", kind = RoadKind.ServiceRoad, width = 10f, lanes = 2, speedLimitKmh = 20f,
                    points = new List<Vector2> { new(BaggageRoadX, ServiceZ), new(BaggageRoadX, 290f) } },
                // đường sát nhà ga, chạy dưới ống lồng (M-095 §5.1 k: biển giới hạn chiều cao)
                new() { id = "SVC-3", kind = RoadKind.ServiceRoad, width = 8f, lanes = 2, speedLimitKmh = 20f,
                    points = new List<Vector2> { new(-25f, ServiceZ), new(-25f, HeadZ), new(EastRoadX, HeadZ), new(EastRoadX, ServiceZ) } },
                new() { id = "TL-A", kind = RoadKind.Taxilane, width = 23f, lanes = 1, speedLimitKmh = 0f, vehicles = VehicleMask.None,
                    points = new List<Vector2> { new(-60f, TaxilaneZ), new(690f, TaxilaneZ) } },
                new() { id = "TWY-P", kind = RoadKind.Taxiway, width = 23f, lanes = 1, speedLimitKmh = 0f, vehicles = VehicleMask.None,
                    points = new List<Vector2> { new(-400f, TaxiwayZ), new(900f, TaxiwayZ) } },
                new() { id = "TWY-L1", kind = RoadKind.Taxiway, width = 23f, lanes = 1, speedLimitKmh = 0f, vehicles = VehicleMask.None,
                    points = new List<Vector2> { new(660f, TaxilaneZ), new(700f, TaxiwayZ) } },
                new() { id = "TWY-L2", kind = RoadKind.Taxiway, width = 23f, lanes = 1, speedLimitKmh = 0f, vehicles = VehicleMask.None,
                    points = new List<Vector2> { new(300f, TaxiwayZ), new(300f, RunwayZ) } },
                new() { id = "RWY-25L", kind = RoadKind.Runway, width = 45f, lanes = 1, speedLimitKmh = 0f, vehicles = VehicleMask.None,
                    points = new List<Vector2> { new(-1200f, RunwayZ), new(1850f, RunwayZ) } },
            };

            l.areas = new List<AreaDef>
            {
                new() { id = "APRON-T1", kind = AreaKind.ApronConcrete, speedLimitKmh = 5f,
                    polygon = Box(-40f, 161f, 645f, 330f) },
                new() { id = "APRON-R2", kind = AreaKind.ApronConcrete, speedLimitKmh = 5f,
                    polygon = Box(120f, 52f, 420f, 161f) },
                new() { id = "GSE-1", kind = AreaKind.GsePark, speedLimitKmh = 10f,
                    polygon = Box(-5f, 95f, 115f, 155f) },
                new() { id = "BAG-1", kind = AreaKind.Baggage, speedLimitKmh = 5f, vehicles = VehicleMask.F4D,
                    polygon = Box(600f, 290f, 665f, 330f) },
            };

            l.crossings = new List<CrossingDef>
            {
                new() { id = "X1", center = new Vector2(CrossingX, TaxilaneZ), headingDeg = 180f, stopOffset = 17f, width = 10f },
            };

            l.points = new List<PointDef>();
            for (var i = 0; i < 4; i++)
                l.points.Add(new PointDef { id = $"SP-GSE-{i + 1:00}", kind = MarkerKind.Spawn, position = new Vector2(1f + 4.5f * (i + 0.5f), 101f), headingDeg = 0f });
            l.points.Add(new PointDef { id = "SP-SVC-W", kind = MarkerKind.Spawn, position = new Vector2(0f, ServiceZ - 3f), headingDeg = 90f });
            l.points.Add(new PointDef { id = "STOP-BAG-1", kind = MarkerKind.Stop, position = new Vector2(622f, 300f), headingDeg = 0f });

            var pbStand = new Vector2(ContactX[3], NoseZ); // stand 20
            l.routes = new List<RouteDef>
            {
                new() { id = "RT-SVC-OUT", description = "Bãi GSE → qua chỗ cắt X1 → đường công vụ → khu hành lý", corridorWidth = 10f,
                    points = new List<Vector2> { new(CrossingX, 150f), new(CrossingX, ServiceZ - 3f), new(BaggageRoadX - 10f, ServiceZ - 3f), new(BaggageRoadX - 3f, 290f) } },
                new() { id = "RT-SVC-IN", description = "Khu hành lý → đường công vụ → qua X1 → bãi GSE", corridorWidth = 10f,
                    points = new List<Vector2> { new(BaggageRoadX + 3f, 290f), new(BaggageRoadX - 6f, ServiceZ + 3f), new(CrossingX + 3f, ServiceZ + 3f), new(CrossingX + 3f, 150f) } },
                new() { id = "RT-HEAD", description = "Đường công vụ sát nhà ga, đi dưới ống lồng", corridorWidth = 8f,
                    points = new List<Vector2> { new(-27f, ServiceZ + 8f), new(-27f, HeadZ - 2f), new(EastRoadX - 2f, HeadZ - 2f), new(EastRoadX - 2f, ServiceZ + 8f) } },
                new() { id = "PB-01", description = "Đẩy A320 ở stand 20 lùi ra đường lăn TL-A, mũi quay về phía đông", corridorWidth = 4f,
                    points = new List<Vector2> { pbStand - new Vector2(0f, 5.07f), new(pbStand.x, ServiceZ + 15f), new(pbStand.x + 6f, TaxilaneZ + 11f),
                        new(pbStand.x + 30f, TaxilaneZ + 1f), new(pbStand.x + 70f, TaxilaneZ) } },
            };
            l.signs = DefaultSigns(l);
            l.serviceVehicles = DefaultVehicles(l);
        }

        public const int CurrentVersion = 5;

        /// <summary>
        /// Nâng asset cũ lên phiên bản hiện tại. v5 vẽ lại toàn bộ theo số liệu T1 thực tế nên ghi đè asset: số stand và toạ độ đổi hết.
        /// </summary>
        public static bool Upgrade(ApronLayout l)
        {
            if (l.layoutVersion >= CurrentVersion) return false;
            Fill(l);
            return true;
        }

        // Xe nền: bãi GSE-A ô 6–10 (ô 1–4 để trống cho điểm xuất phát xe của học viên), GSE-B, quanh stand đang đỗ, khu hành lý.
        private static List<ServiceVehicleDef> DefaultVehicles(ApronLayout l)
        {
            var list = new List<ServiceVehicleDef>();
            void Add(string id, ServiceVehicleKind k, float x, float z, float heading) =>
                list.Add(new ServiceVehicleDef { id = id, kind = k, position = new Vector2(x, z), headingDeg = heading });
            float BayA(int i) => 1f + 4.5f * (i + 0.5f);    // tâm ô thứ i (0 = đầu) của dãy GSE-A
            float BayB(int i) => 60f + 5f * (i + 0.5f);     // dãy GSE-B
            Add("F4D-1", ServiceVehicleKind.F4D, BayA(5), 101f, 0f);
            Add("F4D-2", ServiceVehicleKind.F4D, BayA(6), 101f, 0f);
            Add("GPU-1", ServiceVehicleKind.Gpu, BayA(7), 101f, 0f);
            Add("GPU-2", ServiceVehicleKind.Gpu, BayA(8), 101f, 0f);
            Add("GPU-3", ServiceVehicleKind.Gpu, BayA(9), 101f, 0f);
            Add("FUEL-1", ServiceVehicleKind.FuelTruck, BayB(0), 103f, 0f);
            Add("STAIRS-1", ServiceVehicleKind.PassengerStairs, BayB(1), 103f, 0f);
            Add("ULD-1", ServiceVehicleKind.UldLoader, BayB(2), 103f, 0f);
            Add("BELT-1", ServiceVehicleKind.BeltLoader, BayB(3), 103f, 0f);
            for (var i = 0; i < 3; i++) Add($"DOLLY-{i + 1}", ServiceVehicleKind.Dolly, BayB(4), 98.5f + i * 3.6f, 0f);
            Add("TOW-1", ServiceVehicleKind.Towbar, BayB(5), 103f, 0f);

            foreach (var s in l.stands)
            {
                if (!s.occupied || s.headingDeg != 0f) continue;
                var (x, z) = (s.nose.x, s.nose.y);
                // khoang hàng sau + GPU cạnh mũi: mọi stand; đỗ xa thêm xe thang ở cửa trái, stand ống lồng thêm xe tra nhiên liệu
                Add($"GPU-S{s.id}", ServiceVehicleKind.Gpu, x + 3.5f, z - 4.5f, 270f);
                Add($"BELT-S{s.id}", ServiceVehicleKind.BeltLoader, x + 5.5f, z - 22f, 270f);
                if (s.contact) Add($"FUEL-S{s.id}", ServiceVehicleKind.FuelTruck, x + 8f, z - 17f, 0f);
                else
                {
                    Add($"STAIRS-S{s.id}", ServiceVehicleKind.PassengerStairs, x - 5.2f, z - 9.5f, 90f);
                    Add($"ULD-S{s.id}", ServiceVehicleKind.UldLoader, x - 5.8f, z - 22f, 90f);
                }
            }
            // khu hành lý
            Add("BUS-1", ServiceVehicleKind.ApronBus, 650f, 312f, 90f);
            Add("BUS-2", ServiceVehicleKind.ApronBus, 540f, 245f, 90f);
            Add("BELT-BAG", ServiceVehicleKind.BeltLoader, 620f, 318f, 90f);
            return list;
        }

        // Biển đặt bên phải hướng đi của người đọc, cách mép đường ~1,5 m. headingDeg = hướng người đọc đi tới (0 = +Z, 90 = +X).
        // Chữ trên biển: tiếng Việt kèm tiếng Anh (danh sách chờ Duy duyệt) — sửa ở ApronSignAtlas.Draw.
        private static List<SignDef> DefaultSigns(ApronLayout l)
        {
            var list = new List<SignDef>();
            void Add(string id, SignKind kind, string value, float x, float z, float heading, float wallHeight = 0f, float size = 0f) =>
                list.Add(new SignDef { id = id, kind = kind, value = value, position = new Vector2(x, z), headingDeg = heading, wallHeight = wallHeight, size = size });

            // tốc độ: đường công vụ z=235 (mép nam 229, mép bắc 241) — chiều đông bên nam, chiều tây bên bắc
            const float south = ServiceZ - 7.6f, north = ServiceZ + 7.6f;
            foreach (var x in new[] { 20f, 170f, 330f, 480f }) Add($"SPD20-E-{x:0}", SignKind.Speed, "20", x, south, 90f);
            foreach (var x in new[] { 102f, 237f, 372f, 520f }) Add($"SPD20-W-{x:0}", SignKind.Speed, "20", x, north, 270f);
            Add("SPD25-F16D", SignKind.Speed, "25", -8f, south, 90f);       // F16D khi không kéo tàu bay
            Add("SPD10-GSE", SignKind.Speed, "10", CrossingX - 6.5f, 159f, 180f);       // vào bãi GSE theo đường nối
            Add("SPD5-BAG", SignKind.Speed, "5", BaggageRoadX + 6.5f, 275f, 0f);        // vào khu hành lý

            // chỗ cắt X1: hai phía, vạch dừng cách tâm 17 m, biển bên phải
            Add("STOP-X1-S", SignKind.Stop, null, CrossingX + 7.5f, 161.5f, 0f);
            Add("GIVE-X1-S", SignKind.GiveWay, null, CrossingX + 7.5f, 157.5f, 0f);
            Add("STOP-X1-N", SignKind.Stop, null, CrossingX - 7.5f, 198.5f, 180f);
            Add("GIVE-X1-N", SignKind.GiveWay, null, CrossingX - 7.5f, 202.5f, 180f);

            // số stand: stand ống lồng có cột sau đuôi + biển trên tường nhà ga; stand xa có 2 cột (sau đuôi và trước mũi)
            foreach (var s in l.stands)
            {
                var near = s.headingDeg == 0f;
                Add($"STAND-{s.id}", SignKind.StandNumber, s.id, s.nose.x, near ? north : s.nose.y + 58f, near ? 0f : 180f);
                if (s.contact) Add($"STAND-{s.id}-W", SignKind.StandNumber, s.id, s.nose.x, l.terminalFrontZ - 0.1f, 0f, wallHeight: 6.5f);
                else Add($"STAND-{s.id}-N", SignKind.StandNumber, s.id, s.nose.x + 6f, s.nose.y + (near ? 8f : -8f), near ? 180f : 0f);
            }

            // đường sát nhà ga: giới hạn chiều cao dưới ống lồng (M-095 §5.1 k) + tốc độ
            Add("HEIGHT-W", SignKind.HeightLimit, "4.5", -12f, HeadZ - 5.6f, 90f);
            Add("HEIGHT-E", SignKind.HeightLimit, "4.5", EastRoadX - 17f, HeadZ + 5.6f, 270f);
            Add("SPD20-HW", SignKind.Speed, "20", 3f, HeadZ - 5.6f, 90f);
            Add("SPD20-HE", SignKind.Speed, "20", EastRoadX - 32f, HeadZ + 5.6f, 270f);

            // cảnh báo
            Add("JET-18", SignKind.JetBlast, null, 185f, north, 270f);
            Add("JET-19", SignKind.JetBlast, null, 255f, north, 270f);
            Add("RESTR-TL", SignKind.Restricted, null, CrossingX + 14f, 193f, 0f);
            Add("RESTR-TWY", SignKind.Restricted, null, 200f, 53.5f, 180f);
            Add("SAFE-GSE-1", SignKind.SafetyZone, null, 15f, 157f, 180f);
            Add("SAFE-GSE-2", SignKind.SafetyZone, null, 95f, 157f, 180f);
            Add("NOENT-RWY", SignKind.NoEntry, null, 313.5f, 53.5f, 180f);

            // chỉ hướng
            Add("DIR-GSE", SignKind.DirGse, null, CrossingX - 12f, south, 90f);
            Add("DIR-BAG", SignKind.DirBaggage, null, 575f, south, 90f);
            Add("DIR-EXIT", SignKind.DirExit, null, 15f, north, 270f);
            return list;
        }

        private static List<PropDef> DefaultProps() => new()
        {
            // cọc tiêu ngang đường nối ở hai vạch dừng của X1 (đường rộng 10 m)
            new() { id = "CONE-X1-S", kind = PropKind.ConeSmall, position = new Vector2(41f, 162f), headingDeg = 90f, count = 3, spacing = 4f },
            new() { id = "CONE-X1-N", kind = PropKind.ConeSmall, position = new Vector2(41f, 198f), headingDeg = 90f, count = 3, spacing = 4f },
            // rào thép chắn mép bắc bãi GSE (chừa lối nối)
            new() { id = "BAR-GSE-W", kind = PropKind.SteelBarrier, position = new Vector2(-3f, 156.5f), headingDeg = 90f, count = 12, spacing = 3.7f },
            new() { id = "BAR-GSE-E", kind = PropKind.SteelBarrier, position = new Vector2(53f, 156.5f), headingDeg = 90f, count = 16, spacing = 3.7f },
            // cổng khu hành lý: nón có đèn + pallet hàng
            new() { id = "CONE-BAG", kind = PropKind.ConeBucket, position = new Vector2(616f, 292f), headingDeg = 90f, count = 2, spacing = 8f },
            new() { id = "PAL-BAG", kind = PropKind.Pallet, position = new Vector2(645f, 300f), headingDeg = 0f, count = 4, spacing = 1.6f },
            // vùng an toàn dưới mép sân đỗ: nón có đèn dọc đường lăn
            new() { id = "CONE-TL", kind = PropKind.ConeLight, position = new Vector2(105f, 193f), headingDeg = 90f, count = 6, spacing = 12f },
        };

        private static List<ParkingRowDef> DefaultParking() => new()
        {
            // dãy A: 10 ô 4,5 × 10 m mép nam bãi, xe đỗ quay mũi về đường nối (+Z)
            new() { id = "GSE-A", origin = new Vector2(1f, 96f), headingDeg = 0f, count = 10, bay = new Vector2(4.5f, 10f), firstNumber = 1 },
            // dãy B: 6 ô 5 × 14 m cho xe kéo + dolly / ô lùi 90° (T-08)
            new() { id = "GSE-B", origin = new Vector2(60f, 96f), headingDeg = 0f, count = 6, bay = new Vector2(5f, 14f), firstNumber = 11 },
        };

        private static List<Vector2> Box(float x0, float z0, float x1, float z1) =>
            new() { new(x0, z0), new(x0, z1), new(x1, z1), new(x1, z0) };
    }
}
