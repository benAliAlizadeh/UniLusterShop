using Shop_Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string PageTitle { get; set; }

        public decimal Price { get; set; }
        public int QuantityInStock { get; set; }
        public int Discount { get; set; }

        public DateTime CreatedTime { get; set; }

        public List<Picture> Pictures { get; set; }


        public string CategoryName { get; set; }

        public bool IsActive { get; set; } = false;

    }
}
