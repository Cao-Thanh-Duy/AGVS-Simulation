using AGVS.Training;
using UnityEngine;
using Entry = AGVS.Editor.ExploreCatalogEntry;

namespace AGVS.Editor
{
    /// <summary>
    /// Danh mục bộ phận tìm hiểu được của cần kéo đẩy HYDRO TOWA320S20RH1 (A318–A321): nội dung từ giáo trình
    /// VJC-VJAA-M-096 (§8.3, §8.4, Phụ lục 3 mục 12.3, 12.5, 12.6) + "Danh mục linh kiện xe kéo AGVS" (sheet Thiết bị liên
    /// quan), gắn với object trong FBX Towbar (tên theo 04_Docs/Towbar_rename_map.csv). Danh mục chưa có mã cho thiết
    /// bị → mã nội bộ CK-xx. Toạ độ local theo gốc Towbar (tâm vòng móc kéo, +Z = phía vòng móc, đất ở y = −0,55).
    /// </summary>
    internal static class TowbarExploreCatalog
    {
        internal static readonly Entry Overview = new()
        {
            Id = "tong_quan", Code = "CK-00", Title = "Cần kéo đẩy HYDRO TOWA320S20RH1", Category = "Tổng quan", Zone = PartZone.Exterior,
            Summary = "Cần kéo đẩy nối xe kéo đẩy tàu bay (F16D) với càng trước tàu bay họ A318/A319/A320/A321 (cả bản neo). Ống thép dày, cứng truyền lực kéo, đẩy và lực quay từ xe sang càng mũi. Một đầu là vòng tròn móc kéo cắm vào chốt kéo của xe, đầu kia là móc nối càng trước có cơ cấu khoá và chốt cắt bảo vệ.",
            Specs = new[,] { { "Chiều dài", "5.270", "mm" }, { "Chiều rộng", "904", "mm" }, { "Trọng lượng", "260", "kg" }, { "Vòng tròn móc kéo", "Cố định, Ø trong 76,2", "mm" }, { "Tốc độ khi được kéo đi", "≤ 25", "km/h" }, { "Tốc độ khi kéo đẩy tàu bay", "≤ 15", "km/h" }, { "Nhiệt độ sử dụng", "-20 đến +60", "°C" } },
            Location = "Cần kéo đặt trên sàn xưởng, vòng móc kéo cao ngang chốt móc kéo của xe F16D, bánh xe đang hạ.",
            Usage = "Đi quanh cần kéo để tìm từng bộ phận: nhìn vào bộ phận để làm sáng, bấm E để mở thẻ thông tin. Trình tự dùng: lắp đầu móc vào càng trước tàu bay trước, sau đó xe kéo đẩy mới tiếp cận vòng móc kéo; tháo theo thứ tự ngược lại.",
            Inspection = "Trước khi dùng (M-096 12.6): quan sát bên ngoài, rò rỉ dầu ở đầu xy lanh; cơ cấu nâng/hạ và mức dầu thuỷ lực; bánh xe và áp suất hơi; chốt an toàn, cần khoá móc và đầu móc; số lượng và chủng loại chốt dự phòng.",
            Safety = "Chỉ dùng cần kéo đúng loại tàu bay ghi trên cần. Nguy cơ đụng dập bàn tay, ngón tay và chân: không đứng giữa xe kéo đẩy và cần kéo đẩy.",
            Source = "M-096 Phụ lục 3 mục 12.3.1–12.3.2 (tr. 12-3); mục 12.6",
        };

        internal static readonly Entry[] Entries =
        {
            new()
            {
                Id = "than_can", Code = "CK-01", Title = "Thân cần kéo", Category = "Kết cấu", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Towbar_Body" } },
                Out = new Vector3(1f, 0.3f, 0f),
                Summary = "Ống thép dày, cứng — phần chịu lực chính, truyền lực kéo/đẩy và lực quay (đổi hướng) từ xe kéo đẩy sang càng trước tàu bay. Hai đầu ống bắt vòng móc kéo và đầu móc nối càng trước; dưới ống có hai chân đỡ.",
                Specs = new[,] { { "Chiều dài cần", "5.270", "mm" }, { "Trọng lượng cần", "260", "kg" }, { "Vật liệu", "Ống thép dày", "" } },
                Location = "Toàn bộ phần ống sơn xanh giữa vòng móc kéo và đầu móc nối càng trước.",
                Usage = "Người dùng không thao tác trên thân; chỉ kéo/đẩy khi cả hai đầu cần đã khoá chắc.",
                Inspection = "Quan sát thân không nứt, cong, móp; mối hàn và mối nối không lỏng; không có vết va đập mới.",
                Safety = "Không dùng cần kéo bị cong, nứt hoặc không đúng cấu hình tàu bay.",
                Source = "M-096 mục 12.3.2, 12.3.3 vị trí 1 (tr. 12-3 – 12-4); Danh mục linh kiện (Thiết bị liên quan)",
            },
            new()
            {
                Id = "vong_moc", Code = "CK-02", Title = "Vòng tròn móc kéo", Category = "Liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Towbar_TowingEye" } },
                Out = new Vector3(0f, 0.4f, 1f),
                Summary = "Vòng thép cố định ở đầu cần phía xe, cắm vào chốt kéo (móc kéo) ở đầu hoặc đuôi xe kéo đẩy F16D. Vòng bền, không mài mòn, không vỡ, không biến dạng khi dùng.",
                Specs = new[,] { { "Đường kính trong", "76,2", "mm" }, { "Kiểu", "Cố định", "" }, { "Nối với", "Chốt kéo của xe kéo đẩy", "" } },
                Location = "Đầu cần phía xe kéo đẩy — trong mô hình là đầu gần cổng xưởng, cao ngang chốt móc kéo của F16D.",
                Usage = "Người hỗ trợ dùng bơm tay nâng vòng móc ngang chốt kéo trên xe; xe tiến rất chậm (< 5 km/h) cho vòng lọt vào chốt; cài chốt kéo và khoá lại, lắc nhẹ kiểm tra.",
                Inspection = "Vòng tròn đều, không mòn, nứt, biến dạng; độ rơ khi lắp với chốt.",
                Safety = "Không dùng vòng móc biến dạng hoặc sai cỡ. Không đứng giữa xe và cần kéo khi xe tiếp cận.",
                Source = "M-096 mục 8.3.2, 8.4.2, 12.3.5, 12.5.1 (tr. 8-19 – 8-20, 12-5, 12-8)",
            },
            new()
            {
                Id = "tay_dat", Code = "CK-03", Title = "Tay dắt (quai nắm)", Category = "Kết cấu", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Towbar_GuideHandle" } },
                Out = new Vector3(0f, 1f, 0f),
                Summary = "Các quai nắm trên thân ống để người hỗ trợ dắt, đẩy cần kéo bằng tay khi đưa đầu móc vào càng trước tàu bay hoặc đưa vòng móc tới xe.",
                Specs = new[,] { { "Số quai", "2 cụm (gần hai đầu cần)", "" }, { "Người thao tác", "Nhân viên thông thoại / người hỗ trợ", "" } },
                Location = "Trên thân ống, gần hai đầu cần.",
                Usage = "Nắm quai để dắt cần trên hai bánh xe khi bánh đang hạ; đầu cần kéo được thiết kế để một người lắp/tháo được.",
                Inspection = "Quai không cong, nứt, không lỏng chân hàn.",
                Safety = "Nguy cơ kẹp tay, dập chân khi dắt cần sát xe hoặc càng tàu bay.",
                Source = "M-096 mục 8.3.1 c), 12.3.5 (tr. 8-19, 12-5); vị trí quai theo mô hình 3D",
            },
            new()
            {
                Id = "dau_moc", Code = "CK-04", Title = "Đầu móc nối càng trước tàu bay", Category = "Liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Towbar_Head" } },
                Out = new Vector3(0f, 0.4f, -1f),
                Summary = "Đầu cần phía tàu bay, ôm chốt kéo trên càng mũi. Thiết kế để một người lắp/tháo dễ dàng, có cơ cấu khoá chắc chắn, không tự tuột ngẫu nhiên và chống hiện tượng đầu bị giãn rộng ra.",
                Specs = new[,] { { "Loại tàu bay", "A318 / A319 / A320 / A321 (cả neo)", "" }, { "Khoá", "Có cơ cấu khoá (3)", "" }, { "Chốt bảo vệ", "Chốt cắt (shear pin)", "" } },
                Location = "Đầu cần đối diện vòng móc kéo (cuối thân ống, phía trong xưởng).",
                Usage = "Mở khoá (3) → bơm tay hạ bánh, nâng mũi cần ngang vị trí lắp → dắt cần vào sát càng tàu bay → đóng khoá (3) → lắc nhẹ, đảm bảo móc ôm sát.",
                Inspection = "Kiểm tra đầu móc không nứt, mòn, biến dạng; độ rơ; ghi chủng loại tàu bay trên cần còn đọc được.",
                Safety = "Sai loại đầu nối có thể làm hư càng mũi. Chỉ tháo cần khỏi tàu bay khi cần đã được tháo khỏi xe kéo đẩy.",
                Source = "M-096 mục 8.3.1, 8.4.1, 12.3.3 vị trí 4, 12.3.5, 12.5.2 (tr. 8-19 – 8-20, 12-4 – 12-9)",
            },
            new()
            {
                Id = "ngam_kep", Code = "CK-05", Title = "Ngàm kẹp đầu móc", Category = "Liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Towbar_Head_Jaw_L" }, new[] { "=Towbar_Head_Jaw_R" } },
                Out = new Vector3(0f, 1f, -0.4f),
                Summary = "Hai ngàm hình móc trên đầu móc nối, ôm lấy chốt kéo của càng mũi tàu bay. Khi mở khoá, ngàm mở ra để đưa chốt càng vào; đóng khoá thì ngàm ôm sát, giữ cần không tuột khi kéo/đẩy.",
                Specs = new[,] { { "Số ngàm", "2 (trái, phải)", "" }, { "Điều khiển bởi", "Cần khoá đầu móc", "" } },
                Location = "Mặt trên đầu móc nối, sát mút cần phía tàu bay.",
                Usage = "Mở khoá trước khi đưa đầu cần vào càng; sau khi đóng khoá, lắc nhẹ cần để chắc ngàm đã ôm sát chốt càng.",
                Inspection = "Ngàm không nứt, mòn, cong; đóng/mở nhẹ nhàng, khi đóng không còn khe hở.",
                Safety = "Không đưa tay vào giữa ngàm và chốt càng khi đóng khoá.",
                Source = "M-096 mục 8.3.1 a), d), e); 12.5.2; 12.6 \"Đầu móc với càng tàu bay\" (tr. 12-10 – 12-11)",
            },
            new()
            {
                Id = "can_khoa", Code = "CK-06", Title = "Cần khoá đầu móc", Category = "Liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Towbar_Head_LockLever" } },
                Out = new Vector3(0f, 1f, 0f),
                Summary = "Cơ cấu khoá (3) của đầu móc nối: gạt cần để mở khoá trước khi lắp/tháo, gạt về để khoá ngàm quanh chốt càng mũi. Cơ cấu khoá đảm bảo đầu cần không tự tháo ra ngẫu nhiên.",
                Specs = new[,] { { "Vị trí trong hình M-096", "(3) Cơ cấu khoá", "" }, { "Thao tác", "Bằng tay", "" } },
                Location = "Thanh gạt trên mặt đầu móc nối, gốc xoay ở giá đứng trước ngàm.",
                Usage = "Lắp: mở khoá (3) → đưa cần vào càng → đóng khoá (3) → lắc nhẹ kiểm tra. Tháo: tháo cần khỏi xe trước → mở khoá (3) → nâng mũi cần → rút cần khỏi càng.",
                Inspection = "Kiểm tra cần khoá của móc với tàu bay: gạt được hết hành trình, tự giữ ở vị trí khoá, dây/chốt hãm còn đủ.",
                Safety = "Không kéo/đẩy khi cần khoá chưa về vị trí khoá.",
                Source = "M-096 mục 8.3.1, 8.4.1, 12.3.5, 12.5.2; 12.6 \"Kiểm tra cần khoá của móc với tàu bay\"",
            },
            new()
            {
                Id = "chot_cat", Code = "CK-07", Title = "Chốt bảo vệ (shear pin)", Category = "An toàn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Towbar_ShearPin_01" }, new[] { "=Towbar_ShearPin_02" } },
                Out = new Vector3(0f, 1f, 0f),
                Summary = "Chốt cắt lắp ở đầu kéo của cần, có đường kính không tiêu chuẩn. Chốt được tính toán để bị cắt đứt (gãy) trước khi lực kéo, lực đẩy hoặc lực xoắn lên càng trước tàu bay vượt giới hạn cho phép — hy sinh chốt để bảo vệ càng mũi.",
                Specs = new[,] { { "Đường kính", "Không tiêu chuẩn (riêng từng loại cần)", "" }, { "Bị cắt khi", "Quá tải kéo / đẩy / xoắn", "" }, { "Dụng cụ thay", "Cờ-lê cỡ 10–14 (một số loại)", "" } },
                Location = "Tấm nối giữa thân ống và đầu móc nối (màu đỏ).",
                Usage = "Khi chốt đứt: dừng ngay, báo người chỉ huy. Thay chốt: tháo cần khỏi xe, hạ bánh đỡ cần, đưa xe ra, nâng mũi cần, mở khoá và rút cần ra; thay chốt đúng quy cách rồi móc nối lại.",
                Inspection = "Chốt đúng mã, nguyên vẹn, lắp đủ, không bị thay bằng bu-lông hoặc chốt thường.",
                Safety = "Không tái sử dụng chốt đã biến dạng/đứt; xác định nguyên nhân quá tải trước khi thay.",
                Source = "M-096 mục 12.3.6, 12.5.3, 12.6 (tr. 12-5, 12-9, 12-11); Danh mục linh kiện (Thiết bị liên quan)",
            },
            new()
            {
                Id = "chot_du_phong", Code = "CK-08", Title = "Chốt dự phòng & giá giữ", Category = "An toàn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Towbar_ShearPin_Holder", "=Towbar_ShearPin_Spare_01", "=Towbar_ShearPin_Spare_02" } },
                Out = new Vector3(1f, 0.2f, 0f),
                Summary = "Chốt an toàn dự phòng (1 hoặc 2 cái tuỳ loại cần) cắm sẵn trên giá bắt ở thân cần, để thay ngay khi chốt bảo vệ bị cắt sau sự cố.",
                Specs = new[,] { { "Số lượng", "1 hoặc 2 (tuỳ loại cần)", "chốt" }, { "Chủng loại", "Đúng loại cần và loại tàu bay", "" } },
                Location = "Giá thép nhỏ bên hông thân ống, gần đầu móc nối (nhãn vàng).",
                Usage = "Lấy chốt dự phòng đúng chủng loại để thay chốt bảo vệ đã đứt (xem chốt bảo vệ); sau khi thay, bổ sung lại chốt dự phòng.",
                Inspection = "Kiểm tra số lượng chốt dự phòng (1 hoặc 2 tuỳ loại cần), đúng chủng loại phù hợp với loại tàu bay kéo/đẩy, còn nguyên.",
                Safety = "Không thay chốt bảo vệ bằng bu-lông hoặc chốt không được phê chuẩn.",
                Source = "M-096 mục 12.6 (tr. 12-11) — vị trí (6) chốt an toàn dự phòng; vị trí giá theo mô hình 3D",
            },
            new()
            {
                Id = "bom_tay", Code = "CK-09", Title = "Cơ cấu bơm tay nâng hạ", Category = "Nâng hạ", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Towbar_Lift_Pump", "=Towbar_Lift_PumpHandle" } },
                Out = new Vector3(0f, 1f, 0f),
                Summary = "Bơm thuỷ lực bằng tay (vị trí 3 trong M-096) điều chỉnh độ cao thân cần cho khớp chiều cao càng trước từng loại tàu bay A318–A321, hoặc nâng vòng móc ngang chốt kéo trên xe. Bơm đẩy dầu sang xy lanh để hạ bánh (nâng mũi cần) hoặc thu bánh lên.",
                Specs = new[,] { { "Vị trí trong hình M-096", "(3) Cơ cấu bơm nâng hạ", "" }, { "Truyền động", "Thuỷ lực, bơm tay", "" } },
                Location = "Trên thân ống, phía sau xy lanh nâng hạ; tay bơm nằm dọc trên xy lanh.",
                Usage = "Bơm tay để hạ bánh xe, nâng mũi cần ngang vị trí lắp; sau khi đã lắp cần vào xe kéo đẩy, bơm để thu bánh lên, đảm bảo bánh không chạm đất.",
                Inspection = "Bơm hoạt động, tay bơm không cong; giữ được cao độ (không tự tụt); mức dầu thuỷ lực đủ.",
                Safety = "Tránh để tay/chân trong vùng kẹp khi nâng hạ. Chỉ thu bánh khi cần đã lắp vào xe kéo đẩy.",
                Source = "M-096 mục 8.3.1 b), f), 8.3.2 a), 12.3.3 vị trí 3, 12.3.4, 12.6",
            },
            new()
            {
                Id = "xy_lanh", Code = "CK-10", Title = "Xy lanh thuỷ lực & ống dầu", Category = "Nâng hạ", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Towbar_Lift_Cylinder", "=Towbar_Lift_Hose" } },
                Out = new Vector3(0.6f, 1f, 0f),
                Summary = "Xy lanh thuỷ lực nhận dầu từ bơm tay qua ống dầu, đẩy khung giá đỡ bánh xe để nâng/hạ thân cần, điều chỉnh độ cao cho phù hợp càng trước của các loại A318–A321.",
                Specs = new[,] { { "Dẫn động", "Thuỷ lực", "" }, { "Tác động lên", "Khung giá đỡ bánh xe", "" } },
                Location = "Trên thân ống giữa cần, cần piston nối vào đỉnh khung bánh xe.",
                Usage = "Không thao tác trực tiếp; xy lanh duỗi/thu theo thao tác bơm tay.",
                Inspection = "Quan sát rò rỉ dầu ở đầu xy lanh và các đầu nối ống; ống dầu không nứt, phồng, cọ xát.",
                Safety = "Rò dầu hoặc không giữ được cao độ → không dùng cần, báo bảo dưỡng.",
                Source = "M-096 mục 12.3.4, 12.6 \"Quan sát rò rỉ dầu ở đầu xilanh\" (tr. 12-5, 12-10)",
            },
            new()
            {
                Id = "khung_banh", Code = "CK-11", Title = "Khung giá đỡ bánh xe", Category = "Bánh & khung", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Towbar_Frame", "=Towbar_Axle" } },
                Out = new Vector3(1f, 0f, 0f),
                Summary = "Khung giá đỡ mang trục và hai bánh xe, xoay quanh bản lề dưới thân ống. Xy lanh thuỷ lực đẩy khung để hạ bánh (nâng mũi cần) hoặc thu bánh lên khi cần đã lắp vào xe.",
                Specs = new[,] { { "Bánh xe", "2", "bánh" }, { "Điều chỉnh độ cao", "Bằng xy lanh thuỷ lực", "" } },
                Location = "Dưới giữa thân ống, bản lề ngay dưới xy lanh.",
                Usage = "Bánh hạ: dắt cần bằng tay, căn cao độ. Bánh thu: khi kéo/đẩy tàu bay, bánh không được chạm đất.",
                Inspection = "Khung, bản lề, trục không cong, nứt; chốt bản lề đủ.",
                Safety = "Không đứng/đặt chân dưới khung khi nâng hạ.",
                Source = "M-096 mục 12.3.4 (tr. 12-5), 8.3.1 f)",
            },
            new()
            {
                Id = "banh_xe", Code = "CK-12", Title = "Bánh xe 4.00-4", Category = "Bánh & khung", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Towbar_Wheel_L" }, new[] { "=Towbar_Wheel_R" } },
                Summary = "Hai bánh hơi cỡ 4.00-4 đỡ cần kéo khi di chuyển trên sân đỗ hoặc trong xưởng. Thu lên (không chạm đất) khi cần đã lắp vào xe và đang kéo/đẩy tàu bay.",
                Specs = new[,] { { "Cỡ lốp", "4.00-4", "" }, { "Áp suất hơi", "7", "bar" }, { "Số bánh", "2", "" } },
                Location = "Hai bên khung giá đỡ, dưới giữa cần.",
                Usage = "Dắt/chỉnh vị trí cần bằng tay khi bánh hạ; tốc độ khi cần được xe kéo đi ≤ 25 km/h.",
                Inspection = "Tình trạng lốp, áp suất hơi 7 bar, trục và vòng bi.",
                Safety = "Không suy áp suất từ bánh của xe kéo sang bánh cần kéo.",
                Source = "M-096 mục 12.3.4, 12.6 (tr. 12-5, 12-10); Danh mục linh kiện (Thiết bị liên quan)",
            },
        };
    }
}
