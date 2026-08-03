namespace Presentation.Services.Interfaces
{
    public interface IUserService
    {
        bool HandleReferences(string userId);
        bool RestoreReferences(string userId);
    }
}
