using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services.Abstract
{
    public interface IServiceManager
    {
        IProductService ProductService
        { get; }
        ICategoryService CategoryService { get; }
    }
}