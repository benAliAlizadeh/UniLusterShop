using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class FilterPriceViewModel
    {
        public List<ProductViewModel> Products { get; set; }
        public int ProductCount { get; set; }
    }
}
