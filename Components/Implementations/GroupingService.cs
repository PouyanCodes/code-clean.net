
using MediatR;
using AutoMapper;
using MaWeb.Application.DTOs.Grouping;
using Code.Clean.net.RazorPages.Components.Contracts;
using Code.Clean.net.RazorPages.Models.ModelViews.Grouping;
using MaWeb.Application.Features.Grouping.Requests.Queries;
using MaWeb.Application.Features.Grouping.Requests.Commands;
using Code.Clean.net.RazorPages.Components.Implementations.Base;

namespace Code.Clean.net.RazorPages.Components.Implementations
{
    public class GroupingService : BaseHttpService, IGroupingService
    {
        private readonly IMapper _mapper;
        private readonly IClient _httpClient;
        private readonly ILocalStorageService _localStorageService;

        public GroupingService(IClient httpClient, 
            ILocalStorageService localStorageService,
            IMapper mapper) : base(httpClient, localStorageService)
        {
            _mapper = mapper;
            _httpClient = httpClient;
            _localStorageService = localStorageService;
        }

        #region Commands


        public async Task<int> CreateCategory(CreateCategoryVM createVM)
        {
            AddBearerToken();
            var category = _mapper.Map<CreateCategoryDTO>(createVM);
            return await _httpClient.AddCategory(category);
        }

        public async Task EditCategory(EditCategoryVM editVM)
        {
            AddBearerToken();
            var category = _mapper.Map<EditCategoryDTO>(editVM);
            await _httpClient.EditCategory(category.Id, category);
        }

        public async Task DeleteCategoryWithSubCategories(int id)
        {
            AddBearerToken();

            var subCategories = await GetSubCategories(id);
            await _httpClient.DeleteCategoryPermanent(id);

            foreach (var category in subCategories)
            {
                await DeleteCategoryWithSubCategories(category.Id);
            }
        }


        #endregion

        #region Queries


        public async Task<CategoryVM> GetCategoryById(int id)
        {
            AddBearerToken();
            var category = await _httpClient.GetCategoryById(id);
            return _mapper.Map<CategoryVM>(category);
        }

        public async Task<List<CategoryVM>> GetCategoriesByType(string type)
        {
            var categories = await _httpClient.GetCategoriesByType(type);
            return _mapper.Map<List<CategoryVM>>(categories);
        }

        public async Task<List<CategoryVM>> GetMainCategories()
        {
            var categories = await _httpClient.GetMainCategories();
            return _mapper.Map<List<CategoryVM>>(categories);
        }

        public async Task<List<CategoryVM>> GetSubCategories(int parentId)
        {
            var categories = await _httpClient.GetSubCategories(parentId);
            return _mapper.Map<List<CategoryVM>>(categories);
        }

        public async Task<List<CategoryVM>> GetAllCategories()
        {
            var categories = await _httpClient.GetCategories();
            return _mapper.Map<List<CategoryVM>>(categories);
        }

        public async Task<bool> CategoryExistsById(int id)
        {
            return await _httpClient.CategoryExistsById(id);
        }

        public async Task<bool> CategoryExistsBySlug(string slug)
        {
            return await _httpClient.CategoryExistsBySlug(slug);
        }

        public async Task<bool> MatchIdWithSlug(int id, string slug)
        {
            AddBearerToken();
            return await _httpClient.MatchIdWithSlug(id, slug);
        }


        #endregion
    }
}
