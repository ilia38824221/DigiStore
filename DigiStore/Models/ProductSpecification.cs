using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("ProductSpecifications")]
    public class ProductSpecification : BaseEntity
    {
        [Display(Name = "محصول")]
        [Required]
        public int ProductId { get; set; }

        [Display(Name = "مشخصه")]
        [Required]
        public int SpecificationId { get; set; }

        [Display(Name = "مقدار")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(1000)]
        public string Value { get; set; } = string.Empty;

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; } = 0;

        #region Navigation Properties

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }

        [ForeignKey(nameof(SpecificationId))]
        public virtual Specification? Specification { get; set; }

        #endregion
    }
}