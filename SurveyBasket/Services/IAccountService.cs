namespace SurveyBasket.Services;

public interface IAccountService
{
    Task<Result<UserResponse>> GetMyProfileAsync(string userId, CancellationToken cancellationToken);
}
