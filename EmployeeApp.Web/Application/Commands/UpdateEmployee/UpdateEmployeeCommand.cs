using EmployeeApp.Web.Application.Common.Models;
using MediatR;

namespace EmployeeApp.Web.Application.Commands.UpdateEmployee;

public record UpdateEmployeeCommand : IRequest<Result<EmployeeDto>>
{
   public int EmployeeId { get; init; }

   public string? Name { get; init; }

   public string? NewPassword { get; init; }
}