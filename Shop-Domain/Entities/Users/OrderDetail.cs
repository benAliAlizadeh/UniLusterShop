using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Users
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailId { get; set; }

        [Required]
        public int OrderId { get; set; }
        [Required]
        public int ProductId { get; set; }

        public int? ProductFeatureId { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int Count { get; set; }


        public Order Order { get; set; }

        [ForeignKey("ProductId")]
        public Shop_Domain.Entities.Product.Product Product { get; set; }
        [ForeignKey("ProductFeatureId")]
        public Shop_Domain.Entities.Product.ProductFeature? ProductFeature { get; set; }
    }
}
