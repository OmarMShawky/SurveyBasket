namespace SurveyBasket.Helpers;

public class EmailBodyBuilder
{
    public static string GenerateEmailBody(string template, Dictionary<string, string> templateValues)
    {
        string templatePath = $"{Directory.GetCurrentDirectory()}/{template}.html";
        var reader = new StringReader(templatePath);
        var body = reader.ReadToEnd();

        foreach ( var value in templateValues )
        {
            body = body.Replace(value.Key, value.Value);
        }

        return body;
    }
}
