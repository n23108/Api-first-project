using DTOs;

namespace Services
{
    public enum UserOperationStatus
    {
        Success,
        NotFound,
        WeakPassword,
        UserNameTaken
    }

    public record UserOperationResult(
        UserOperationStatus Status,
        UserResponseDto? User = null,
        PasswordResult? PasswordResult = null)
    {
        public static UserOperationResult Succeeded(UserResponseDto? user = null) => new(UserOperationStatus.Success, user);
        public static UserOperationResult NotFound() => new(UserOperationStatus.NotFound);
        public static UserOperationResult WeakPassword(PasswordResult passwordResult) => new(UserOperationStatus.WeakPassword, PasswordResult: passwordResult);
        public static UserOperationResult UserNameTaken() => new(UserOperationStatus.UserNameTaken);
    }
}
