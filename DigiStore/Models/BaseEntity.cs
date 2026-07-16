using System.ComponentModel.DataAnnotations;

namespace DigiStore.Models
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "تاریخ ایجاد")]
        public DateTime CreateDate { get; set; } = DateTime.Now;

        [Display(Name = "تاریخ ویرایش")]
        public DateTime? UpdateDate { get; set; }

        [Display(Name = "فعال")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "حذف شده")]
        public bool IsDeleted { get; set; } = false;
    }
}