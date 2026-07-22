using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Cities")]
    public class City : BaseEntity
    {
        [Display(Name = "استان")]
        [Required]
        public int ProvinceId { get; set; }

        [Display(Name = "نام شهر")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "کد شهر")]
        [MaxLength(10)]
        public string? Code { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; } = 0;

        #region Navigation Properties

        [ForeignKey(nameof(ProvinceId))]
        public virtual Province? Province { get; set; }

        public virtual ICollection<Address> Addresses { get; set; }
            = new HashSet<Address>();

        #endregion
    }
}