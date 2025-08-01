
using AutoMapper;
using MaWeb.Application.DTOs.Blog;
using MaWeb.Application.DTOs.Grouping;
using MaWeb.Application.DTOs.Identity;
using Code.Clean.net.RazorPages.Models.ModelViews.Blog;
using Code.Clean.net.RazorPages.Models.ModelViews.Grouping;
using Code.Clean.net.RazorPages.Models.ModelViews.Identity;

namespace Code.Clean.net.RazorPages.Models.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Identity

            CreateMap<UserVM, UserDTO>().ReverseMap();

            #endregion

            #region Grouping

            CreateMap<CategoryVM, CategoryDTO>().ReverseMap();
            CreateMap<CreateCategoryVM, CreateCategoryDTO>().ReverseMap();
            CreateMap<EditCategoryVM, EditCategoryDTO>().ReverseMap();

            CreateMap<CategoryVM, EditCategoryVM>().ReverseMap();

            #endregion

            #region Blog

            CreateMap<ArticleVM, ArticleDTO>().ReverseMap();
            CreateMap<CreateArticleVM, CreateArticleDTO>().ReverseMap();
            CreateMap<EditArticleVM, EditArticleDTO>().ReverseMap();

            CreateMap<ArticleVM, EditArticleVM>().ReverseMap();
            CreateMap<ArticleVM, ArticleDisplayVM>().ReverseMap();

            #endregion
        }
    }
}
