
using Code.Clean.net.RazorPages.Models.ModelViews.Grouping;

namespace Code.Clean.net.RazorPages.Components.Contracts
{
    public interface IGroupingService
    {
        // Commands

        Task<int> CreateCategory(CreateCategoryVM createVM);
        Task EditCategory(EditCategoryVM editVM);
        Task DeleteCategoryWithSubCategories(int id);


        // Queries

        Task<CategoryVM> GetCategoryById(int id);
        Task<List<CategoryVM>> GetCategoriesByType(string type);
        Task<List<CategoryVM>> GetMainCategories();
        Task<List<CategoryVM>> GetSubCategories(int parentId);
        Task<List<CategoryVM>> GetAllCategories();
        Task<bool> CategoryExistsById(int id);
        Task<bool> CategoryExistsBySlug(string slug);
        Task<bool> MatchIdWithSlug(int id, string slug);
    }
}

