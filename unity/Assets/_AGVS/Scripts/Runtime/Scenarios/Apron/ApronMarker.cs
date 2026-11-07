using UnityEngine;

namespace AGVS.Scenarios.Apron
{
    /// <summary>Điểm có tên trên sân đỗ (xuất phát, điểm đi qua, dừng, chờ, càng mũi, mốc giới hạn đẩy). Hướng = forward của transform.</summary>
    public sealed class ApronMarker : MonoBehaviour
    {
        [SerializeField] private string _id;
        [SerializeField] private MarkerKind _kind;
        [Tooltip("Gắn với stand / tuyến nào (id trong bố cục)")]
        [SerializeField] private string _ownerId;

        public string Id => _id;
        public MarkerKind Kind => _kind;
        public string OwnerId => _ownerId;
        public Vector3 Position => transform.position;
        public Quaternion Rotation => transform.rotation;

        public void Setup(string id, MarkerKind kind, string ownerId)
        {
            _id = id;
            _kind = kind;
            _ownerId = ownerId;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Gizmos.color = _kind switch
            {
                MarkerKind.Spawn => Color.green,
                MarkerKind.Stop => Color.red,
                MarkerKind.WaitPoint => Color.yellow,
                MarkerKind.NoseGear => Color.cyan,
                MarkerKind.PushbackLimit => new Color(1f, 0.5f, 0f),
                _ => Color.white,
            };
            var p = transform.position + Vector3.up * 0.5f;
            Gizmos.DrawSphere(p, 0.6f);
            Gizmos.DrawLine(p, p + transform.forward * 3f);
            UnityEditor.Handles.Label(p + Vector3.up * 1.2f, _id);
        }
#endif
    }
}
