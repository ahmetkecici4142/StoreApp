using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "{0} Required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "{0} Required")]
        public decimal Price { get; set; }
        public string? Summary { get; set; } = String.Empty;
        public string? ImageUrl { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
    }

}