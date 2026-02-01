using Shop_Domain.Entities.Blog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface IBlogRepository : ICrudRepository<Blog>
    {
        Task<List<Blog>> GetLatelyBlogs();
        Task<int> GetCount();
    }
}
