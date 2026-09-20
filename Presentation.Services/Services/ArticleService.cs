using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class ArticleService : EntityServices<Article>, IArticleService
    {
        public ArticleService(IArticleRepository repository) : base(repository)
        {
        }
    }
}
