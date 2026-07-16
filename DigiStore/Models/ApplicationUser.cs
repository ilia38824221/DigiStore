using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace DigiStore.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Display(Name = "نام")]
        [MaxLength(100)]
        public string Name { get; set; }

        [Display(Name = "نام خانوادگی")]
        [MaxLength(100)]
        public string Family { get; set; }

        [Display(Name = "کد ملی")]
        [MaxLength(10)]
        public string NationalCode { get; set; }

        [Display(Name = "تصویر")]
        public string? Avatar { get; set; }

        [Display(Name = "تاریخ عضویت")]
        public DateTime RegisterDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public string FullName
        {
            get
            {
                return $"{Name} {Family}";
            }
        }
    }
}