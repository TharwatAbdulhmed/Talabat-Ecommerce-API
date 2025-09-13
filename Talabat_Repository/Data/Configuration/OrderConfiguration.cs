using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talabat_Core.Model.OrderAggregate;

namespace Talabat_Repository.Data.Configuration
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.OwnsOne(O => O.ShippingAddress, Sh => Sh.WithOwner());

            //-------------------------
            //HasConv.. take two lamdaExp.. First(take type of data that stored in DB)
            //And Scound => (when get data from database take string than convation to OrderStatus)
            builder.Property(O => O.Status)
                .HasConversion(
                OStatus => OStatus.ToString(),
                OStatus => (OrderStatus) Enum.Parse(typeof(OrderStatus), OStatus)
                );


            builder.Property(P=>P.SubTotal).HasColumnType("decimal(18,2)");
            //-----------------------------
            //change Relation from DeliveryMethod one to one InstadOf 1 to M
            //builder.HasOne(O => O.DeliveryMethod).WithOne();


            builder.HasOne(p => p.DeliveryMethod)
                .WithMany().OnDelete(DeleteBehavior.SetNull);

        }
    }
}
