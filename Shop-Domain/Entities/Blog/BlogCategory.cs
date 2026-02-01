using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Blog
{
    public class BlogCategory
    {
        public int BlogCategoryId { get; set; }
        public string Name { get; set; }

        public ICollection<BlogCategoryToBlog> BlogCategoryToBlogs { get; set; }
    }
}
