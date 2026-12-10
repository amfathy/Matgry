namespace Matgry.APIs.Errors
{
    public class ApiResponseExceptionError : ApiResponse
    {   
        public string? Details { get; set; }
        public ApiResponseExceptionError(int statuscode, string? message = null , string? details = null ) : base(statuscode, message)
        {
            Details = details;
        }

    

        
    }
}
