using Matgary.Core.Entities;
using Matgary.Core.Repositories;
using Matgary.Repository;
using Matgary.Repository.Data;
using Matgary.Repository.Identity;
using Matgary.Repository.Repositories;
using Matgary.Service.Interfaces;
using Matgry.APIs.Errors;
using Matgry.APIs.Extensions;
using Matgry.APIs.Helper;
using Matgry.APIs.Middleware;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Matgry.APIs
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Configure Services

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            // Store database.
            builder.Services.AddDbContext<StoreContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                options.LogTo(Console.WriteLine, LogLevel.Information);
            });

            // ASP.NET Core Identity database.
            builder.Services.AddDbContext<AppIdentityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
                options.LogTo(Console.WriteLine, LogLevel.Information);
            });

            builder.Services.AddIdentityService();

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IProductService, ProductService>();

            builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfiles).Assembly);

            // Return a consistent response body for automatic model validation errors.
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = actionContext =>
                {
                    var errors = actionContext.ModelState
                        .Where(entry => entry.Value?.Errors.Count > 0)
                        .SelectMany(entry => entry.Value!.Errors)
                        .Select(error => error.ErrorMessage)
                        .ToArray();

                    var validationErrorResponse = new ApiResponseValidationError
                    {
                        Errors = errors
                    };

                    return new BadRequestObjectResult(validationErrorResponse);
                };
            });

            #endregion

            var app = builder.Build();

            #region Apply Migrations

            // HasData records are inserted by EF Core migrations.
            // Create a migration locally and apply it to your local databases.
            using (var scope = app.Services.CreateScope())
            {
                var storeContext = scope.ServiceProvider.GetRequiredService<StoreContext>();
                var identityContext = scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>();

                await storeContext.Database.MigrateAsync();
                await identityContext.Database.MigrateAsync();
            }

            #endregion

            app.UseMiddleware<ExceptionMiddlware>();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
