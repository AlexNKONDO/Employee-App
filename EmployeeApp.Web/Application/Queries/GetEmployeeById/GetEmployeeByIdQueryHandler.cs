using EmployeeApp.Web.Application.Common.Models;
using EmployeeApp.Web.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EmployeeApp.Web.Application.Queries.GetEmployeeById;

public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeDto>>
{
   private readonly ApplicationDbContext _context;

   public GetEmployeeByIdQueryHandler(ApplicationDbContext context)
   {
      _context = context;
   }

   public async Task<Result<EmployeeDto>> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
   {
      var employeeDto = await _context.Employees
          .Where(e => e.Id == request.EmployeeId)
          .Select(e => new EmployeeDto
          {
             Id = e.Id,
             Username = e.Username,
             Email = e.Email,
             Name = e.Name,
             CreatedAt = e.CreatedAt
          })
          .FirstOrDefaultAsync(cancellationToken);

      if (employeeDto == null)
         return Result<EmployeeDto>.Failure("Employé non trouvé.");

      return Result<EmployeeDto>.Success(employeeDto);
   }
}