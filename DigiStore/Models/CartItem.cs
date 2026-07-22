using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("CartItems")]
    public class CartItem : BaseEntity
    {
        [Display(Name = "سبد خرید")]
        [Required]
        public int CartId { get; set; }

        [Display(Name = "تنوع محصول")]
        [Required]
        public int ProductVariantId { get; set; }

        [Display(Name = "تعداد")]
        [Range(1, 1000)]
        public int Quantity { get; set; }

        [Display(Name = "قیمت واحد")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Display(Name = "تخفیف")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        [Display(Name = "جمع")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        #region Navigation Properties

        [ForeignKey(nameof(CartId))]
        public virtual Cart? Cart { get; set; }

        [ForeignKey(nameof(ProductVariantId))]
        public virtual ProductVariant? ProductVariant { get; set; }

        #endregion
    }
}