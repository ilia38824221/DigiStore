using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Coupons")]
    public class Coupon : BaseEntity
    {
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "کد تخفیف")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "نوع تخفیف")]
        public DiscountType DiscountType { get; set; }

        [Display(Name = "مقدار تخفیف")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Value { get; set; }

        [Display(Name = "حداکثر مبلغ تخفیف")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MaxDiscountAmount { get; set; }

        [Display(Name = "حداقل مبلغ خرید")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MinimumPurchaseAmount { get; set; }

        [Display(Name = "حداکثر تعداد استفاده")]
        public int? MaxUsageCount { get; set; }

        [Display(Name = "تعداد استفاده شده")]
        public int UsedCount { get; set; } = 0;

        [Display(Name = "حداکثر استفاده هر کاربر")]
        public int? MaxUsagePerUser { get; set; }

        [Display(Name = "شروع")]
        public DateTime StartDate { get; set; }

        [Display(Name = "پایان")]
        public DateTime EndDate { get; set; }

        [Display(Name = "فعال")]
        public bool IsEnabled { get; set; } = true;

        [Display(Name = "فقط کاربران جدید")]
        public bool OnlyFirstPurchase { get; set; }

        [Display(Name = "ارسال رایگان")]
        public bool FreeShipping { get; set; }

        [Display(Name = "قابل ترکیب")]
        public bool AllowCombination { get; set; }

        [Display(Name = "نمایش عمومی")]
        public bool IsPublic { get; set; } = true;
        public int? CategoryId { get; set; }

        public int? BrandId { get; set; }

        public int? ProductId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }

        [ForeignKey(nameof(BrandId))]
        public virtual Brand? Brand { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }
    }
}