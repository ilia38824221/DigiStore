using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Favorites")]
    public class Favorite : BaseEntity
    {
        [Display(Name = "کاربر")]
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "محصول")]
        [Required]
        public int ProductId { get; set; }

        #region Navigation

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }

        #endregion
    }
}