using EmployeeApp.Web.Configuration;
using Microsoft.Extensions.Options;
using System.Linq;

namespace EmployeeApp.Web.Services.PasswordValidation;

public class SpecialCharValidationStrategy : IPasswordValidationStrategy
{
   private readonly PasswordPolicyOptions _options;

   public SpecialCharValidationStrategy(IOptions<PasswordPolicyOptions> options)
   {
      _options = options.Value;
   }

   /// <summary>
   /// Valide que le mot de passe contient le nombre minimum de caractères spéciaux
   /// </summary>
   public ValidationResult Validate(string password)
   {
      if (string.IsNullOrWhiteSpace(password))
      {
         return ValidationResult.Failure("Le mot de passe ne peut pas être vide.");
      }

      int specialCharCount = password.Count(c => _options.AllowedSpecialChars.Contains(c));

      if (specialCharCount < _options.RequiredSpecialChars)
      {
         return ValidationResult.Failure(
             $"Le mot de passe doit contenir au moins {_options.RequiredSpecialChars} " +
             $"caractère(s) spécial(aux) parmi : {_options.AllowedSpecialChars}");
      }

      return ValidationResult.Success();
   }
}