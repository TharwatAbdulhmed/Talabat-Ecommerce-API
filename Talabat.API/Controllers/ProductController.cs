using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.API.Dtos;
using Talabat.API.Errors;
using Talabat.API.Helpers;
using Talabat_Core.Model;
using Talabat_Core.Repositories;
using Talabat_Core.ServicesContract;
using Talabat_Core.Specifications;
using Talabat_Core.Specifications.ProductSpecifiaction;

namespace Talabat.API.Controllers
{

    public class ProductsController : ApiBaseController
    {
        private readonly IProductService _productService;

        ///private readonly IGenericRepository<Product> productRepo;
        ///private readonly IGenericRepository<ProductBrand> brandRepo;
        ///private readonly IGenericRepository<ProductCategory> categoryRepo;
        private readonly IMapper mapper;

        public ProductsController(IProductService productService,IMapper mapper)
        {
            _productService = productService;
            ///productRepo = ProductRepo;
            ///this.brandRepo = brandRepo;
            ///this.categoryRepo = categoryRepo;
            this.mapper = mapper;
            //after assign filed need make scope to make obj using DI in program
        }

        ////make first endPoint
        //[Authorize(AuthenticationSchemes = "Bearer")]
        [HttpGet]
        public async Task<ActionResult<Pagination<ProductToReturnDto>>> GetProducts([FromQuery]ProductSpecParams productSpec)
        {
            
            var products = await _productService.GetProductsAsync(productSpec);

            var Count = await _productService.GetCountAsync(productSpec);
            var data = mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductToReturnDto>>(products);
            
            if (products is null) 
                return NotFound(new ApiResponse(404));

            return Ok(new Pagination<ProductToReturnDto>(productSpec.PageIndex,productSpec.PageSize, Count,data));
        }

        [ProducesResponseType(typeof(ProductToReturnDto),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse),StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductToReturnDto>> GetbyId(int id)
        {
            
            var specProduct2 = new SpecProductWithBrandAndCategory(id);
            var product = await _productService.GetProductByIdAsync(id);

            var mappedProduct2 = mapper.Map<Product,ProductToReturnDto>(product);

            if (product is null)
                return NotFound(new ApiResponse(404));

            return Ok(mappedProduct2);
        }
        [HttpGet("brands")] //GET: api/product/brand
        public async Task<ActionResult<IReadOnlyList<ProductBrand>>> GetBrand()
        {
            var brands =  await _productService.GetBrandsAsync();

            return Ok(brands);
        }

        [HttpGet("categories")] //GET: api/product/categorie
        public async Task<ActionResult<IReadOnlyList<ProductCategory>>> GetCategorie()
        {
            var categories = await _productService.GetCategoriesAsync();

            return Ok(categories);
        }
    }
}
