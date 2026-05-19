namespace CMG_Retail_ERP_Service.Repositories.Response
{
    public class BaseResponse<T>
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }

        public static BaseResponse<T> Fail(int statusCode, string message) => new() { StatusCode = statusCode, Message = message };

        // 1. Primary Success Method (Takes message and data)
        public static BaseResponse<T> Success(string message, T data) => new() { StatusCode = 200, Message = message, Data = data };

        // 2. 'Ok' method for naming flexibility (Calls the Success method)
        public static BaseResponse<T> Ok(T data, string message = "Request successful.")
        {
            // Note: I'm making 'message' optional here as per your prompt's desired signature
            return Success(message, data);
        }

        // 3. Optional: 'Success' overload that allows omitting the message (for convenience)
        public static BaseResponse<T> Success(T data)
        {
            return Success("Request successful.", data);
        }
    }
}