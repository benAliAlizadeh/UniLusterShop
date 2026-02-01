using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Users
{
    public class DiscountCode
    {
        [Key]
        public int DiscountCodeId { get; set; }

        public int UserId { get; set; }

        [Required]
        public string Code { get; set; }

        [Required]
        public decimal Discount { get; set; }

        public bool IsActive { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
        
    }
}
