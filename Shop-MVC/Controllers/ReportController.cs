using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop_Application.Interfaces;
using Shop_Domain.ViewModels;

namespace Shop_MVC.Controllers
{
    [ApiController]
    public class ReportController : ControllerBase
    {
        //private int _orderId;
        private readonly IProductService _db;

        public ReportController(IProductService db)
        {
            _db = db;
        }

        [HttpGet("GetPrint/{id}")]
        [AllowAnonymous]
        public async Task<ReportViewModel> Get(int id)
        {
            return await _db.Report(id);
        }
    }
}
