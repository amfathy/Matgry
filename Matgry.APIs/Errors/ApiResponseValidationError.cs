namespace Matgry.APIs.Errors
{
    public class ApiResponseValidationError : ApiResponse
    {
        public IEnumerable<string> Errors { get; set; }
        public ApiResponseValidationError(int statuscode = 400) : base(statuscode)
        {
            Errors = new List<string>();    
        }
    }
}
