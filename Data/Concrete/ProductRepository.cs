using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Data.Abstract;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace Data.Concrete
{
    public class ProductRepository(StoreAppContext context) : RepositoryBase<Product>(context), IProductRepository
    {

        public IQueryable<Product> GetAllProducts(bool trackChanges) => FindAll(trackChanges);
        public Product? GetProduct(int id, bool trackChanges) => FindBy(x => x.Id == id, trackChanges);


    }
}