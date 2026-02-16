using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeeApp.Web.Models.Entities;

public class Employee
{
   [Key]
   public int Id { get; set; }

   [Required]
   [MaxLength(50)]
   public string Username { get; set; } = string.Empty;

   [Required]
   [MaxLength(100)]
   [EmailAddress]
   public string Email { get; set; } = string.Empty;

   [Required]
   [MaxLength(100)]
   public string Name { get; set; } = string.Empty;

   [Required]
   public string PasswordHash { get; set; } = string.Empty;

   public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

}
