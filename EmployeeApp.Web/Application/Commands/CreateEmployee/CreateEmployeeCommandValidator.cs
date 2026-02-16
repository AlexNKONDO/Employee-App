using FluentValidation;

namespace EmployeeApp.Web.Application.Commands.CreateEmployee;

/// <summary>
/// Utilise FluentValidation pour valider les données avant d'exécuter le Handler
/// </summary>
public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
{
   public CreateEmployeeCommandValidator()
   {
      RuleFor(x => x.Username)
          .NotEmpty()
          .WithMessage("Le nom d'utilisateur est requis.")
          .MaximumLength(50)
          .WithMessage("Le nom d'utilisateur ne peut pas dépasser 50 caractères.")
          .Matches("^[a-zA-Z0-9_]+$")
          .WithMessage("Le nom d'utilisateur ne peut contenir que des lettres, chiffres et underscores.");

      RuleFor(x => x.Email)
          .NotEmpty()
          .WithMessage("L'email est requis.")
          .MaximumLength(100)
          .WithMessage("L'email ne peut pas dépasser 100 caractères.")
          .EmailAddress()
          .WithMessage("L'email n'est pas valide.");

      RuleFor(x => x.Name)
          .NotEmpty()
          .WithMessage("Le nom est requis.")
          .MaximumLength(100)
          .WithMessage("Le nom ne peut pas dépasser 100 caractères.");

      RuleFor(x => x.Password)
         .NotEmpty()
         .WithMessage("Le mot de passe est requis.");

   }
}