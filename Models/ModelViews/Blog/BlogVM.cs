
using Code.Clean.net.RazorPages.Models.ModelViews.Common;

namespace Code.Clean.net.RazorPages.Models.ModelViews.Blog
{
    public class BaseArticleVM : ContentVM
    {
        public string? Introduction { get; set; }
        public string? Body { get; set; }
    }

    public class CreateArticleVM : BaseArticleVM
    {
        public IFormFile? PosterFile { get; set; }
    }

    public class ArticleVM : BaseArticleVM
    {
        public int Id { get; set; }
        public DateTime CreateDate { get; set; }
    }

    public class EditArticleVM : BaseArticleVM
    {
        public int Id { get; set; }
        public IFormFile? PosterFile { get; set; }
    }
}
