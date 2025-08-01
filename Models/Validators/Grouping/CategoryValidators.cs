
using FluentValidation;
using MaWeb.Application.Tools.Validators;
using Code.Clean.net.RazorPages.Models.Validators.Common;
using Code.Clean.net.RazorPages.Models.ModelViews.Grouping;

namespace Code.Clean.net.RazorPages.Models.Validators.Grouping
{
    // ---- Customizable Based On The Project ----

    public class BaseCategoryValidator : CustomValidator<BaseCategoryVM>
    {
        public BaseCategoryValidator()
        {
            Include(new BaseValidator());

            RuleFor(input => input.Slug)
                .NotEmpty().WithMessage(errorMessage.RequiredSlug)
                .MaximumLength(50).WithMessage(errorMessage.SlugMaxLengthExceeded(50));

            RuleFor(input => input.Slug)
                .Must(slug => TextValidator.SlugValidation(slug)).WithMessage(errorMessage.InvalidSlug)
                .When(input => input.Slug != null);
        }
    }

    public class CreateCategoryValidator : CustomValidator<CreateCategoryVM>
    {
        public CreateCategoryValidator()
        {
            Include(new BaseCategoryValidator());
        }
    }

    public class EditCategoryValidator : CustomValidator<EditCategoryVM>
    {
        public EditCategoryValidator()
        {
            Include(new BaseCategoryValidator());
        }
    }
}
