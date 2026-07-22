using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Colors")]
    public class Color : BaseEntity
    {
        public Color()
        {
            ProductVariants = new HashSet<ProductVariant>();
        }

        [Display(Name = "نام رنگ")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(100)]
        public string Name { get; set; }

        [Display(Name = "کد رنگ")]
        [Required]
        [MaxLength(20)]
        public string Code { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; }

        #region Navigation

        public virtual ICollection<ProductVariant> ProductVariants { get; set; }

        #endregion
    }
}