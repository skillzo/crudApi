namespace CrudApi.Helpers;

public class BaseResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public int StatusCode { get; set; }
    public string? Error { get; set; }




    private BaseResponse(
        bool success,
        string message,
        T? data,
        int statusCode,
        string? error = null)
    {
        Success = success;
        Message = message;
        Data = data;
        StatusCode = statusCode;
        Error = error;
    }


    public static BaseResponse<T> SuccessResponse(T data, string message = "Success", int statusCode = 200)
    {
        return new BaseResponse<T>(true, message, data, statusCode);
    }

    public static BaseResponse<T> ErrorResponse(string message, int statusCode = 500, string? error = null)
    {
        return new BaseResponse<T>(false, message, default, statusCode);
    }

}