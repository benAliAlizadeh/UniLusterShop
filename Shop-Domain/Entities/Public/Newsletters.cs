using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Public
{
    public class Newsletters
    {
        [Key]
        public int NewslettersId { get; set; }

        [EmailAddress]
        public string Email { get; set; }
    }
}
