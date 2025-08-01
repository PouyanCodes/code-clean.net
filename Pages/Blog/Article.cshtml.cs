
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Code.Clean.net.RazorPages.Components.Contracts;
using Code.Clean.net.RazorPages.Models.ModelViews.Blog;

namespace Code.Clean.net.RazorPages.Pages.Blog
{
    public class ArticleModel : PageModel
    {
        private readonly IArticleService _articleService;

        public ArticleModel(IArticleService articleService)
        {
            _articleService = articleService;
        }

        public ArticleDisplayVM Article { get; set; }


        public async Task<IActionResult> OnGet(string id)
        {
            if (!await _articleService.ArticleExistsByUrl(id))
                return NotFound();
            else
            {
                Article = await _articleService.GetArticleForDisplay(id);
                return Page();
            }
        }
    }
}
