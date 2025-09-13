using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.API.Dtos;
using Talabat.API.Errors;
using Talabat_Core.Model.OrderAggregate;
using Talabat_Core.ServicesContract;

namespace Talabat.API.Controllers
{

    //this controller and all endpoint is authorized 
    //to use this controller must have token to allow make orders 
    //if you want make endpoint unAuthorized use this flag -> [AllowAnonymous]
        [Authorize]
    public class OrdersController : ApiBaseController
    {
        private readonly IOrderServices orderServices;
        private readonly IMapper mapper;

        public OrdersController(IOrderServices orderServices, IMapper mapper)
        {
            this.orderServices = orderServices;
            this.mapper = mapper;
        }

        [ProducesResponseType(typeof(Order), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder(OrderDto orderDto)
        {
            var address = mapper.Map<AddressDto, Address>(orderDto.ShippingAddress);
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var order = await orderServices.CreateOrderAsync(buyerEmail, orderDto.BasketId, orderDto.DeliveryMethodId, address);
            if (order is null) return BadRequest(new ApiResponse(400));
            return Ok(order);
        }

        [HttpGet] // api / orders
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetOrdersForUserAsync()
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            var orders = await orderServices.GetOrdersForUserAsync(buyerEmail);
            return Ok(mapper.Map<IReadOnlyList<Order>,IReadOnlyList<OrderToReturnDto>>(orders));
        }
        [HttpGet("{id}")] //Specific Segment  /api/orders/1?email=
        public async Task<ActionResult<OrderToReturnDto>> GerOrderForUserIdAsync(int id)
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);

            var order = await orderServices.GetOrderByIdForUserAsync(id, buyerEmail);
            if (order is null) return BadRequest(new ApiResponse(404));
            return Ok(mapper.Map<Order,OrderToReturnDto>(order));
        }
        [AllowAnonymous]
        [HttpGet("deliveryMethods")] //GET /api /orders/deliveryMethods
        public async Task<ActionResult<IReadOnlyList<Order>>> GetDeliveryMethods()
        {
            var delivery = await orderServices.GetALlDeliveryMethods();
            return Ok(delivery);
        }

    }
}
