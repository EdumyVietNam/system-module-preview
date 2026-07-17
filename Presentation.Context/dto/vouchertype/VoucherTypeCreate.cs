namespace Presentation.Context.DTOs.VoucherType
{
    public class VoucherTypeCreate : BaseCreateModel
    {
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }
    }
}