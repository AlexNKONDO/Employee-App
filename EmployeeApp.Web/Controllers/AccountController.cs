using EmployeeApp.Web.Application.Commands.CreateEmployee;
using EmployeeApp.Web.Application.Commands.LoginEmployee;
using EmployeeApp.Web.Models.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EmployeeApp.Web.Controllers;

public class AccountController : Controller
{
   private readonly IMediator _mediator;
   private readonly ILogger<AccountController> _logger;

   public AccountController(IMediator mediator, ILogger<AccountController> logger)
   {
      _mediator = mediator;
      _logger = logger;
   }

   [HttpGet]
   [AllowAnonymous]
   public IActionResult Register()
   {
      if (User.Identity?.IsAuthenticated == true)
         return RedirectToAction("Index", "Profile");

      return View();
   }

   [HttpPost]
   [AllowAnonymous]
   [ValidateAntiForgeryToken]
   public async Task<IActionResult> Register(RegisterViewModel model)
   {
      if (User.Identity?.IsAuthenticated == true)
         return RedirectToAction("Index", "Profile");

      if (!ModelState.IsValid)
         return View(model);

      var command = new CreateEmployeeCommand
      {
         Username = model.Username,
         Email = model.Email,
         Name = model.Name,
         Password = model.Password
      };

      // Envoi de la Command via MediatR (Pattern Mediator)
      var result = await _mediator.Send(command);

      if (!result.IsSuccess)
      {
         ModelState.AddModelError(string.Empty, result.Error);
         return View(model);
      }

      _logger.LogInformation("Nouvel employé créé : {Username}", model.Username);

      TempData["SuccessMessage"] = "Inscription réussie ! Vous pouvez maintenant vous connecter.";
      return RedirectToAction(nameof(Login));
   }

   [HttpGet]
   [AllowAnonymous]
   public IActionResult Login(string? returnUrl = null)
   {
      if (User.Identity?.IsAuthenticated == true)
         return RedirectToAction("Index", "Profile");

      ViewData["ReturnUrl"] = returnUrl;
      return View();
   }

   [HttpPost]
   [AllowAnonymous]
   [ValidateAntiForgeryToken]
   public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
   {
      ViewData["ReturnUrl"] = returnUrl;

      if (User.Identity?.IsAuthenticated == true)
         return RedirectToAction("Index", "Profile");

      if (!ModelState.IsValid)
         return View(model);

      var command = new LoginEmployeeCommand(model.UsernameOrEmail, model.Password);

      // Envoyer la Command via MediatR
      var result = await _mediator.Send(command);

      if (!result.IsSuccess)
      {
         ModelState.AddModelError(string.Empty, result.Error);
         return View(model);
      }

      var claims = new List<Claim>
      {
         new Claim(ClaimTypes.NameIdentifier, result.Data!.Id.ToString()),
         new Claim(ClaimTypes.Name, result.Data.Username),
         new Claim(ClaimTypes.Email, result.Data.Email),
         new Claim("FullName", result.Data.Name)
      };
      var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
      var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

      var authProperties = new AuthenticationProperties
      {
         IsPersistent = model.RememberMe,  // Cookie persistant si on a choisi se souvenir de moi
         ExpiresUtc = model.RememberMe
              ? DateTimeOffset.UtcNow.AddDays(30)
              : DateTimeOffset.UtcNow.AddHours(8)
      };

      // Créer le cookie d'authentification
      await HttpContext.SignInAsync(
          CookieAuthenticationDefaults.AuthenticationScheme,
          claimsPrincipal,
          authProperties);

      _logger.LogInformation("Utilisateur connecté : {Username}", result.Data.Username);

      // Rediriger vers l'URL de retour ou vers le profil
      if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
      {
         return Redirect(returnUrl);
      }

      return RedirectToAction("Index", "Profile");
   }

   [HttpPost]
   [Authorize]
   [ValidateAntiForgeryToken]
   public async Task<IActionResult> Logout()
   {
      var username = User.Identity?.Name;
      await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
      _logger.LogInformation("Utilisateur déconnecté : {Username}", username);

      return RedirectToAction(nameof(Login));
   }

   [HttpGet]
   [AllowAnonymous]
   public IActionResult AccessDenied()
   {
      return View();
   }
}