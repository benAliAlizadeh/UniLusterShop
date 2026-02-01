using Microsoft.EntityFrameworkCore;
using Shop_Data.Data;
using Shop_Domain.Entities.Blog;
using Shop_Domain.Entities.Public;
using Shop_Domain.Interfaces;
using Shop_Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class TagToBlogRepository : CrudRepository<TagToBlog>, ITagToBlogRepository
    {
        public TagToBlogRepository(AppDbContext context) : base(context)
        {
        }


        public async Task<List<Tag>> GetTagsAsync(int productId) => await _context.TagToProducts
            .Where(c => c.ProductId == productId)
            .Include(c => c.Tag)
            .Select(c => new Tag()
            {
                Name = c.Tag.Name,
                TagId = c.TagId
            }).ToListAsync();

    }
}
