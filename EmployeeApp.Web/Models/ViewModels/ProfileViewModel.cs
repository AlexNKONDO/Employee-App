using System.ComponentModel.DataAnnotations;

namespace EmployeeApp.Web.Models.ViewModels;

public class ProfileViewModel
{
   [Display(Name = "Nom d'utilisateur")]
   public string Username { get; set; } = string.Empty;

   [Display(Name = "Email")]
   public string Email { get; set; } = string.Empty;

   [Display(Name = "Nom complet")]
   [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser {1} caractères.")]
   public string? Name { get; set; }

   [Display(Name = "Nouveau mot de passe")]
   [DataType(DataType.Password)]
   public string? NewPassword { get; set; }

   [Display(Name = "Confirmer le nouveau mot de passe")]
   [DataType(DataType.Password)]
   [Compare("NewPassword", ErrorMessage = "Le mot de passe et la confirmation ne correspondent pas.")]
   // Problème de compare : si NewPassword = null et ConfirmNewPassword = null, Compare considère ça comme valide ! (les deux sont null)
   public string? ConfirmNewPassword { get; set; }
}