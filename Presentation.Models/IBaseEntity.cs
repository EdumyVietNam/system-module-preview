namespace Presentation.Model.Interfaces
{
    public interface IBaseEntity
    {
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }
}
