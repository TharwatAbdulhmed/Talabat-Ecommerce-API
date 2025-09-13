using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat_Core.Model;
using Talabat_Core.Specifications.ProductSpecifiaction;

namespace Talabat_Core.Specifications
{
    public class ProductWithFiltrationForCountSpec : BaseSpecifications<Product>
    {

        public ProductWithFiltrationForCountSpec(ProductSpecParams productSpec) : base(P =>
        (string.IsNullOrEmpty(productSpec.Search) || P.Name.ToLower().Contains(productSpec.Search)) &&
        (!productSpec.brandId.HasValue || P.BrandId == productSpec.brandId)  &&
        (!productSpec.CategoryId.HasValue || P.CategoryId == productSpec.CategoryId)
        )
        {
            
        }

    }
}
