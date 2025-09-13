using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Talabat_Core.Model;
using Talabat_Core.Model.OrderAggregate;

namespace Talabat_Repository.Data
{
    public static class StoreContextSeed
    {
        public  static async Task SeedAsync(StoreContext dbContext)
        {
            //0): this data add one time only in project no need add again
            if (!dbContext.productBrands.Any())
            {
                //1): (need add data to DB)-> need obj form context
                //2): -> using class file to using method ReadText that take path from file and open and read the data
                var brandData = File.ReadAllText("../Talabat_Repository/Data/DataSeed/brands.json");
                //3): class jsonSer.. fun(deserialize) transferee.. form json to any data (EX:string of list) //but method(Serialize) transferee to json
                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandData);
                //4): for loop to data and add in db
                if (brands?.Count() > 0)
                {
                    foreach (var databrand in brands)
                    {
                        await dbContext.Set<ProductBrand>().AddAsync(databrand);
                    }
                    await dbContext.SaveChangesAsync();
                }

            }

            if (!dbContext.productCategories.Any())
            {
                var productCategory = File.ReadAllText("../Talabat_Repository/Data/DataSeed/Category.json");

                var types = JsonSerializer.Deserialize<List<ProductCategory>>(productCategory);

                if(types?.Count() > 0)
                {
                    foreach(var datatype in types)
                    {
                      await  dbContext.Set<ProductCategory>().AddAsync(datatype);
                    }
                    await dbContext.SaveChangesAsync();
                }
            }

            if(!dbContext.Products.Any())
            {
                var productdata = File.ReadAllText("../Talabat_Repository/Data/DataSeed/products.json");

                var products = JsonSerializer.Deserialize<List<Product>>(productdata);

                if(products?.Count() > 0)
                {
                    foreach(var product in products)
                    {
                       await dbContext.Set<Product>().AddAsync(product);
                    }
                    await dbContext.SaveChangesAsync();
                }
            }

             if(!dbContext.DeliveryMethods.Any())
            {
                var Deliverydata = File.ReadAllText("../Talabat_Repository/Data/DataSeed/delivery.json");

                var Delivery = JsonSerializer.Deserialize<List<DeliveryMethod>>(Deliverydata);

                if(Delivery?.Count() > 0)
                {
                    foreach(var deliverydata in Delivery)
                    {
                       await dbContext.Set<DeliveryMethod>().AddAsync(deliverydata);
                    }
                    await dbContext.SaveChangesAsync();
                }
            }
           
        }
    }
}
