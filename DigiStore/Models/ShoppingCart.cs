using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("ShoppingCarts")]
    public class ShoppingCart : BaseEntity
    {
        [Display(Name = "کاربر")]
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "فعال")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "جمع کل")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [Display(Name = "مبلغ تخفیف")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Display(Name = "هزینه ارسال")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingCost { get; set; }

        [Display(Name = "مبلغ قابل پرداخت")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PayAmount { get; set; }

        [Display(Name = "کد تخفیف")]
        public string? CouponCode { get; set; }

        public int? CouponId { get; set; }

        [ForeignKey(nameof(CouponId))]
        public virtual Coupon? Coupon { get; set; }
        #region Navigation

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        public virtual ICollection<ShoppingCartItem> ShoppingCartItems { get; set; }
            = new HashSet<ShoppingCartItem>();

        #endregion
    }
}