
using FluentValidation;
using MaWeb.Application.Tools.Validators;
using Code.Clean.net.RazorPages.Models.ModelViews.Blog;
using Code.Clean.net.RazorPages.Models.Validators.Common;

namespace Code.Clean.net.RazorPages.Models.Validators.Blog
{
    // ---- Customizable Based On The Project ----

    public class BaseArticleValidator : CustomValidator<BaseArticleVM>
    {
        public BaseArticleValidator()
        {
            Include(new ContentValidator());

            RuleFor(input => input.Introduction)
                .MaximumLength(500).WithMessage(errorMessage.IntroductionMaxLengthExceeded(500))
                .Must(introduction => TextValidator.ValidateSafeCharacters(introduction)).WithMessage(errorMessage.InvalidText)
                .When(input => !string.IsNullOrEmpty(input.Introduction));
        }
    }

    public class CreateArticleValidator : CustomValidator<CreateArticleVM>
    {
        public CreateArticleValidator()
        {
            Include(new BaseArticleValidator());

            RuleFor(file => file.PosterFile)
                .Must(file => ImageValidator.Validate(file)).WithMessage(errorMessage.InvalidImage)
                .Must(file => file.Length < 1024 * 1024 * 2).WithMessage(errorMessage.ImageMaxSizeExceeded(2))
                .When(file => file.PosterFile != null);
        }
    }

    public class EditArticleValidator : CustomValidator<EditArticleVM>
    {
        public EditArticleValidator()
        {
            Include(new BaseArticleValidator());

            RuleFor(file => file.PosterFile)
                .Must(file => ImageValidator.Validate(file)).WithMessage(errorMessage.InvalidImage)
                .Must(file => file.Length < 1024 * 1024 * 2).WithMessage(errorMessage.ImageMaxSizeExceeded(2))
                .When(file => file.PosterFile != null);
        }
    }
}
