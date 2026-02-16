using System;

namespace EmployeeApp.Web.Application.Common.Models
{
   public class EmployeeDto
   {
      public int Id { get; set; }
      public string Username { get; set; } = string.Empty;
      public string Email { get; set; } = string.Empty;
      public string Name { get; set; } = string.Empty;
      public DateTime CreatedAt { get; set; }
   }
}
