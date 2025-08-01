
using FluentValidation;
using MaWeb.Application.Tools.Validators;
using Code.Clean.net.RazorPages.Models.ModelViews.Common;

namespace Code.Clean.net.RazorPages.Models.Validators.Common
{
    // ---- Customizable Based On The Project ----

    public class BaseValidator : CustomValidator<BaseVM>
    {
        public BaseValidator()
        {
            RuleFor(input => input.Title)
                .NotEmpty().WithMessage(errorMessage.RequiredTitle)
                .MaximumLength(100).WithMessage(errorMessage.TitleMaxLengthExceeded(100));

            RuleFor(input => input.Title)
                .Must(title => TextValidator.ValidateSafeCharacters(title)).WithMessage(errorMessage.InvalidText)
                .When(input => input.Title != null);

            RuleFor(input => input.Description)
                .Must(description => TextValidator.ValidateAllowedCharacters(description)).WithMessage(errorMessage.InvalidText)
                .When(input => !string.IsNullOrEmpty(input.Description));
        }
    }

    public class ContentValidator : CustomValidator<ContentVM>
    {
        public ContentValidator()
        {
            Include(new BaseValidator());

            RuleFor(input => input.Url)
                .NotEmpty().WithMessage(errorMessage.RequiredUrl)
                .MaximumLength(50).WithMessage(errorMessage.UrlMaxLengthExceeded(50));

            // For Better SEO , Only English Characters Are Allowed

            RuleFor(input => input.Url)
                .Must(Url => TextValidator.SlugValidation(Url)).WithMessage(errorMessage.InvalidUrl)
                .When(input => input.Url != null);
        }
    }
}
