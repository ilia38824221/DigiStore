using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Specifications")]
    public class Specification : BaseEntity
    {
        [Display(Name = "عنوان مشخصه")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "گروه مشخصات")]
        [Required]
        public int SpecificationGroupId { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; } = 0;

        [Display(Name = "قابل فیلتر")]
        public bool IsFilter { get; set; } = false;

        [Display(Name = "نمایش در مشخصات اصلی")]
        public bool ShowInProductPage { get; set; } = true;

        #region Navigation

        [ForeignKey(nameof(SpecificationGroupId))]
        public virtual SpecificationGroup? SpecificationGroup { get; set; }

        public virtual ICollection<ProductSpecification> ProductSpecifications { get; set; }
            = new HashSet<ProductSpecification>();
   
        #endregion
    }
}