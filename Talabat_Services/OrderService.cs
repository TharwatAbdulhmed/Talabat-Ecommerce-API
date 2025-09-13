using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Talabat_Core.Model;
using Talabat_Core.Model.OrderAggregate;
using Talabat_Core.Repositories;
using Talabat_Core.ServicesContract;
using Talabat_Core.Specifications;

namespace Talabat_Services
{
    public class OrderService : IOrderServices
    {
        private readonly IBasketRepository basketRepo;
        private readonly IUnitOfWork unitOfWork;

        public OrderService(IBasketRepository basketRepo , IUnitOfWork unitOfWork)
        {
            this.basketRepo = basketRepo;
            this.unitOfWork = unitOfWork;
        }
        public async Task<Order> CreateOrderAsync(string buyerEmail, string basketId, int deliveryMethodId, Address shippingAddress)
        {
            //get basket from basketRepo
            var basket = await basketRepo.GetBasketAsync(basketId);

            //get selected items at basket from productsRepo
            var OrderItems = new List<OrderItem>();
            if(basket?.Items?.Count > 0)
            {
               var ProductReps = unitOfWork.Repository<Product>();
                foreach(var item in basket.Items)
                {
                    var Product = await ProductReps.GetByIdAsync(item.Id);
                    var ProductItemOrder = new ProductItemOrder(item.Id,item.ProductName,item.PictureUrl);
                    var OrderItem = new OrderItem(ProductItemOrder, Product.Price,item.Quantity);
                    OrderItems.Add(OrderItem);
                }
            }

            //Calc SubTotal
            var subTotal = OrderItems.Sum(OrderItem => OrderItem.Price * OrderItem.Quentity);

            //get delivery method from delivery method repo
            var deliveryMethod = await unitOfWork.Repository<DeliveryMethod>().GetByIdAsync(deliveryMethodId);

            //Create Order
            var order = new Order(buyerEmail,shippingAddress,deliveryMethod,OrderItems,subTotal);
             await unitOfWork.Repository<Order>().AddAsync(order);

            //6: save in Db but not allow access To DbContext: you must using UnitOfWork
            var result = await unitOfWork.CompletAsync();
            if (result <= 0) return null;
            return order;
        }

        public async Task<IReadOnlyList<DeliveryMethod>> GetALlDeliveryMethods()
            => await unitOfWork.Repository<DeliveryMethod>().GetAllAsync(); //this is shorCut 
            //var deliveryRepo = unitOfWork.Repository<DeliveryMethod>();
            //var delivery = await deliveryRepo.GetAllAsync();
            //return delivery;
            
        

        public async Task<Order?> GetOrderByIdForUserAsync(int orderId, string buyerEmail)
        {
            var orderSpec = new OrderSpecification(orderId,buyerEmail);
            var order = await unitOfWork.Repository<Order>().GetByIdSpecAsync(orderSpec);
            return order;
        }

        public async Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string buyerEmail)
        {
            var order = new OrderSpecification(buyerEmail);
            var orders = await unitOfWork.Repository<Order>().GetAllSpecAsync(order);
            return orders;
        }
    }
}
