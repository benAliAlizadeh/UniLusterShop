
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Public
{
    public class Message
    {
        [Key]
        public int MessageId { get; set; }

        public string Title { get; set; }

        public string Text { get; set; }

        [EmailAddress]
        public string? Email { get; set; }
        public string? Name { get; set; }

        public int UserId { get; set; }

    }
}
