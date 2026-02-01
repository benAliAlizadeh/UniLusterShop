using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class SearchProductsViewModel
    {
        public List<ProductViewModel> Products { get; set; }
        public int? ProductsCount { get; set; }
    }
}
