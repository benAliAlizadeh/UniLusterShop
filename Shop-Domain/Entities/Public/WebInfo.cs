using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Public
{
    public class WebInfo
    {
        [Key]
        public int InfoId { get; set; }

        public string Name { get; set; }
        public string Logo { get; set; }

        [Required]
        public string AboutUsText { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 3)]
        public string AboutUsShortText { get; set; }

        [StringLength(200, MinimumLength = 3)]
        public string AboutUsImage { get; set; }

        [Required]
        [StringLength(300, MinimumLength = 3)]
        public string Address { get; set; }

        [Required]
        [StringLength(300, MinimumLength = 3)]
        public string Location { get; set; }

        [Required]
        [StringLength(150, MinimumLength = 3)]
        public string Email { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string PhoneNumber { get; set; }

        [StringLength(50, MinimumLength = 3)]
        public string PhoneNumber2 { get; set; }

        public bool IsActive { get; set; }
    }
}
