using OrgaSys.Server.Model;
using Humanizer;
using Microsoft.AspNetCore.Mvc.ModelBinding;

/// <summary>
/// Métodos de extensão para facilitar o tratamento de erros de validação do ModelState no ASP.NET Core MVC.
/// </summary>
public static class MVCExtensionsMethods
{
    /// <summary>
    /// Converte os erros do ModelState em uma lista de objetos JsonValidationError.
    /// Isso facilita o retorno dos erros de validação em APIs de forma padronizada.
    /// </summary>
    /// <param name="modelState">O ModelStateDictionary contendo os erros de validação.</param>
    /// <returns>Enumerable de JsonValidationError com chave e mensagem de erro.</returns>
    public static IEnumerable<JsonValidationError> ToListErrors(this ModelStateDictionary modelState)
    {
        // Se não houver nenhum erro no ModelState, retorna um elemento nulo.
        if (!modelState.Any())
        {
            yield return null;
        }

        // Itera sobre cada entrada do ModelState (campo e seus erros)
        foreach (KeyValuePair<string, ModelStateEntry> error in modelState)
        {
            ModelErrorCollection errors = error.Value.Errors;
            // Para cada erro associado ao campo, cria um objeto JsonValidationError
            foreach (ModelError item in errors)
            {
                yield return new JsonValidationError
                {
                    Key = FormatKeyName(error.Key), // Formata o nome do campo
                    Message = item.ErrorMessage     // Mensagem de erro
                };
            }
        }
    }

    /// <summary>
    /// Formata o nome da chave do campo para camelCase e remove o prefixo do modelo, se existir.
    /// Isso deixa o retorno mais amigável para o front-end.
    /// </summary>
    /// <param name="key">Nome original do campo no ModelState.</param>
    /// <returns>Nome formatado em camelCase.</returns>
    private static string FormatKeyName(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return string.Empty;
        }

        // Divide o nome do campo por pontos (.) para separar prefixos de modelo
        string[] array = key.Split('.');
        if (array.Length == 1)
        {
            // Se não houver prefixo, apenas camelCase
            return key.Camelize();
        }

        // Remove o primeiro elemento (prefixo do modelo) e aplica camelCase ao restante
        return string.Join(".", array.Skip(1)).Camelize();
    }
}