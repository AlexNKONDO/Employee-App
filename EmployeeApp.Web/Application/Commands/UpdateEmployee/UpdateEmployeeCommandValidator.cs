using FluentValidation;

namespace EmployeeApp.Web.Application.Commands.UpdateEmployee;

public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
   public UpdateEmployeeCommandValidator()
   {
      RuleFor(x => x.EmployeeId)
          .GreaterThan(0)
          .WithMessage("L'Id de l'employé est invalide.");

      RuleFor(x => x.Name)
          .MaximumLength(100)
          .WithMessage("Le nom ne peut pas dépasser 100 caractères.")
          .When(x => x.Name != null); // Valide seulement si Name est fourni

      RuleFor(x => x.NewPassword)
          .NotEmpty()
          .WithMessage("Le nouveau mot de passe ne peut pas être vide.")
          .When(x => x.NewPassword != null); // Valide seulement si fourni

      // Validation personnalisée pour s'assurer qu'au moins un champ est modifié
      RuleFor(x => x)
          .Must(x => x.Name != null || x.NewPassword != null)
          .WithMessage("Vous devez modifier au moins un champ (nom ou mot de passe).");
   }
}