using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Data.Abstract;
using Entities.Concrete;

namespace Data.Concrete
{
    public class CategoryRepository(StoreAppContext context) : RepositoryBase<Category>(context), ICategoryRepository
    {

    }
}