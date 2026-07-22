using DigiStore.ViewModels.Components;
using DigiStore.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace DigiStore.ViewComponents
{
    public class PageHeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(PageHeaderVM model)
        {
            return View(model);
        }
    }
}