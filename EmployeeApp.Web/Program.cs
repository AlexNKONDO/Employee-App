using EmployeeApp.Web.Application.Commands.CreateEmployee;
using EmployeeApp.Web.Configuration;
using EmployeeApp.Web.Data;
using EmployeeApp.Web.Services.PasswordValidation;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

var builder = WebApplication.CreateBuilder(args);

// ====================================
// CONFIGURATION DES SERVICES
// ====================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
   options.UseSqlServer(
       builder.Configuration.GetConnectionString("DefaultConnection"),
       sqlOptions =>
       {
          // Réessai automatique en cas d'erreur temporaire SQL Server
          sqlOptions.EnableRetryOnFailure(
               maxRetryCount: 3,
               maxRetryDelay: TimeSpan.FromSeconds(5),
               errorNumbersToAdd: null);
       });

   if (builder.Environment.IsDevelopment())
   {
      // Pour afficher les détails des erreurs
      options.EnableSensitiveDataLogging();
      options.EnableDetailedErrors();
   }
});

builder.Services.AddMediatR(config =>
{
   config.RegisterServicesFromAssembly(typeof(CreateEmployeeCommand).Assembly);
});

builder.Services.AddValidatorsFromAssembly(typeof(CreateEmployeeCommand).Assembly);

builder.Services.Configure<PasswordPolicyOptions>(
    //builder.Configuration.GetSection(PasswordPolicyOptions.SectionName));
    builder.Configuration.GetSection("PasswordPolicy"));

// Enregistrer toutes les strat�gies de validation
builder.Services.AddScoped<IPasswordValidationStrategy, LengthValidationStrategy>();
builder.Services.AddScoped<IPasswordValidationStrategy, SpecialCharValidationStrategy>();

// Enregistrer le validateur principal (compositeur)
builder.Services.AddScoped<IPasswordValidator, PasswordValidator>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
       options.LoginPath = "/Account/Login";   // Redirection si non authentifi�
       options.LogoutPath = "/Account/Logout";  // URL de d�connexion
       options.AccessDeniedPath = "/Account/AccessDenied"; // Redirection si acc�s refus�
       options.ExpireTimeSpan = TimeSpan.FromHours(8); // Cookie valide 8 heures
       options.SlidingExpiration = true;  // Renouvellement automatique
       options.Cookie.HttpOnly = true;  // Protection XSS
       //options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS uniquement
       options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // test pour HTTP
       //options.Cookie.SameSite = SameSiteMode.Strict;  // Protection CSRF
       options.Cookie.SameSite = SameSiteMode.Lax;  // Protection CSRF
    });

builder.Services.AddAuthorization();

builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation(); // Hot reload des vues en d�veloppement

// builder.Services.AddHttpsRedirection(options =>
// {
//    options.HttpsPort = 443;
// });

// ====================================
//  BUILD DE L'APPLICATION
// ====================================
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
   app.UseDeveloperExceptionPage();
}
else
{
   app.UseExceptionHandler("/Home/Error");
   app.UseHsts();
}

// On accepte le HTTP, mais ne doit pas servir une page en http, mais qu'en HTTPS"
// app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();