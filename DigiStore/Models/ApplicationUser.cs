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
        public virtual ICollection<Address> Addresses { get; set; }
                       = new HashSet<Address>();
        public virtual ICollection<Favorite> Favorites { get; set; }
            = new HashSet<Favorite>();

        public virtual ICollection<ProductComment> ProductComments { get; set; }
            = new HashSet<ProductComment>();

        public virtual ICollection<ProductQuestion> ProductQuestions { get; set; }
            = new HashSet<ProductQuestion>();

        public virtual ICollection<Cart> Carts { get; set; }
            = new HashSet<Cart>();

        public virtual ICollection<Order> Orders { get; set; }
            = new HashSet<Order>();

    
        public virtual ICollection<Payment> Payments { get; set; }
            = new HashSet<Payment>();

        public string FullName
        {
            get
            {
                return $"{Name} {Family}";
            }
        }
    }
}