
using AutoMapper;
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
    public class EditArticleModel : BaseArticlePage
    {
        private readonly IMapper _mapper;
        private readonly IValidator<EditArticleVM> _editValidator;

        public EditArticleModel(IGroupingService groupingService, IArticleService articleService,
           IMapper mapper, IValidator<EditArticleVM> editValidator) : base(groupingService, articleService)
        {
            _mapper = mapper;
            _editValidator = editValidator;
        }


        [BindProperty]
        public EditArticleVM EditVM { get; set; }
        public List<int> SelectedCategories { get; set; }
        public List<CategoryVM> Categories { get; set; }


        public async Task LoadCategories()
        {
            Categories = (await _groupingService.GetCategoriesByType("Weblog"))
                           .Concat(await _groupingService.GetCategoriesByType("Global")).ToList();

            SelectedCategories = await _articleService.GetArticleCategories(EditVM.Id);
        }


        public async Task<IActionResult> OnGet(int id)
        {
            if (!await _articleService.ArticleExistsById(id))
                return NotFound();
            else
            {
                EditVM = _mapper.Map<EditArticleVM>(await _articleService.GetArticleById(id));
                await LoadCategories();
                return Page();
            }
        }


        public async Task<IActionResult> OnPost(List<int> selectedCategories)
        {
            await LoadCategories();

            if (!string.IsNullOrEmpty(EditVM.Url))
                EditVM.Url = EditVM.Url.ToLower();

            var result = await _editValidator.ValidateAsync(EditVM);

            if (!result.IsValid)
            {
                result.AddToModelState(ModelState, nameof(EditVM));
                return Page();
            }

            if (!await _articleService.MatchIdWithUrl(EditVM.Id, EditVM.Url)
               && await _articleService.ArticleExistsByUrl(EditVM.Url))
            {
                ModelState.AddModelError("EditVM.Url", "این url قبلا استفاده شده است ؛ لطفا مورد دیگری را وارد کنید");
                return Page();
            }

            #region Save Poster

            if (EditVM.PosterFile == null)
            {
                if (EditVM.Poster == null)
                    EditVM.Poster = "Default";
            }
            else
            {
                DeletePoster(EditVM.Poster);
                EditVM.Poster = AddPoster(EditVM.PosterFile);
            }

            #endregion

            await _articleService.EditArticle(EditVM);

            // Edit Categories

            await _articleService.DeleteArticleCategories(EditVM.Id);
            await _articleService.AddCategoriesToArticle(EditVM.Id, selectedCategories);

            return RedirectToPage("ArticlesManagement");
        }
    }
}
