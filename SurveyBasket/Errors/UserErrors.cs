namespace SurveyBasket.Errors;

public static class UserErrors
{
    public static readonly Error InvalidCredentials =
        new ("User.InvalidCredentials", "Invalid email or password.", StatusCodes.Status401Unauthorized);

    public static readonly Error InvalidJwtToken =
        new ("User.InvalidJwtToken", "Invalid Jwt token.", StatusCodes.Status401Unauthorized);

    public static readonly Error InvalidRefreshToken =
        new ("User.InvalidRefreshToken", "Invalid refresh token.", StatusCodes.Status401Unauthorized);

    public static readonly Error DuplicateEmail =
        new ("User.DuplicateEmail", "An account already exists with this email.", StatusCodes.Status409Conflict);

    public static readonly Error EmailNotConfirmed =
        new("User.EmailNotConfirmed", "Email address has not been confirmed yet.", StatusCodes.Status403Forbidden);

    public static readonly Error InvalidConfirmationCode =
        new ("User.InvalidConfirmationCode", "Invalid confirmation code.", StatusCodes.Status400BadRequest);

    public static readonly Error EmailAlreadyConfirmed =
        new ("User.EmailAlreadyConfirmed", "Email has already been confirmed.", StatusCodes.Status400BadRequest);

    public static readonly Error InvalidId =
        new("User.InvalidId", "User Id is invalid", StatusCodes.Status404NotFound);
}