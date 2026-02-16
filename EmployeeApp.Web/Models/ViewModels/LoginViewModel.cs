using System.ComponentModel.DataAnnotations;

namespace EmployeeApp.Web.Models.ViewModels;

public class LoginViewModel
{
   [Required(ErrorMessage = "Le nom d'utilisateur ou l'email est requis.")]
   [Display(Name = "Nom d'utilisateur ou Email")]
   public string UsernameOrEmail { get; set; } = string.Empty;

   [Required(ErrorMessage = "Le mot de passe est requis.")]
   [Display(Name = "Mot de passe")]
   [DataType(DataType.Password)]
   public string Password { get; set; } = string.Empty;

   // TODO: Esssayer Remember Me sans le Input hidden
   [Display(Name = "Se souvenir de moi")]
   public bool RememberMe { get; set; }
}