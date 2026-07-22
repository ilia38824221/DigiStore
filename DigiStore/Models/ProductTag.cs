using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("ProductTags")]
    public class ProductTag : BaseEntity
    {
        [Display(Name = "محصول")]
        [Required]
        public int ProductId { get; set; }

        [Display(Name = "برچسب")]
        [Required]
        public int TagId { get; set; }

        #region Navigation

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }

        [ForeignKey(nameof(TagId))]
        public virtual Tag? Tag { get; set; }

        #endregion
    }
}