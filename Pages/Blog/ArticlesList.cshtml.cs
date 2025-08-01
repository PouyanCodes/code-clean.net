
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Code.Clean.net.RazorPages.Components.Contracts;
using Code.Clean.net.RazorPages.Models.ModelViews.Blog;

namespace Code.Clean.net.RazorPages.Pages.Blog
{
    public class ArticlesListModel : PageModel
    {
        private readonly IArticleService _articleService;

        public ArticlesListModel(IArticleService articleService)
        {
            _articleService = articleService;
        }

        public PaginatedArticleListVM ArticlesList { get; set; }


        public async Task<IActionResult> OnGet()
        {
            ArticlesList = await _articleService.GetArticlesForDisplay("", null, 1, 10);
            return Page();
        }
    }
}
