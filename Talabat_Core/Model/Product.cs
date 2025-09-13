using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat_Core.Model
{
    public class Product:BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string PictureUrl { get; set; }
        public decimal Price { get; set; }

        //Relation one from Brand to this class M 
        public int BrandId { get; set; } //by convention know this is foreign key for product-brand
        public ProductBrand Brand { get; set; }

        public int CategoryId { get; set; }
        public ProductCategory Category { get; set; }


    }
}
