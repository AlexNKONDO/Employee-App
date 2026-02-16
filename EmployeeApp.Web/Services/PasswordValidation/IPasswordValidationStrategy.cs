namespace EmployeeApp.Web.Services.PasswordValidation;

/// <summary>
/// Chaque stratégie de validation implémente cette interface
/// </summary>
public interface IPasswordValidationStrategy
{
   /// <summary>
   /// Valide le mot de passe selon une règle spécifique
   /// </summary>
   /// <param name="password">Le mot de passe à valider</param>
   /// <returns>
   /// ValidationResult avec :
   /// - IsValid = true si la règle est respectée
   /// - ErrorMessage = message d'erreur si la règle n'est pas respectée
   /// </returns>
   ValidationResult Validate(string password);
}

/// <summary>
/// Résultat d'une validation
/// </summary>
public class ValidationResult
{
   public bool IsValid { get; set; }
   public string ErrorMessage { get; set; } = string.Empty;

   public static ValidationResult Success() => new ValidationResult { IsValid = true };

   public static ValidationResult Failure(string errorMessage)
   {
      return new ValidationResult
      {
         IsValid = false,
         ErrorMessage = errorMessage
      };
   }
}