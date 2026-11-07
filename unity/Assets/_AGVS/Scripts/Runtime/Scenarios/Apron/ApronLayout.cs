using System;
using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Scenarios.Apron
{
    /// <summary>Loại đường: quyết định vật liệu, vạch sơn và xe nào được vào.</summary>
    public enum RoadKind
    {
        ServiceRoad,
        Connector,
        Taxilane,
        Taxiway,
        Runway,
    }

    /// <summary>Loại vùng mặt bằng (đa giác). Vùng xe được hoạt động hay cấm suy ra từ loại + <see cref="AreaDef.vehicles"/>.</summary>
    public enum AreaKind
    {
        ApronConcrete,
        GsePark,
        Baggage,
        Grass,
        Restricted,
    }

    /// <summary>Loại vùng logic mà kịch bản / luật chấm dùng (suy ra từ stand, đường, vùng).</summary>
    public enum ZoneKind
    {
        ServiceRoad,
        Era,
        WaitPoint,
        Taxilane,
        CrossingStop,
        GsePark,
        Baggage,
        Apron,
        Forbidden,
    }

    public enum MarkerKind
    {
        Spawn,
        Waypoint,
        Stop,
        WaitPoint,
        NoseGear,
        PushbackLimit,
    }

    [Flags]
    public enum VehicleMask
    {
        None = 0,
        F4D = 1,
        F16D = 2,
        All = F4D | F16D,
    }

    [Serializable]
    public sealed class StandDef
    {
        [Tooltip("Số stand in trên biển / mặt đất, vd. 12")]
        public string id = "10";
        [Tooltip("Vị trí MŨI tàu bay khi đỗ đúng vạch dừng (x, z — mét)")]
        public Vector2 nose;
        [Tooltip("Hướng mũi tàu bay (độ, 0 = +Z về phía nhà ga, theo chiều kim đồng hồ nhìn từ trên)")]
        public float headingDeg;
        [Tooltip("Stand có ống lồng (contact) hay đỗ xa (remote)")]
        public bool contact;
        [Tooltip("Mã loại tàu bay, Release 1.0 chỉ có A320")]
        public string aircraft = "A320";
        [Tooltip("Có đặt tàu bay giữ chỗ khi dựng cảnh không (kịch bản có thể bật/tắt lúc chạy)")]
        public bool occupied = true;
    }

    [Serializable]
    public sealed class RoadDef
    {
        public string id = "SVC";
        public RoadKind kind;
        [Tooltip("Đường tim (x, z — mét), tối thiểu 2 điểm")]
        public List<Vector2> points = new();
        [Tooltip("Bề rộng mặt đường (m)")]
        public float width = 10f;
        [Tooltip("Số làn (vạch giữa nét đứt nếu ≥ 2)")]
        public int lanes = 2;
        [Tooltip("Giới hạn tốc độ (km/h); 0 = xe mặt đất không được vào")]
        public float speedLimitKmh = 20f;
        public VehicleMask vehicles = VehicleMask.All;
    }

    [Serializable]
    public sealed class AreaDef
    {
        public string id = "AREA";
        public AreaKind kind;
        [Tooltip("Đa giác (x, z — mét), theo một chiều, không tự cắt")]
        public List<Vector2> polygon = new();
        public float speedLimitKmh = 10f;
        public VehicleMask vehicles = VehicleMask.All;
    }

    [Serializable]
    public sealed class PointDef
    {
        public string id = "P";
        public MarkerKind kind;
        public Vector2 position;
        public float headingDeg;
    }

    [Serializable]
    public sealed class RouteDef
    {
        public string id = "RT";
        [Tooltip("Mô tả ngắn, vd. Đẩy tàu stand 14 ra đường lăn")]
        public string description;
        public List<Vector2> points = new();
        [Tooltip("Bề rộng hành lang cho phép (m) — ra ngoài là vi phạm 'lệch tuyến'")]
        public float corridorWidth = 6f;
    }

    /// <summary>Một chỗ cắt ngang đường lăn: hai vạch dừng ở hai phía + vùng chờ.</summary>
    [Serializable]
    public sealed class CrossingDef
    {
        public string id = "X1";
        [Tooltip("Tâm chỗ cắt (x, z)")]
        public Vector2 center;
        [Tooltip("Hướng đường công vụ đi qua (độ)")]
        public float headingDeg;
        [Tooltip("Khoảng cách từ tâm tới vạch dừng mỗi phía (m)")]
        public float stopOffset = 17f;
        [Tooltip("Bề rộng đường công vụ tại chỗ cắt (m)")]
        public float width = 10f;
    }

    public enum PaintColor
    {
        White,
        Yellow,
        Red,
        Black,
    }

    public enum LineStyle
    {
        Solid,
        Dashed,
        Double,
        /// <summary>Đỏ – trắng xen kẽ (giới hạn an toàn).</summary>
        Alternating,
    }

    /// <summary>Vạch sơn thêm tay cho bài tập (ngoài vạch builder tự sinh từ đường / stand / chỗ cắt).</summary>
    [Serializable]
    public sealed class MarkingDef
    {
        public string id = "MK";
        public PaintColor color = PaintColor.White;
        public LineStyle style = LineStyle.Solid;
        [Tooltip("Đường gấp khúc (x, z — mét)")]
        public List<Vector2> points = new();
        [Tooltip("Bề rộng vạch (m) — Annex 14: vạch dẫn 0,15 m, vạch dừng 0,3–0,9 m")]
        public float width = 0.15f;
        [Tooltip("Nét đứt: dài nét / khoảng hở (m)")]
        public Vector2 dash = new(3f, 3f);
        [Tooltip("Khép kín thành đa giác (viền ô)")]
        public bool closed;
    }

    /// <summary>Chữ / số sơn trên mặt đất (STOP, số stand, tốc độ…).</summary>
    [Serializable]
    public sealed class PaintTextDef
    {
        public string id = "TX";
        public string text = "STOP";
        public PaintColor color = PaintColor.White;
        public Vector2 position;
        [Tooltip("Hướng người đọc nhìn về (độ) — chữ đứng thẳng khi lái xe theo hướng này")]
        public float headingDeg;
        [Tooltip("Chiều cao chữ (m, dọc theo hướng lái)")]
        public float height = 2.5f;
        [Tooltip("Nền ô đen phía sau (biển số stand)")]
        public bool backing;
    }

    public enum SignKind
    {
        /// <summary>Giới hạn tốc độ — <see cref="SignDef.value"/> = 5, 10, 20, 25.</summary>
        Speed,
        Stop,
        GiveWay,
        NoEntry,
        Restricted,
        SafetyZone,
        JetBlast,
        DirGse,
        DirBaggage,
        DirExit,
        /// <summary>Số stand — <see cref="SignDef.value"/> = id stand.</summary>
        StandNumber,
        /// <summary>Giới hạn chiều cao dưới ống lồng (M-095 §5.1 k) — <see cref="SignDef.value"/> = số mét.</summary>
        HeightLimit,
    }

    /// <summary>Biển báo đặt trên sân đỗ. Mọi biển dùng chung 1 prefab + 1 atlas mặt biển, chỉ khác <see cref="kind"/> / <see cref="value"/>.</summary>
    [Serializable]
    public sealed class SignDef
    {
        public string id = "SG";
        public SignKind kind;
        [Tooltip("Số liệu in trên biển: tốc độ (km/h) hoặc số stand; bỏ trống nếu loại biển không có")]
        public string value;
        [Tooltip("Chân cột / tâm biển nếu gắn tường (x, z — mét)")]
        public Vector2 position;
        [Tooltip("Hướng người đọc đang đi tới (độ, 0 = +Z, 90 = +X) — mặt biển quay về phía người đó")]
        public float headingDeg;
        [Tooltip("Bề rộng mặt biển (m); 0 = mặc định theo loại")]
        public float size;
        [Tooltip("Gắn tường nhà ga (không cột): tâm biển cao bấy nhiêu m; 0 = biển có cột")]
        public float wallHeight;
    }

    public enum PropKind
    {
        ConeSmall,
        ConeLight,
        ConeBucket,
        Barrier,
        SteelBarrier,
        Fence,
        Barrel,
        Pallet,
    }

    /// <summary>Đồ vật tĩnh dùng model có sẵn (cọc tiêu, rào…). <see cref="count"/> &gt; 1 đặt thành hàng theo hướng <see cref="headingDeg"/>.</summary>
    [Serializable]
    public sealed class PropDef
    {
        public string id = "PR";
        public PropKind kind;
        public Vector2 position;
        [Tooltip("Hướng vật / hướng của hàng (độ)")]
        public float headingDeg;
        [Tooltip("Số vật trong hàng")]
        public int count = 1;
        [Tooltip("Khoảng cách giữa hai vật trong hàng (m)")]
        public float spacing = 1.5f;
    }

    public enum ServiceVehicleKind
    {
        PassengerStairs,
        BeltLoader,
        UldLoader,
        Gpu,
        FuelTruck,
        ApronBus,
        /// <summary>Xe F4D đỗ nền (bản tĩnh, không script).</summary>
        F4D,
        Dolly,
        Towbar,
    }

    /// <summary>Xe / thiết bị mặt đất đỗ làm cảnh nền (không điều khiển được). Chạy kịch bản xe thật dùng <see cref="PointDef"/> Spawn.</summary>
    [Serializable]
    public sealed class ServiceVehicleDef
    {
        public string id = "SV";
        public ServiceVehicleKind kind;
        public Vector2 position;
        [Tooltip("Hướng mũi xe (độ, 0 = +Z)")]
        public float headingDeg;
    }

    /// <summary>Dãy ô đỗ thiết bị có đánh số (bãi GSE).</summary>
    [Serializable]
    public sealed class ParkingRowDef
    {
        public string id = "P";
        [Tooltip("Góc đầu dãy (x, z)")]
        public Vector2 origin;
        [Tooltip("Hướng xe đỗ quay đầu vào (độ)")]
        public float headingDeg;
        public int count = 6;
        [Tooltip("Ô: rộng × sâu (m)")]
        public Vector2 bay = new(4f, 10f);
        [Tooltip("Số của ô đầu tiên")]
        public int firstNumber = 1;
    }

    /// <summary>Kích thước loại tàu bay (m) — dùng cho tàu giữ chỗ, vùng ERA, mốc càng mũi.</summary>
    [Serializable]
    public sealed class AircraftSpec
    {
        public string code = "A320";
        public float length = 37.57f;
        public float wingspan = 35.80f;
        public float height = 11.76f;
        [Tooltip("Khoảng cách từ mũi tới càng mũi (m)")]
        public float noseGearFromNose = 5.07f;
        [Tooltip("Lề ERA thêm ra ngoài thân / cánh (m)")]
        public float eraMargin = 3f;
    }

    /// <summary>
    /// Bố cục sân đỗ dạng dữ liệu — nguồn duy nhất để dựng cảnh (blockout, mặt đường, vạch, vùng logic). Sửa asset rồi
    /// chạy lại menu AGVS ▸ Map ▸ Dựng sân đỗ là cảnh cập nhật; kịch bản đọc vùng / điểm / tuyến theo <c>id</c> nên đổi vị
    /// trí không phải sửa code kịch bản. Toạ độ mét, gốc ở góc tây nam sân đỗ, +Z hướng về nhà ga, +X dọc nhà ga.
    /// Số đo nào không có trong giáo trình là giá trị prototype (BR-24) — ghi ở <see cref="notes"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "AL_Apron", menuName = "AGVS/Apron Layout")]
    public sealed class ApronLayout : ScriptableObject
    {
        [Tooltip("Phiên bản dữ liệu — builder nâng cấp asset cũ (thêm phần mới) mà không ghi đè chỗ đã sửa")]
        public int layoutVersion;
        public string displayName = "Sân đỗ";
        [TextArea(3, 10)] public string notes;
        public List<AircraftSpec> aircraft = new() { new AircraftSpec() };
        public List<StandDef> stands = new();
        public List<RoadDef> roads = new();
        public List<AreaDef> areas = new();
        public List<CrossingDef> crossings = new();
        public List<PointDef> points = new();
        public List<RouteDef> routes = new();
        [Header("Vạch sơn (MAP-03)")]
        [Tooltip("Bật vạch tự sinh từ đường, stand, chỗ cắt")]
        public bool autoMarkings = true;
        [Tooltip("Chữ tốc độ sơn trên đường công vụ cách nhau (m); 0 = không sơn")]
        public float speedTextSpacing = 150f;
        public List<ParkingRowDef> parkingRows = new();
        public List<MarkingDef> markings = new();
        public List<PaintTextDef> paintTexts = new();
        [Header("Biển báo + đồ vật (MAP-04)")]
        public List<SignDef> signs = new();
        public List<PropDef> props = new();
        public List<ServiceVehicleDef> serviceVehicles = new();
        [Header("Chi tiết mặt đất (MAP-02)")]
        [Tooltip("Tự sinh vết dầu / vết lốp ở stand, gờ viền, nắp cống")]
        public bool autoDetails = true;
        [Tooltip("Hạt giống ngẫu nhiên của vết bẩn — đổi để có bản bố trí khác")]
        public int detailSeed = 7;
        [Tooltip("Khoảng cách điểm chờ thiết bị trước mũi tàu bay (m) — M-096 §8.2.2: 7,5 m")]
        public float waitPointDistance = 7.5f;
        [Tooltip("Tốc độ tối đa trong ERA (km/h) — M-095 §5.2.2: 5 km/h")]
        public float eraSpeedKmh = 5f;
        [Tooltip("Mép nhà ga (z) — dựng khối nhà ga giữ chỗ từ đây ra sau")]
        public float terminalFrontZ = 330f;
        [Tooltip("Kích thước nền cỏ quanh sân bay (m)")]
        public Vector2 groundSize = new(3000f, 2000f);

        public AircraftSpec Spec(string code) => aircraft.Find(a => a.code == code) ?? (aircraft.Count > 0 ? aircraft[0] : new AircraftSpec());

        /// <summary>Kiểm tra dữ liệu: id trùng, đường &lt; 2 điểm, đa giác &lt; 3 điểm. Trả về danh sách lỗi (rỗng = hợp lệ).</summary>
        public List<string> Validate()
        {
            var errors = new List<string>();
            var ids = new HashSet<string>();
            void Id(string kind, string id)
            {
                if (string.IsNullOrWhiteSpace(id)) errors.Add($"{kind} thiếu id");
                else if (!ids.Add(kind + ":" + id)) errors.Add($"{kind} trùng id {id}");
            }
            foreach (var s in stands) Id("stand", s.id);
            foreach (var r in roads)
            {
                Id("road", r.id);
                if (r.points.Count < 2) errors.Add($"đường {r.id} cần ≥ 2 điểm");
                if (r.width <= 0f) errors.Add($"đường {r.id} bề rộng ≤ 0");
            }
            foreach (var a in areas)
            {
                Id("area", a.id);
                if (a.polygon.Count < 3) errors.Add($"vùng {a.id} cần ≥ 3 điểm");
            }
            foreach (var c in crossings) Id("crossing", c.id);
            foreach (var p in points) Id("point", p.id);
            foreach (var r in routes)
            {
                Id("route", r.id);
                if (r.points.Count < 2) errors.Add($"tuyến {r.id} cần ≥ 2 điểm");
            }
            foreach (var m in markings)
            {
                Id("marking", m.id);
                if (m.points.Count < 2) errors.Add($"vạch {m.id} cần ≥ 2 điểm");
            }
            foreach (var t in paintTexts) Id("text", t.id);
            foreach (var p in parkingRows) Id("parking", p.id);
            foreach (var s in signs)
            {
                Id("sign", s.id);
                if ((s.kind == SignKind.Speed || s.kind == SignKind.StandNumber) && string.IsNullOrWhiteSpace(s.value))
                    errors.Add($"biển {s.id} cần value (tốc độ / số stand)");
            }
            foreach (var v in serviceVehicles) Id("vehicle", v.id);
            foreach (var p in props)
            {
                Id("prop", p.id);
                if (p.count < 1) errors.Add($"đồ vật {p.id} count < 1");
            }
            return errors;
        }
    }
}
