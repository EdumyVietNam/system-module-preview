using System.Linq.Expressions;
using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class UserDocumentService : EntityServices<UserDocument>, IUserDocumentService
    {
        private readonly IUserDocumentRepository _docRepository;

        public UserDocumentService(IUserDocumentRepository repository) : base(repository)
        {
            _docRepository = repository;
        }

        public IEnumerable<TDestination> GetMany<TDestination>(
            Expression<Func<UserDocument, bool>> where,
            Expression<Func<UserDocument, TDestination>> selector)
        {
            return _docRepository.GetMany(where, selector);
        }
    }
}
