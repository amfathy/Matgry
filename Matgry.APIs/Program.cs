using Matgary.Core.Entities;
using Matgary.Core.Entities.Entity;
using Matgary.Core.Repositories;
using Matgary.Repository;
using Matgary.Repository.Data;
using Matgary.Repository.Data.DataSeed;
using Matgary.Repository.Identity;
using Matgary.Repository.Repositories;
using Matgary.Service.Interfaces;
using Matgry.APIs.Errors;
using Matgry.APIs.Extensions;
using Matgry.APIs.Helper;
using Matgry.APIs.Middleware;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Matgry.APIs
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Congfigure Service
           
            builder.Services.AddControllers();

            builder.Services.AddOpenApi();



            //-----------------------------------------------------------------------------------------------
            // database connections 
            builder.Services.AddDbContext<StoreContext>( options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                options.LogTo(Console.WriteLine, LogLevel.Information);
            });
            builder.Services.AddDbContext<AppIdentityDbContext>(Options =>
            {
                Options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
                Options.LogTo(Console.WriteLine, LogLevel.Information);
            });
            //-----------------------------------------------------------------------------------------------


            //-----------------------------------------------------------------------------------------------
            // Extension method to add identity service
            builder.Services.AddIdentityService();
            //-----------------------------------------------------------------------------------------------


            //-----------------------------------------------------------------------------------------------
            //INSTED OF CREATING THIS FOR EACH TYPE LIKE : 
            //builder.Services.AddScoped<IGenericRepository<Product>, GenericRepository<Product>>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            //-----------------------------------------------------------------------------------------------

            builder.Services.AddScoped<IProductRepository, ProductRepository>();

            builder.Services.AddScoped<IProductService, ProductService>();

            //-----------------------------------------------------------------------------------------------
            // injection for mapping and Dtos
            builder.Services.AddAutoMapper(cfg => { },typeof(MappingProfiles).Assembly);
            //----------------------------------------------------------------



            //----------------------------------------------------------------
            // Handling ValidationError "Bad Request"

            builder.Services.Configure<ApiBehaviorOptions>(Options =>
            {
                Options.InvalidModelStateResponseFactory = (ActionResult) =>
                {
                    var errors = ActionResult.ModelState
                    .Where(p => p.Value.Errors.Count() > 0)
                    .SelectMany(p => p.Value.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToArray();

                    var ValidationErrorResponse = new ApiResponseValidationError()
                    {
                        Errors = errors
                    };

                    return new BadRequestObjectResult(ValidationErrorResponse);
                };

            });

            //----------------------------------------------------------------
           
            #endregion



            var app = builder.Build();

            #region Add services to container 
            //-----------------------------------------------------------------------------------------------
            // instead of update dbase manually from cmd , we ask CLR to get object from storecontext and 
            // call Database.MigrateAsync from object .
            // we explicitlt take the object and call the ctor .

            using (var Scope = app.Services.CreateScope())
            {
                var dbContext = Scope.ServiceProvider.GetRequiredService<StoreContext>();
                var IdentityDbContext = Scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>();
                var userManager = Scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                await dbContext.Database.MigrateAsync(); // update database 
                await IdentityDbContext.Database.MigrateAsync();

               

                await AppIdentityDbContextSeed.SeedUserAsync(userManager);
                await StoreContextSeed.SeedAsync(dbContext);  
            }
            //-----------------------------------------------------------------------------------------------
            #endregion


            app.UseMiddleware<ExceptionMiddlware>();

            #region Configure HTTP Request 
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthorization();

            app.MapControllers(); 
            #endregion
              
            app.Run();
        }
    }
}
