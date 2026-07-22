namespace Presentation.Services.Interfaces
{
    public interface IUserService
    {
        Task<bool> HandleReferences(string userId);
        Task<bool> RestoreReferences(string userId);
    }
}