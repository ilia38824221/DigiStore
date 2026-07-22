using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Tags")]
    public class Tag : BaseEntity
    {
        [Display(Name = "نام برچسب")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "اسلاگ")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(150)]
        public string Slug { get; set; } = string.Empty;

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; } = 0;

        #region Navigation

        public virtual ICollection<ProductTag> ProductTags { get; set; }
            = new HashSet<ProductTag>();

        #endregion
    }
}