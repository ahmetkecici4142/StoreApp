using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Services.Abstract;

namespace MvcUI.Components
{
    public class CategoriesMenuViewComponent(IServiceManager serviceManager) : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var categories = serviceManager.CategoryService.GetAll(false);
            return View(categories);
        }

    }
}