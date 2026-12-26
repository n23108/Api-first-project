namespace Services
{
    public enum ServiceStatus
    {
        Success,
        NotFound,
        Invalid,
        Conflict
    }

    public record ServiceResult(ServiceStatus Status, string? Error = null)
    {
        public static ServiceResult Success() => new(ServiceStatus.Success);
        public static ServiceResult NotFound() => new(ServiceStatus.NotFound);
        public static ServiceResult Invalid(string error) => new(ServiceStatus.Invalid, error);
        public static ServiceResult Conflict(string error) => new(ServiceStatus.Conflict, error);
    }

    public record ServiceResult<T>(ServiceStatus Status, T? Value = default, string? Error = null)
    {
        public static ServiceResult<T> Success(T value) => new(ServiceStatus.Success, value);
        public static ServiceResult<T> NotFound() => new(ServiceStatus.NotFound);
        public static ServiceResult<T> Invalid(string error) => new(ServiceStatus.Invalid, Error: error);
    }
}
