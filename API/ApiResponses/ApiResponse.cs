namespace MultiTenancy.API.ApiResponses
{
    public class ApiResponse
    {
        public bool Success { get; protected set; }
        public int Status { get; protected set; }
        public string Message { get; protected set; }

        // Static factory methods
        public static ApiResponse SuccessResponse(int statusCode = StatusCodes.Status200OK, string message = null)
        {
            return new ApiResponse
            {
                Success = true,
                Status = statusCode,
                Message = message
            };
        }

        public static ApiResponse Failure(string message, int statusCode = StatusCodes.Status400BadRequest)
        {
            return new ApiResponse
            {
                Success = false,
                Status = statusCode,
                Message = message
            };
        }
    }

    public class ApiResponse<T> : ApiResponse
    {
        public T Data { get; private set; }

        // Static factory methods
        public static ApiResponse<T> SuccessResponse(
            T data = default,
            int statusCode = StatusCodes.Status200OK,
            string message = null)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Status = statusCode,
                Message = message,
                Data = data
            };
        }

        public static ApiResponse<T> Failure(string message, int statusCode = StatusCodes.Status400BadRequest)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Status = statusCode,
                Message = message,
                Data = default
            };
        }
    }

}
