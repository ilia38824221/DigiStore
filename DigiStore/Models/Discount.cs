using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Discounts")]
    public class Discount : BaseEntity
    {
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "محصول")]
        public int? ProductId { get; set; }

        [Display(Name = "تنوع محصول")]
        public int? ProductVariantId { get; set; }

        [Display(Name = "نوع تخفیف")]
        public DiscountType DiscountType { get; set; }

        [Display(Name = "مقدار تخفیف")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Value { get; set; }

        [Display(Name = "حداکثر تخفیف")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MaxDiscountAmount { get; set; }

        [Display(Name = "تاریخ شروع")]
        public DateTime StartDate { get; set; }

        [Display(Name = "تاریخ پایان")]
        public DateTime EndDate { get; set; }

        [Display(Name = "فعال")]
        public bool IsEnabled { get; set; } = true;


        [Display(Name = "حداقل مبلغ خرید")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MinimumPurchaseAmount { get; set; }

        [Display(Name = "حداکثر تعداد استفاده")]
        public int? MaxUsageCount { get; set; }

        [Display(Name = "تعداد استفاده شده")]
        public int UsedCount { get; set; } = 0;

        [Display(Name = "قابل استفاده برای هر کاربر")]
        public int? MaxUsagePerUser { get; set; }

        [Display(Name = "قابل ترکیب با سایر تخفیف‌ها")]
        public bool AllowCombination { get; set; } = false;


        #region Navigation

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }

        [ForeignKey(nameof(ProductVariantId))]
        public virtual ProductVariant? ProductVariant { get; set; }

        #endregion
    }
}