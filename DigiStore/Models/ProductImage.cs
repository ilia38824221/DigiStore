using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("ProductImages")]
    public class ProductImage : BaseEntity
    {
        [Display(Name = "محصول")]
        public int ProductId { get; set; }

        [Display(Name = "نام فایل")]
        [Required]
        [MaxLength(300)]
        public string ImageName { get; set; }

        [Display(Name = "متن جایگزین")]
        [MaxLength(300)]
        public string? Alt { get; set; }

        [Display(Name = "عنوان")]
        [MaxLength(300)]
        public string? Title { get; set; }

        [Display(Name = "تصویر اصلی")]
        public bool IsMain { get; set; } = false;

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; } = 0;

        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; }
    }
}