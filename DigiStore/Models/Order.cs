using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;

namespace DigiStore.Models
{
    [Table("Orders")]
    public class Order : BaseEntity
    {
        [Display(Name = "کاربر")]
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "شماره سفارش")]
        [Required]
        [MaxLength(30)]
        public string OrderNumber { get; set; } = string.Empty;

        [Display(Name = "وضعیت سفارش")]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        [Display(Name = "جمع کالاها")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Display(Name = "تخفیف")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Display(Name = "هزینه ارسال")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingCost { get; set; }

        [Display(Name = "مالیات")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Display(Name = "مبلغ نهایی")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PayAmount { get; set; }

        public virtual ICollection<Payment> Payments { get; set; }
                = new HashSet<Payment>();



        [Display(Name = "توضیحات")]
        [MaxLength(1000)]
        public string? Description { get; set; }

        [Display(Name = "تاریخ پرداخت")]
        public DateTime? PaymentDate { get; set; }

        [Display(Name = "تاریخ ارسال")]
        public DateTime? ShippingDate { get; set; }

        [Display(Name = "آدرس")]
        public int? AddressId { get; set; }
     
        [Display(Name = "کد تخفیف")]
        public int? CouponId { get; set; }

        [Display(Name = "شماره پیگیری")]
        [MaxLength(100)]
        public string? TrackingCode { get; set; }

        [Display(Name = "شماره مرسوله")]
        [MaxLength(100)]
        public string? ShippingTrackingCode { get; set; }

        [Display(Name = "روش ارسال")]
        public int ShipmentId { get; set; }

        [Display(Name = "هزینه ارسال")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingPrice { get; set; }
        #region Navigation
        [ForeignKey(nameof(ShipmentId))]
        public virtual Shipment? Shipment { get; set; }


        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }
            = new HashSet<OrderItem>();
       
        [ForeignKey(nameof(CouponId))]
        public virtual Coupon? Coupon { get; set; }

        [ForeignKey(nameof(AddressId))]
        public virtual Address? Address { get; set; }
        #endregion
    }
}