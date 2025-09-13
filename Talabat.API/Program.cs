using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Talabat_Repository.Data;
using Talabat_Core.Repositories;
using Talabat_Repository;
using Talabat.API.Helpers;
using Microsoft.AspNetCore.Mvc;
using Talabat.API.Errors;
using StackExchange.Redis;
using Talabat.API.MiddleWare;
using Talabat.API.Extensions;
using Talabat_Repository.Identity;
using Microsoft.AspNetCore.Identity;
using Talabat_Core.Identitiy;


namespace Talabat.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            //Connection String
            #region Connection String
            builder.Services.AddDbContext<StoreContext>(options =>
                {
                    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                });
            builder.Services.AddDbContext<AppIdentityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            });

            builder.Services.AddSingleton<IConnectionMultiplexer>(options =>
            {
                var Connection = builder.Configuration.GetConnectionString("Radis");

                return ConnectionMultiplexer.Connect(Connection);
            });
            #endregion

            //this fun include info about ((IBasketRepository , IGenericRepository , AutoMapper , ApiBahviorOptions))
            builder.Services.AddApplicationServices();

            //this fun include info about (services for configuration Identity and services for auth..)
            builder.Services.AddIdentityServices(builder.Configuration);

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyPolice", options =>
                {
                    options.AllowAnyHeader().AllowAnyMethod().WithOrigins(builder.Configuration["FrontEndURL"]);
                });
            });
            var app = builder.Build();

            //Update DB
            #region Update DataBase
            //1): collect all Scoped in var 
            using (var scope = app.Services.CreateScope())
            {
                //2): call provider -> response form (reSolve dependency form the scope)
                //that depend on the option & Call option 
                var services = scope.ServiceProvider;
                //5): using ILoggerFactory
                var loggerFactory = services.GetRequiredService<ILoggerFactory>();
                try
                {
                    //3): than create obj from storeContext
                    var dbContext = services.GetRequiredService<StoreContext>();
                    //4): in the end make migration & update DB in cade run program
                    await dbContext.Database.MigrateAsync();
                    await StoreContextSeed.SeedAsync(dbContext);
                    //###): Update for Db for IdentityDb
                    var identityDb = services.GetRequiredService<AppIdentityDbContext>();
                    await identityDb.Database.MigrateAsync();
                    //Read fun for identity data seed
                    var userManager = services.GetRequiredService<UserManager<AppUser>>();
                    await IdentityDbContextSeed.SeedUserAsync(userManager);
                }
                catch (Exception ex)
                {
                    //in case error i need display in level kestrel(Program) to make this --> using ILoggerFactory 
                    var logger = loggerFactory.CreateLogger<Program>();
                    logger.LogError(ex, "An error occurred during applying the migration.");
                }
            }
            
            #endregion

            //make Configure Pipline

            #region Configure Kistrall MiddleWare
            app.UseMiddleware<ExceptionMiddleware>();
            #endregion


            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //Middleware of NotFound Error 
            app.UseStatusCodePagesWithReExecute("/errors/{0}");
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCors("MyPolice");
            app.MapControllers();
            app.UseAuthentication();
            app.UseAuthorization();
            app.Run();
        }
    }
}