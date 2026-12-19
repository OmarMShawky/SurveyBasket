namespace SurveyBasket.Services;

public class AccountService(ApplicationDbContext dbContext) : IAccountService
{
    private readonly ApplicationDbContext _dbContext = dbContext;


    public async Task<Result<UserResponse>> GetMyProfileAsync(string userId, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.FirstAsync(cancellationToken);

        if (user is null)
            return Result.Failure<UserResponse>(UserErrors.InvalidId);

        return Result.Success<UserResponse>(user.Adapt<UserResponse>());
    }

    
}
