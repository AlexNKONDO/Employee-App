using EmployeeApp.Web.Application.Commands.UpdateEmployee;
using EmployeeApp.Web.Application.Queries.GetEmployeeById;
using EmployeeApp.Web.Models.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EmployeeApp.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
   private readonly IMediator _mediator;
   private readonly ILogger<ProfileController> _logger;

   public ProfileController(IMediator mediator, ILogger<ProfileController> logger)
   {
      _mediator = mediator;
      _logger = logger;
   }

   [HttpGet]
   public async Task<IActionResult> Index()
   {
      var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

      if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
      {
         _logger.LogWarning("Impossible de récupérer l'ID de l'utilisateur connecté.");
         return RedirectToAction("Login", "Account");
      }

      var query = new GetEmployeeByIdQuery(userId);

      // Envoyer la Query via MediatR
      var result = await _mediator.Send(query);

      // Vérifier le résultat
      if (!result.IsSuccess)
      {
         _logger.LogWarning("Employé non trouvé pour l'Id : {UserId}", userId);
         return RedirectToAction("Login", "Account");
      }

      var viewModel = new ProfileViewModel
      {
         Username = result.Data!.Username,
         Email = result.Data.Email,
         Name = result.Data.Name
      };

      return View(viewModel);
   }

   [HttpPost]
   [ValidateAntiForgeryToken]
   public async Task<IActionResult> Index(ProfileViewModel model)
   {
      var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

      if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
      {
         _logger.LogWarning("Impossible de récupérer l'ID de l'utilisateur connecté.");
         return RedirectToAction("Login", "Account");
      }

      if (!ModelState.IsValid)
         return View(model);

      if (string.IsNullOrWhiteSpace(model.Name) && string.IsNullOrWhiteSpace(model.NewPassword))
      {
         ModelState.AddModelError(string.Empty, "Vous devez modifier au moins un champ (nom ou mot de passe).");
         return View(model);
      }

      // Comme l'annotation Compare ne gère pas les cas null, on vérifie les password null ici
      if (!string.IsNullOrWhiteSpace(model.NewPassword))
      {
         if (string.IsNullOrWhiteSpace(model.ConfirmNewPassword))
         {
            ModelState.AddModelError(nameof(model.ConfirmNewPassword), "La confirmation du mot de passe est requise.");
            return View(model);
         }

         if (model.NewPassword != model.ConfirmNewPassword)
         {
            ModelState.AddModelError(nameof(model.ConfirmNewPassword), "Le mot de passe et la confirmation ne correspondent pas.");
            return View(model);
         }
      }

      var command = new UpdateEmployeeCommand
      {
         EmployeeId = userId,
         Name = string.IsNullOrWhiteSpace(model.Name) ? null : model.Name,
         NewPassword = string.IsNullOrWhiteSpace(model.NewPassword) ? null : model.NewPassword
      };

      var result = await _mediator.Send(command);

      if (!result.IsSuccess)
      {
         ModelState.AddModelError(string.Empty, result.Error);
         return View(model);
      }

      _logger.LogInformation("Profil mis à jour pour l'utilisateur : {UserId}", userId);

      model.Username = result.Data!.Username;
      model.Email = result.Data.Email;
      model.Name = result.Data.Name;
      model.NewPassword = null;
      model.ConfirmNewPassword = null;

      TempData["SuccessMessage"] = "Votre profil a été mis à jour avec succès.";

      return View(model);
   }
}