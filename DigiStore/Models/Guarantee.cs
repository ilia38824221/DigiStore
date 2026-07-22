using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Guarantees")]
    public class Guarantee : BaseEntity
    {
        public Guarantee()
        {
            ProductVariants = new HashSet<ProductVariant>();
        }

        [Display(Name = "نام گارانتی")]
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [Display(Name = "مدت (ماه)")]
        public int Months { get; set; }

        [Display(Name = "توضیحات")]
        [MaxLength(1000)]
        public string? Description { get; set; }

        public virtual ICollection<ProductVariant> ProductVariants { get; set; }
    }
}