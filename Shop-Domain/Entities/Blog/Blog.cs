using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Blog
{
    public class Blog
    {
        [Key]
        public int BlogId { get; set; }

        [Required]
        public string PageTitle { get; set; }

        [Required]
        public string BlogTitle { get; set; }

        [Required]
        public string CreatorManager { get; set; }
        [Required]
        public string AboutManager { get; set; }

        [Required]
        public string ShortDescription { get; set; }

        [Required]
        public string MainText { get; set; }

        [Required]
        public string ImageName { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public DateTime RegisterDateTime { get; set; }

        [Required]
        public DateTime UpdateDateTime { get; set; }

        public ICollection<TagToBlog> TagToBlogs { get; set; }
        public ICollection<BlogCategoryToBlog> BlogCategoryToBlogs { get; set; }

    }
}
