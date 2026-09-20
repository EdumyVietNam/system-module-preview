namespace Presentation.Context.DTOs.Level
{
    public class LevelCreate : BaseCreateModel
    {
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }
    }
}
