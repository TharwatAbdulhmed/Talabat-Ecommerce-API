using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Talabat_Core.Model;

namespace Talabat_Core.Specifications.ProductSpecifiaction
{
    public class SpecProductWithBrandAndCategory : BaseSpecifications<Product>
    {
        public SpecProductWithBrandAndCategory(ProductSpecParams productSpec)
            : base(P =>
            (string.IsNullOrEmpty(productSpec.Search) || P.Name.ToLower().Contains(productSpec.Search))&&
            (!productSpec.brandId.HasValue || P.BrandId == productSpec.brandId) &&
            (!productSpec.CategoryId.HasValue || P.CategoryId == productSpec.CategoryId)
            )     
        {
            //f ctor that criteria = null
            Includes.Add(p=>p.Brand);
            Includes.Add(p=>p.Category);

            if(!string.IsNullOrEmpty(productSpec.sort))
            {
                switch (productSpec.sort)
                {
                    case "priceAsc":
                        AddOrderBy(p => p.Price);
                        break;
                    case "priceDesc":
                        AddOrderByDesc(p => p.Price);
                        break;
                    default:
                        AddOrderBy(p => p.Name);
                        break;
                }

            }


            ApplyPagination(productSpec.PageSize*(productSpec.PageIndex-1),productSpec.PageSize); //Standard Logic for Pagination
        }

        public SpecProductWithBrandAndCategory(int id):base(P=>P.Id==id)
        {
            Includes.Add(p => p.Brand);
            Includes.Add(p => p.Category);
        }
    }
}
