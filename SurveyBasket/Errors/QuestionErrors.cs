namespace SurveyBasket.Errors;

public static class QuestionErrors
{
    public static readonly Error QuestionNotFound =
        new("Question.NotFound", "No question found with the given Id", StatusCodes.Status404NotFound);

    public static readonly Error DuplicateContent =
        new("Question.DuplicateContent", "A question with the same content already exists", StatusCodes.Status409Conflict);
}
