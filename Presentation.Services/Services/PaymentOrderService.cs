using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class PaymentOrderService : EntityServices<PaymentOrder>, IPaymentOrderService
    {
        public PaymentOrderService(IPaymentOrderRepository repository) : base(repository)
        {
        }
    }
}
