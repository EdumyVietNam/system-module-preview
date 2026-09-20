using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class PaymentOrderRepository : Repository<PaymentOrder>, IPaymentOrderRepository
    {
        public PaymentOrderRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
