using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Product
{
    public class ProductFeature
    {
        [Key]
        public int ProductFeatureId { get; set; }

        public int ProductId { get; set; }

        [Required]
        public string Title { get; set; }

        public string? Value { get; set; }


        public bool IsActive { get; set; }

        [ForeignKey("ProductId")]
        public Product Product { get; set; }

    }
}
