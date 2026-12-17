namespace SmartTaskAI.API.Services;

public enum ServiceResultStatus
{
    Success,
    NotFound,
    Forbidden,
    Invalid
}

public sealed class ServiceResult<T>
{
    public ServiceResultStatus Status { get; init; }

    public string Message { get; init; } = string.Empty;

    public T? Data { get; init; }

    public static ServiceResult<T> Success(T data, string message = "Success")
    {
        return new ServiceResult<T>
        {
            Status = ServiceResultStatus.Success,
            Message = message,
            Data = data
        };
    }

    public static ServiceResult<T> NotFound(string message)
    {
        return new ServiceResult<T>
        {
            Status = ServiceResultStatus.NotFound,
            Message = message
        };
    }

    public static ServiceResult<T> Forbidden(string message)
    {
        return new ServiceResult<T>
        {
            Status = ServiceResultStatus.Forbidden,
            Message = message
        };
    }

    public static ServiceResult<T> Invalid(string message)
    {
        return new ServiceResult<T>
        {
            Status = ServiceResultStatus.Invalid,
            Message = message
        };
    }

    public static ServiceResult<T> FromStatus(ServiceResultStatus status, string message)
    {
        return new ServiceResult<T>
        {
            Status = status,
            Message = message
        };
    }
}
