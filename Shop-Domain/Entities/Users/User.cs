using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Seller;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Users
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public int RoleId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [MaxLength(350)]
        public string? Email { get; set; }

        [MaxLength(20)]
        [Required]
        public string PhoneNumber { get; set; }
        //public bool PhoneNumberConfirmed { get; set; }

        public string? Telephone { get; set; }

        [MaxLength(20)]
        public string? NationalCode { get; set; }

        public string? Password { get; set; }

        public bool IsActive { get; set; }

        public decimal Amount { get; set; }

        [MaxLength(400)]
        public string? ImageName { get; set; }

        [MaxLength(500)]
        public string? Bio { get; set; }

        public string? Work { get; set; }

        public string? BirthDay { get; set; }

        public string? ShabaNumber { get; set; }

        [Required]
        public DateTime RegisterDateTime { get; set; }

        [ForeignKey("RoleId")]
        public Role Role { get; set; }

        public List<Address> Addresses { get; set; }
        public List<DiscountCode> DiscountCodes { get; set; }
        public List<Order> Orders { get; set; }
        public List<PaymentIdpay> PaymentIdpays { get; set; }
        public List<Comment> Comments { get; set; }
        public ICollection<LikedProductToUser> LikedProductToUsers { get; set; }

    }
}
