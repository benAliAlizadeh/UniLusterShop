using Shop_Domain.Entities.Public;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Blog
{
    public class TagToBlog
    {
        public int BlogId { get; set; }
        public int TagId { get; set; }

        [ForeignKey("BlogId")]
        public Blog Blog { get; set; }

        [ForeignKey("TagId")]
        public Tag Tag { get; set; }
    }
}
