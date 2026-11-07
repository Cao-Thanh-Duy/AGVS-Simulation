using AGVS.Training;
using UnityEngine;
using Entry = AGVS.Editor.ExploreCatalogEntry;

namespace AGVS.Editor
{
    /// <summary>
    /// Danh mục bộ phận tìm hiểu được của dolly hành lý 5 feet: nội dung từ giáo trình VJC-VJAA-M-095 (Phụ lục 2, checklist
    /// bảo dưỡng hằng ngày; quy định ≤ 4 dolly, tổng dài ≤ 12,2 m) + "Danh mục linh kiện xe kéo AGVS" (sheet Thiết bị
    /// liên quan), gắn với object trong FBX Dolly (bảng tên theo issue LVS-EQ-02 #76; tên cũ → mới:
    /// AGVS_Model_3D/Equipment/Dolly/04_Docs/Dolly_rename_map.csv). Mã nội bộ DL-xx.
    /// Gốc Dolly = tâm khoen càng kéo (cao 0,29 m), +Z = phía càng kéo; thân dolly nằm về phía −Z.
    /// Mẫu tên: "=Tên" đúng object; "Tiền tố*" mọi object bắt đầu bằng tiền tố (vd. "Dolly_Roller_L_*" = 6 con lăn);
    /// "Tên" object và các con (vd. chốt + xích/tay nắm).
    /// </summary>
    internal static class DollyExploreCatalog
    {
        internal static readonly Entry Overview = new()
        {
            Id = "tong_quan", Code = "DL-00", Title = "Dolly hành lý 5 feet", Category = "Tổng quan", Zone = PartZone.Exterior,
            Summary = "Rơ-moóc chuyên dùng chở thùng (container) hành lý LD1, LD2, LD3… trên sân đỗ. Các dolly nối với nhau thành đoàn, được xe đầu kéo (F4D) kéo từ kho/nhà ga ra tàu bay và ngược lại. Sàn có hai dãy con lăn và có thể quay tròn 360°.",
            Specs = new[,] { { "Lọt lòng sàn rộng (chốt hãm phải → trái)", "1.560", "mm" }, { "Lọt lòng sàn dài", "1.575", "mm" }, { "Chiều cao mặt sàn", "508", "mm" }, { "Trọng tải tối đa", "1.600", "kg" }, { "Sàn quay", "360", "°" }, { "Đoàn kéo tối đa", "4 dolly, tổng dài ≤ 12,2 m", "" } },
            Location = "Dolly đặt trên sàn xưởng, càng kéo duỗi về phía trước, cao ngang họng móc kéo sau của xe F4D.",
            Usage = "Đi quanh dolly để tìm từng bộ phận: nhìn vào bộ phận để làm sáng, bấm E để mở thẻ thông tin. Người lái xe đầu kéo kiểm tra, bảo dưỡng dolly hằng ngày trước khi đưa vào sử dụng.",
            Inspection = "Hằng ngày (M-095 PL2 mục 4–5): chốt an toàn sau và hông; hệ thống phanh (cam, cần phanh, má phanh); khung và con lăn (rulo); bánh trước và sau; càng chữ A, móc kéo.",
            Safety = "Xe đầu kéo không kéo quá 4 dolly, tổng chiều dài các dolly ≤ 12,2 m (không kể cần kéo). Chỉ tháo dolly khi xe đã dừng hẳn; không vừa chạy vừa xả dolly. Không đứng giữa xe và dolly khi lùi đấu nối.",
            Source = "M-095 Phụ lục 2 mục 1–2, 4–5 (tr. 9-8 – 9-11); quy định khai thác (giới hạn đoàn dolly)",
        };

        internal static readonly Entry[] Entries =
        {
            new()
            {
                Id = "khung", Code = "DL-01", Title = "Khung dolly", Category = "Khung", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Dolly_Frame" } },
                Out = new Vector3(1f, -0.2f, 0f),
                Summary = "Khung chế tạo từ các thanh sắt công nghiệp hàn nối chắc chắn — nền đỡ sàn xoay, hai trục bánh, càng kéo và móc kéo sau.",
                Specs = new[,] { { "Kết cấu", "Thép hàn", "" }, { "Trọng tải tối đa", "1.600", "kg" } },
                Location = "Khung dầm sơn xanh dưới sàn con lăn, nối hai trục bánh.",
                Usage = "Đặt tải đúng vị trí trên sàn, khoá tải (chốt an toàn) trước khi di chuyển.",
                Inspection = "Toàn bộ khung: không nứt, võng, móp bất thường; mối hàn và bề mặt chịu tải còn tốt.",
                Safety = "Không kéo dolly quá tải hoặc khung móp bất thường → đưa về xưởng sửa chữa.",
                Source = "M-095 PL2 mục 3a, 5 \"Khung và bánh xe\" (tr. 9-9, 9-11)",
            },
            new()
            {
                Id = "san_xoay", Code = "DL-02", Title = "Sàn xoay & thanh dẫn hướng", Category = "Sàn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Dolly_Deck_Turntable" }, new[] { "=Dolly_TurntableLock" } },
                Out = new Vector3(0f, 0.3f, 1f),
                Summary = "Mặt sàn đặt trên mâm xoay, quay được tròn 360° để xoay hướng thùng hàng khi xếp dỡ ở hai bên tàu bay. Thanh dẫn hướng hai đầu dọc giữ thùng không trượt theo chiều dọc dolly. Cần khoá (núm đỏ) trên dầm ngang trước giữ sàn không tự xoay khi kéo.",
                Specs = new[,] { { "Góc quay sàn", "360", "°" }, { "Lọt lòng", "1.560 × 1.575", "mm" }, { "Khoá sàn xoay", "Cần gạt + chốt", "" } },
                Location = "Toàn bộ mặt sàn phía trên khung, quay quanh tâm dolly; cần khoá sàn ở dầm ngang phía càng kéo.",
                Usage = "Mở khoá, xoay sàn về đúng hướng xếp dỡ khi dolly đã dừng; đóng khoá sàn và khoá chốt an toàn trước khi kéo.",
                Inspection = "Sàn xoay êm, không kẹt; thanh dẫn không cong, không kẹt dị vật; cần khoá sàn gài chắc.",
                Safety = "Không xoay sàn khi đang có người đứng/đẩy thùng trên con lăn.",
                Source = "M-095 PL2 mục 2 (sàn quay 360°), 3a (tr. 9-8 – 9-9); thanh dẫn hướng theo mô hình 3D",
            },
            new()
            {
                Id = "con_lan", Code = "DL-03", Title = "Dãy con lăn", Category = "Sàn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "Dolly_Roller_L_*" }, new[] { "Dolly_Roller_R_*" } },
                Out = new Vector3(0f, 1f, 0f),
                Summary = "Bề mặt chịu tải gồm 02 dãy con lăn hình ống, các trục song song nhau; ổ đỡ thường là ổ bi cầu. Thùng hàng lăn trên con lăn để đưa lên/xuống dolly.",
                Specs = new[,] { { "Số dãy", "2 (× 6 con lăn trên mô hình)", "" }, { "Đường kính con lăn", "89", "mm" }, { "Khoảng cách 2 trục con lăn", "254 hoặc 305 (mô hình: 254)", "mm" }, { "Ổ đỡ", "Ổ bi cầu", "" } },
                Location = "Hai dãy trên mặt sàn, hai bên lối đi giữa.",
                Usage = "Đẩy thùng có kiểm soát trên con lăn rồi gài chốt an toàn trước khi kéo.",
                Inspection = "Con lăn (rulo) quay tự do, không kẹt cứng, không mất chốt, không gãy; trục còn chắc.",
                Safety = "Không đưa tay vào khe con lăn khi thùng đang chuyển động.",
                Source = "M-095 PL2 mục 3a, 5 \"Toàn bộ khung, rulo\" (tr. 9-9, 9-11)",
            },
            new()
            {
                Id = "loi_di", Code = "DL-04", Title = "Lối đi giữa (sàn thao tác)", Category = "Sàn", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Dolly_Walkway" } },
                Out = new Vector3(0f, 1f, 0f),
                Summary = "Mặt sàn bố trí giữa 2 dãy con lăn để người xếp dỡ đi lại, đẩy và hiệu chỉnh vị trí thùng trên dolly khi cần.",
                Specs = new[,] { { "Vị trí", "Giữa 2 dãy con lăn", "" } },
                Location = "Dải tấm chống trượt chạy dọc giữa sàn, giữa 2 dãy con lăn.",
                Usage = "Chỉ bước lên khi dolly đã dừng hẳn và phanh; đứng trên lối đi, không đứng trên con lăn.",
                Inspection = "Tấm sàn không thủng, không trơn trượt, không lỏng.",
                Safety = "Không đứng trên dolly khi đoàn đang di chuyển.",
                Source = "M-095 PL2 mục 3a (tr. 9-9)",
            },
            new()
            {
                Id = "chot_an_toan", Code = "DL-05", Title = "Chốt an toàn (sau & hông)", Category = "Giữ tải", Zone = PartZone.Exterior,
                Pieces = new[]
                {
                    new[] { "Dolly_StopPin_Side_L" }, new[] { "Dolly_StopPin_Side_R" },
                    new[] { "Dolly_StopPin_Rear_L" }, new[] { "Dolly_StopPin_Rear_R" },
                },
                Out = new Vector3(0f, 1f, 0f),
                Summary = "Chốt an toàn giữ thùng không trượt ra ngoài khi dolly di chuyển trên sân đỗ. Chốt hông (hai bên, theo phương xếp hàng) có lò xo và tay nắm; khoảng giữa hai chốt hông là chiều rộng lọt lòng 1.560 mm. Chốt sau có dây xích giữ chốt và khoá chốt tự động.",
                Specs = new[,] { { "Chốt hông", "2, lò xo + tay nắm", "" }, { "Chốt sau", "2, xích giữ + khoá tự động", "" }, { "Khoảng cách 2 chốt hông", "1.560", "mm" } },
                Location = "Chốt hông ở giữa hai mép trái, phải của sàn; chốt sau ở mép sau sàn (phía móc kéo sau). Sơn vàng, tay nắm chốt hông đỏ.",
                Usage = "Hạ chốt khi đẩy thùng lên/xuống; đặt thùng xong thì bật/gài chốt và xác nhận chốt ở vị trí khoá.",
                Inspection = "Chốt bật lên được, lò xo còn, không nghiêng, không mất tay nắm; khoá chốt tự động còn tác dụng; đủ số lượng.",
                Safety = "Không kéo dolly có tải khi chốt không khoá. Chốt hông mất/hư/nghiêng → không dùng.",
                Source = "M-095 PL2 mục 3a, 4, 5 \"An toàn\" (tr. 9-9 – 9-11)",
            },
            new()
            {
                Id = "banh_xe", Code = "DL-06", Title = "Cụm bánh trước và sau", Category = "Bánh & chuyển hướng", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Dolly_Wheel_FL" }, new[] { "=Dolly_Wheel_FR" }, new[] { "=Dolly_Wheel_RL" }, new[] { "=Dolly_Wheel_RR" } },
                Summary = "Bốn cụm bánh đỡ tải và cho dolly chuyển hướng theo càng kéo: 02 cụm bánh sau trên trục cố định, 02 cụm bánh trước trên cầu chuyển hướng.",
                Specs = new[,] { { "Số bánh", "4", "" }, { "Bánh sau", "Trục cố định", "" }, { "Bánh trước", "Cầu chuyển hướng", "" } },
                Location = "Bốn góc dưới khung.",
                Usage = "Kéo êm, quan sát vệt bánh của dolly khi vào cua.",
                Inspection = "Bánh không quấn ni-lông, không rơ lỏng, không hư bạc đạn; bánh cao su không bể, không mòn vẹt.",
                Safety = "Bánh kẹt hoặc đảo làm dolly mất ổn định → kéo dolly về xưởng sửa.",
                Source = "M-095 PL2 mục 3b, 5 \"Khung và bánh xe\" (tr. 9-9, 9-11)",
            },
            new()
            {
                Id = "cau_truoc", Code = "DL-07", Title = "Cầu trước chuyển hướng", Category = "Bánh & chuyển hướng", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Dolly_Axle_Front" } },
                Out = new Vector3(0f, 0f, 1f),
                Summary = "Cụm cầu trước mang hai bánh trước, quay quanh mâm xoay dưới khung theo hướng càng kéo — quyết định bán kính quay vòng và độ dễ di chuyển của dolly. Dolly chở container đơn nhỏ thường dùng kiểu chuyển hướng trục cầu trước, góc quay tới 45°.",
                Specs = new[,] { { "Kiểu (mô hình)", "Chuyển hướng trục cầu trước", "" }, { "Góc quay tối đa", "45", "°" } },
                Location = "Dưới đầu dolly (phía càng kéo); càng chữ A bắt bản lề vào cầu này.",
                Usage = "Không điều khiển trực tiếp; cầu xoay theo càng kéo khi xe đầu kéo vào cua.",
                Inspection = "Mâm xoay không kẹt, không rơ; trục và bạc không mòn.",
                Safety = "Vào cua gấp làm dolly lật hoặc va chạm — giữ tốc độ thấp khi quay đầu.",
                Source = "M-095 PL2 mục 3b-i (tr. 9-9)",
            },
            new()
            {
                Id = "truc_sau", Code = "DL-08", Title = "Trục sau cố định", Category = "Bánh & chuyển hướng", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Dolly_Axle_Rear" } },
                Out = new Vector3(0f, -0.3f, -1f),
                Summary = "Trục cố định mang 02 cụm bánh sau; cùng mang tang trống phanh của dolly.",
                Specs = new[,] { { "Kiểu", "Trục cố định", "" } },
                Location = "Dưới đuôi dolly, gần móc kéo sau.",
                Usage = "Không điều khiển trực tiếp.",
                Inspection = "Trục không cong; ổ bi bánh sau không rơ, không kêu.",
                Safety = "Trục cong làm dolly kéo lệch → không đưa vào đoàn.",
                Source = "M-095 PL2 mục 3b-i (tr. 9-9)",
            },
            new()
            {
                Id = "phanh", Code = "DL-09", Title = "Hệ thống phanh", Category = "Phanh", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Dolly_Brake_Drum_RL" }, new[] { "=Dolly_Brake_Drum_RR" }, new[] { "=Dolly_Brake_Cable" } },
                Out = new Vector3(1f, -0.4f, 0f),
                Summary = "Phanh tang trống (hoặc má guốc) giữ dolly đứng yên trên sân đỗ, kể cả chỗ hơi dốc, trơn. Phanh liên động với càng kéo: dựng càng đứng vuông góc mặt đất thì thanh kéo/dây cáp căng ra, đóng phanh; hạ càng chạm đất là kiểu phanh tự động (tuỳ thiết kế).",
                Specs = new[,] { { "Kiểu phanh", "Tang trống hoặc má guốc", "" }, { "Tác động", "Bằng tay (dựng càng) hoặc tự động", "" } },
                Location = "Tang trống phía trong hai bánh sau; cáp phanh chạy dưới khung từ bản lề càng kéo về hai tang trống.",
                Usage = "Đặt càng kéo về vị trí phanh khi tách dolly khỏi xe; xác nhận phanh đã nhả trước khi kéo.",
                Inspection = "Cam, cần phanh, má phanh: cần phanh không cong gãy, má phanh không mòn, cam không mòn và còn tác dụng; cơ cấu liên động hoạt động.",
                Safety = "Không xếp dỡ khi dolly có nguy cơ trôi. Không kéo khi phanh chưa nhả.",
                Source = "M-095 PL2 mục 3c, 5 \"Hệ thống phanh\" (tr. 9-10)",
            },
            new()
            {
                Id = "cang_keo", Code = "DL-10", Title = "Càng kéo chữ A & vòng kéo", Category = "Liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Dolly_Drawbar", "=Dolly_Drawbar_Eye" } },
                Out = new Vector3(0f, 0.6f, 1f),
                Summary = "Càng chữ A lắp phía trước dolly, thẳng góc với chiều tiến lùi, truyền lực kéo từ xe đầu kéo (hoặc dolly phía trước). Vòng kéo ở mút càng cắm vào chốt móc kéo; nhấc càng dựng đứng lên thì dolly phanh.",
                Specs = new[,] { { "Kiểu", "Càng chữ A", "" }, { "Nối với", "Móc kéo sau F4D / dolly phía trước", "" } },
                Location = "Đầu dolly, bản lề ở cầu trước, vòng kéo ở mút càng.",
                Usage = "Căn vòng càng vào họng móc kéo, hạ chốt chặn hết hành trình và kiểm tra khoá; với dolly, hạ càng về vị trí làm việc theo thiết kế.",
                Inspection = "Càng chữ A không mất bu-lông giữ, chốt không rơ lỏng; vòng kéo không mòn, biến dạng.",
                Safety = "Không kéo khi càng chưa khoá hoặc bị cong. Không đứng giữa xe và dolly khi lùi đấu nối.",
                Source = "M-095 PL2 mục 3c, 5 \"Càng chữ A\" (tr. 9-10 – 9-11); Danh mục linh kiện (Thiết bị liên quan)",
            },
            new()
            {
                Id = "tay_nam_cang", Code = "DL-11", Title = "Tay nắm càng", Category = "Liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Dolly_Drawbar_Handle" } },
                Out = new Vector3(0f, 1f, 0.3f),
                Summary = "Tay nắm trên càng kéo để người thao tác nhấc, dựng hoặc hạ càng và dắt dolly bằng tay khi đấu nối.",
                Specs = new[,] { { "Vị trí", "Sát vòng kéo", "" } },
                Location = "Quai sơn đỏ trên cổ càng, ngay sau vòng kéo.",
                Usage = "Nắm tay nắm nhấc càng đưa vòng kéo tới họng móc, hoặc dựng càng đứng để phanh dolly.",
                Inspection = "Tay nắm càng không mất, không gãy.",
                Safety = "Giữ chắc tay nắm khi nhấc càng — càng rơi có thể dập chân.",
                Source = "M-095 PL2 mục 5 \"Tay nắm càng bị mất hoặc gãy\" (tr. 9-11)",
            },
            new()
            {
                Id = "moc_sau", Code = "DL-12", Title = "Móc kéo sau & chốt", Category = "Liên kết", Zone = PartZone.Exterior,
                Pieces = new[] { new[] { "=Dolly_RearHitch", "=Dolly_RearHitch_Pin" } },
                Out = new Vector3(0f, 0.4f, -1f),
                Summary = "Móc gắn phía sau dolly để nối thêm dolly kế tiếp trong đoàn kéo. Chốt sau có dây xích giữ chốt và khoá chốt tự động.",
                Specs = new[,] { { "Giữ chốt", "Dây xích", "" }, { "Đoàn kéo tối đa", "4 dolly, tổng dài ≤ 12,2 m", "" } },
                Location = "Chính giữa đuôi dolly.",
                Usage = "Đưa vòng càng của dolly sau vào móc, hạ chốt hết hành trình; kiểm tra chốt ở cả hai đầu đoàn xe.",
                Inspection = "Chốt sau không mất, còn dây xích giữ chốt, khoá chốt tự động còn tác dụng; họng móc không mòn, nứt mối hàn.",
                Safety = "Thiếu chốt hoặc chốt lỏng có thể làm tuột đoàn dolly. Chỉ nối số dolly trong giới hạn khai thác.",
                Source = "M-095 PL2 mục 3c, 5 \"An toàn\" (tr. 9-10 – 9-11); quy định ≤ 4 dolly",
            },
        };
    }
}
