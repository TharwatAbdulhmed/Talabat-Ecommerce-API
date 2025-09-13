using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat_Core.Model.OrderAggregate;

namespace Talabat_Core.ServicesContract
{
    public interface IOrderServices
    {
        Task<IReadOnlyList<DeliveryMethod>> GetALlDeliveryMethods();

        Task<Order?> CreateOrderAsync(string buyerEmail, string basketId, int deliveryMethodId, Address shippingAddress);

        Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string buyerEmail);

        Task<Order?> GetOrderByIdForUserAsync(int orderId, string buyerEmail);
    }
}
