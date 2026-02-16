using System.Collections.Generic;
using System.Linq;

namespace EmployeeApp.Web.Services.PasswordValidation;

/// <summary>
/// Compose toutes les stratégies de validation depassword
/// Implémente le Pattern Strategy (Composition)
/// </summary>
public class PasswordValidator : IPasswordValidator
{
   private readonly IEnumerable<IPasswordValidationStrategy> _strategies;

   /// <summary>
   /// Constructeur avec injection de toutes les stratégies
   /// IOC injecte automatiquement toutes les implémentations de IPasswordValidationStrategy
   /// </summary>
   public PasswordValidator(IEnumerable<IPasswordValidationStrategy> strategies)
   {
      _strategies = strategies;
   }

   /// <summary>
   /// Valide le mot de passe en appliquant les stratégies
   /// </summary>
   public ValidationResult Validate(string password)
   {
      var errors = new List<string>();

      // Appliquer chaque stratégie une par une
      foreach (var strategy in _strategies)
      {
         var result = strategy.Validate(password);

         if (!result.IsValid)
            errors.Add(result.ErrorMessage);
      }

      if (errors.Any())
         return ValidationResult.Failure(string.Join(" ", errors));

      return ValidationResult.Success();
   }
}