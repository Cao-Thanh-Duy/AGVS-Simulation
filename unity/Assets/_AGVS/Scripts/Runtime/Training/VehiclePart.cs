using System.Collections.Generic;
using UnityEngine;

namespace AGVS.Training
{
    /// <summary>Khu vực của bộ phận: chỉ bộ phận thuộc khu vực đang xem mới bắt tia / hiện chấm.</summary>
    public enum PartZone
    {
        /// <summary>Đứng ngoài xe (đi bộ tự do hoặc xoay 360° quanh xe).</summary>
        Exterior = 0,
        /// <summary>Ngồi ghế lái / xem 360° trong cabin.</summary>
        Cabin = 1,
    }

    /// <summary>
    /// Một bộ phận tìm hiểu được trên xe. Không nằm trong FBX: builder tạo object riêng dưới gốc xe, giữ tham chiếu tới
    /// các renderer của mô hình (để làm sáng) và các MeshCollider con (để bắt tia, cũng là vật cản khi đi bộ).
    /// Điểm neo (chấm + tên) tính sẵn ở Editor theo toạ độ local của gốc xe — xe di chuyển thì điểm neo đi theo.
    /// </summary>
    public sealed class VehiclePart : MonoBehaviour
    {
        [Tooltip("Nội dung hiển thị")]
        [SerializeField] private PartInfo _info;
        [Tooltip("Khu vực: ngoài xe hoặc trong cabin")]
        [SerializeField] private PartZone _zone;
        [Tooltip("Gốc xe; điểm neo tính theo toạ độ local của gốc này")]
        [SerializeField] private Transform _vehicleRoot;
        [Tooltip("Renderer của mô hình được làm sáng khi nhắm / chọn")]
        [SerializeField] private List<Renderer> _renderers = new();
        [Tooltip("Collider bắt tia (object con do builder tạo)")]
        [SerializeField] private List<Collider> _colliders = new();
        [Tooltip("Điểm hiện chấm + tên (local theo gốc xe). Nhiều điểm khi bộ phận gồm nhiều cụm, vd. 4 bánh xe")]
        [SerializeField] private List<Vector3> _localAnchors = new();
        [Tooltip("Tâm bộ phận (local theo gốc xe) — camera 360° nhắm vào đây khi chọn")]
        [SerializeField] private Vector3 _localCenter;
        [Tooltip("Bán kính bao quanh bộ phận (m) — để camera 360° lùi vừa khung hình")]
        [SerializeField] private float _radius = 0.5f;
        [Tooltip("Hướng nhìn đẹp nhất tới bộ phận (local theo gốc xe, từ camera tới bộ phận)")]
        [SerializeField] private Vector3 _localViewDirection = Vector3.forward;
        [Tooltip("Ưu tiên khi nhiều bộ phận chồng nhau dưới tia nhắm: số lớn thắng (bộ phận nhỏ nằm trên bộ phận lớn)")]
        [SerializeField] private int _pickPriority;
        [Tooltip("Bộ phận này là lối vào cabin (cửa): khi nhắm vào thì bấm F để vào ghế lái")]
        [SerializeField] private bool _entersCabin;
        [Tooltip("Camera chụp ảnh xem trước không lùi xa hơn khoảng này (m); 0 = không giới hạn. Bộ phận trong cabin đặt bằng khoảng cách tới mắt người lái để camera không xuyên vách cabin")]
        [SerializeField] private float _previewMaxDistance;
        [Tooltip("Điểm đặt camera để nhìn rõ bộ phận (local theo gốc xe), builder dò sẵn để không bị vật khác che (vd. màn EDM sau vô-lăng). Chỉ dùng khi HasViewPoint")]
        [SerializeField] private Vector3 _localViewPoint;
        [SerializeField] private bool _hasViewPoint;
        [Tooltip("\"Xem hoạt động\": bộ phận tự chạy minh hoạ trên mô hình (builder nạp từ danh mục của xe); demo đầu là demo chính (phím V), demo sau là demo phụ (phím B)")]
        [SerializeField] private List<PartDemo> _demos = new();

        public PartInfo Info => _info;
        public IReadOnlyList<PartDemo> Demos => _demos;
        /// <summary>Demo chính (đầu tiên), null nếu không có.</summary>
        public PartDemo Demo => HasDemo ? _demos[0] : null;
        public bool HasDemo => _demos.Count > 0 && _demos[0] != null && !_demos[0].IsEmpty;
        public PartDemo GetDemo(int index) => index >= 0 && index < _demos.Count && _demos[index] != null && !_demos[index].IsEmpty ? _demos[index] : null;

        /// <summary>Builder gắn demo (các object trong demo đã được gán theo tên).</summary>
        public void SetDemos(List<PartDemo> demos) => _demos = demos ?? new List<PartDemo>();
        public PartZone Zone => _zone;
        public string Id => _info != null ? _info.Id : name;
        public string DisplayName => _info != null ? _info.Title : name;
        public IReadOnlyList<Renderer> Renderers => _renderers;
        public float Radius => _radius;
        public int PickPriority => _pickPriority;
        public bool EntersCabin => _entersCabin;
        public float PreviewMaxDistance => _previewMaxDistance;
        public bool HasViewPoint => _hasViewPoint;
        public Vector3 ViewPoint => _vehicleRoot.TransformPoint(_localViewPoint);

        /// <summary>Builder đặt điểm nhìn đã dò (không bị che).</summary>
        public void SetViewPoint(Vector3 localViewPoint)
        {
            _localViewPoint = localViewPoint;
            _hasViewPoint = true;
        }
        public Transform VehicleRoot => _vehicleRoot;
        public Vector3 Center => _vehicleRoot.TransformPoint(_localCenter);
        public Vector3 ViewDirection => _vehicleRoot.TransformDirection(_localViewDirection).normalized;
        public int AnchorCount => _localAnchors.Count;
        public Vector3 GetAnchor(int index) => _vehicleRoot.TransformPoint(_localAnchors[index]);

        public void Setup(PartInfo info, PartZone zone, Transform vehicleRoot, List<Renderer> renderers, List<Collider> colliders,
            List<Vector3> localAnchors, Vector3 localCenter, float radius, Vector3 localViewDirection, int pickPriority, bool entersCabin, float previewMaxDistance)
        {
            _info = info;
            _zone = zone;
            _vehicleRoot = vehicleRoot;
            _renderers = renderers;
            _colliders = colliders;
            _localAnchors = localAnchors;
            _localCenter = localCenter;
            _radius = radius;
            _localViewDirection = localViewDirection;
            _pickPriority = pickPriority;
            _entersCabin = entersCabin;
            _previewMaxDistance = previewMaxDistance;
        }

        /// <summary>Bật/tắt bắt tia. Collider vẫn là vật cản khi đi bộ nên chỉ tắt bộ phận trong cabin khi đứng ngoài.</summary>
        public void SetPickable(bool value)
        {
            foreach (var c in _colliders)
                if (c != null) c.enabled = value;
        }

        /// <summary>Điểm neo gần camera nhất (vd. bánh xe phía người xem).</summary>
        public Vector3 NearestAnchor(Vector3 from)
        {
            if (_localAnchors.Count == 0) return Center;
            var best = GetAnchor(0);
            var bestSqr = (best - from).sqrMagnitude;
            for (var i = 1; i < _localAnchors.Count; i++)
            {
                var p = GetAnchor(i);
                var d = (p - from).sqrMagnitude;
                if (d < bestSqr) { best = p; bestSqr = d; }
            }
            return best;
        }
    }
}
