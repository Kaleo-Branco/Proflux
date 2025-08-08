using OrgaSys.Server.Model;
using Humanizer;
using Microsoft.AspNetCore.Mvc.ModelBinding;

public static class MVCExtensionsMethods
{
    public static IEnumerable<JsonValidationError> ToListErrors(this ModelStateDictionary modelState)
    {
        if (!modelState.Any())
        {
            yield return null;
        }

        foreach (KeyValuePair<string, ModelStateEntry> error in modelState)
        {
            ModelErrorCollection errors = error.Value.Errors;
            foreach (ModelError item in errors)
            {
                yield return new JsonValidationError
                {
                    Key = FormatKeyName(error.Key),
                    Message = item.ErrorMessage
                };
            }
        }
    }

    private static string FormatKeyName(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return string.Empty;
        }

        string[] array = key.Split('.');
        if (array.Length == 1)
        {
            return key.Camelize();
        }

        return string.Join(".", array.Skip(1)).Camelize();
    }
}