using Microsoft.AspNetCore.Http;
using Shop_Application.Interfaces.Admin;
using Shop_Domain.Entities.Product;
using Shop_Domain.Entities.Seller;
using Shop_Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Application.Services.Admin
{
    public class AdminSellerService : IAdminSellerService
    {
        private readonly ISellerRepository _seller;
        public AdminSellerService(ISellerRepository seller)
        {
            _seller = seller;
        }

        public async Task EditSeller(Seller seller, IFormFile ContractBirthCertificate, IFormFile ContractNationalCard)
        {
            var s = await _seller.FindByIdAsync(seller.SellerId);

            s.ShabaNumber = seller.ShabaNumber;
            s.ContractNumber = seller.ContractNumber;
            s.StoreName = seller.StoreName;
            s.ContractEndDate = seller.ContractEndDate;
            s.ContractStartDate = seller.ContractStartDate;
            s.GivePrice = seller.GivePrice;
            s.IsActive = seller.IsActive;
            s.NationalCode = seller.NationalCode;
            s.Price = seller.Price;
            s.StoreAddress = seller.StoreAddress;
            //s.StoreCreatedTime = seller.StoreCreatedTime;
            s.StoreDescription = seller.StoreDescription;
            s.StoreName = seller.StoreName;

            if (ContractBirthCertificate?.Length > 0)
            {
                string imageName = $"{seller.StoreName}" + Guid.NewGuid() + Path.GetExtension(ContractBirthCertificate.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "SellerDoc",
                    imageName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    ContractBirthCertificate.CopyTo(stream);
                }

                s.ContractBirthCertificate = imageName;
            }

            if (ContractNationalCard?.Length > 0)
            {
                string imageName1 = $"{seller.StoreName}" + Guid.NewGuid() + Path.GetExtension(ContractNationalCard.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "SellerDoc",
                    imageName1);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    ContractNationalCard.CopyTo(stream);
                }
                s.ContractNationalCard = imageName1;
            }

            await _seller.UpdateAsync(s);
            await _seller.SaveChangesAsync(); 

        }

        public async Task<Seller> GetSellerById(int id)
        {
            return await _seller.FindByIdAsync(id);
        }

        public async Task<List<Seller>> GetSellers()
        {
            return (List<Seller>)await _seller.GetAllAsync();
        }
    }
}
