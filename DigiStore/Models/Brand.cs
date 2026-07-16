using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Brands")]
    public class Brand : BaseEntity
    {
        public Brand()
        {
            Products = new HashSet<Product>();
        }

        [Display(Name = "نام برند")]
        [Required(ErrorMessage = "{0} الزامی است.")]
        [MaxLength(150)]
        public string Name { get; set; }

        [Display(Name = "نام انگلیسی")]
        [MaxLength(150)]
        public string? EnglishName { get; set; }

        [Display(Name = "اسلاگ")]
        [Required]
        [MaxLength(200)]
        public string Slug { get; set; }

        [Display(Name = "لوگو")]
        [MaxLength(300)]
        public string? Logo { get; set; }

        [Display(Name = "کشور سازنده")]
        [MaxLength(100)]
        public string? Country { get; set; }

        [Display(Name = "وب سایت")]
        [MaxLength(300)]
        public string? Website { get; set; }

        [Display(Name = "توضیحات")]
        [MaxLength(2000)]
        public string? Description { get; set; }

        #region SEO

        [MaxLength(250)]
        public string? MetaTitle { get; set; }

        [MaxLength(500)]
        public string? MetaKeywords { get; set; }

        [MaxLength(1000)]
        public string? MetaDescription { get; set; }

        #endregion

        public virtual ICollection<Product> Products { get; set; }
    }
}