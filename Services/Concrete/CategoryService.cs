using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Data.Abstract;
using Data.Concrete;
using Entities.Concrete;
using Services.Abstract;

namespace Services.Concrete
{
    public class CategoryService(IRepositoryManager repositoryManager) : ICategoryService
    {
        public IEnumerable<Category> GetAll(bool trackChanges)
        {
            return repositoryManager.CategoryRepository.FindAll(trackChanges);
        }
    }
}