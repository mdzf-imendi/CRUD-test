namespace WinningProductsHub.Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; private set; }
    public T? Data { get; private set; }
    public string? Error { get; private set; }
    public int? StatusCode { get; private set; }

    public static Result<T> Success(T data) => new() { IsSuccess = true, Data = data };
    public static Result<T> Failure(string error, int statusCode = 400) => 
        new() { IsSuccess = false, Error = error, StatusCode = statusCode };
}

public class Result
{
    public bool IsSuccess { get; private set; }
    public string? Error { get; private set; }
    public int? StatusCode { get; private set; }

    public static Result Success() => new() { IsSuccess = true };
    public static Result Failure(string error, int statusCode = 400) => 
        new() { IsSuccess = false, Error = error, StatusCode = statusCode };
}
