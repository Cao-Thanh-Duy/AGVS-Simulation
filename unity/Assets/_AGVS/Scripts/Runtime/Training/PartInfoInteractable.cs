using UnityEngine;

namespace AGVS.Training
{
    /// <summary>Bộ phận xe: bấm vào để mở bảng thông tin.</summary>
    public class PartInfoInteractable : Interactable
    {
        [Tooltip("Dữ liệu hiển thị (ScriptableObject PartInfo)")]
        [SerializeField] private PartInfo _info;
        [Tooltip("Chỉ tương tác được khi ngồi trong cabin (cần số, bàn đạp...)")]
        [SerializeField] private bool _cabinOnly;

        public PartInfo Info => _info;
        public override string DisplayName => _info ? _info.Title : name;
        public override bool AvailableOutside => !_cabinOnly;

        public void Setup(PartInfo info, bool cabinOnly)
        {
            _info = info;
            _cabinOnly = cabinOnly;
        }

        public override void Interact() => TrainingUI.Instance.ShowInfo(_info, null);
    }
}
