using Shop_Domain.Entities.Seller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface ISellerRepository : ICrudRepository<Seller>
    {
        Task<Seller> GetByUserId(int id);
    }
}
