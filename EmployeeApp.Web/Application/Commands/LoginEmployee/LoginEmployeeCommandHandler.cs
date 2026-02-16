using EmployeeApp.Web.Application.Common.Models;
using EmployeeApp.Web.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace EmployeeApp.Web.Application.Commands.LoginEmployee;

public class LoginEmployeeCommandHandler : IRequestHandler<LoginEmployeeCommand, Result<EmployeeDto>>
{
   private readonly ApplicationDbContext _context;

   public LoginEmployeeCommandHandler(ApplicationDbContext context)
   {
      _context = context;
   }

   /// <summary>
   /// Authentifier un employé avec son username ou email
   /// </summary>
   public async Task<Result<EmployeeDto>> Handle(
       LoginEmployeeCommand request,
       CancellationToken cancellationToken)
   {
      bool isEmail = request.UsernameOrEmail.Contains('@');

      var employee = isEmail
          ? await _context.Employees.FirstOrDefaultAsync(e => e.Email == request.UsernameOrEmail, cancellationToken)
          : await _context.Employees.FirstOrDefaultAsync(e => e.Username == request.UsernameOrEmail, cancellationToken);

      if (employee == null)
         return Result<EmployeeDto>.Failure("Identifiants incorrects.");

      if (!BCrypt.Net.BCrypt.Verify(request.Password, employee.PasswordHash))
         return Result<EmployeeDto>.Failure("Identifiants incorrects.");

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