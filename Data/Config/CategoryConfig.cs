using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Config
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired();
            builder.HasData(
                new Category { Id = 1, Name = "Kırtasiye" },
                new Category { Id = 2, Name = "Oyun" },
                new Category { Id = 3, Name = "Yemek" },
                new Category { Id = 4, Name = "Giyim" },
                new Category { Id = 5, Name = "ErkekGiyim" },
                new Category { Id = 6, Name = "PCb" },
                new Category { Id = 7, Name = "Kitap" }


            );
        }
    }
}