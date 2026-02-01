using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_Domain.Entities.Users
{
    public class PaymentIdpay
    {
        [Key]
        public int PaymentIdPayId { get; set; }

        [Required]
        public int UserId { get; set; }

        public TransactionStatus StatusOnSend { get; set; }
        public string? ResId { get; set; }
        public string? Link { get; set; }
        public int? ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }

        //after payment
        public int Status { get; set; }
        public long TrackId { get; set; }

        [Required]
        public int OrderId { get; set; }

        public decimal Amount { get; set; }

        public DateTime CreationDate { get; set; }

        public TransactionType TransactionType { get; set; }

        //after verify
        public bool IsVerify { get; set; }
        public DateTime VerifyDate { get; set; }

        public string ReportTrackId { get; set; }
        public decimal ReportAmount { get; set; }
        public DateTime PayDate { get; set; }
        public string CardNo { get; set; }
        public string HashedCardNo { get; set; } //SHA256

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("OrderId")]
        public Order Order { get; set; }
    }

    public enum TransactionStatus
    {
        /// <summary>
        /// ناموفق
        /// </summary>
        Unsuccessful = 0,
        /// <summary>
        /// موفق
        /// </summary>
        Successfully = 1,
        /// <summary>
        /// در انتظار
        /// </summary>
        Waiting = 2
    }

    public enum TransactionType
    {
        /// <summary>
        /// واریز
        /// </summary>
        Deposit = 0,
        /// <summary>
        /// برداشت
        /// </summary>
        Withdrawal = 1
    }
}
