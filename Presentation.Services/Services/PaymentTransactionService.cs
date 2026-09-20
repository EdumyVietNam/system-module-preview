using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class PaymentTransactionService : EntityServices<PaymentTransaction>, IPaymentTransactionService
    {
        public PaymentTransactionService(IPaymentTransactionRepository repository) : base(repository)
        {
        }
    }
}
