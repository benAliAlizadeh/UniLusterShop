using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Public
{
    public class PageInfo
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Logo { get; set; }
        public string footer { get; set; }
    }
}
