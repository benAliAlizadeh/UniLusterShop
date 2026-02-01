using Shop_Domain.Entities.Users;
using Shop_Domain.Entities.Seller;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Product
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        public int SellerId { get; set; }

        [Required]
        public string ProductName { get; set; }
        [Required]
        public string PageTitle { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string ShortDescription { get; set; }

        [Required]
        public bool IsActive { get; set; }
        public bool SellerActive { get; set; }

        public string? HasVariety { get; set; }

        [Required]
        public string Made { get; set; }

        public decimal Price { get; set; }

        public decimal ShippingCost { get; set; }

        public int QuantityInStock { get; set; }

        public int Discount { get; set; }

        public DateTime CreatedTime { get; set; }
        public DateTime UpdateTime { get; set; }

        public ICollection<CategoryToProduct>? CategoryToProducts { get; set; }
        public ICollection<TagToProduct>? TagToProducts { get; set; }


        [ForeignKey("SellerId")]
        public Shop_Domain.Entities.Seller.Seller Seller { get; set; }

        public List<OrderDetail>? OrderDetails { get; set; }
        public List<Comment>? Comments { get; set; }
        public List<Picture>? Pictures { get; set; }
        public List<Property>? Properteis { get; set; }
        public ICollection<ProductFeature>? ProductFeatures { get; set; }
        public ICollection<LikedProductToUser>? LikedProductToUsers { get; set; }
    }
}
