using DigiStore.Models;

namespace DigiStore.Areas.Admin.ViewModels.Categories
{
    public class CategoryListVM
    {
        public List<Category> Categories { get; set; } = new();

        public string? Search { get; set; }

        public int TotalCount
        {
            get
            {
                return Categories.Count;
            }
        }
    }
}