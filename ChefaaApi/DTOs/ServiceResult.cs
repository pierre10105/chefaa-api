namespace ChefaaApi.DTOs;

public class ServiceResult<T>
{
    public T? Data { get; set; }
    public string? Error { get; set; }
    public int StatusCode { get; set; } = 200;
    public bool Success => Error == null;

    public static ServiceResult<T> Ok(T data) => new() { Data = data };
    public static ServiceResult<T> Fail(string error, int statusCode = 400) =>
        new() { Error = error, StatusCode = statusCode };
}