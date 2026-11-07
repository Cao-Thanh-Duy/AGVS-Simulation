using UnityEngine;

namespace AGVS.Editor
{
    /// <summary>
    /// Thông số riêng của một xe cho <see cref="VehicleExploreBuilder"/>: cảnh, danh mục bộ phận, chỗ ngồi/ra xe, chữ
    /// trên UI. Toạ độ local theo gốc xe (mét, đầu xe +Z, tay lái bên trái = phía −X).
    /// </summary>
    internal sealed class VehicleExploreSpec
    {
        /// <summary>Mã xe: tên object gốc trong cảnh, thư mục + tiền tố PartInfo (PI_&lt;Code&gt;_…).</summary>
        public string Code;
        public string ScenePath;
        public string LookProfilePath;
        public ExploreCatalogEntry Overview;
        public ExploreCatalogEntry[] Entries;

        /// <summary>Tâm xe: hướng "ra ngoài" để đặt chấm bộ phận tính từ điểm này.</summary>
        public Vector3 VehicleLocalCenter;
        /// <summary>Tâm xoay của chế độ 360° ngoại thất và khoảng cách camera khi nhìn toàn xe.</summary>
        public Vector3 OrbitLocalCenter;
        public float OrbitDistance;
        /// <summary>Mắt người lái khi ngồi (trục Z của điểm này = hướng nhìn).</summary>
        public Vector3 SeatEyeLocal;
        /// <summary>Chỗ đứng sau khi ra khỏi cabin; quay mặt theo SeatExitYaw (độ, local xe).</summary>
        public Vector3 SeatExitLocal;
        public float SeatExitYaw;
        /// <summary>Chỗ người học đứng lúc bắt đầu và điểm (local xe) người học quay mặt về.</summary>
        public Vector3 PlayerStartLocal;
        public Vector3 PlayerLookLocal;
        /// <summary>Khoang người lái: camera dò điểm nhìn bộ phận cabin không được ra ngoài hộp này.</summary>
        public Bounds CabinInterior;

        /// <summary>
        /// Có ghế lái/cabin không. Thiết bị (cần kéo đẩy, dolly) = false: không dựng SeatAnchor/SeatExit, bỏ chế độ cabin
        /// (Seat*, CabinInterior không dùng).
        /// </summary>
        public bool HasCabin = true;
        /// <summary>Danh từ chỉ đối tượng trong câu hướng dẫn trên UI ("xe", "cần kéo đẩy", "dolly").</summary>
        public string Noun = "xe";

        public string UiTitle, UiSubtitle;
        /// <summary>Chữ trên biển thông tin trong xưởng: thay chữ có chứa BoardTextMatch bằng BoardText.</summary>
        public string BoardTextMatch, BoardText;
        /// <summary>
        /// Cảnh có tương tác cũ (PartInfoInteractable, DashboardInteractable… + collider gắn thẳng trên mesh xe, của
        /// TrainingUI): gỡ đi, vì collider trên mesh chặn tia ngắm trước collider của VehiclePart.
        /// </summary>
        public bool StripLegacyInteraction;
        /// <summary>
        /// Bổ sung object còn thiếu vào xe trong cảnh trước khi gán bộ phận (vd. đèn báo số L của F4D — FBX riêng). Chạy
        /// lại builder thì hàm này phải tự xoá bản cũ.
        /// </summary>
        public System.Action<Transform> PrepareVehicle;
        /// <summary>Gắn cửa cabin mở được (xe, nhóm [Explore]) — vd. F16D: hoạt cảnh đi tới cửa + mở cửa khi vào ghế lái.</summary>
        public System.Action<Transform, Transform> AddDoors;

        public string InfoFolder => $"Assets/_AGVS/ScriptableObjects/Training/{Code}";
    }
}
