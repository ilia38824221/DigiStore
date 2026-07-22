using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Payments")]
    public class Payment : BaseEntity
    {
        [Display(Name = "سفارش")]
        [Required]
        public int OrderId { get; set; }

        [Display(Name = "کاربر")]
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "مبلغ")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Display(Name = "وضعیت پرداخت")]
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        [Display(Name = "درگاه")]
        public PaymentGateway Gateway { get; set; }

        [Display(Name = "کد رهگیری")]
        [MaxLength(200)]
        public string? TrackingCode { get; set; }

        [Display(Name = "کد مرجع")]
        [MaxLength(200)]
        public string? RefId { get; set; }

        [Display(Name = "Authority")]
        [MaxLength(200)]
        public string? Authority { get; set; }

        [Display(Name = "شماره کارت")]
        [MaxLength(50)]
        public string? CardNumber { get; set; }

        [Display(Name = "تاریخ پرداخت")]
        public DateTime? PaymentDate { get; set; }

        [Display(Name = "پیام بانک")]
        [MaxLength(1000)]
        public string? BankMessage { get; set; }

        [Display(Name = "IP کاربر")]
        [MaxLength(50)]
        public string? UserIp { get; set; }

        [Display(Name = "مرورگر")]
        [MaxLength(300)]
        public string? UserAgent { get; set; }

        [Display(Name = "توضیحات")]
        [MaxLength(1000)]
        public string? Description { get; set; }

        [Display(Name = "شناسه تراکنش داخلی")]
        [MaxLength(100)]
        public string PaymentToken { get; set; } = Guid.NewGuid().ToString();

        #region Navigation

        [ForeignKey(nameof(OrderId))]
        public virtual Order? Order { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        #endregion
    }
}