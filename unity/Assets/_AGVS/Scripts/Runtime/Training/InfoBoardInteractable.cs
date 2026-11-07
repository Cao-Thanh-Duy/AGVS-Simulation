namespace AGVS.Training
{
    /// <summary>Biển thông tin đặt trong xưởng (thông số chung của xe).</summary>
    public sealed class InfoBoardInteractable : PartInfoInteractable
    {
        public override string ActionHint => "Đọc bảng thông tin";
        public override bool AvailableFromCabin => false;
    }
}
