using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Data.Abstract;

namespace Data.Concrete
{
    public class RepositoryManager(IProductRepository productRepository, ICategoryRepository categoryRepository, StoreAppContext context) : IRepositoryManager
    {
        public IProductRepository ProductRepository => productRepository;

        public ICategoryRepository CategoryRepository => categoryRepository;

        public void Save()
        {
            context.SaveChanges();
        }
    }
}