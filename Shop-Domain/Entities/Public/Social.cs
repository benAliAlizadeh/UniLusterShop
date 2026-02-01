using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Public
{
    public class Social
    {
        [Key]
        public int SocialId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string SocialPic { get; set; }

        [Required]
        public string Link { get; set; }
    }
}
