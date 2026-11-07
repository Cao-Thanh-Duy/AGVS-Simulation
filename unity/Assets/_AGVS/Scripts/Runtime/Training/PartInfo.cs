using System;
using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Nội dung tìm hiểu của một bộ phận xe. Giảng viên điền trong Inspector
    /// (Assets/_AGVS/ScriptableObjects/Training/&lt;Xe&gt;), không cần sửa code hay cảnh.
    /// Thẻ thông tin hiện trước: mã, tên, nhóm, tác dụng, thông số chính, kiểm tra trước ca;
    /// bấm "Chi tiết" mới hiện vị trí, cách sử dụng, lưu ý và nguồn tài liệu.
    /// </summary>
    [CreateAssetMenu(menuName = "AGVS/Training/Thông tin bộ phận", fileName = "PartInfo")]
    public sealed class PartInfo : ScriptableObject
    {
        [Tooltip("Mã định danh, không đổi sau khi đã gắn vào xe")]
        [SerializeField] private string _id;
        [Tooltip("Mã tra cứu theo danh mục linh kiện (vd. F16D-009); để trống nếu bộ phận chưa có trong danh mục")]
        [SerializeField] private string _code;
        [Tooltip("Tên hiển thị dưới tâm ngắm và tiêu đề bảng thông tin")]
        [SerializeField] private string _title;
        [Tooltip("Nhóm: Tổng quan, Khung & liên kết, Động lực, Bánh & lái, Đèn, Cabin, Điều khiển, An toàn...")]
        [SerializeField] private string _category;
        [Tooltip("Tác dụng — 1–3 câu ngắn, hiện ngay trên thẻ")]
        [TextArea(3, 12)] [SerializeField] private string _summary;
        [Tooltip("Bảng thông số: nhãn, giá trị, đơn vị (3–5 dòng đầu hiện trên thẻ)")]
        [SerializeField] private List<Spec> _specs = new();
        [Tooltip("Ảnh minh hoạ (tuỳ chọn; để trống thì cảnh tự chụp ảnh bộ phận từ mô hình 3D)")]
        [SerializeField] private Sprite _image;
        [Tooltip("Vị trí / nhận dạng trên xe")]
        [TextArea(2, 8)] [SerializeField] private string _location;
        [Tooltip("Cách sử dụng / thao tác")]
        [TextArea(2, 10)] [SerializeField] private string _usage;
        [Tooltip("Kiểm tra trước ca")]
        [TextArea(2, 10)] [SerializeField] private string _inspection;
        [Tooltip("Lưu ý an toàn / dấu hiệu bất thường (hiện nổi bật)")]
        [TextArea(2, 6)] [SerializeField] private string _safetyNote;
        [Tooltip("Nguồn tài liệu, vd. M-096 mục 2.3.2.7, trang 2-6")]
        [SerializeField] private string _source;

        public string Id => _id;
        public string Code => _code;
        public string Title => _title;
        public string Category => _category;
        public string Summary => _summary;
        public IReadOnlyList<Spec> Specs => _specs;
        public Sprite Image => _image;
        public string Location => _location;
        public string Usage => _usage;
        public string Inspection => _inspection;
        public string SafetyNote => _safetyNote;
        public string Source => _source;

        /// <summary>Chỉ dùng cho công cụ Editor tạo dữ liệu mẫu lần đầu.</summary>
        public void InitPlaceholder(string id, string title, string category, string summary, IEnumerable<Spec> specs, string safetyNote)
        {
            _id = id;
            _title = title;
            _category = category;
            _summary = summary;
            _specs = new List<Spec>(specs);
            _safetyNote = safetyNote;
        }

        /// <summary>Chỉ dùng cho công cụ Editor nạp nội dung từ danh mục linh kiện.</summary>
        public void InitFromCatalog(string id, string code, string title, string category, string summary, IEnumerable<Spec> specs,
            string location, string usage, string inspection, string safetyNote, string source)
        {
            InitPlaceholder(id, title, category, summary, specs, safetyNote);
            _code = code;
            _location = location;
            _usage = usage;
            _inspection = inspection;
            _source = source;
        }

        [Serializable]
        public sealed class Spec
        {
            [SerializeField] private string _label;
            [SerializeField] private string _value;
            [SerializeField] private string _unit;

            public Spec(string label, string value = "", string unit = "")
            {
                _label = label;
                _value = value;
                _unit = unit;
            }

            public string Label => _label;
            public string Value => _value;
            public string Unit => _unit;
        }
    }
}
