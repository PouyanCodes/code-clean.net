
using Microsoft.AspNetCore.Mvc;
using Code.Clean.net.RazorPages.Utility;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Code.Clean.net.RazorPages.Components.Contracts;

namespace Code.Clean.net.RazorPages.Pages.Admin.Articles
{
    [CheckPermission(4)]
    public class DeleteArticleModel : PageModel
    {
        private readonly IArticleService _articleService;

        public DeleteArticleModel(IArticleService articleService)
        {
            _articleService = articleService;
        }

        public async Task<IActionResult> OnGet(int id)
        {
            if (!await _articleService.ArticleExistsById(id))
                return NotFound();
            else
            {
                if (await _articleService.HasCategory(id))
                    await _articleService.DeleteArticleCategories(id);

                await _articleService.DeleteArticle(id);
                return RedirectToPage("ArticlesManagement");
            }
        }
    }
}
