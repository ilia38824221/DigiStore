using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Shipments")]
    public class Shipment : BaseEntity
    {
        [Display(Name = "نام روش ارسال")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "توضیحات")]
        [MaxLength(1000)]
        public string? Description { get; set; }

        [Display(Name = "هزینه ارسال")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Display(Name = "حداقل مبلغ خرید")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MinimumPurchaseAmount { get; set; }

        [Display(Name = "حداکثر مبلغ خرید")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MaximumPurchaseAmount { get; set; }

        [Display(Name = "ارسال رایگان")]
        public bool IsFree { get; set; }

        [Display(Name = "زمان تحویل (روز)")]
        public int DeliveryDays { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; }

        #region Navigation

        public virtual ICollection<Order> Orders { get; set; }
            = new HashSet<Order>();

        #endregion
    }
}