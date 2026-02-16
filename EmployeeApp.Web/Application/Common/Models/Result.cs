using System.Collections.Generic;

namespace EmployeeApp.Web.Application.Common.Models
{
   public class Result<T>
   {
      public bool IsSuccess { get; private set; }
      public T? Data { get; private set; }
      public string Error { get; private set; } = string.Empty;
      public List<string> Errors { get; private set; } = new();

      // Constructeur privé : on force l'utilisation des méthodes statiques Success/Failure
      private Result(bool isSuccess, T? data, string error, List<string>? errors = null)
      {
         IsSuccess = isSuccess;
         Data = data;
         Error = error;
         Errors = errors ?? new List<string>();
      }

      public static Result<T> Success(T data)
      {
         return new Result<T>(true, data, string.Empty);
      }

      public static Result<T> Failure(string error)
      {
         return new Result<T>(false, default, error);
      }

      /// <summary>
      /// Crée un résultat d'échec avec plusieurs erreurs (validation)
      /// </summary>
      public static Result<T> Failure(List<string> errors)
      {
         return new Result<T>(false, default, string.Join(", ", errors), errors);
      }
   }

   public class Result
   {
      public bool IsSuccess { get; private set; }
      public string Error { get; private set; } = string.Empty;
      public List<string> Errors { get; private set; } = new();

      private Result(bool isSuccess, string error, List<string>? errors = null)
      {
         IsSuccess = isSuccess;
         Error = error;
         Errors = errors ?? new List<string>();
      }

      public static Result Success()
      {
         return new Result(true, string.Empty);
      }

      public static Result Failure(string error)
      {
         return new Result(false, error);
      }

      public static Result Failure(List<string> errors)
      {
         return new Result(false, string.Join(", ", errors), errors);
      }
   }
}
