using EmployeeApp.Web.Application.Common.Models;
using MediatR;

namespace EmployeeApp.Web.Application.Commands.CreateEmployee;

public record CreateEmployeeCommand : IRequest<Result<EmployeeDto>>
{
   public string Username { get; init; } = string.Empty;

   public string Email { get; init; } = string.Empty;

   public string Name { get; init; } = string.Empty;

   public string Password { get; init; } = string.Empty;
}