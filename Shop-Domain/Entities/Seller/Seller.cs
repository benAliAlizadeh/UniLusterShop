using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Seller
{
    public class Seller
    {
        [Key]
        public int SellerId { get; set; }


        [Required]
        public string StoreName { get; set; }

        public string StoreDescription { get; set; }

        public DateTime StoreCreatedTime { get; set; }

        public string NationalCode { get; set; }
        public string ShabaNumber { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public DateTime ContractStartDate { get; set; }

        [Required]
        public DateTime ContractEndDate { get; set; }

        public string StoreAddress { get; set; }

        public string ContractNationalCard { get; set; }
        public string ContractBirthCertificate { get; set; }
        public string ContractNumber { get; set; }

        public decimal Price { get; set; }
        public decimal GivePrice { get; set; }


        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }

        public List<Shop_Domain.Entities.Product.Product> Products { get; set; }
    }
}
