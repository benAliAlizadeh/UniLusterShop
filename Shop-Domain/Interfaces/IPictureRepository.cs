using Shop_Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Interfaces
{
    public interface IPictureRepository : ICrudRepository<Picture>
    {
        Task<Picture>? FindByPositionId(int productId, int positionId);
    }
}
