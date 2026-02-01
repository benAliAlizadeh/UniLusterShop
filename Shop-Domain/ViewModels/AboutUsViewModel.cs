using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Public;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class AboutUsViewModel
    {
        public WebInfo Info { get; set; }
        public IEnumerable<Brand> Brands { get; set; }
        public IEnumerable<Question> Questions { get; set; }
        public int ProductCount { get; set; }
        public int SelerCount { get; set; }
        public int UserCount { get; set; }
        public int BlogCount { get; set; }
    }
}
