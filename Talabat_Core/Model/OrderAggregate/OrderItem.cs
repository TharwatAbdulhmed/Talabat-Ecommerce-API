using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat_Core.Model.OrderAggregate
{
    public class OrderItem : BaseEntity
    {
        //Clean Code : if using prop for other class make this prop encapsolution in class
        public ProductItemOrder Product {  get; set; }
        public decimal Price { get; set; }
        public int Quentity {  get; set; }

        public OrderItem()
        {
            
        }
        public OrderItem(ProductItemOrder product, decimal price, int quentity)
        {
            Product = product;
            Price = price;
            Quentity = quentity;
        }
    }
}
