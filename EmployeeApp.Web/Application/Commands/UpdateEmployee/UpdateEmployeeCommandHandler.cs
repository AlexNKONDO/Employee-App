using EmployeeApp.Web.Application.Common.Models;
using EmployeeApp.Web.Data;
using EmployeeApp.Web.Services.PasswordValidation;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace EmployeeApp.Web.Application.Commands.UpdateEmployee;

public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, Result<EmployeeDto>>
{
   private readonly ApplicationDbContext _context;
   private readonly IPasswordValidator _passwordValidator;

   public UpdateEmployeeCommandHandler(ApplicationDbContext context, IPasswordValidator passwordValidator)
   {
      _context = context;
      _passwordValidator = passwordValidator;
   }

   public async Task<Result<EmployeeDto>> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
   {
      var employee = await _context.Employees.FindAsync(request.EmployeeId, cancellationToken);

      if (employee == null)
         return Result<EmployeeDto>.Failure("Employé non trouvé.");

      if (request.Name != null)
         employee.Name = request.Name;

      if (request.NewPassword != null)
      {
         // Valider le nouveau mot de passe avec le Pattern Strategy
         var passwordValidation = _passwordValidator.Validate(request.NewPassword);

         if (!passwordValidation.IsValid)
            return Result<EmployeeDto>.Failure(passwordValidation.ErrorMessage);

         employee.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
      }

      await _context.SaveChangesAsync(cancellationToken);

      var employeeDto = new EmployeeDto
      {
         Id = employee.Id,
         Username = employee.Username,
         Email = employee.Email,
         Name = employee.Name,
         CreatedAt = employee.CreatedAt
      };

      return Result<EmployeeDto>.Success(employeeDto);
   }
}