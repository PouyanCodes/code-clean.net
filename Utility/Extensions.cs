
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Code.Clean.net.RazorPages.Utility
{
    public static class Extensions
    {     
        public static void AddToModelState(this ValidationResult result, ModelStateDictionary modelState, string prefix = "")
        {
            foreach (var error in result.Errors)
            {
                var fullPropertyName = string.IsNullOrEmpty(prefix) ?
                    error.PropertyName : $"{prefix}.{error.PropertyName}";

                modelState.AddModelError(fullPropertyName, error.ErrorMessage);
            }
        }
    }
}
