
using FluentValidation;

namespace Code.Clean.net.RazorPages.Models.Validators.Common
{
    public abstract class CustomValidator<T> : AbstractValidator<T>
    {
        // ---- Customizable Based On The Project ----

        public IValidationErrorMessages errorMessage = new PersianValidationErrorMessages();
    }

}