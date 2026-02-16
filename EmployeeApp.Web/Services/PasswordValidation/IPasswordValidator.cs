namespace EmployeeApp.Web.Services.PasswordValidation;

/// <summary>
/// Compose toutes les stratégies de validation du mot de passe
/// </summary>
public interface IPasswordValidator
{
   ValidationResult Validate(string password);
}