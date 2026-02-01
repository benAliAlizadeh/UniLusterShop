using Shop_Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface IDiscountCodeRepository : ICrudRepository<DiscountCode>
    {
        Task<DiscountCode> GetDiscountCodeById(int id);
        Task<DiscountCode>? GetDiscountCodeByCode(string code, int userId);
    }
}
