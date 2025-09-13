using System.ComponentModel.DataAnnotations;
using Talabat_Core.Model.OrderAggregate;

namespace Talabat.API.Dtos
{
    public class OrderDto
    {
        [Required]
        public string BuyerEmail { get; set; }
        [Required]
        public string BasketId { get; set; }
        [Required]
        public int DeliveryMethodId { get; set; }

        public AddressDto ShippingAddress { get; set; }

       

    }
}
