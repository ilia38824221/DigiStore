using DigiStore.Areas.Admin.ViewModels.Categories;
using DigiStore.Repository;
using Microsoft.AspNetCore.Mvc;

namespace DigiStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _context;

        public CategoryController(IUnitOfWork context)
        {
            _context = context;
        }

        public IActionResult Index(string? search)
        {
            var query = _context.Categories.GetQuery();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => x.Title.Contains(search));
            }

            CategoryListVM vm = new CategoryListVM();

            vm.Search = search;

            vm.Categories = query
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Title)
                .ToList();

            return View(vm);
        }
    }
}