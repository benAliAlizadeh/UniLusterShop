using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Seller
{
    public class SellerContract
    {
        [Key]
        public int SellerContractId { get; set; }

        [Required]
        public string ContractNumber { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Required]
        public int Clearanceinterval { get; set; }

        public Seller Seller { get; set; }
    }
}
