using Shop_Data.Data;
using Shop_Domain.Entities.Public;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Data.Repositories
{
    public class NewslettersRepository : CrudRepository<Newsletters>, INewslettersRepository
    {
        public NewslettersRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistAsync(string email) => _context.Newsletters.Any(c => c.Email == email);
    }
}
