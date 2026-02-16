using EmployeeApp.Web.Application.Common.Models;
using MediatR;

namespace EmployeeApp.Web.Application.Commands.LoginEmployee;

public record LoginEmployeeCommand(string UsernameOrEmail, string Password) : IRequest<Result<EmployeeDto>>;