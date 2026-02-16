using EmployeeApp.Web.Configuration;
using Microsoft.Extensions.Options;

namespace EmployeeApp.Web.Services.PasswordValidation;

public class LengthValidationStrategy : IPasswordValidationStrategy
{
   private readonly PasswordPolicyOptions _options;

   /// <summary>
   /// Les options sont injectées depuis appsettings.json
   /// </summary>
   public LengthValidationStrategy(IOptions<PasswordPolicyOptions> options)
   {
      _options = options.Value;
   }

   /// <summary>
   /// Valide que le mot de passe a la longueur minimale requise
   /// </summary>
   public ValidationResult Validate(string password)
   {
      if (string.IsNullOrWhiteSpace(password))
      {
         return ValidationResult.Failure("Le mot de passe ne peut pas être vide.");
      }

      // Vérifier la longueur minimale (x dans les requis)
      if (password.Length < _options.MinLength)
      {
         return ValidationResult.Failure(
             $"Le mot de passe doit contenir au moins {_options.MinLength} caractères.");
      }

      // Validation réussie
      return ValidationResult.Success();
   }
}