using UnityEngine;

namespace AGVS.Training
{
    /// <summary>Tay nắm cửa: vào ghế lái hoặc ra khỏi cabin.</summary>
    public sealed class CabinEntryInteractable : Interactable
    {
        [Tooltip("Vị trí mắt người lái khi ngồi (camera đặt tại đây, hướng nhìn = trục Z)")]
        [SerializeField] private Transform _seatAnchor;
        [Tooltip("Chỗ đứng sau khi ra khỏi cabin")]
        [SerializeField] private Transform _exitPoint;

        public override string DisplayName => "Cửa cabin";
        public override string ActionHint => FirstPersonController.Instance != null && FirstPersonController.Instance.Seated ? "Ra khỏi cabin" : "Vào ghế lái";

        public void Setup(Transform seatAnchor, Transform exitPoint)
        {
            _seatAnchor = seatAnchor;
            _exitPoint = exitPoint;
        }

        public override void Interact()
        {
            var player = FirstPersonController.Instance;
            if (player.Seated) player.ExitSeat();
            else player.EnterSeat(_seatAnchor, _exitPoint);
        }
    }
}
