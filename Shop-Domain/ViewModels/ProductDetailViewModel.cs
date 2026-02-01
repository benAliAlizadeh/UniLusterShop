using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class ProductDetailViewModel
    {
        public IEnumerable<ProductViewModel> RelatedProducts { get; set; }
        public ProductCartDetailViewModel ProductCartDetailViewModel { get; set; }
        public CommentViewModel Comment { get; set; }
    }
}
