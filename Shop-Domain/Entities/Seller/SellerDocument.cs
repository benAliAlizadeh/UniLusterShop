using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Seller
{
    public class SellerDocument
    {
        [Key]
        public int SellerDocumentId { get; set; }

        [Required]
        public int SellerId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Picture { get; set; }

        public bool isActive { get; set; }

        [ForeignKey("SellerId")]
        public Seller Seller { get; set; }
    }
}
