using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Seller
{
    public class SellerAddress
    {
        [Key]
        public int AddressId { get; set; }

        [Required]
        public int SellerId { get; set; }

        public string Ostan { get; set; }

        public string City { get; set; }

        public string Text { get; set; }

        public int No { get; set; }

        public int PostCode { get; set; }

        [ForeignKey("SellerId")]
        public Seller Seller { get; set; }
    }
}
