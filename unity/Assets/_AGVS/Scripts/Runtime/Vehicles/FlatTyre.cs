using UnityEngine;

namespace AGVS.Vehicles
{
    /// <summary>
    /// Hư hỏng "lốp xẹp" gài sẵn cho kịch bản kiểm tra xe (T-01 bước 2): đổi mesh bánh sang bản xẹp
    /// (<c>Art/Models/Vehicles/F4D/Src/F4D_FlatTyre.fbx</c>) và hạ bánh xuống đúng độ lún để lốp vẫn chạm đất.
    /// Gắn trên chính object bánh (vd. <c>Wheel_FL</c>); mesh xẹp có cùng pivot (tâm trục) với mesh gốc.
    /// </summary>
    [RequireComponent(typeof(MeshFilter))]
    public sealed class FlatTyre : MonoBehaviour
    {
        [Tooltip("Mesh bánh xẹp (Wheel_XX_Flat trong F4D_FlatTyre.fbx)")]
        [SerializeField] private Mesh _flatMesh;
        [Tooltip("Độ lún của tâm bánh khi xẹp (m) — chênh lệch localPosition.y giữa Wheel_XX và Wheel_XX_Flat")]
        [SerializeField] private float _drop = 0.055f;
        [Tooltip("Xẹp ngay khi vào cảnh (bình thường kịch bản tự gọi SetFlat)")]
        [SerializeField] private bool _flatOnStart;

        private MeshFilter _filter;
        private Mesh _normalMesh;
        private bool _isFlat;

        public bool IsFlat => _isFlat;
        public Mesh FlatMesh => _flatMesh;
        public float Drop => _drop;

        public void Setup(Mesh flatMesh, float drop)
        {
            _flatMesh = flatMesh;
            _drop = drop;
        }

        private void Start()
        {
            if (_flatOnStart) SetFlat(true);
        }

        /// <summary>Bật/tắt lốp xẹp. Gọi lại cùng trạng thái không làm gì (không hạ bánh hai lần).</summary>
        public void SetFlat(bool flat)
        {
            if (flat == _isFlat || _flatMesh == null) return;
            if (_filter == null) _filter = GetComponent<MeshFilter>();
            if (flat) _normalMesh = _filter.sharedMesh;
            _filter.sharedMesh = flat ? _flatMesh : _normalMesh;
            transform.localPosition += Vector3.down * (flat ? _drop : -_drop);
            _isFlat = flat;
        }

        [ContextMenu("Xẹp lốp")]
        private void MakeFlat() => SetFlat(true);

        [ContextMenu("Bơm lại lốp")]
        private void Restore() => SetFlat(false);
    }
}
