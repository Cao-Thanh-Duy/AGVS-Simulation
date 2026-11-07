using UnityEngine;

namespace AGVS.Scenarios.Apron
{
    /// <summary>Gắn trên prefab biển báo: cho kịch bản / kiểm thử tra biển theo id và loại.</summary>
    public sealed class ApronSign : MonoBehaviour
    {
        [SerializeField] private string _id;
        [SerializeField] private SignKind _kind;
        [SerializeField] private string _value;

        public string Id => _id;
        public SignKind Kind => _kind;
        public string Value => _value;

        public void Setup(string id, SignKind kind, string value)
        {
            _id = id;
            _kind = kind;
            _value = value;
        }
    }
}
