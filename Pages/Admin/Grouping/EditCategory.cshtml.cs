
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Code.Clean.net.RazorPages.Utility;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Code.Clean.net.RazorPages.Components.Contracts;
using Code.Clean.net.RazorPages.Models.ModelViews.Grouping;

namespace Code.Clean.net.RazorPages.Pages.Admin.Grouping
{
    [CheckPermission(3)]
    public class EditCategoryModel : PageModel
    {
        private readonly IMapper _mapper;
        private readonly IGroupingService _groupingService;
        private readonly IValidator<EditCategoryVM> _editValidator;

        public EditCategoryModel(IMapper mapper, IGroupingService groupingService,
           IValidator<EditCategoryVM> editValidator)
        {
            _mapper = mapper;
            _groupingService = groupingService;
            _editValidator = editValidator;
        }


        [BindProperty]
        public EditCategoryVM EditVM { get; set; }
        public List<CategoryVM> Categories { get; set; }


        private async Task<IActionResult> LoadCategories()
        {
            Categories = await _groupingService.GetAllCategories();
            return Page();
        }


        public async Task<IActionResult> OnGet(int id)
        {
            if (!await _groupingService.CategoryExistsById(id))
                return NotFound();
            else
            {
                await LoadCategories();
                EditVM = _mapper.Map<EditCategoryVM>(await _groupingService.GetCategoryById(id));
                return Page();
            }
        }


        public async Task<IActionResult> OnPost()
        {
            await LoadCategories();

            if (!string.IsNullOrEmpty(EditVM.Slug))
                EditVM.Slug = EditVM.Slug.ToLower();

            var result = await _editValidator.ValidateAsync(EditVM);

            if (!result.IsValid)
            {
                result.AddToModelState(ModelState, nameof(EditVM));
                return Page();
            }

            if (!await _groupingService.MatchIdWithSlug(EditVM.Id, EditVM.Slug)
               && await _groupingService.CategoryExistsBySlug(EditVM.Slug))

            {
                ModelState.AddModelError("EditVM.Slug", "این نامک قبلا استفاده شده است ؛ لطفا نامک دیگری را انتخاب کنید");
                return Page();
            }

            await _groupingService.EditCategory(EditVM);
            return RedirectToPage("CreateCategory");
        }
    }
}
