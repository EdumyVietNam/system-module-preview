using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class UserDocumentRepository : Repository<UserDocument>, IUserDocumentRepository
    {
        public UserDocumentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
