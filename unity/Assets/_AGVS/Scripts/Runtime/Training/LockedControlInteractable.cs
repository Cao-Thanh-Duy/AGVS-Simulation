using UnityEngine;

namespace AGVS.Training
{
    /// <summary>
    /// Bộ điều khiển bị khoá trong chế độ tìm hiểu xe (chìa khoá, bàn đạp, cần số, phanh tay):
    /// bình điện bật nhưng học viên không khởi động hay vận hành được xe.
    /// </summary>
    public sealed class LockedControlInteractable : PartInfoInteractable
    {
        [Tooltip("Thông báo khi học viên thử thao tác")]
        [TextArea(2, 4)] [SerializeField] private string _lockedMessage = "Chế độ tìm hiểu xe: không được khởi động hay vận hành xe.";

        public override string ActionHint => "Thử thao tác";

        public void SetMessage(string message) => _lockedMessage = message;

        public override void Interact()
        {
            TrainingUI.Instance.Toast(_lockedMessage, true);
            TrainingUI.Instance.ShowInfo(Info, _lockedMessage);
        }
    }
}
