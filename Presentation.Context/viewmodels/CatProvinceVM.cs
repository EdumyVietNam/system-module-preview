using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels
{
    public class CatProvinceVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = "Unknow";
        public string Description { get; set; } = "";
        public string Code { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "";
        public GeneralStatus Status { get; set; }
        public int? ParentId { get; set; }
        public CatProvinceVM? Parent { get; set; }
        public List<CatProvinceVM>? Children { get; set; }
    }
}
