namespace Presentation.Context.DTOs.GradingRule
{
    public class GradingRuleCreate : BaseCreateModel
    {
        public decimal MinScore { get; set; }
        public decimal MaxScore { get; set; }
        public bool IsPass { get; set; }
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }
    }
}