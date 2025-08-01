
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Code.Clean.net.RazorPages.Utility;
using Code.Clean.net.RazorPages.Components.Contracts;
using Code.Clean.net.RazorPages.Models.ModelViews.Blog;
using Code.Clean.net.RazorPages.Models.ModelViews.Grouping;
using Code.Clean.net.RazorPages.Pages.Admin.Articles.Shared;

namespace Code.Clean.net.RazorPages.Pages.Admin.Articles
{
    [CheckPermission(4)]
    public class AddArticleModel : BaseArticlePage
    {
        private readonly IValidator<CreateArticleVM> _createValidator;

        public AddArticleModel(IGroupingService groupingService, IArticleService articleService,
            IValidator<CreateArticleVM> createValidator) : base(groupingService, articleService)
        {
            _createValidator = createValidator;
        }


        [BindProperty]
        public CreateArticleVM CreateVM { get; set; }
        public List<CategoryVM> Categories { get; set; }


        public async Task LoadCategories()
        {
            Categories = (await _groupingService.GetCategoriesByType("Weblog"))
                           .Concat(await _groupingService.GetCategoriesByType("Global")).ToList();
        }


        public async Task<IActionResult> OnGet()
        {
            await LoadCategories();
            return Page();
        }


        public async Task<IActionResult> OnPost(List<int> selectedCategories)
        {
            await LoadCategories();

            if (!string.IsNullOrEmpty(CreateVM.Url))
                CreateVM.Url = CreateVM.Url.ToLower();

            var result = await _createValidator.ValidateAsync(CreateVM);

            if (!result.IsValid)
            {
                result.AddToModelState(ModelState, nameof(CreateVM));
                return Page();
            }

            if (await _articleService.ArticleExistsByUrl(CreateVM.Url))
            {
                ModelState.AddModelError("CreateVM.Url", "این Url قبلا استفاده شده است ؛ لطفا نامک دیگری را انتخاب کنید");
                return Page();
            }

            #region Save Poster

            if (CreateVM.PosterFile == null)
                CreateVM.Poster = "Default";
            else
                CreateVM.Poster = AddPoster(CreateVM.PosterFile);

            #endregion

            int articleId = await _articleService.CreateArticle(CreateVM);

            // Add Categories

            if (selectedCategories.Count > 0)
                await _articleService.AddCategoriesToArticle(articleId, selectedCategories);

            return RedirectToPage("ArticlesManagement");
        }
    }
}
