using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat_Core.Model;
using Talabat_Core.Repositories;
using Talabat_Core.ServicesContract;
using Talabat_Core.Specifications;
using Talabat_Core.Specifications.ProductSpecifiaction;

namespace Talabat_Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IReadOnlyList<Product>> GetProductsAsync(ProductSpecParams specParams)
        {
            var spec = new SpecProductWithBrandAndCategory(specParams);
            var products = await _unitOfWork.Repository<Product>().GetAllSpecAsync(spec);
            return products;
        }
      
        public async Task<Product> GetProductByIdAsync(int ProductId)
        {
            var Spec = new SpecProductWithBrandAndCategory(ProductId);
            var product = await _unitOfWork.Repository<Product>().GetByIdSpecAsync(Spec);
            return product;
        }

        public async Task<IReadOnlyList<ProductBrand>> GetBrandsAsync()
            => await _unitOfWork.Repository<ProductBrand>().GetAllAsync();


        public async Task<IReadOnlyList<ProductCategory>> GetCategoriesAsync()
            => await _unitOfWork.Repository<ProductCategory>().GetAllAsync();


        public Task<int> GetCountAsync(ProductSpecParams specParams)
        {
            var CountSpec = new ProductWithFiltrationForCountSpec(specParams);
            var Count = _unitOfWork.Repository<Product>().GetCountWithSpecAsync(CountSpec);
            return Count;
        }
    }
}
