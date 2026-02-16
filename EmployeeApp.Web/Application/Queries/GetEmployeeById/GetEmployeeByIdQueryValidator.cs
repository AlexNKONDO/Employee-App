using FluentValidation;

namespace EmployeeApp.Web.Application.Queries.GetEmployeeById;

public class GetEmployeeByIdQueryValidator : AbstractValidator<GetEmployeeByIdQuery>
{
   public GetEmployeeByIdQueryValidator()
   {
      RuleFor(x => x.EmployeeId)
          .GreaterThan(0)
          .WithMessage("L'ID de l'employé doit être supérieur à 0.");
   }
}