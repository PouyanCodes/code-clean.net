
using MaWeb.Application.Tools.IO;
using MaWeb.Application.Tools.Convertors;
using MaWeb.Application.Tools.Generators;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Code.Clean.net.RazorPages.Components.Contracts;

namespace Code.Clean.net.RazorPages.Pages.Admin.Articles.Shared
{
    public abstract class BaseArticlePage : PageModel
    {
        protected readonly IGroupingService _groupingService;
        protected readonly IArticleService _articleService;

        protected BaseArticlePage(IGroupingService groupingService,
            IArticleService articleService)
        {
            _groupingService = groupingService;
            _articleService = articleService;
        }

        protected string AddPoster(IFormFile imgFile)
        {
            const string blogPath = "wwwroot/WebContent/Blog";
            string folderName = CodeGenerator.GenerateUniqeCodeByDateTime();
            string savePath = Path.Combine(blogPath, folderName);

            Directory.CreateDirectory(savePath);

            // Upload Main Image

            FileHelper.FileUpload(Path.Combine(savePath, "Main.jpg"), imgFile);

            // Create Thumbnail

            ImageConvertor.ResizeImage(Path.Combine(savePath, "Main.jpg"),
            Path.Combine(savePath, "Small.jpg"), 200);

            return folderName;
        }

        protected void DeletePoster(string directoryName)
        {
            if (directoryName != "Default")
            {
                string posterDirectory = Path.Combine("wwwroot/WebContent/Blog", directoryName);

                if (Directory.Exists(posterDirectory))
                    Directory.Delete(posterDirectory, true);
            }
        }

    }
}
