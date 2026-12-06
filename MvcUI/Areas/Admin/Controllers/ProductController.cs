using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Concrete;
using Entities.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Abstract;

namespace MvcUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController(IServiceManager serviceManager) : Controller
    {
        public IActionResult Index()
        {
            var data = serviceManager.ProductService.GetAll(false);
            return View(data);
        }
        public IActionResult Create()
        {
            // var selectList = new SelectList(serviceManager.CategoryService.GetAll(false), "CategoryId", "CategoryName", "1");
            ViewBag.Categories = serviceManager.CategoryService.GetAll(false);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] CreateProductDto createProductDto, IFormFile file)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            var fileName = DateTime.UtcNow + ".jpg";
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);

            }
            createProductDto.ImageUrl = String.Concat("/images/", fileName);
            serviceManager.ProductService.Create(createProductDto);
            return RedirectToAction("Index");
        }


        public IActionResult Update(int id)
        {
            var product = serviceManager.ProductService.GetOne(id, false);
            return View(product);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(Product product)
        {
            return View();
        }
    }
}