using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Categories")]
    public class Category : BaseEntity
    {
        public Category()
        {
            Children = new HashSet<Category>();
            Products = new HashSet<Product>();
        }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [StringLength(200)]
        public string Title { get; set; }

        [Display(Name = "عنوان انگلیسی")]
        [StringLength(200)]
        public string? EnglishTitle { get; set; }

        [Display(Name = "اسلاگ")]
        [Required]
        [StringLength(250)]
        public string Slug { get; set; }

        [Display(Name = "تصویر")]
        [StringLength(300)]
        public string? ImageName { get; set; }

        [Display(Name = "آیکون")]
        [StringLength(100)]
        public string? Icon { get; set; }

        [Display(Name = "توضیحات")]
        [StringLength(1000)]
        public string? Description { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; } = 0;

        [Display(Name = "نمایش در منو")]
        public bool ShowInMenu { get; set; } = true;

        [Display(Name = "والد")]
        public int? ParentId { get; set; }

        #region SEO

        [Display(Name = "Meta Title")]
        [StringLength(250)]
        public string? MetaTitle { get; set; }

        [Display(Name = "Meta Keywords")]
        [StringLength(500)]
        public string? MetaKeywords { get; set; }

        [Display(Name = "Meta Description")]
        [StringLength(1000)]
        public string? MetaDescription { get; set; }

        #endregion

        #region Navigation

        [ForeignKey(nameof(ParentId))]
        public virtual Category? Parent { get; set; }

        public virtual ICollection<Category> Children { get; set; }

        public virtual ICollection<Product> Products { get; set; }

        #endregion
    }
}