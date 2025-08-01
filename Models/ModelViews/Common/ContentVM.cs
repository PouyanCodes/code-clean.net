
namespace Code.Clean.net.RazorPages.Models.ModelViews.Common
{
    public class ContentVM : BaseVM
    {
        public int OwnerId { get; set; }
        public string? Poster { get; set; }
        public bool IsVisible { get; set; }
        public string OwnerType { get; set; }
        public string Url { get; set; }
    }
}
