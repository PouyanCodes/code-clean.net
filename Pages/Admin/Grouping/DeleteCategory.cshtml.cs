
using Microsoft.AspNetCore.Mvc;
using Code.Clean.net.RazorPages.Utility;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Code.Clean.net.RazorPages.Components.Contracts;

namespace Code.Clean.net.RazorPages.Pages.Admin.Grouping
{
    [CheckPermission(3)]
    public class DeleteCategoryModel : PageModel
    {
        private readonly IGroupingService _groupingService;

        public DeleteCategoryModel(IGroupingService groupingService)
        {
            _groupingService = groupingService;
        }

        public async Task<IActionResult> OnGet(int id)
        {
            if (!await _groupingService.CategoryExistsById(id))
                return NotFound();
            else
            {
                await _groupingService.DeleteCategoryWithSubCategories(id);
                return RedirectToPage("CreateCategory");
            }
        }
    }
}
