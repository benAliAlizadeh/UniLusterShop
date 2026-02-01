using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Users
{
    public class Address
    {
        [Key]
        public int AddressId { get; set; }

        [Required]
        public int UserId { get; set; }

        public string Ostan { get; set; }

        public string City { get; set; }

        public string Postal { get; set; }

        public string No { get; set; }
        public string? Unit { get; set; }
        public string ReceiverFullName { get; set; }
        public string PhoneNumber { get; set; }
        public string? NationalCode { get; set; }

        public string PostCode { get; set; }

        public DateTime CreateDate { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
