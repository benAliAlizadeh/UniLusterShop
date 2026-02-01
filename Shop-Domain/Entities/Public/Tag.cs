using Shop_Domain.Entities.Blog;
using Shop_Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Public
{
    public class Tag
    {
        [Key]
        public int TagId { get; set; }

        [Required]
        [MaxLength(300)]
        public string Name { get; set; }

        public ICollection<TagToProduct> TagToProducts { get; set; }
        public ICollection<TagToBlog> TagToBlogs { get; set; }
    }
}
