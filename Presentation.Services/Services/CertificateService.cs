using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CertificateService : EntityServices<Certificate>, ICertificateService
    {
        public CertificateService(ICertificateRepository repository) : base(repository)
        {
        }
    }
}
