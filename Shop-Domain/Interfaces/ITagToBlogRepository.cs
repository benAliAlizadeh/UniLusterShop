using Shop_Domain.Entities.Blog;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface ITagToBlogRepository : ICrudRepository<TagToBlog>
    {
    }
}
