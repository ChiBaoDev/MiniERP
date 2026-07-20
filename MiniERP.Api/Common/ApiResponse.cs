namespace MiniERP.Api.Common;

public class ApiResponse
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public object? Data { get; set; }

    public object? Errors { get; set; }


    public static ApiResponse Ok(
        object? data = null,
        string message = "Success")
    {
        return new ApiResponse
        {
            Success = true,
            Message = message,
            Data = data,
            Errors = null
        };
    }


    public static ApiResponse Fail(
        string message,
        object? errors = null)
    {
        return new ApiResponse
        {
            Success = false,
            Message = message,
            Data = null,
            Errors = errors
        };
    }
}
