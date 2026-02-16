using EmployeeApp.Web.Application.Common.Models;
using MediatR;

namespace EmployeeApp.Web.Application.Queries.GetEmployeeById;

public record GetEmployeeByIdQuery : IRequest<Result<EmployeeDto>>
{
   public int EmployeeId { get; init; }

   public GetEmployeeByIdQuery(int employeeId)
   {
      EmployeeId = employeeId;
   }
}