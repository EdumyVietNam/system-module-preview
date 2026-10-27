using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class PaymentOrderItemRepository : Repository<PaymentOrderItem>, IPaymentOrderItemRepository
{
    public PaymentOrderItemRepository(ApplicationDbContext context) : base(context)
    {
    }
}
