using UnityEngine;

namespace AGVS.Training
{
    public enum CabinControlKind
    {
        GearLever,
        ParkingBrake,
        MainSwitch,
        Key,
    }

    /// <summary>Vùng bấm (collider) của một bộ điều khiển trong cabin ở chế độ học — <see cref="LearnController"/> nhắm tia vào đây.</summary>
    public sealed class CabinControl : MonoBehaviour
    {
        [SerializeField] private CabinControlKind _kind;
        [SerializeField] private string _displayName;
        [Tooltip("Object mesh của bộ điều khiển (để đối chiếu với bộ phận cần làm nổi bật của bước)")]
        [SerializeField] private string _partName;

        public CabinControlKind Kind => _kind;
        public string DisplayName => _displayName;
        public string PartName => _partName;

        public void Setup(CabinControlKind kind, string displayName, string partName)
        {
            _kind = kind;
            _displayName = displayName;
            _partName = partName;
        }
    }
}
