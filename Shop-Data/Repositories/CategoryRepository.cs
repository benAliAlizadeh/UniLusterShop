using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Product;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class CategoryRepository : CrudRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Category>> GetParentCategoreis()
        {
            return await _context.Categories.Where(c => c.ParentId == 0 || c.ParentId == null).ToListAsync();
        }
        public async Task<List<Category>> GetChildCategoreis()
        {
            return await _context.Categories.Where(c => c.ParentId != 0 || c.ParentId != null).ToListAsync();
        }
    }
}
