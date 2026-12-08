
using Matgary.Core.Entities;
using Matgary.Core.Repositories;
using Matgary.Repository;
using Matgary.Repository.Data;
using Matgary.Repository.Data.DataSeed;
using Matgry.APIs.Helper;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;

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
            builder.Services.AddDbContext<StoreContext>( options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                options.LogTo(Console.WriteLine, LogLevel.Information);
            });

            //-----------------------------------------------------------------------------------------------
            //INSTED OF CREATING THIS FOR EACH TYPE LIKE : 
            //builder.Services.AddScoped<IGenericRepository<Product>, GenericRepository<Product>>();
    
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddAutoMapper(typeof(MappingProfiles));
            //-----------------------------------------------------------------------------------------------

            #endregion

            var app = builder.Build();

            #region Add services to container 

            // instead of update dbase manually from cmd , we ask CLR to get object from storecontext and 
            // call Database.MigrateAsync from object .
            // we explicitlt take the object and call the ctor .

            using (var Scope = app.Services.CreateScope())
            {
                var dbContext = Scope.ServiceProvider.GetRequiredService<StoreContext>();

                await dbContext.Database.MigrateAsync(); // update database 

                await StoreContextSeed.SeedAsync(dbContext);
            }

            #endregion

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
