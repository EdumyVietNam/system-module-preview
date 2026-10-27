using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class PaymentOrderItemService : EntityServices<PaymentOrderItem>, IPaymentOrderItemService
{
    public PaymentOrderItemService(IPaymentOrderItemRepository repository) : base(repository)
    {
    }
}
