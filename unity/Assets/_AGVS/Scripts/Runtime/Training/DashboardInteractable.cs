namespace AGVS.Training
{
    /// <summary>Bảng đồng hồ: mở bảng điều khiển đèn và trạng thái xe (chỉ khi ngồi trong cabin).</summary>
    public sealed class DashboardInteractable : PartInfoInteractable
    {
        public override string ActionHint => "Mở bảng điều khiển";
        public override bool AvailableOutside => false;
        public override void Interact() => TrainingUI.Instance.ShowDashboard(Info);
    }
}
