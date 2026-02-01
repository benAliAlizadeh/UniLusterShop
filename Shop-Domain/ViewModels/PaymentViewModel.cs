using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.ViewModels
{
    public class PaymentViewModel
    {
        public string order_id { get; set; }
        public string amount { get; set; }
        public string? name { get; set; }
        public string? phone { get; set; }
        public string? desc { get; set; }
        public string callback { get; set; }
    }

    public class PaymentResViewModel
    {
        public int status_code { get; set; }
        public string? id { get; set; }
        public string? link { get; set; }
        public int? error_code { get; set; }
        public string? error_message { get; set; }
    }

    public class PaymentRes201ViewModel
    {
        public string id { get; set; }
        public string link { get; set; }
    }

    public class PaymentResErrorViewModel
    {
        public int error_code { get; set; }
        public string error_message { get; set; }
    }

    public class ReturnToTheAcceptorSiteRes
    {
        public int status { get; set; }
        public long track_id { get; set; }
        public string id { get; set; }
        public string order_id { get; set; }
        public decimal amount { get; set; }
        public string card_no { get; set; }
        public string hashed_card_no { get; set; }
        public DateTime date { get; set; }
    }

    public class ConfirmTheTransactionResVm
    {
        public ConfirmTheTransactionRes? ConfirmTheTransactionRes { get; set; }
        public PaymentResErrorViewModel? ResErrorViewModel { get; set; }
    }
    public class ConfirmTheTransactionRes
    {
        public int status { get; set; }
        public string id { get; set; }
        public string order_id { get; set; }
        public string track_id { get; set; }
        public string date { get; set; }
        public string amount { get; set; }
        public Payment payment { get; set; }
        public Verify verify { get; set; }  
    }

    public class Account
    {
        public string id { get; set; }
        public string iban { get; set; }
        public string number { get; set; }
        public string name { get; set; }
        public Bank bank { get; set; }
    }

    public class Bank
    {
        public string id { get; set; }
        public string title { get; set; }
    }

    public class Payer
    {
        public string name { get; set; }
        public string phone { get; set; }
        public string mail { get; set; }
        public string desc { get; set; }
    }

    public class Payment
    {
        public string track_id { get; set; }
        public string card_no { get; set; }
        public string hashed_card_no { get; set; }
        public string amount { get; set; }
        public string date { get; set; }
    }

    public class Settlement
    {
        public string amount { get; set; }
        public Account account { get; set; }
    }

    public class Verify
    {
        public string date { get; set; }
    }

    public class Wage
    {
        public string by { get; set; }
        public string type { get; set; }
        public string amount { get; set; }
        public string percent { get; set; }
    }


    public class SendVerifyRequest
    {
        public string id { get; set; }
        public string order_id { get; set; }
    }
}
