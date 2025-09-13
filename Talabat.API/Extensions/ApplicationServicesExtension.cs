using Microsoft.AspNetCore.Mvc;
using Talabat.API.Errors;
using Talabat.API.Helpers;
using Talabat_Core.Repositories;
using Talabat_Core.ServicesContract;
using Talabat_Repository;
using Talabat_Services;

namespace Talabat.API.Extensions
{
    public static class ApplicationServicesExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            //add in this fun (IBasketRepository , IGenericRepository , AutoMapper , ApiBahviorOptions)

            //IBasketRepository
            services.AddScoped(typeof(IBasketRepository), typeof(BasketRepository));

            //IGenericRepository
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            //IUnitOfWork
            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));

            //IOrderServices
            services.AddScoped(typeof(IOrderServices), typeof(OrderService));

            //IProductService
            services.AddScoped(typeof(IProductService), typeof(ProductService));

            //make auto mapper 
            services.AddAutoMapper(typeof(MappingProfile));

            //this point using for change the api behavior for the obj return from factory for validation
            services.Configure<ApiBehaviorOptions>(option =>
            {
                option.InvalidModelStateResponseFactory = actionContext =>
                {
                    var errors = actionContext.ModelState.Where(p => p.Value.Errors.Count() > 0)
                                             .SelectMany(p => p.Value.Errors)
                                             .Select(e => e.ErrorMessage)
                                             .ToArray();

                    var validationErrorRespose = new ApiValidationErrorResponse()
                    {
                        Errors = errors
                    };

                    return new BadRequestObjectResult(validationErrorRespose);
                };

            });

            return services;
        }
    }
}
