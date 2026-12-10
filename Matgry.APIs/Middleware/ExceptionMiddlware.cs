using Matgry.APIs.Errors;
using System.Net;
using System.Text.Json;

namespace Matgry.APIs.Middleware
{
    public class ExceptionMiddlware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddlware> _logger;
        private readonly IHostEnvironment _env;


        public ExceptionMiddlware( RequestDelegate Next , ILogger<ExceptionMiddlware> logger , IHostEnvironment env)
        {
            _next = Next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);  


            }catch (Exception ex) 
            {
                _logger.LogError(ex, ex.Message); // production need to log error in the database 
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int) HttpStatusCode.InternalServerError;

                var Response = _env.IsDevelopment() ? new ApiResponseExceptionError((int)HttpStatusCode.InternalServerError, ex.Message, ex.StackTrace.ToString()) 
                    : new ApiResponseExceptionError((int)HttpStatusCode.InternalServerError);

                var jsonResponse = JsonSerializer.Serialize(Response);
                await context.Response.WriteAsync(jsonResponse);
            }
        }
    }
}
