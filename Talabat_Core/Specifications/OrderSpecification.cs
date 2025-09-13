using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat_Core.Model;
using Talabat_Core.Model.OrderAggregate;

namespace Talabat_Core.Specifications
{
    public class OrderSpecification : BaseSpecifications<Order> 
    {
        public OrderSpecification(string buyerEmail) 
            : base(P=> P.BuyerEmail == buyerEmail)
        {
            Includes.Add(p=>p.DeliveryMethod);
            Includes.Add(p=>p.Items);

            AddOrderByDesc(o=>o.OrderDate);
        }

        public OrderSpecification(int id , string buyerEmail)
            :base(p=>p.Id == id && p.BuyerEmail == buyerEmail)
        {
            Includes.Add(p => p.DeliveryMethod);
            Includes.Add(p => p.Items);
        }

    }
}
