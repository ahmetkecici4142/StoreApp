using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Data.Abstract;
using Entities.Concrete;
using Entities.Dtos;
using Services.Abstract;

namespace Services.Concrete
{
    public class ProductService(IRepositoryManager repositoryManager, IMapper mapper) : IProductService
    {
        public void Create(CreateProductDto createProductDto)
        {


            // Product product = new Product
            // {

            // };

            var product = mapper.Map<Product>(createProductDto);
            repositoryManager.ProductRepository.Create(product);
            repositoryManager.Save();
        }


        public IEnumerable<Product> GetAll(bool trackChanges)
        {
            return repositoryManager.ProductRepository.GetAllProducts(trackChanges);
        }

        public Product? GetOne(int id, bool trackChanges)
        {
            var product = repositoryManager.ProductRepository.GetProduct(id, trackChanges);
            if (product == null)
            {
                throw new Exception("Product not found");
            }
            return product;
        }

        public void Update(Product product)
        {
            repositoryManager.ProductRepository.Update(product);

        }
    }
}