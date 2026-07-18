using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels
{
    public class CatOccupationVM
    {
        /// <summary>Mã định danh</summary>
        public int Id { get; set; }
        /// <summary>Tên ngành nghề</summary>
        public string Name { get; set; } = "Unknow";
        /// <summary>Mô tả</summary>
        public string Description { get; set; } = "";
        /// <summary>Mã code</summary>
        public string Code { get; set; } = "";
        /// <summary>Ngày tạo</summary>
        public DateTime CreatedAt { get; set; }
        /// <summary>Người tạo</summary>
        public string CreatedBy { get; set; } = "";
        /// <summary>Trạng thái</summary>
        public GeneralStatus Status { get; set; }
        /// <summary>Cha</summary>
        public int? ParentId { get; set; }
        /// <summary>Object cha</summary>
        public CatOccupationVM? Parent { get; set; }
        /// <summary>Danh sách ngành nghề con</summary>
        public List<CatOccupationVM>? Children { get; set; }
    }
}