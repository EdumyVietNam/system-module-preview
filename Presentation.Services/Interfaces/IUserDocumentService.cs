using System.Linq.Expressions;
using Presentation.Models;

namespace Presentation.Services.Interfaces
{
    public interface IUserDocumentService : IEntityServices<UserDocument>
    {
        IEnumerable<TDestination> GetMany<TDestination>(
            Expression<Func<UserDocument, bool>> where,
            Expression<Func<UserDocument, TDestination>> selector);
    }
}
