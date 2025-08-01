
using Code.Clean.net.RazorPages.Models.ModelViews.Blog;

namespace Code.Clean.net.RazorPages.Components.Contracts
{
    public interface IArticleService
    {
        // Commands

        Task<int> CreateArticle(CreateArticleVM createVM);
        Task AddCategoryToArticle(int articleId, int categoryId);
        Task AddCategoriesToArticle(int articleId, List<int> categoryIds);
        Task EditArticle(EditArticleVM editVM);
        Task DeleteArticle(int id);
        Task DeleteMany(List<int> articleIds);
        Task DeleteCategories(int categoryId);
        Task DeleteArticleCategories(int articleId);

        // Queries

        Task<ArticleVM> GetArticleById(int id);
        Task<ArticleVM> GetArticleByUrl(string url);
        Task<List<ArticleVM>> GetArticlesByCategory(int categoryId);
        Task<List<ArticleVM>> GetArticlesByCategory(string categorySlug);
        Task<List<int>> GetArticleCategories(int articleId);
        Task<ArticleDisplayVM> GetArticleForDisplay(string url);
        Task<PaginatedArticleListVM> GetArticlesForDisplay(string filter = "", int? categoryId = null, int pageId = 1, int take = 5);
        Task<List<ArticleVM>> GetAllArticles();
        Task<bool> ArticleExistsById(int id);
        Task<bool> ArticleExistsByUrl(string url);
        Task<bool> MatchIdWithUrl(int id, string url);
        Task<bool> HasCategory(int articleId);
    }
}
