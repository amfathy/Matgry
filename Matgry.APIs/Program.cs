
namespace Matgry.APIs
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Congfigure Service
           
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            #endregion

            var app = builder.Build();

            #region Configure HTTP Request 
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers(); //
            #endregion

            app.Run();
        }
    }
}
