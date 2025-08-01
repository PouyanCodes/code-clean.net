
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Code.Clean.net.RazorPages.Utility;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Code.Clean.net.RazorPages.Components.Contracts;
using Code.Clean.net.RazorPages.Models.ModelViews.Grouping;

namespace Code.Clean.net.RazorPages.Pages.Admin.Grouping
{
    [CheckPermission(3)]
    public class CreateCategoryModel : PageModel
    {
        private readonly IGroupingService _groupingService;
        private readonly IValidator<CreateCategoryVM> _createValidator;

        public CreateCategoryModel(IGroupingService groupingService,
         IValidator<CreateCategoryVM> createValidator)
        {
            _groupingService = groupingService;
            _createValidator = createValidator;
        }


        [BindProperty]
        public CreateCategoryVM CreateVM { get; set; }
        public List<CategoryVM> Categories { get; set; }


        private async Task LoadCategories()
        {
            Categories = await _groupingService.GetAllCategories();
        }


        public async Task<IActionResult> OnGet()
        {
            await LoadCategories();
            return Page();
        }


        public async Task<IActionResult> OnPost()
        {
            await LoadCategories();

            if (!string.IsNullOrEmpty(CreateVM.Slug))
                CreateVM.Slug = CreateVM.Slug.ToLower();

            var result = await _createValidator.ValidateAsync(CreateVM);

            if (!result.IsValid)
            {
                result.AddToModelState(ModelState, nameof(CreateVM));
                return Page();
            }

            if (await _groupingService.CategoryExistsBySlug(CreateVM.Slug))
            {
                ModelState.AddModelError("CreateVM.Slug", "این نامک قبلا استفاده شده است ؛ لطفا نامک دیگری را انتخاب کنید");
                return Page();
            }

            await _groupingService.CreateCategory(CreateVM);
            return RedirectToPage();
        }
    }
}
