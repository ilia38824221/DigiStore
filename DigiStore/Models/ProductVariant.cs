using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("ProductVariants")]
    public class ProductVariant : BaseEntity
    {
        [Display(Name = "محصول")]
        [Required]
        public int ProductId { get; set; }

        [Display(Name = "کد کالا (SKU)")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(100)]
        public string SKU { get; set; } = string.Empty;

        [Display(Name = "بارکد")]
        [MaxLength(100)]
        public string? Barcode { get; set; }



        [Display(Name = "رنگ")]
        public int? ColorId { get; set; }

        [Display(Name = "گارانتی")]
        public int? GuaranteeId { get; set; }

       

        [Display(Name = "قیمت خرید")]
        [Required]
        [Range(0, 999999999)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }

        [Display(Name = "قیمت فروش")]
        [Required]
        [Range(0, 999999999)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

      
        [Display(Name = "قیمت قبل از تخفیف")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? OldPrice { get; set; }

        [Display(Name = "تعداد موجودی")]
        [Range(0, 1000000)]
        public int Stock { get; set; } = 0;

        [Display(Name = "حداقل موجودی")]
        [Range(0, 100000)]
        public int MinimumStock { get; set; } = 5;

        public virtual ICollection<Discount> Discounts { get; set; }
                       = new HashSet<Discount>();

        public virtual ICollection<ShoppingCartItem> ShoppingCartItems { get; set; }
                      = new HashSet<ShoppingCartItem>();

        public virtual ICollection<OrderItem> OrderItems { get; set; }
                      = new HashSet<OrderItem>();

        public virtual ICollection<CartItem> CartItems { get; set; }
            = new HashSet<CartItem>();

       
        [Display(Name = "وزن")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Weight { get; set; }

        [Display(Name = "پیش فرض")]
        public bool IsDefault { get; set; } = false;

        [Display(Name = "قابل فروش")]
        public bool IsAvailable { get; set; } = true;

        [Display(Name = "فعال")]
        public bool IsActiveVariant { get; set; } = true;

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }

        [ForeignKey(nameof(ColorId))]
        public virtual Color? Color { get; set; }

        [ForeignKey(nameof(GuaranteeId))]
        public virtual Guarantee? Guarantee { get; set; }
    }
}