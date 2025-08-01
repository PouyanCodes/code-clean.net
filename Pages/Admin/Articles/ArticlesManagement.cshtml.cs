
using Microsoft.AspNetCore.Mvc;
using Code.Clean.net.RazorPages.Utility;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Code.Clean.net.RazorPages.Components.Contracts;
using Code.Clean.net.RazorPages.Models.ModelViews.Blog;

namespace Code.Clean.net.RazorPages.Pages.Admin.Articles
{
    [CheckPermission(4)]
    public class ArticlesManagementModel : PageModel
    {
        private readonly IArticleService _articleService;

        public ArticlesManagementModel(IArticleService articleService)
        {
            _articleService = articleService;
        }


        [BindProperty]
        public List<ArticleVM> Articles { get; set; }


        public async Task<IActionResult> OnGet()
        {
            Articles = await _articleService.GetAllArticles();
            return Page();
        }


        public async Task<IActionResult> OnPost(List<int> articleIds)
        {
            if (articleIds.Count == 0)
                return RedirectToPage();

            foreach (var articleId in articleIds)
            {
                if (await _articleService.HasCategory(articleId))
                    await _articleService.DeleteArticleCategories(articleId);
            }

            await _articleService.DeleteMany(articleIds);
            return RedirectToPage();
        }
    }
}
