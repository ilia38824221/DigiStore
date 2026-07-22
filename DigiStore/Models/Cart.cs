using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Carts")]
    public class Cart : BaseEntity
    {
        [Display(Name = "کاربر")]
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "وضعیت")]
        public bool IsFinalized { get; set; } = false;

        [Display(Name = "تاریخ نهایی شدن")]
        public DateTime? FinalizedDate { get; set; }

        [Display(Name = "جمع کل")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; } = 0;

        [Display(Name = "تخفیف")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        [Display(Name = "هزینه ارسال")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingCost { get; set; } = 0;

        [Display(Name = "مبلغ قابل پرداخت")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PayableAmount { get; set; } = 0;

        #region Navigation Properties

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        public virtual ICollection<CartItem> CartItems { get; set; }
            = new HashSet<CartItem>();

        #endregion
    }
}