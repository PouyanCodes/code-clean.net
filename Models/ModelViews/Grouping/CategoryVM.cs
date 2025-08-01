
using Code.Clean.net.RazorPages.Models.ModelViews.Common;

namespace Code.Clean.net.RazorPages.Models.ModelViews.Grouping
{
    public class BaseCategoryVM : BaseVM
    {
        public int ParentId { get; set; }
        public string CategoryType { get; set; }
        public string Slug { get; set; }
    }

    public class CreateCategoryVM : BaseCategoryVM
    {

    }

    public class CategoryVM : BaseCategoryVM
    {
        public int Id { get; set; }
    }

    public class EditCategoryVM : BaseCategoryVM
    {
        public int Id { get; set; }
    }
}
