
namespace Code.Clean.net.RazorPages.Models.ModelViews.Blog
{
    public class PaginatedArticleListVM
    {
        public List<ArticleDisplayVM> Articles { get; set; }
        public int CurrentPage { get; set; }
        public int PageCount { get; set; }
    }
}
