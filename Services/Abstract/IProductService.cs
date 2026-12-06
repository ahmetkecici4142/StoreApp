using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Concrete;
using Entities.Dtos;

namespace Services.Abstract
{
    public interface IProductService
    {
        IEnumerable<Product> GetAll(bool trackChanges);
        Product? GetOne(int id, bool trackChanges);
        void Create(CreateProductDto product);
        void Update(Product product);
    }
}