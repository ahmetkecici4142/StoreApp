using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Concrete;

namespace Services.Abstract
{
    public interface ICategoryService
    {
        IEnumerable<Category> GetAll(bool trackChanges);

    }
}