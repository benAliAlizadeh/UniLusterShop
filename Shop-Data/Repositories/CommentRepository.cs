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
    public class CommentRepository : CrudRepository<Comment> , ICommentRepository
    {
        public CommentRepository(AppDbContext context) : base(context)
        {
        }
    }
}
