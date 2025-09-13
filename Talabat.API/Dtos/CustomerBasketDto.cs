using System.ComponentModel.DataAnnotations;
using Talabat_Core.Model;

namespace Talabat.API.Dtos
{
    public class CustomerBasketDto
    {
        [Required]
        public string Id { get; set; }
        public List<BasketItemDto> Items { get; set; }
    }
}
