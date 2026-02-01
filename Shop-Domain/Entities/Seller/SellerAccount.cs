using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Seller
{
    public class SellerAccount
    {
        [Key]
        public int AccountId { get; set; }
        public int SellerId { get; set; }

        [Required]
        public string AccountName { get; set; }

        [Required]
        public string AccountHolderName { get; set; }

        [Required]
        public int ShabaNumber { get; set; }

        [Required]
        public int AccountNumber { get; set; }

        [ForeignKey("SellerId")]
        public Seller Seller { get; set; }
    }
}
