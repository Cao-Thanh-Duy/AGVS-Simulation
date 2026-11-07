using AGVS.Training;
using UnityEngine;
using Entry = AGVS.Editor.ExploreCatalogEntry;

namespace AGVS.Editor
{
    /// <summary>
    /// Danh mục bộ phận tìm hiểu được của xe F16D: gắn nội dung (từ "Danh mục linh kiện xe kéo AGVS" + giáo trình
    /// VJC-VJAA-M-096) với object trong FBX F16D. Builder dùng bảng này để tạo PartInfo + VehiclePart.
    /// Mẫu tên object: xem <see cref="ExploreCatalogEntry"/>.
    /// </summary>
    internal static partial class F16DExploreCatalog
    {
        /// <summary>Thông tin chung của xe — gắn vào bảng thông tin đặt trong xưởng, không phải bộ phận.</summary>
        internal static readonly Entry Overview = new()
        {
            Id = "tong_quan", Code = "F16D-026", Title = "Xe kéo đẩy tàu bay BLISS-FOX F16D", Category = "Tổng quan", Zone = PartZone.Exterior,
            Summary = "Xe kéo đẩy tàu bay dùng cần kéo đẩy (towbar). Động cơ truyền mô-men qua hộp số tự động, hai trục các-đăng tới cả cầu trước và cầu sau — 4 bánh đều chủ động. Xe phải nặng để tạo lực kéo/đẩy lớn; kéo/đẩy được CRJ, ATR 42/72, Embraer, A318–A321, B737…",
            Specs = new[,] { { "Dài × rộng × cao", "5.706 × 2.300 × 2.100", "mm" }, { "Trọng lượng bản thân", "15.000", "kg" }, { "Lực kéo", "15", "tấn lực" }, { "Tốc độ tối đa (tiến, không tải)", "30", "km/h" }, { "Khoảng sáng gầm", "280", "mm" }, { "Động cơ", "DEUTZ TCD2011, 76 kW", "" } },
            Location = "Xe đặt giữa xưởng, đầu xe (cabin) quay về phía cửa.",
            Usage = "Đi quanh xe để tìm từng bộ phận: nhìn vào bộ phận để làm sáng, bấm E để mở thẻ thông tin. Ngồi vào ghế lái (nhắm vào cửa cabin, bấm F) để tìm hiểu bảng điều khiển.",
            Inspection = "Kiểm tra ngày: khung vỏ, kính, gương, đèn, gạt mưa, thiết bị PCCC; mức nhiên liệu; khoang động cơ; hệ thống truyền động, phanh, lái, thủy lực, điện và báo hiệu.",
            Source = "VJC-VJAA-M-096 mục 2.2–2.3, trang 2-2 – 2-3; mục 7.1",
        };

        internal static readonly Entry[] Entries =
        {
            // ============================================================ NGOẠI THẤT
            new()
            {
                Id = "khung_xe", Code = "F16D-001", Title = "Khung xe & tấm đối trọng", Category = "Khung & liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Main", "=Main.001", "=Front Base", "=back", "=back.001", "=midle", "=midle.003", "=Middle Front", "Middle Sup*", "Middle Bolt*", "Main Sup*", "Mock*", "foot*", "Back Ladder*" } },
                Out = new Vector3(1f, 0.1f, 0f),
                Summary = "Khung (chassis) gồm các tấm thép dày hàn điện chắc chắn — nền lắp cabin, động cơ, hai cầu và móc kéo. Hai bên hông có tấm thép nặng làm đối trọng để tăng tự trọng: xe phải nặng mới tạo được lực kéo/đẩy lớn.",
                Specs = new[,] { { "Dài × rộng × cao", "5.706 × 2.300 × 2.100", "mm" }, { "Trọng lượng bản thân", "15.000", "kg" }, { "Lực kéo", "15", "tấn lực" }, { "Khoảng sáng gầm", "280", "mm" } },
                Location = "Toàn bộ thân xe phía sau cabin; tấm đối trọng ở hai bên hông. Thang lên nóc ở đuôi xe.",
                Usage = "Người lái không điều khiển khung riêng; chỉ kéo/đẩy đúng loại tàu bay và cần kéo cho phép.",
                Inspection = "Quan sát khung vỏ: vết nứt, biến dạng, mối hàn và điểm gắn móc kéo ở hai đầu xe. Kiểm tra tuần: rạn nứt hoặc biến dạng khung, cầu xe, chốt.",
                Safety = "Khung hoặc điểm neo móc kéo bị nứt, biến dạng → ngừng khai thác và báo bảo dưỡng.",
                Source = "M-096 mục 2.2, 2.3.2.1 (tr. 2-2 – 2-3); mục 7.1–7.2",
            },
            new()
            {
                Id = "cabin", Code = "F16D-002", Title = "Cabin lái", Category = "Khung & cabin", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=cabin", "=cabin.001", "=cabin.002", "=cabin.003", "=Cabin Back Glass", "=glass", "=cabin Sup", "=Cabin Hinge L", "=Cabin Hinge R", "=Cabin Lock L", "=Cabin Lock R" } },
                Out = new Vector3(0.35f, 0.25f, 1f),
                Summary = "Cabin kín bằng thép ở đầu xe, kính an toàn xung quanh, cửa ra vào hai bên hông (phía trên có cửa kính trượt để thông thoáng) và hệ thống điều hòa không khí.",
                Specs = new[,] { { "Kết cấu", "Thép, loại kín", "" }, { "Cửa ra vào", "2 (hai bên hông)", "" }, { "Ghế", "01 ghế lái + 01 ghế phụ", "" }, { "Tay lái", "Bên trái xe", "" }, { "Điều hòa", "Có", "" } },
                Location = "Đầu xe (phía trước), đặt trên khung. Vô-lăng ở bên trái cabin, cụm công tắc bên phải người lái.",
                Usage = "Vào/ra bằng cửa hai bên. Chỉnh độ cao ghế lái trước khi chạy; mở cửa kính trượt để thông thoáng, đóng kín khi dùng điều hòa.",
                Inspection = "Quan sát tình trạng ngoài cabin: gương vỡ, kính biến dạng, gạt mưa hỏng, các bộ phận biến dạng/nứt vỡ ảnh hưởng đến hoạt động của xe.",
                Safety = "Không vận hành khi kính chắn gió nứt vỡ làm hạn chế tầm nhìn.",
                Source = "M-096 mục 2.3.2.2 (tr. 2-3 – 2-4); mục 7.4",
            },
            new()
            {
                Id = "cua_cabin", Code = "F16D-002", Title = "Cửa cabin & tay nắm", Category = "Khung & cabin", Zone = PartZone.Exterior, EntersCabin = true,
                Pieces = new[]
                {
                    new[] { "door R", "=sup door R" },
                    new[] { "door L", "=sup door L", "sup door window L*", "=sup door window l c 2" },
                },
                Summary = "Hai cửa thép hai bên hông cabin, phần trên có cửa kính trượt. Tay nắm ngoài có ổ khóa; bên trong có tay nắm mở cửa.",
                Specs = new[,] { { "Số cửa", "2", "" }, { "Kính", "An toàn; phần trên trượt mở", "" }, { "Khóa", "Ổ khóa ở tay nắm ngoài", "" } },
                Location = "Hai bên hông cabin; cửa phía người lái nằm bên trái xe (cùng phía vô-lăng).",
                Usage = "Nắm tay nắm ngoài để mở, lên ghế lái và đóng cửa trước khi di chuyển. Trong mô phỏng: nhắm vào cửa và bấm F để ngồi vào ghế lái, bấm F lần nữa để ra.",
                Inspection = "Cửa đóng kín, khóa và bản lề chắc chắn; kính cửa không nứt vỡ.",
                Safety = "Chỉ lên/xuống xe khi xe đã dừng hẳn, cần số N và phanh tay ON.",
                Source = "M-096 mục 2.3.2.2 (tr. 2-3)",
            },
            new()
            {
                Id = "moc_keo_truoc", Code = "F16D-003", Title = "Móc kéo & chốt kéo trước", Category = "Khung & liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Front Tow Hook", "=Front Tow Hook Lock" } },
                Demos = new[] { FrontHitchDemo(), PinOnlyDemo(false) },
                Out = new Vector3(0f, 0.2f, 1f),
                Summary = "Móc kéo một tầng nằm trên đường trục của xe, để nối vòng móc của cần kéo đẩy tàu bay. Chốt kéo hình trụ thẳng đứng, đầu chốt có tay nắm và được giữ với móc bằng xích thép.",
                Specs = new[,] { { "Kiểu", "Móc một tầng", "" }, { "Vị trí", "Đầu xe, trên trục giữa", "" }, { "Chốt kéo", "Trụ đứng, có tay nắm", "" }, { "Giữ chốt", "Xích thép", "" } },
                Location = "Chính giữa đầu xe, dưới cụm đèn trước; móc luôn gắn chặt với xe.",
                Usage = "Rút chốt, đưa vòng móc của cần kéo vào họng móc đúng chiều cao, cắm lại chốt hết hành trình rồi kiểm tra bằng mắt/tay. Chỉ di chuyển khi cả hai đầu cần kéo đã khóa và người chỉ huy cho phép.",
                Inspection = "Chốt đứng và xích giữ chốt còn đủ; móc không nứt, mòn, biến dạng; họng móc không có vật cản.",
                Safety = "Không di chuyển khi chốt chưa khóa hoặc vòng cần kéo chưa ngồi đúng họng móc. Không đứng giữa xe và cần kéo khi xe chưa được cố định.",
                Source = "M-096 mục 2.3.2.3 (tr. 2-4); mục 7.1; Ch.8 kéo đẩy tàu bay",
            },
            new()
            {
                Id = "moc_keo_sau", Code = "F16D-003", Title = "Móc kéo & chốt kéo sau", Category = "Khung & liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Rear Tow Hook", "=Rear Tow Hook Lock", "Lock Back" } },
                Demos = new[] { RearHitchDemo(), PinOnlyDemo(true) },
                Out = new Vector3(0f, 0.2f, -1f),
                Summary = "Móc kéo một tầng ở đuôi xe, cùng kiểu với móc trước — xe có thể nối cần kéo ở đầu này hoặc đầu kia tùy hướng làm việc. Chốt trụ đứng có tay nắm, giữ bằng xích thép.",
                Specs = new[,] { { "Kiểu", "Móc một tầng", "" }, { "Vị trí", "Đuôi xe, trên trục giữa", "" }, { "Chốt kéo", "Trụ đứng, có tay nắm", "" }, { "Giữ chốt", "Xích thép", "" } },
                Location = "Chính giữa đuôi xe, dưới dải đèn hậu.",
                Usage = "Như móc trước: rút chốt, đưa vòng cần kéo vào, cắm chốt hết hành trình và kiểm tra trước khi di chuyển.",
                Inspection = "Chốt, xích giữ chốt, họng móc: không mất chốt, không nứt, không biến dạng.",
                Safety = "Không di chuyển khi chốt chưa khóa. Không đứng trong vùng giữa xe và cần kéo.",
                Source = "M-096 mục 2.3.2.3 (tr. 2-4); mục 7.1",
            },
            new()
            {
                Id = "banh_xe", Code = "F16D-009", Title = "Bánh xe & lốp", Category = "Bánh & lái", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Wheel F1" }, new[] { "Wheel F2" }, new[] { "Wheel B1" }, new[] { "Wheel B2" } },
                Summary = "Bốn bánh không săm lắp trên hai cầu DANA 212. Cả hai cầu đều chủ động và đều là cầu lái nên xe có 3 chế độ lái: 2 bánh trước, 4 bánh và cua bò.",
                Specs = new[,] { { "Số bánh", "4, không săm", "" }, { "Cỡ lốp", "295/80 R22.5", "" }, { "Áp suất tối đa", "8,27 bar (120 psi)", "" }, { "Cầu xe", "DANA 212 trước + sau", "" }, { "Chế độ lái", "2 bánh / 4 bánh / cua bò", "" } },
                Location = "Hai bánh trước dưới cabin, hai bánh sau ở đuôi xe. Cầu trước lắp cứng vào khung, cầu sau treo trụ pivot.",
                Usage = "Lái bằng vô-lăng; chọn chế độ lái trước khi chạy (2 bánh trước khi đi đường công vụ hoặc kéo, 4 bánh khi đẩy lùi tàu bay).",
                Inspection = "Đo áp suất từng lốp bằng đồng hồ (8,27 bar / 120 psi); quan sát mòn, nứt, vật lạ, tắc-kê bánh. Kiểm tra tuần: độ mòn lốp và tắc-kê.",
                Safety = "Không dùng thông số lốp của xe F4D cho F16D. Lốp non, rách hoặc quá áp → không khai thác.",
                Source = "M-096 mục 2.3.2.6–2.3.2.8 (tr. 2-5 – 2-6); mục 7.2, 7.4 (tr. 7-2, 7-6)",
            },
            new()
            {
                Id = "khoang_dong_co", Code = "F16D-004", Title = "Khoang động cơ DEUTZ", Category = "Động lực & truyền động", Zone = PartZone.Exterior,
                Pieces = new[]
                {
                    new[] { "=Side Door R", "=Logo R", "=Body_SideDoor_Lock_R", "=Side Door Lock.002_R", "=Side Hinge R_R", "=Side Hinge R.001_R" },
                    new[] { "=Side Door L", "=Logo L", "=Body_SideDoor_Lock_L", "=Side Door Lock.002", "=Side Hinge R", "=Side Hinge R.001" },
                    new[] { "Middle Trapdoor*", "Side Door Lock", "Side Hinge Cabin*", "=Body_Trapdoor_Prop", "Engine_*" },
                },
                Demos = new[] { EngineBayDemo() },
                Out = new Vector3(1f, 0.25f, 0f),
                Summary = "Động cơ diesel DEUTZ TCD2011 — 4 thì, 4 xy-lanh thẳng hàng, tăng áp, làm mát bằng nước, phun nhiên liệu điện tử (EMR). Mô-men qua hộp số Power Shift DANA T12000 và hai trục các-đăng tới cả hai cầu.",
                Specs = new[,] { { "Dung tích xy-lanh", "3,4", "lít" }, { "Công suất tối đa", "76 kW @ 2.400", "rpm" }, { "Mô-men cực đại", "520 Nm @ 1.600", "rpm" }, { "Nhớt động cơ", "15W40 — các-te 10 lít", "" }, { "Hộp số", "DANA T12000 — 4 tiến, 3 lùi", "" } },
                Location = "Giữa thân xe, sau cabin. Tiếp cận qua hai cửa thăm có lưới ở hai bên hông và các nắp trên nóc thân xe.",
                Usage = "Khởi động: phanh tay ON, cần số N, xoay công tắc điện chính sang ON rồi START (giữ không quá 30 giây; hụt thì về ON, chờ ít nhất 20 giây). Nổ máy rồi để chạy không tải hâm nóng.",
                Inspection = "Mở cửa thăm: rò rỉ chất lỏng, mức nhớt (đo khi nguội, giữa Min–Max), nước làm mát, dây cua-roa, độ rung/tiếng ồn và màu khí xả.",
                Safety = "Động cơ tự tắt khi áp suất nhớt thấp hoặc nhiệt độ cao; không khởi động được nếu cần số không ở N. Không mở nắp két nước khi máy đang nóng.",
                Source = "M-096 mục 2.3.2.4–2.3.2.5, 2.3.2.13, 2.5.1 (tr. 2-4 – 2-5, 2-9, 2-20); mục 7.1, 7.4",
            },
            new()
            {
                Id = "thung_nhien_lieu", Code = "F16D-014", Title = "Thùng nhiên liệu", Category = "Nhiên liệu", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Fuel Box", "Fuel Cap", "Fuel Base", "=Diesel" } },
                Demos = new[] { FuelCapDemo() },
                Out = new Vector3(-1f, 0.1f, 0f),
                Summary = "Thùng chứa dầu diesel cho động cơ, đủ cho xe hoạt động liên tục khoảng 8 giờ. Miệng đổ có nắp và nhãn DIESEL ở hông trái thân xe.",
                Specs = new[,] { { "Dung tích", "150", "lít" }, { "Nhiên liệu", "Diesel", "" }, { "Thời gian hoạt động", "≈ 8 giờ liên tục", "" } },
                Location = "Hông trái thân xe, phía trên tấm đối trọng, cạnh nhãn DIESEL.",
                Usage = "Đổ đúng nhiên liệu diesel qua nắp có nhãn DIESEL, đóng chặt nắp sau khi đổ. Theo dõi mức nhiên liệu trên đồng hồ của màn hình EDM.",
                Inspection = "Kiểm tra mức nhiên liệu khi nhận ca và trước khi di chuyển; nắp đóng kín, không rò rỉ quanh nắp và thùng.",
                Safety = "Tắt máy khi tiếp nhiên liệu, không để lửa gần; lau sạch nhiên liệu tràn.",
                Source = "M-096 mục 2.3.2.10 (tr. 2-6); mục 7.1, 7.3",
            },
            new()
            {
                Id = "cat_mat", Code = "F16D-053", Title = "Công tắc cắt mát (khóa mát)", Category = "Điện", Zone = PartZone.Exterior,
                // tay xoay + đế lấy từ FBX riêng F16D_BatteryIsolator.fbx (F16DExploreBuilder.AttachBatteryIsolator) — đổi tên, trục Z vuông góc mặt công tắc
                Pieces = new[] { new[] { "Body_BatteryIsolator_*", "=Battery Isolatcor Bolt", "=Battery Isolatcor Sup", "=batery", "=warning" } },
                Out = new Vector3(1f, 0.1f, 0f),
                Summary = "Công tắc ngắt toàn bộ nguồn điện từ ắc-quy. Hệ điện của xe là 24 V DC, cấp bởi 02 bình 12 V – 90 Ah mắc nối tiếp hoặc máy phát xoay chiều 50 A.",
                Specs = new[,] { { "Điện áp hệ thống", "24 V DC", "" }, { "Ắc-quy", "2 × 12 V – 90 Ah, nối tiếp", "" }, { "Máy phát", "Xoay chiều 50 A", "" }, { "Tay xoay (mô hình)", "Đế Ø 34 mm, tay quét bán kính 88 mm", "" }, { "OFF → ON (theo nhãn in cạnh công tắc)", "90° theo chiều kim đồng hồ; ON = tay chúc xuống", "" } },
                Location = "Hông phải thân xe, dưới nắp khoang (cạnh bản lề), cạnh nhãn BATTERY ISOLATOR.",
                Usage = "Đầu ca: xoay theo chiều kim đồng hồ để đóng công tắc cắt mát, rồi mới bật công tắc điện chính. Cuối ca: tắt máy, xoay công tắc điện chính về vị trí tắt, sau đó xoay công tắc cắt mát ngược chiều kim đồng hồ về OFF.",
                Inspection = "Tình trạng ắc-quy và cọc bắt: lắc nhẹ từng cọc, cọc sạch, chắc, không ô-xy hóa. Ắc-quy khô có đèn báo: xanh tốt, vàng cần nạp bổ sung, đỏ cần thay.",
                Safety = "Không ngắt cắt mát khi động cơ đang chạy. Máy khởi động nóng bất thường khi không hoạt động → báo kỹ thuật.",
                Source = "M-096 mục 2.3.2.12 (tr. 2-9), 2.4.12 vị trí 21 (tr. 2-20), 2.5.5 (tr. 2-22); mục 7.4",
                Demos = new[] { StartEngineDemo(), StopEngineDemo() },
            },
            new()
            {
                Id = "den_truoc", Code = "F16D-025", Title = "Cụm đèn trước", Category = "Đèn & tín hiệu", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Front Cabin Light base", "Front Cabin Light Botl*" } },
                Demos = new[] { LowBeamDemo(), HighBeamDemo(), TurnSignalDemo() },
                Out = new Vector3(0f, 0f, 1f),
                Summary = "Cụm đèn ở đầu xe gồm đèn pha/cốt/dừng đỗ (trắng) và đèn xi-nhan, khẩn nguy (cam): chiếu sáng khi làm việc ban đêm và báo hướng di chuyển.",
                Specs = new[,] { { "Đèn trắng", "Pha, cốt, dừng đỗ", "" }, { "Đèn cam", "Xi-nhan, khẩn nguy", "" }, { "Công tắc đèn cốt / dừng đỗ", "Vị trí 11", "" }, { "Công tắc đèn pha", "Vị trí 14", "" } },
                Location = "Dải đèn ngang đầu xe, dưới kính chắn gió, phía trên móc kéo trước.",
                Usage = "Đèn cốt/dừng đỗ bằng công tắc 3 vị trí (11), đèn pha bằng công tắc 14; nháy pha và xi-nhan bằng công tắc trên trục lái; đèn khẩn nguy bằng công tắc 12.",
                Inspection = "Đèn sáng đủ, chao đèn không nứt vỡ; thử xi-nhan và đèn khẩn nguy trước khi di chuyển.",
                Safety = "Ban đêm luôn bật đèn và đèn nhận biết khi di chuyển trên sân đỗ.",
                Source = "M-096 mục 2.4.12 (tr. 2-19); mục 7.1, 7.3",
            },
            new()
            {
                Id = "den_hau", Code = "F16D-025", Title = "Cụm đèn hậu", Category = "Đèn & tín hiệu", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Back Light Base" } },
                Demos = new[] { RearFogDemo(), TurnSignalDemo() },
                Out = new Vector3(0f, 0f, -1f),
                Summary = "Dải đèn ở đuôi xe gồm đèn hậu/phanh (đỏ), xi-nhan (cam) và đèn trắng, báo hiệu cho người và phương tiện phía sau.",
                Specs = new[,] { { "Đèn đỏ", "Hậu, phanh", "" }, { "Đèn cam", "Xi-nhan, khẩn nguy", "" }, { "Đèn trắng", "Lùi / chiếu sáng sau", "" }, { "Đèn chống mù sau", "Công tắc vị trí 23", "" } },
                Location = "Dải đèn ngang đuôi xe, phía trên móc kéo sau.",
                Usage = "Hoạt động theo công tắc đèn và xi-nhan; bật đèn chống mù sau khi tầm nhìn kém.",
                Inspection = "Đèn sáng đủ, kính đèn sạch, không nứt vỡ.",
                Safety = "Khi lùi hoặc đẩy tàu bay, đèn phía sau phải hoạt động để người khác nhận biết.",
                Source = "M-096 mục 2.4.12 vị trí 23 (tr. 2-20); mục 7.1",
            },
            new()
            {
                Id = "den_nhan_biet", Code = "F16D-047", Title = "Đèn nhận biết (trên nóc)", Category = "Đèn & tín hiệu", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "TopFront Light.003" } },
                Demos = new[] { BeaconDemo() },
                Out = new Vector3(0f, 1f, 0.6f),
                Summary = "Đèn nháy màu cam trên nóc cabin giúp người và phương tiện khác trên sân đỗ nhận biết xe đang hoạt động.",
                Specs = new[,] { { "Màu", "Cam (hổ phách)", "" }, { "Vị trí", "Nóc cabin", "" }, { "Công tắc", "Vị trí 13 — đèn nhận biết", "" } },
                Location = "Chính giữa nóc cabin, phía trước.",
                Usage = "Bật đèn nhận biết bằng công tắc trên bảng điều khiển suốt thời gian xe hoạt động trên sân đỗ.",
                Inspection = "Đèn sáng/nháy, chao đèn không nứt vỡ — kiểm tra cùng còi, xi-nhan, gạt mưa.",
                Safety = "Đèn nhận biết không hoạt động → báo kỹ thuật trước khi đưa xe ra sân đỗ.",
                Source = "M-096 mục 2.4.12 vị trí 13 (tr. 2-19); mục 7.1, 7.3",
            },
            new()
            {
                Id = "den_lam_viec", Code = "F16D-050", Title = "Đèn làm việc & đèn chiếu chốt kéo", Category = "Đèn & tín hiệu", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Small Circle Light Front*" }, new[] { "Small Circle Light Back*" }, new[] { "Small Circle Light Middle*" } },
                Demos = new[] { WorkLightDemo() },
                Summary = "Các đèn tròn nhỏ chiếu sáng vùng móc/chốt kéo và khu vực làm việc phía trước, phía sau xe — giúp nối cần kéo chính xác khi thiếu sáng.",
                Specs = new[,] { { "Đèn làm việc", "Công tắc vị trí 15", "" }, { "Đèn chiếu sáng chốt kéo", "Công tắc vị trí 16", "" } },
                Location = "Cạnh móc kéo trước, cạnh móc kéo sau và trên nóc phía đuôi xe.",
                Usage = "Bật khi nối/tháo cần kéo hoặc làm việc trong điều kiện thiếu sáng; tắt khi không cần để không làm chói người khác.",
                Inspection = "Đèn sáng, kính đèn sạch, không nứt.",
                Safety = "Không nối cần kéo khi không nhìn rõ chốt và họng móc.",
                Source = "M-096 mục 2.4.12 vị trí 15, 16 (tr. 2-19)",
            },
            new()
            {
                Id = "guong_ngoai", Code = "F16D-057", Title = "Gương chiếu hậu ngoài", Category = "Tầm nhìn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Mirror", "=kinh chieu hau sup", "=Mirror Bolt" }, new[] { "Mirror Back*" } },
                Out = new Vector3(0f, 0.2f, 1f),
                // mesh "Mirror" chứa cả hai gương trước → tâm hộp bao nằm giữa khoảng trống trước xe; đặt chấm ngay mặt
                // từng gương (dò bằng tia: đầu gương ở x ±1,40 m, cao 1,28 m, mặt trước z 2,75 m)
                PieceAnchors = new[] { new[] { new Vector3(1.40f, 1.28f, 2.76f), new Vector3(-1.40f, 1.28f, 2.76f) } },
                Summary = "Các gương chiếu hậu lắp hai bên và phía sau xe giúp người lái quan sát hai bên hông và khu vực phía sau khi kéo/đẩy tàu bay.",
                Specs = new[,] { { "Vị trí", "Hai bên hông + đuôi xe", "" }, { "Điều chỉnh", "Công tắc chỉnh gương (vị trí 26)", "" } },
                Location = "Hai gương trên tay đỡ dài ở hai góc đầu xe; một gương ở góc phải đuôi xe.",
                Usage = "Điều chỉnh gương trước khi di chuyển để nhìn rõ hai bên và phía sau; dùng công tắc chỉnh gương trong cabin.",
                Inspection = "Gương không vỡ, tay đỡ chắc; điều chỉnh gương trước khi di chuyển / phục vụ.",
                Safety = "Gương vỡ hoặc lệch không chỉnh được → báo kỹ thuật, không kéo đẩy tàu bay.",
                Source = "M-096 mục 2.3.2.2 (tr. 2-4), 2.4.12 vị trí 26; mục 7.3–7.4",
            },
            new()
            {
                Id = "gat_mua", Code = "F16D-030", Title = "Cần gạt mưa", Category = "Tầm nhìn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Wiper L", "=Wiper R", "Wiper_Rear_Arm", "=Body_RearWiper_Motor", "=Body_Washer_Nozzle_L", "=Body_Washer_Nozzle_R" } },
                Demos = new[] { FrontWiperDemo(), WasherDemo(), RearWiperDemo() },
                Out = new Vector3(0f, 0.3f, 1f),
                Summary = "Hai cần gạt nước kính chắn gió giữ tầm nhìn khi trời mưa, kèm chức năng rửa kính. Xe có thêm gạt nước kính sau.",
                Specs = new[,] { { "Gạt kính trước", "2 cần", "" }, { "Điều khiển", "Công tắc trên trục lái", "" }, { "Rửa kính", "Có", "" }, { "Gạt kính sau", "Công tắc vị trí 24", "" } },
                Location = "Chân kính chắn gió phía trước cabin.",
                Usage = "Bật gạt mưa và rửa kính bằng công tắc tích hợp trên trục lái; gạt kính sau bằng công tắc 24.",
                Inspection = "Lưỡi gạt không rách, gạt sạch; thử gạt mưa và rửa kính trước khi di chuyển.",
                Safety = "Mưa lớn mà gạt mưa hỏng → không di chuyển trên sân đỗ.",
                Source = "M-096 mục 2.4.1 vị trí 5, 2.4.12 vị trí 24; mục 7.1, 7.4",
            },
            new()
            {
                Id = "binh_cuu_hoa", Code = "", Title = "Bình cứu hỏa", Category = "An toàn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Equip_FireExtinguisher", "Fire Extinguisher Sup*" } },
                Demos = new[] { ExtinguisherDemo() },
                Out = new Vector3(-0.4f, 0f, -1f),
                Summary = "Bình chữa cháy xách tay gắn trên giá ở đuôi xe — thiết bị PCCC phải có và phải kiểm tra khi nhận ca.",
                Specs = new[,] { { "Vị trí", "Đuôi xe, góc trái", "" }, { "Gá lắp", "Giá kẹp, bu-lông", "" } },
                Location = "Góc trái đuôi xe, cạnh biển số sau.",
                Usage = "Khi có cháy nhỏ: tháo bình khỏi giá, rút chốt an toàn, hướng loa phun vào gốc lửa, bóp cò và quét đều; báo ngay cho người phụ trách.",
                Inspection = "Kiểm tra tình trạng bình cứu hỏa khi nhận ca: bình còn trên giá, kẹp chắc, chốt và niêm phong còn nguyên, kim áp suất trong vùng cho phép.",
                Safety = "Chỉ dập đám cháy nhỏ khi bảo đảm an toàn cho bản thân; cháy lớn phải rời xa và báo động.",
                Source = "M-096 mục 7.1 (thiết bị PCCC); quy trình nhận ca. Cách dùng bình: hướng dẫn PCCC chung",
            },
            new()
            {
                Id = "chen_banh", Code = "", Title = "Chèn bánh xe", Category = "An toàn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "box_of_wheel_blocker", "Wheel locker*" } },
                Demos = new[] { ChockDemo() },
                Out = new Vector3(-0.6f, 1f, 0f),
                Summary = "Hai khối chèn bánh cất trong hộp trên thân xe; đặt vào bánh khi đỗ để xe không trôi.",
                Specs = new[,] { { "Số lượng", "2", "" }, { "Vị trí cất", "Trên thân xe, sau cabin", "" } },
                Location = "Hộp trên nóc thân xe, phía trái, ngay sau cabin.",
                Usage = "Sau khi dừng xe: về N, phanh tay ON, tắt máy, ra khỏi cabin và chèn bánh. Cất chèn bánh trước khi cho xe chạy.",
                Inspection = "Kiểm tra đủ 2 chèn bánh xe khi nhận ca.",
                Safety = "Luôn chèn bánh khi đỗ xe để kiểm tra (vd. dầu hộp số) hoặc rời xe.",
                Source = "M-096 mục 7.4 (kiểm tra dầu hộp số: cài phanh tay và chèn bánh); quy trình nhận ca",
            },
            new()
            {
                Id = "camera_sau", Code = "", Title = "Camera & đèn sau", Category = "Tầm nhìn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Rear Camera Back", "Rear Camera Back Box*", "Rear Camera Back Link*", "Rear Camera Red", "Rear Camera Red Bolt*", "Rear Camera Red Box*", "=Rear Camera Red glass" } },
                Out = new Vector3(0f, 0.2f, -1f),
                Summary = "Camera gắn ở đuôi xe giúp người lái quan sát phía sau khi lùi hoặc đẩy tàu bay; bên cạnh có đèn báo màu đỏ.",
                Specs = new[,] { { "Vị trí", "Giữa đuôi xe, trên biển số", "" } },
                Location = "Đuôi xe, phía trên biển số sau.",
                Usage = "Xem hình ảnh camera trên màn hình trong cabin khi lùi; luôn kết hợp quan sát gương và hiệu lệnh của người chỉ huy.",
                Inspection = "Ống kính sạch, không nứt; hình ảnh rõ trên màn hình.",
                Safety = "Camera chỉ hỗ trợ — không thay thế người chỉ huy và cảnh giới khi đẩy lùi tàu bay.",
                Source = "Theo mô hình 3D; giáo trình M-096 chưa mô tả camera của F16D — giảng viên bổ sung nếu cần",
            },
            new()
            {
                Id = "dung_khan_cap_sau", Code = "", Title = "Nút dừng khẩn cấp (đuôi xe)", Category = "An toàn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=emergency button.003", "=emergency button.004", "=emergency button.005", "=emergency card.001" } },
                Out = new Vector3(0.3f, 0.2f, -1f),
                Summary = "Nút nấm đỏ ở đuôi xe cho phép người bên ngoài dừng khẩn cấp khi có nguy hiểm.",
                Specs = new[,] { { "Kiểu", "Nút nấm đỏ, nhấn để dừng", "" }, { "Vị trí", "Đuôi xe, bên phải", "" } },
                Location = "Bên phải đuôi xe, phía trên đèn hậu.",
                Usage = "Nhấn mạnh nút để dừng khẩn cấp; chỉ nhả nút (xoay) sau khi sự cố đã được xử lý và có hướng dẫn của kỹ thuật.",
                Inspection = "Kiểm tra công tắc khẩn cấp cùng khóa điện chính và công tắc cắt mát (hệ thống điện).",
                Safety = "Chỉ dùng khi khẩn cấp; báo người phụ trách sau khi sử dụng.",
                Source = "M-096 mục 7.1 (hệ thống điện: công tắc khẩn cấp)",
            },

            // ============================================================ TRONG CABIN
            new()
            {
                Id = "vo_lang", Code = "F16D-029", Title = "Vô-lăng lái", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Steering Wheel Base", "steering wheel link*", "steering link sup*" } },
                Summary = "Vô-lăng bên trái cabin điều khiển hệ thống lái thủy lực: 4 xy-lanh thủy lực một tầng điều khiển hướng quay của cả 4 bánh.",
                Specs = new[,] { { "Vị trí", "Bên trái cabin (số 4)", "" }, { "Hệ thống", "Lái thủy lực", "" }, { "Xy-lanh lái", "4, một tầng", "" }, { "Chế độ lái", "2 bánh / 4 bánh / cua bò", "" } },
                Location = "Trước ghế lái, bên trái cabin.",
                Usage = "Đánh lái êm, quan sát hướng bánh; chọn chế độ lái phù hợp trước khi chạy.",
                Inspection = "Tĩnh: nổ máy, đánh lái hai phía rồi trả về giữa — lực nhẹ. Khi chạy: đánh hết lái rồi trả về, không tiếng kêu, có xu hướng tự trả về giữa, vô-lăng không lệch.",
                Safety = "Lái nặng hoặc mất trợ lực → dừng xe an toàn, báo kỹ thuật. Bơm điện khẩn cấp duy trì lái khi mất nguồn thủy lực.",
                Source = "M-096 mục 2.3.2.8, 2.3.2.11, 2.4.1 (tr. 2-6 – 2-11); mục 7.4",
            },
            new()
            {
                Id = "cong_tac_truc_lai", Code = "F16D-030", Title = "Công tắc trên trục lái", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Dash_ColumnLevers" } },
                Demos = new[] { TurnSignalDemo(), HighBeamDemo(), FrontWiperDemo(), WasherDemo(), HornDemo() },
                Summary = "Cụm cần gạt bên trái trục lái tích hợp: xi-nhan báo rẽ, nháy pha / đèn pha, còi, gạt mưa và rửa kính.",
                Specs = new[,] { { "1.1", "Xi-nhan hướng rẽ", "" }, { "1.2", "Nháy pha / đèn pha", "" }, { "1.3", "Còi", "" }, { "1.4", "Gạt mưa", "" }, { "1.5", "Rửa kính", "" } },
                Location = "Bên trái trục vô-lăng (vị trí 5).",
                Usage = "Báo rẽ trước khi chuyển hướng; nháy pha hoặc dùng còi để cảnh báo; bật gạt mưa và rửa kính khi cần.",
                Inspection = "Thử còi, xi-nhan, đèn và gạt mưa trước khi di chuyển.",
                Safety = "Luôn báo rẽ khi đổi hướng trên sân đỗ.",
                Source = "M-096 mục 2.4.1 vị trí 5 (tr. 2-10); mục 7.3",
            },
            new()
            {
                Id = "ban_dap_ga", Code = "F16D-027", Title = "Bàn đạp ga", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "pedal" } },
                Summary = "Bàn đạp bên phải (vị trí 1) điều khiển tốc độ động cơ và tốc độ xe.",
                Specs = new[,] { { "Vị trí", "1 — bên phải", "" }, { "Chân điều khiển", "Chân phải", "" }, { "Tốc độ tối đa", "30 km/h (không tải)", "" }, { "Khi kéo/đẩy tàu bay", "≤ 10 km/h", "" } },
                Location = "Sàn cabin, bên phải bàn đạp phanh.",
                Usage = "Sau khi chọn số và nhả phanh chân, từ từ đạp ga cho xe chuyển động. Với hộp số Power Shift chỉ dùng 01 chân phải cho cả ga và phanh.",
                Inspection = "Làm quen chân ga trước khi chạy; bàn đạp hồi về tự do, không kẹt.",
                Safety = "Không tăng tốc hoặc dừng đột ngột khi đang kéo/đẩy tàu bay.",
                Source = "M-096 mục 2.4.1, 2.5.3 (tr. 2-10, 2-21); mục 7.3; Ch.8",
            },
            new()
            {
                Id = "ban_dap_phanh", Code = "F16D-028", Title = "Bàn đạp phanh", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=pedal.001", "=pedal sup" } },
                Summary = "Bàn đạp phanh chính (vị trí 2): phanh đĩa ướt lắp trong cả cầu trước và cầu sau, dẫn động thủy lực hoàn toàn.",
                Specs = new[,] { { "Vị trí", "2 — cạnh bàn đạp ga", "" }, { "Loại phanh", "Đĩa ướt, thủy lực", "" }, { "Mạch phanh", "3 mạch riêng: chính, tay, dự phòng", "" }, { "Hành trình tự do", "1–2 cm (tham khảo)", "" } },
                Location = "Sàn cabin, bên trái bàn đạp ga.",
                Usage = "Đạp mạnh phanh trước khi nhả phanh tay và cài số; dừng xe bằng cách đạp phanh từ từ.",
                Inspection = "Thử ở bàn thử hoặc khu vực riêng: chạy khoảng 5 km/h, đạp từ từ hết hành trình rồi nhả, kiểm tra quãng dừng. Kiểm tra hành trình tự do 1–2 cm.",
                Safety = "Có biện pháp phòng mất phanh khi thử. Hệ thống phanh dự phòng dùng bình tích áp thủy lực.",
                Source = "M-096 mục 2.3.2.9, 2.4.1 (tr. 2-6, 2-10); mục 7.4 (tr. 7-4)",
            },
            new()
            {
                Id = "can_so", Code = "F16D-031", Title = "Cần số Power Shift", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=Dash_GearSelector", "=Dash_GearSelector_Plate", "=gear shift base", "=box" } },
                Demos = new[] { GearShiftDemo() },
                Summary = "Cần số bên phải người lái điều khiển hộp số Power Shift DANA T12000. Gạt tới hoặc lùi cùng chiều với hướng xe sẽ di chuyển.",
                Specs = new[,] { { "Hộp số", "DANA T12000 Power Shift", "" }, { "Số", "4 tiến, 3 lùi", "" }, { "Dầu hộp số", "DEXRON III — 15 lít", "" }, { "Khóa khởi động", "Chỉ nổ máy khi ở N", "" } },
                Location = "Bên phải ghế lái, trên hộp giữa cabin.",
                Usage = "Khởi động ở N. Chạy: phanh tay ON, kiểm tra đồng hồ, đạp mạnh phanh chân, nhả phanh tay, chọn số tiến/lùi phù hợp, nhả phanh, ga nhẹ. Dừng: phanh từ từ, về N, phanh tay ON.",
                Inspection = "Mức dầu hộp số (định kỳ): đỗ ngang, phanh tay, chèn bánh; máy chạy không tải, chuyển N → D → N, đọc thước ở dải HOT — giữa Min và Max.",
                Safety = "Không đổi chiều tiến/lùi khi xe chưa dừng hẳn. Kiểm tra màn hình hiển thị đúng số trước khi nhả phanh.",
                Source = "M-096 mục 2.3.2.5, 2.4.1–2.4.3, 2.5.3–2.5.5 (tr. 2-5, 2-11, 2-21); mục 7.4",
            },
            new()
            {
                Id = "man_hinh_edm", Code = "F16D-035", Title = "Màn hình EDM", Category = "Màn hình", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Dash_EDM*" } },
                Summary = "Màn hình điện tử hiển thị tình trạng kỹ thuật xe: đồng hồ tốc độ, mức nhiên liệu và trang thông số — giờ máy, điện áp ắc-quy, nhiệt độ dầu hộp số, áp suất thủy lực, lỗi.",
                Specs = new[,] { { "Đồng hồ", "Tốc độ, mức nhiên liệu", "" }, { "Trang thông số", "Cầu sau, hướng & số, giờ máy", "" }, { "Cảnh báo", "Điện áp, nhiệt dầu hộp số, áp suất thủy lực, lỗi", "" }, { "Trang khác", "Lịch sử hư hỏng, lịch sử bảo dưỡng", "" }, { "Nút bấm", "7 nút mỗi bên màn", "" } },
                Location = "Phía trước người lái, sau vô-lăng.",
                Usage = "Theo dõi trước và trong khi chạy; dùng các nút hai bên màn để chuyển trang thông số, lịch sử hư hỏng, bảo dưỡng.",
                Inspection = "Kiểm tra ở 2 chế độ (bật khóa điện, nổ máy): không có đèn báo lỗi, các thông số trong giới hạn.",
                Safety = "Có cảnh báo lỗi → dừng xe an toàn và báo kỹ thuật.",
                Source = "M-096 mục 2.4.5, 2.4.7–2.4.9 (tr. 2-13 – 2-16); mục 7.4",
            },
            new()
            {
                Id = "man_hinh_spicer", Code = "F16D-032", Title = "Màn hình SPICER (hộp số)", Category = "Màn hình", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Dash_Spicer*" } },
                // chấm đặt lên nhãn "SPICER" bên trái cửa sổ số (không che số đỏ); toạ độ local xe: tâm màn (-0,199; 1,165; 2,039) + 7 cm sang trái + 1 cm ra khỏi mặt
                PieceAnchors = new[] { new[] { new Vector3(-0.238f, 1.169f, 2.098f) } },
                Demos = new[] { GearShiftDemo() },
                Summary = "Màn hình hiển thị số đang cài và mã hư hỏng của hộp số; cùng màn EATON cho biết hướng di chuyển, số đã chọn và phanh tay đã cài.",
                Specs = new[,] { { "Hiển thị", "Số đã chọn, mã lỗi hộp số", "" }, { "Đèn D / F", "Báo trạng thái", "" } },
                Location = "Đầu cụm bảng điều khiển bên phải người lái.",
                Usage = "Sau khi cài số, kiểm tra màn hình hiển thị đúng hướng và số trước khi nhả phanh.",
                Inspection = "Bật khóa điện: không có mã lỗi hộp số.",
                Safety = "Có mã lỗi hộp số → không di chuyển, báo kỹ thuật.",
                Source = "M-096 mục 2.4.2–2.4.3, 2.4.12 vị trí 7 (tr. 2-11 – 2-12, 2-19)",
            },
            new()
            {
                Id = "dieu_hoa", Code = "F16D-043", Title = "Điều hòa & quạt", Category = "Tiện nghi cabin", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Dash_Knob_AC*", "Dash_Label_AC*" } },
                Summary = "Các núm xoay bật điều hòa không khí/quạt và chọn nhiệt độ trong cabin.",
                Specs = new[,] { { "Núm 1", "Điều hòa & quạt", "" }, { "Núm 2", "Chọn nhiệt độ", "" } },
                Location = "Hàng núm xoay trên cùng của bảng điều khiển bên phải.",
                Usage = "Đóng cửa và cửa kính trượt khi dùng điều hòa.",
                Inspection = "Núm xoay không gãy, quạt và điều hòa hoạt động.",
                Safety = "Giữ kính thông thoáng, không để hơi nước làm mờ kính.",
                Source = "M-096 mục 2.4.10 vị trí 1, 2 (tr. 2-17)",
            },
            new()
            {
                Id = "phanh_tay", Code = "F16D-034", Title = "Công tắc phanh tay", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Dash_Knob_ParkBrake*" } },
                Summary = "Công tắc phanh đỗ: tác động lên các đĩa phanh ướt trong cầu sau, nhả phanh bằng áp suất thủy lực. Khi cài, màn hình EATON báo phanh tay.",
                Specs = new[,] { { "Tác động", "Đĩa ướt trong cầu sau", "" }, { "Nhả phanh", "Bằng thủy lực", "" }, { "Nhả khi mất thủy lực", "Bơm điện khẩn cấp / bơm tay", "" } },
                Location = "Bảng điều khiển bên phải người lái, hàng dưới.",
                Usage = "ON khi đỗ và khi khởi động; chỉ nhả (OFF) sau khi đã đạp mạnh phanh chân, ngay trước khi cài số.",
                Inspection = "Cài phanh tay, cài số tiến, ga nhẹ (hạn chế chân ga) — xe không được di chuyển.",
                Safety = "Cấm dùng phanh tay để dừng xe bình thường.",
                Source = "M-096 mục 2.3.2.9, 2.4.4, 2.4.11 (tr. 2-6, 2-12, 2-17); mục 7.4",
            },
            new()
            {
                Id = "khoa_dien", Code = "F16D-051", Title = "Công tắc điện chính (khóa điện)", Category = "Điều khiển", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "Dash_KeySwitch*", "=key hole base" } },
                Summary = "Ổ khóa điện chính: OFF → ON (cấp điện, một số đèn tín hiệu sáng) → START (khởi động); thả tay thì tự trả về ON.",
                Specs = new[,] { { "Vị trí", "OFF / ON / START", "" }, { "Góc xoay (theo vạch in trên mặt ổ)", "OFF → ON 35°, ON → START 32°", "" }, { "Giữ START tối đa", "30", "giây" }, { "Chờ khởi động lại", "≥ 20", "giây" }, { "Khóa khởi động", "Chỉ nổ máy khi cần số ở N", "" } },
                Location = "Bảng điều khiển bên phải người lái, góc dưới.",
                Usage = "Đóng công tắc cắt mát → phanh tay ON, cần số N → xoay ON, kiểm tra đèn → xoay START, nổ máy thì thả tay (chìa tự về ON). Tắt máy: về N, phanh tay ON, xoay về vị trí tắt rồi tắt công tắc cắt mát.",
                Inspection = "Kiểm tra khóa điện chính, công tắc cắt mát, công tắc khẩn cấp (hệ thống điện).",
                Safety = "Không giữ START quá 30 giây; không nổ thì xoay ngược chiều kim đồng hồ về ON và chờ ít nhất 20 giây. Vòng tua ~800 v/ph trong \"Xem hoạt động\" là giá trị minh hoạ.",
                Source = "M-096 mục 2.3.2.13 (tr. 2-9), 2.4.12 vị trí 17 (tr. 2-19), 2.5.1 (tr. 2-20 – 2-21), 2.5.5 (tr. 2-22); mục 7.1",
                Demos = new[] { StartEngineDemo(), StopEngineDemo() },
            },
            new()
            {
                Id = "cong_tac_den", Code = "F16D-045", Title = "Cụm công tắc đèn", Category = "Đèn & tín hiệu", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=Dash_Switch_LowBeam", "=Dash_Switch_Hazard", "=Dash_Switch_Headlight", "=Dash_Switch_WorkLight", "=Dash_Switch_Beacon", "=Dash_Switch_HighBeam_Turn", "=Dash_Switch_HitchLight", "=Dash_Switch_RearFog", "Dash_SwitchRow*" } },
                Demos = new[] { LowBeamDemo(), HighBeamDemo(), HazardDemo(), BeaconDemo(), WorkLightDemo(), RearFogDemo() },
                Summary = "Hàng công tắc bập bênh trên bảng điều khiển: đèn cốt/dừng đỗ (3 vị trí), đèn khẩn nguy, đèn nhận biết, đèn pha, đèn làm việc, đèn chiếu sáng chốt kéo.",
                Specs = new[,] { { "11", "Đèn cốt / dừng đỗ / OFF", "" }, { "12", "Đèn khẩn nguy", "" }, { "13", "Đèn nhận biết", "" }, { "14", "Đèn pha", "" }, { "15", "Đèn làm việc", "" }, { "16", "Đèn chiếu sáng chốt kéo", "" }, { "23", "Đèn chống mù sau", "" } },
                Location = "Giữa bảng điều khiển bên phải người lái.",
                Usage = "Ban đêm bật đèn chiếu sáng bảng điều khiển, đèn cốt và đèn nhận biết trước khi di chuyển; bật đèn khẩn nguy khi xe gặp sự cố.",
                Inspection = "Thử từng đèn: đèn chiếu sáng, xi-nhan, đèn nhận biết đều hoạt động.",
                Safety = "Không tắt đèn nhận biết khi xe đang hoạt động trên sân đỗ.",
                Source = "M-096 mục 2.4.12 vị trí 11–16 (tr. 2-19)",
            },
            new()
            {
                Id = "che_do_lai", Code = "F16D-036", Title = "Công tắc chọn chế độ lái", Category = "Chế độ lái", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=Dash_Switch_SteeringMode" } },
                Summary = "Chọn 1 trong 3 chế độ lái: 2 bánh trước, 4 bánh, hoặc cua bò (4 bánh cùng hướng để xe đi chéo/ngang).",
                Specs = new[,] { { "Vị trí 1", "Lái 2 bánh trước", "" }, { "Vị trí 2", "Lái 4 bánh", "" }, { "Vị trí 3", "Lái cua bò", "" } },
                Location = "Bảng điều khiển bên phải, hàng công tắc trên.",
                Usage = "Đi đường công vụ hoặc kéo tàu bay: 2 bánh trước. Đẩy lùi tàu bay: 4 bánh. Kéo tàu bay gặp chướng ngại phía trước: cua bò để đi ngang qua.",
                Inspection = "Chỉ báo chế độ hiển thị đúng, bánh xe phản ứng theo vô-lăng.",
                Safety = "Trong điều kiện bình thường cấm chọn chế độ lái cua bò.",
                Source = "M-096 mục 2.3.2.8, 2.4.6, 2.5.2 (tr. 2-6, 2-13, 2-21)",
            },
            new()
            {
                Id = "dung_khan_cap", Code = "", Title = "Nút dừng khẩn cấp (cabin)", Category = "An toàn", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=Dash_EmergencyStop", "=emergency button.001", "=emergency button.002", "=emergency card" } },
                Summary = "Nút nấm đỏ trên mặt táp-lô để dừng khẩn cấp khi có nguy hiểm.",
                Specs = new[,] { { "Kiểu", "Nút nấm đỏ, nhấn để dừng", "" }, { "Vị trí", "Giữa táp-lô, trước kính chắn gió", "" } },
                Location = "Mặt trên táp-lô, giữa cabin.",
                Usage = "Nhấn mạnh nút khi có nguy hiểm; chỉ nhả sau khi đã xử lý xong sự cố.",
                Inspection = "Kiểm tra công tắc khẩn cấp hoạt động (hệ thống điện).",
                Safety = "Chỉ dùng khi khẩn cấp; báo người phụ trách sau khi sử dụng.",
                Source = "M-096 mục 7.1 (hệ thống điện: công tắc khẩn cấp)",
            },
            new()
            {
                Id = "ghe_lai", Code = "F16D-002", Title = "Ghế lái & dây an toàn", Category = "Tiện nghi cabin", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "chair*", "seatbelt*" } },
                Summary = "Ghế lái điều chỉnh được độ cao, có tay vịn và dây an toàn; cabin có thêm 01 ghế phụ lái.",
                Specs = new[,] { { "Điều chỉnh", "Độ cao", "" }, { "Dây an toàn", "Có", "" }, { "Ghế phụ", "01", "" } },
                Location = "Bên trái cabin, sau vô-lăng.",
                Usage = "Chỉnh độ cao để với tới bàn đạp và nhìn rõ phía trước; thắt dây an toàn trước khi chạy.",
                Inspection = "Ghế chắc chắn, cơ cấu chỉnh và dây an toàn hoạt động.",
                Safety = "Thắt dây an toàn trong suốt thời gian điều khiển xe.",
                Source = "M-096 mục 2.3.2.2 (tr. 2-3)",
            },
            new()
            {
                Id = "bo_dam", Code = "", Title = "Bộ đàm", Category = "Liên lạc", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "phone*", "Phone base", "motorola plane*" } },
                Summary = "Bộ đàm gắn trên táp-lô để liên lạc với người chỉ huy kéo đẩy và Đài chỉ huy trong khi làm việc.",
                Specs = new[,] { { "Dùng để", "Nhận lệnh, báo bất thường", "" } },
                Location = "Bên phải táp-lô, cạnh nút dừng khẩn cấp.",
                Usage = "Thường xuyên canh nghe bộ đàm; chỉ dịch chuyển tàu bay khi nhận lệnh của người chỉ huy; chủ động báo khi phát hiện nguy cơ va chạm.",
                Inspection = "Nhận ca: bộ đàm hoạt động tốt, pin đầy. Giao ca: bàn giao bộ đàm đúng vị trí quy định.",
                Safety = "Mất liên lạc với người chỉ huy → dừng xe ngay.",
                Source = "M-096 quy trình nhận ca và kéo đẩy tàu bay (bộ đàm)",
            },
            new()
            {
                Id = "guong_trong", Code = "", Title = "Gương chiếu hậu trong cabin", Category = "Tầm nhìn", Zone = PartZone.Cabin,
                Pieces = new[] { new[] { "=mirror face", "base mirror*", "mirror bae bolt*" } },
                Summary = "Gương nhỏ phía trên kính chắn gió giúp quan sát phía sau qua kính sau cabin.",
                Specs = new[,] { { "Vị trí", "Trên kính chắn gió, giữa cabin", "" } },
                Location = "Mép trên kính chắn gió.",
                Usage = "Chỉnh gương trước khi chạy để thấy rõ phía sau qua kính sau cabin.",
                Inspection = "Gương không vỡ, chân gương chắc.",
                Safety = "Kết hợp gương ngoài và quan sát trực tiếp khi lùi.",
                Source = "M-096 mục 7.3 (điều chỉnh gương)",
            },
        };
    }
}
