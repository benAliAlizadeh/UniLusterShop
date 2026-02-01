using Microsoft.AspNetCore.Mvc;
using ReportWithCore2.Models;
using Stimulsoft.Base;
using Stimulsoft.Report.Mvc;
using Stimulsoft.Report;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;

namespace ReportWithCore2.Controllers
{
    public class HomeController : Controller
    {
        //private int _orderId;
        private readonly HttpClient _client;

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("printClient");
            StiLicense.LoadFromString("6vJhGtLLLz2GNviWmUTrhSqnOItdDwjBylQzQcAOiHl2AD0gPVknKsaW0un+3PuM6TTcPMUAWEURKXNso0e5OJN40hxJjK5JbrxU+NrJ3E0OUAve6MDSIxK3504G4vSTqZezogz9ehm+xS8zUyh3tFhCWSvIoPFEEuqZTyO744uk+ezyGDj7C5jJQQjndNuSYeM+UdsAZVREEuyNFHLm7gD9OuR2dWjf8ldIO6Goh3h52+uMZxbUNal/0uomgpx5NklQZwVfjTBOg0xKBLJqZTDKbdtUrnFeTZLQXPhrQA5D+hCvqsj+DE0n6uAvCB2kNOvqlDealr9mE3y978bJuoq1l4UNE3EzDk+UqlPo8KwL1XM+o1oxqZAZWsRmNv4Rr2EXqg/RNUQId47/4JO0ymIF5V4UMeQcPXs9DicCBJO2qz1Y+MIpmMDbSETtJWksDF5ns6+B0R7BsNPX+rw8nvVtKI1OTJ2GmcYBeRkIyCB7f8VefTSOkq5ZeZkI8loPcLsR4fC4TXjJu2loGgy4avJVXk32bt4FFp9ikWocI9OQ7CakMKyAF6Zx7dJF1nZw");
        }

        [Route("Print/{id}")]
        public async Task<IActionResult> Index(int id)
        {
            return View(1);
        }

        private StiReport LoadReport()
        {
            var report = new StiReport();
            report.Load(StiNetCoreHelper.MapPath(this, "wwwroot/Reports/Report.mrt"));

            return report;
        }

        public IActionResult PrintReport()
        {
            var report = LoadReport();

            return StiNetCoreReportResponse.PrintAsPdf(report);
        }

        public IActionResult ExportReport()
        {
            var report = LoadReport();

            return StiNetCoreReportResponse.ResponseAsPdf(report);
        }

        public async Task<IActionResult> Report(int id)
        {
            StiReport report = new StiReport();
            report.Load(StiNetCoreHelper.MapPath(this, "wwwroot/Reports/Report.mrt"));
            //var model = await GetReport(new Request() { id = id });

            ReportDetailViewModel model = new ReportDetailViewModel()
            {
                Address = "dsfesfsefesf",
                AllPrice = 65442,
                DateTime = DateTime.Now,
                Description = "fdgdggdrgrdgdrgdrgdhffygn",
                Discont = 1000,
                FullPrice = 80000,
                FullName = "ali",
                Number = "9057877165",
                OrderId = 1,
                Receiver = " علی علیزاده : 090955555555",
                Seler = "گل آپار",
                TrackId = "4554524gfg255453435"
            };

            List<ReportProdutViewModel> produt = new List<ReportProdutViewModel>();
            for (int i = 0; i < 6; i++)
            {
                ReportProdutViewModel reportProdut = new ReportProdutViewModel()
                {
                    Count = 3,
                    Price = 52000,
                    ProductId = i,
                    ProductName = "کالا " + i
                };
                produt.Add(reportProdut);
            }

            report.RegData("order", model);
            report.RegData("orderDetail", produt);

            return StiNetCoreViewer.GetReportResult(this, report);
        }

        public async Task<IActionResult> ViewerEvent()
        {
            return StiNetCoreViewer.ViewerEventResult(this);

        }
        public IActionResult Design(string id)
        {
            return RedirectToAction("Reports", "Design", new { id });
        }


        public async Task<ReportViewModel> GetReport(Request model)
        {
            var jsonBody = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            var result = await _client.PostAsync("/GetPrint", content);
            string response = await result.Content.ReadAsStringAsync();

            if (result.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<ReportViewModel>(response);
            }
            throw new Exception();
        }
    }
}
