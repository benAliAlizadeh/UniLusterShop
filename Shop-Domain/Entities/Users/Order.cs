using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Users
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public int UserId { get; set; }

        public int AddressId { get; set; }

        public int DiscountCodeId { get; set; }

        [Required]
        public DateTime CreateDate { get; set; }
        public bool IsFinaly { get; set; }

        public string? Message { get; set; }
        public OrderStatus Status { get; set; }


        [ForeignKey("UserId")]
        public User User { get; set; }

        public List<OrderDetail> OrderDetails { get; set; }
    }

    public enum OrderStatus
    {
        /// <summary>
        /// معلق
        /// </summary>
        Unknown = 0,
        Sent = 1,
        Sending = 2,
        Canceled = 3,
    }
}
