using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DevShop.Core.Models
{
    public class Product : BaseEntity
    {
        public required string Name { get; set; } = string.Empty;    
        public required string Description { get; set; } = string.Empty;
        public required decimal Price { get; set; }
        public required string PictureUrl { get; set; } = string.Empty;
        public required string Type { get; set; } = string.Empty;
        public required string Brand { get; set; } = string.Empty;
        public int QuantityInStock { get; set; }

        
    }
}