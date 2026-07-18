using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels
{
    public class CatGradingRuleVM
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal MinScore { get; set; }
        public decimal MaxScore { get; set; }
        public bool IsPass { get; set; }
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }

        public GeneralStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}