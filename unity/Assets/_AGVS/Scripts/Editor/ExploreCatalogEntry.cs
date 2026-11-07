using AGVS.Training;
using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Một bộ phận tìm hiểu được trong danh mục của một xe (F16DExploreCatalog, F4DExploreCatalog): nội dung PartInfo +
    /// mẫu tên object trong FBX. Mẫu tên: "Tên" = object đó và mọi con; "=Tên" = chỉ đúng object đó; "Tiền tố*" = mọi
    /// object bắt đầu bằng tiền tố (không lấy con). Mỗi nhóm trong Pieces là một cụm có chấm riêng (vd. 4 bánh xe).
    /// </summary>
    internal sealed class ExploreCatalogEntry
    {
        public string Id, Code, Title, Category;
        public PartZone Zone;
        public string[][] Pieces;
        /// <summary>Hướng "ra ngoài" (local xe) để đặt chấm trên mặt bộ phận; null = tự tính từ tâm xe.</summary>
        public Vector3? Out;
        /// <summary>Điểm neo đặt tay theo từng cụm (local xe); null/thiếu = tự tính từ hộp bao của cụm.</summary>
        public Vector3[][] PieceAnchors;
        public bool EntersCabin;
        public string Summary, Location, Usage, Inspection, Safety, Source;
        public string[,] Specs;
        /// <summary>"Xem hoạt động" (tuỳ chọn): demo chính trước, demo phụ sau; object ghi theo tên trong FBX, builder tìm và gán.</summary>
        public PartDemo[] Demos;
    }
}
