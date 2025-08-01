
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Blog;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Code.Clean.net.RazorPages.Components.Contracts;
using Code.Clean.net.RazorPages.Models.ModelViews.Blog;
using MaWeb.Application.Features.Blog.Requests.Queries;
using MaWeb.Application.Features.Blog.Requests.Commands;
using Code.Clean.net.RazorPages.Components.Implementations.Base;

namespace Code.Clean.net.RazorPages.Components.Implementations
{
    public class ArticleService : BaseHttpService, IArticleService
    {
        private readonly IMapper _mapper;
        private readonly IClient _httpClient;
        private readonly ILocalStorageService _localStorageService;

        public ArticleService(IClient httpClient,
            ILocalStorageService localStorageService,
            IMapper mapper) : base(httpClient, localStorageService)
        {
            _mapper = mapper;
            _httpClient = httpClient;
            _localStorageService = localStorageService;
        }

        #region Commands

        public async Task<int> CreateArticle(CreateArticleVM createVM)
        {
            AddBearerToken();
            var article = _mapper.Map<CreateArticleDTO>(createVM);
            return await _httpClient.AddArticle(article);
        }

        public async Task AddCategoryToArticle(int articleId, int categoryId)
        {
            AddBearerToken();
            await _httpClient.AddCategoryToArticle(articleId, categoryId);
        }

        public async Task AddCategoriesToArticle(int articleId, List<int> categoryIds)
        {
            AddBearerToken();
            await _httpClient.AddCategoriesToArticle(articleId, categoryIds);
        }

        public async Task EditArticle(EditArticleVM editVM)
        {
            AddBearerToken();
            var article = _mapper.Map<EditArticleDTO>(editVM);
            await _httpClient.EditArticle(article.Id, article);
        }

        public async Task DeleteArticle(int id)
        {
            AddBearerToken();
            await _httpClient.DeleteArticle(id);
        }

        public async Task DeleteMany(List<int> articleIds)
        {
            AddBearerToken();
            await _httpClient.DeleteArticleMultiple(articleIds);
        }

        public async Task DeleteCategories(int categoryId)
        {
            // TODO BETTER

            AddBearerToken();
            await _httpClient.DeleteArticleCategories(categoryId);
        }

        public async Task DeleteArticleCategories(int articleId)
        {
            AddBearerToken();
            await _httpClient.DeleteArticleCategories(articleId);
        }

        #endregion

        #region Queries

        public async Task<ArticleVM> GetArticleById(int id)
        {
            AddBearerToken();
            var article = await _httpClient.GetArticleById(id);
            return _mapper.Map<ArticleVM>(article);
        }

        public async Task<ArticleVM> GetArticleByUrl(string url)
        {
            var article = await _httpClient.GetArticleByUrl(url);
            return _mapper.Map<ArticleVM>(article);
        }

        public async Task<List<ArticleVM>> GetArticlesByCategory(int categoryId)
        {
            var articles = await _httpClient.GetArticlesByCategoryId(categoryId);
            return _mapper.Map<List<ArticleVM>>(articles);
        }

        public async Task<List<ArticleVM>> GetArticlesByCategory(string categorySlug)
        {
            var articles = await _httpClient.GetArticlesByCategorySlug(categorySlug);
            return _mapper.Map<List<ArticleVM>>(articles);
        }

        public async Task<List<int>> GetArticleCategories(int articleId)
        {
            return (await _httpClient.GetArticlCategories(articleId)).ToList();
        }

        public async Task<ArticleDisplayVM> GetArticleForDisplay(string url)
        {
            var article = await _httpClient.GetArticleByUrl(url);
            return _mapper.Map<ArticleDisplayVM>(article);
        }

        public async Task<PaginatedArticleListVM> GetArticlesForDisplay(string filter = "", int? categoryId = null, int pageId = 1, int take = 5)
        {
            var articlesList = (await _httpClient.GetArticlesByFilter(filter, categoryId, pageId, take));

            int totalItems = articlesList.Count();
            int pageCount = (int)Math.Ceiling((double)totalItems / take);

            if (pageId > pageCount && pageCount > 0)
                pageId = pageCount;

            var articlesVMs = _mapper.Map<List<ArticleVM>>(articlesList);

            return new PaginatedArticleListVM
            {
                CurrentPage = pageId,
                PageCount = pageCount,
                Articles = _mapper.Map<List<ArticleDisplayVM>>(articlesVMs)
            };
        }

        public async Task<List<ArticleVM>> GetAllArticles()
        {
            var articles = await _httpClient.GetArticles();
            return _mapper.Map<List<ArticleVM>>(articles);
        }

        public async Task<bool> ArticleExistsById(int id)
        {
            return await _httpClient.ArticleExistsById(id);
        }

        public async Task<bool> ArticleExistsByUrl(string url)
        {
            return await _httpClient.ArticleExistsByUrl(url);
        }

        public async Task<bool> MatchIdWithUrl(int id, string url)
        {
            AddBearerToken();
            return await _httpClient.MatchIdWithSlug(id, url);
        }

        public async Task<bool> HasCategory(int articleId)
        {
            return await _httpClient.HasCategory(articleId);
        }


        #endregion

    }
}
