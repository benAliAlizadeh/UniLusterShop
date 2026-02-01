using Shop_Domain.Entities.Public;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Product
{
    public class TagToProduct
    {
        public int ProductId { get; set; }
        public int TagId { get; set; }

        [ForeignKey("ProductId")]
        public Product Product { get; set; }

        [ForeignKey("TagId")]
        public Tag Tag { get; set; }
    }
}
