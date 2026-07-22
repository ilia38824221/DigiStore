using DigiStore.ViewModels.Shared;
using Microsoft.AspNetCore.Mvc;

namespace DigiStore.ViewComponents
{
    public class StatCardViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(
            string title,
            string value,
            string icon,
            string color,
            string percent)
        {
            var model = new StatCardVM
            {
                Title = title,
                Value = value,
                Icon = icon,
                Color = color,
                Percent = percent
            };

            return View(model);
        }
    }
}