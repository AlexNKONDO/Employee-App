namespace EmployeeApp.Web.Configuration;

public class PasswordPolicyOptions
{
   //public const string SectionName = "PasswordPolicy";

   public int MinLength { get; set; } = 8;

   public int RequiredSpecialChars { get; set; } = 2;

   public string AllowedSpecialChars { get; set; } = "@#!%&";
}
