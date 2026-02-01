using System;
using System.Collections.Generic;

namespace ReportWithCore2.Models
{
    public class ReportViewModel
    {
        public ReportDetailViewModel ReportDetail { get; set; }
        public List<ReportProdutViewModel> ReportProduts { get; set; }
    }

    public class ReportDetailViewModel
    {
        public int OrderId { get; set; }
        public string Description { get; set; }
        public string Seler { get; set; }
        public string TrackId { get; set; }
        public DateTime DateTime { get; set; }
        public string Address { get; set; }
        public string Receiver { get; set; }
        public string Number { get; set; }
        public string FullName { get; set; }
        public decimal AllPrice { get; set; }
        public decimal Discont { get; set; }
        public decimal FullPrice { get; set; }
    }

    public class ReportProdutViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Count { get; set; }
        public decimal Price { get; set; }
    }

    public class Request
    {
        public int id  { get; set; }
    }
}
