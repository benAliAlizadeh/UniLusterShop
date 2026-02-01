using Microsoft.AspNetCore.Http;
using Shop_Domain.Entities.Seller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Interfaces.Admin
{
    public interface IAdminSellerService
    {
        Task<List<Seller>> GetSellers();

        Task<Seller> GetSellerById(int id);
        Task EditSeller(Seller seller, IFormFile ContractBirthCertificate, IFormFile ContractNationalCard);
    }
}
