using System.ComponentModel.DataAnnotations;

namespace EmployeeApp.Web.Models.ViewModels;

public class RegisterViewModel
{
   [Required(ErrorMessage = "Le nom d'utilisateur est requis.")]
   [Display(Name = "Nom d'utilisateur")]
   [StringLength(50, ErrorMessage = "Le nom d'utilisateur ne peut pas dépasser {1} caractères.")]
   [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Le nom d'utilisateur ne peut contenir que des lettres, chiffres et underscores.")]
   public string Username { get; set; } = string.Empty;

   [Required(ErrorMessage = "L'email est requis.")]
   [Display(Name = "Email")]
   [EmailAddress(ErrorMessage = "L'email n'est pas valide.")]
   [StringLength(100, ErrorMessage = "L'email ne peut pas dépasser {1} caractères.")]
   public string Email { get; set; } = string.Empty;

   [Required(ErrorMessage = "Le nom est requis.")]
   [Display(Name = "Nom complet")]
   [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser {1} caractères.")]
   public string Name { get; set; } = string.Empty;

   [Required(ErrorMessage = "Le mot de passe est requis.")]
   [Display(Name = "Mot de passe")]
   [DataType(DataType.Password)]
   public string Password { get; set; } = string.Empty;

   [Required(ErrorMessage = "La confirmation du mot de passe est requise.")]
   [Display(Name = "Confirmer le mot de passe")]
   [DataType(DataType.Password)]
   [Compare("Password", ErrorMessage = "Le mot de passe et la confirmation ne correspondent pas.")]
   public string ConfirmPassword { get; set; } = string.Empty;
}