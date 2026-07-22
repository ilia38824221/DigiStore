using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Provinces")]
    public class Province : BaseEntity
    {
        [Display(Name = "نام استان")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "کد استان")]
        [MaxLength(10)]
        public string? Code { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; } = 0;

        #region Navigation Properties

        public virtual ICollection<City> Cities { get; set; }
            = new HashSet<City>();

        public virtual ICollection<Address> Addresses { get; set; }
            = new HashSet<Address>();

        #endregion
    }
}