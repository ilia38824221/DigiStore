using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("SpecificationGroups")]
    public class SpecificationGroup : BaseEntity
    {
        [Display(Name = "نام گروه")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "دسته بندی")]
        [Required]
        public int CategoryId { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; } = 0;

        #region Navigation

        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }

        public virtual ICollection<Specification> Specifications { get; set; }
            = new HashSet<Specification>();

        #endregion
    }
}