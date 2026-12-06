using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Data.Abstract;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace MvcUI.Controllers
{
    public class CategoryController(IRepositoryManager repositoryManager) : Controller
    {

        public IActionResult Index()
        {
            return View(repositoryManager.CategoryRepository.FindAll(false));
        }

    }
}