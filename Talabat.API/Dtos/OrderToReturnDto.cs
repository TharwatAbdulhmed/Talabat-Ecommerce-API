using Talabat_Core.Model.OrderAggregate;

namespace Talabat.API.Dtos
{
    public class OrderToReturnDto
    {
        public int Id { get; set; }

        //this email get from token for security
        //public string BuyerEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; } 

        public string Status { get; set; }

        public Address ShippingAddress { get; set; }

        //if need make FK for Deliverymethod
        //public int DeliveryMethodId { get; set; }

        public string DeliveryMethod { get; set; }
        public decimal DeliveryMethodCost { get; set; }

        public ICollection<OrderItemDto> Items { get; set; } = new HashSet<OrderItemDto>();

        public decimal SubTotal { get; set; }

        public string PaymentIntentId { get; set; } = string.Empty;

        public decimal Total { get; set; }
       
    }
}
