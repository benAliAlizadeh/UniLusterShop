using Shop_Domain.Entities.Blog;
using Shop_Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class IndexViewModel
    {
        public IEnumerable<ProductViewModel> ProductsWithDiscount { get; set; }
        public IEnumerable<ProductViewModel> LastedProducts { get; set; }
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Brand> Brands { get; set; }
        public IEnumerable<Blog> Blogs { get; set; }
    }
}
