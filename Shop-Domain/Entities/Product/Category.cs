using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Product
{
    public class Category
    {
        public int CategoryId { get; set; }
        public int? ParentId { get; set; } = 0;
        public string Name { get; set; }
        public string? Picture { get; set; }

        public ICollection<CategoryToProduct> CategoryToProducts { get; set; }
    }
}
