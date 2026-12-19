namespace SurveyBasket.Controllers;

[Route("MyProfile")]
[ApiController]
[Authorize]
public class AccountsController(IAccountService accountService) : ControllerBase
{
    private readonly IAccountService _accountService = accountService;
    [HttpGet("")]
    public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken)
    {
        var result = await _accountService.GetMyProfileAsync(User.GetUserId()!, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
