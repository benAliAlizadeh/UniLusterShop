using Shop_Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class CategoreisViewModel
    {
        public List<Category> Categories { get; set; }
        public List<Category> CategoriesChild { get; set; }
    }
}
