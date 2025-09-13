using Microsoft.AspNetCore.Identity;
using Talabat_Core.Identitiy;
using Talabat_Core.ServicesContract;
using Talabat_Repository.Identity;
using Talabat_Services;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;

namespace Talabat.API.Extensions
{
    public static class IdentityServicesExtantion
    {
        public static IServiceCollection AddIdentityServices(this IServiceCollection Services,IConfiguration configuration)
        {
            //here make other services for identity
            Services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                //Here add Configuration & Construns Ex:Password
            }).AddEntityFrameworkStores<AppIdentityDbContext>();

            Services.AddScoped(typeof(IAuthService), typeof(AuthService));


            Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }
            
            )
                .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme,options =>
                {
                    //Configure Authentication Handler
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateAudience = true,
                        ValidAudience = configuration["JWT:ValidAudience"],
                        ValidateIssuer = true,
                        ValidIssuer = configuration["JWT:ValidIssuer"],
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecurityKey"])),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromDays(double.Parse(configuration["JWT:DurationInDays"])),

                    };
                })
                .AddJwtBearer("Bearer2",options =>
                {

                });

            return Services;
        }
    }
}
