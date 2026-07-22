using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("ShoppingCartItems")]
    public class ShoppingCartItem : BaseEntity
    {
        [Required]
        public int ShoppingCartId { get; set; }

        [Required]
        public int ProductVariantId { get; set; }

        [Display(Name = "تعداد")]
        [Range(1, 1000)]
        public int Count { get; set; } = 1;

        [Display(Name = "قیمت واحد")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Display(Name = "مبلغ کل")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        #region Navigation

        [ForeignKey(nameof(ShoppingCartId))]
        public virtual ShoppingCart? ShoppingCart { get; set; }

        [ForeignKey(nameof(ProductVariantId))]
        public virtual ProductVariant? ProductVariant { get; set; }

        #endregion
    }
}