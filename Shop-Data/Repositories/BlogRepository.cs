using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Blog;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class BlogRepository : CrudRepository<Blog>, IBlogRepository
    {
        public BlogRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<int> GetCount() => await _context.Blogs.CountAsync();
        public async Task<List<Blog>> GetLatelyBlogs()
        {
            return await _context.Blogs.Where(b => b.IsActive).OrderBy(c => c.UpdateDateTime).Take(5).ToListAsync();
        }
    }
}
