using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.WebUtilities;
using SurveyBasket.Helpers;
using SurveyBasket.Settings;
using System.Security.Cryptography;
namespace SurveyBasket.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IOptions<MailSettings> mailOptions,
    IJwtProvider jwtProvider,
    IEmailSender emailSender,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
    private readonly IOptions<MailSettings> _mailOptions = mailOptions;
    private readonly IJwtProvider _jwtProvider = jwtProvider;
    private readonly IEmailSender _emailSender = emailSender;
    private readonly ILogger<AuthService> _logger = logger;
    private readonly int _refreshTokenExpiryDays = 14;

    public async Task<Result<AuthResponse>> GetTokenAsync(string Email, string password, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(Email);

        if (user is null)
            return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

        var result = await _signInManager.PasswordSignInAsync(user, password, false, false);

        if (!result.Succeeded)
            return Result.Failure<AuthResponse>(result.IsNotAllowed ? UserErrors.EmailNotConfirmed : UserErrors.InvalidCredentials);

        //var isValidPassword = await _userManager.CheckPasswordAsync(user, password);

        //if (!isValidPassword)
        //    return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

        var (token, duration) = _jwtProvider.GenerateToken(user, cancellationToken);
        var refreshToken = GenerateRefreshToken();
        var refreshTokenExpiration = DateTime.UtcNow.AddDays(_refreshTokenExpiryDays);

        user.RefreshTokens.Add(new RefreshToken
        {
            Token = refreshToken,
            ExpiredAt = refreshTokenExpiration
        });

        var updatedUserResult = await _userManager.UpdateAsync(user);

        if (!updatedUserResult.Succeeded)
            return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

        var response = new AuthResponse
        (
            Id: user.Id,
            Email: user.Email!,
            FirstName: user.FirstName!,
            LastName: user.LastName!,
            Token: token,
            ExpiresIn: duration,
            RefreshToken: refreshToken,
            RefreshTokenExpiration: refreshTokenExpiration
        );

        return Result.Success(response);
    }

    public async Task<Result<AuthResponse>> RefreshTokenAsync(string token, string refreshToken, CancellationToken cancellationToken = default)
    {
        var userId = _jwtProvider.ValidateToken(token);

        if (userId is null)
            return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
            return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

        var userRefreshToken = user.RefreshTokens.FirstOrDefault(t => t.Token == refreshToken && t.IsActive);

        if (userRefreshToken is null)
            return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

        userRefreshToken.RevokedAt = DateTime.UtcNow;

        var (newToken, expiresIn) = _jwtProvider.GenerateToken(user, cancellationToken);
        var newRefreshToken = GenerateRefreshToken();
        var refreshTokenExpiration = DateTime.UtcNow.AddDays(_refreshTokenExpiryDays);

        user.RefreshTokens.Add(new RefreshToken
        {
            Token = newRefreshToken,
            ExpiredAt = refreshTokenExpiration
        });

        await _userManager.UpdateAsync(user);

        var response = new AuthResponse(
            Id: user.Id,
            Email: user.Email!,
            FirstName: user.FirstName!,
            LastName: user.LastName!,
            Token: newToken,
            ExpiresIn: expiresIn,
            RefreshToken: newRefreshToken,
            RefreshTokenExpiration: refreshTokenExpiration);

        return Result.Success(response);

    }

    public async Task<Result> RevokeRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellationToken = default)
    {
        var userId = _jwtProvider.ValidateToken(token);

        if (userId is null)
            return Result.Failure(UserErrors.InvalidCredentials);

        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
            return Result.Failure(UserErrors.InvalidCredentials);

        var userRefreshToken = user.RefreshTokens.FirstOrDefault(t => t.Token == refreshToken && t.IsActive);

        if (userRefreshToken is null)
            return Result.Failure(UserErrors.InvalidCredentials);

        userRefreshToken.RevokedAt = DateTime.UtcNow;

        await _userManager.UpdateAsync(user);
        return Result.Success();

    }

    public async Task<Result> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var EmailExists = await _userManager.Users.AnyAsync(u => u.Email == request.Email, cancellationToken);

        if (EmailExists)
            return Result.Failure(UserErrors.DuplicateEmail);

        var user = request.Adapt<ApplicationUser>();

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var error = result.Errors.First();
            return Result.Failure(new(error.Code, error.Description, StatusCodes.Status409Conflict));
        }

        var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

        _logger.LogInformation("Confirmation code: {code}", code);

        //TODO Send email

        //await _emailSender.SendConfirmationLinkAsync(user, code);
        var templateValues = new Dictionary<string, string>
        {
            {"{{Name}}", user.FirstName! },
            {"{{Code}}", code }
        };

        await _emailSender.SendEmailAsync(
            request.Email,
            "Confirmation Mail",
            EmailBodyBuilder.GenerateEmailBody("EmailConfirmation", templateValues));

        return Result.Success();

    }

    public async Task<Result> ConfirmEmailAsync(ConfirmEmailRequest request)
    {
        if (await _userManager.FindByIdAsync(request.UserId) is not { } user)
            return Result.Failure(UserErrors.InvalidConfirmationCode);

        if (user.EmailConfirmed)
            return Result.Failure(UserErrors.EmailAlreadyConfirmed);

        var code = request.Code;

        try
        {
            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
        }
        catch (FormatException)
        {
            return Result.Failure(UserErrors.InvalidConfirmationCode);
        }

        var result = await _userManager.ConfirmEmailAsync(user, code);

        if (result.Succeeded)
            return Result.Success();

        var error = result.Errors.First();
        return Result.Failure(new(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    public async Task<Result> ResendConfirmationEmailAsync(ResendConfirmationEmailRequest request)
    {
        if (await _userManager.FindByEmailAsync(request.Email) is not { } user)
            return Result.Success();

        if (user.EmailConfirmed)
            return Result.Failure(UserErrors.EmailAlreadyConfirmed);

        var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

        _logger.LogInformation("Confirmation code: {code}", code);

        //TODO : Send Email

        return Result.Success();
    }

    private static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }

}
