using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Services.Abstract;

namespace Services.Concrete
{
    public class ServiceManager(IProductService productService, ICategoryService categoryService) : IServiceManager
    {
        public IProductService ProductService => productService;

        public ICategoryService CategoryService => categoryService;
    }
}