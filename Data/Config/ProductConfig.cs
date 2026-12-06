using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Config
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name).IsRequired();
            var products = new Product[]
            {
                new Product(){ImageUrl="/images/1.jpg",CategoryId=3,Price=115,Name="Pencil",Id=2},
                new Product(){ImageUrl="/images/2.jpg",CategoryId=2,Price=55,Name="Computer",Id=1},
                new Product(){ImageUrl="/images/3.jpg",CategoryId=5,Price=15,Name="Notebook",Id=3},
                new Product(){ImageUrl="/images/4.jpg",CategoryId=7,Price=45,Name="Gta6",Id=4},
                new Product(){ImageUrl="/images/5.jpg",CategoryId=2,Price=5555,Name="Claude",Id=5},

            };
            builder.HasData(products);
        }
    }
}