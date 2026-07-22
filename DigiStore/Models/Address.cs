using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Addresses")]
    public class Address : BaseEntity
    {
        [Display(Name = "کاربر")]
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "استان")]
        [Required]
        public int ProvinceId { get; set; }

        [Display(Name = "شهر")]
        [Required]
        public int CityId { get; set; }

        [Display(Name = "نام گیرنده")]
        [Required]
        [MaxLength(150)]
        public string ReceiverName { get; set; } = string.Empty;

        [Display(Name = "شماره موبایل")]
        [Required]
        [MaxLength(20)]
        public string Mobile { get; set; } = string.Empty;

        [Display(Name = "آدرس")]
        [Required]
        [MaxLength(1000)]
        public string FullAddress { get; set; } = string.Empty;

        [Display(Name = "کد پستی")]
        [Required]
        [MaxLength(20)]
        public string PostalCode { get; set; } = string.Empty;

        [Display(Name = "پلاک")]
        [MaxLength(20)]
        public string? Plaque { get; set; }

        [Display(Name = "واحد")]
        [MaxLength(20)]
        public string? Unit { get; set; }

        [Display(Name = "پیش فرض")]
        public bool IsDefault { get; set; }

        [Display(Name = "IP کاربر")]
        [MaxLength(50)]
        public string? UserIp { get; set; }

        [Display(Name = "مرورگر")]
        [MaxLength(300)]
        public string? UserAgent { get; set; }

        [Display(Name = "توضیحات")]
        [MaxLength(1000)]
        public string? Description { get; set; }

        #region Navigation

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        [ForeignKey(nameof(ProvinceId))]
        public virtual Province? Province { get; set; }

        [ForeignKey(nameof(CityId))]
        public virtual City? City { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
            = new HashSet<Order>();

        #endregion
    }
}