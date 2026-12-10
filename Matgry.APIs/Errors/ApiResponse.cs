namespace Matgry.APIs.Errors
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }

        public ApiResponse(int statuscode , string? message = null )
        {
            StatusCode = statuscode ;   
            message = message ?? GetMessagebyStatusCode(StatusCode);
        }

        private string? GetMessagebyStatusCode(int statusCode)
        {
            return StatusCode switch
            {
                400 => "Bad Request" , 
                401 => "You are not authorized " , 
                404 => "Resource not found ",
                500 => "Internal server error " ,
                _   => null ,
            };
        }
    }
}
