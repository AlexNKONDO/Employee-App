using FluentValidation;

namespace EmployeeApp.Web.Application.Commands.LoginEmployee;

public class LoginEmployeeCommandValidator : AbstractValidator<LoginEmployeeCommand>
{
   public LoginEmployeeCommandValidator()
   {
      RuleFor(x => x.UsernameOrEmail)
          .NotEmpty()
          .WithMessage("Le nom d'utilisateur ou l'email est requis.");

      RuleFor(x => x.Password)
          .NotEmpty()
          .WithMessage("Le mot de passe est requis.");
   }
}