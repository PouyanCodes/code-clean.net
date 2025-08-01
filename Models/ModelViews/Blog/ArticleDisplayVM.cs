
namespace Code.Clean.net.RazorPages.Models.ModelViews.Blog
{
    public class ArticleDisplayVM
    {
		public string Poster { get; set; }
		public string Title { get; set; }
		public int OwnerId { get; set; }
		public string? Introduction { get; set; }
		public string? Body { get; set; }
		public string Url {  get; set; }
		public DateTime CreateDate { get; set; }       
    }
}
