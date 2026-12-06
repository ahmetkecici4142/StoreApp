using Data;
using Data.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services.Abstract;

namespace MvcUI.Controllers
{
    public class ProductsController(StoreAppContext context, IServiceManager serviceManager) : Controller
    {

        //without DI
        // public IActionResult Index()
        // {
        //     var context = new StoreAppContext(
        //        new DbContextOptionsBuilder<StoreAppContext>().UseSqlite("").Options
        //     );
        //     return View();
        // }
        public IActionResult Index()
        {
            var data = serviceManager.ProductService.GetAll(false).ToList();
            return View(data);
        }
        public IActionResult Get(int id)
        {
            var model = serviceManager.ProductService.GetOne(id, false);
            return View(model);
        }
    }
}