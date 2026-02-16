using EmployeeApp.Web.Application.Common.Models;
using EmployeeApp.Web.Data;
using EmployeeApp.Web.Models.Entities;
using EmployeeApp.Web.Services.PasswordValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace EmployeeApp.Web.Application.Commands.CreateEmployee;

public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, Result<EmployeeDto>>
{
   private readonly ApplicationDbContext _context;
   private readonly IPasswordValidator _passwordValidator;

   public CreateEmployeeCommandHandler(ApplicationDbContext context, IPasswordValidator passwordValidator)
   {
      _context = context;
      _passwordValidator = passwordValidator;
   }

   public async Task<Result<EmployeeDto>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
   {
      var usernameExists = await _context.Employees.AnyAsync(e => e.Username == request.Username, cancellationToken);

      if (usernameExists)
         return Result<EmployeeDto>.Failure("Ce nom d'utilisateur est déjà utilisé.");

      var emailExists = await _context.Employees.AnyAsync(e => e.Email == request.Email, cancellationToken);

      if (emailExists)
         return Result<EmployeeDto>.Failure("Cet email est déjà utilisé.");

      var passwordValidation = _passwordValidator.Validate(request.Password);

      if (!passwordValidation.IsValid)
         return Result<EmployeeDto>.Failure(passwordValidation.ErrorMessage);

      string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

      var employee = new Employee
      {
         Username = request.Username,
         Email = request.Email,
         Name = request.Name,
         PasswordHash = passwordHash,
         CreatedAt = DateTime.UtcNow
      };

      _context.Employees.Add(employee);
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