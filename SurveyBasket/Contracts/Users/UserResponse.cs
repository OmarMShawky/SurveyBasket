namespace SurveyBasket.Contracts.Users;

public record UserResponse(
    string FirstName,
    string LastName,
    string Email,
    string Username
    );