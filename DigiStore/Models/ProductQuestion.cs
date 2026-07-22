using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("ProductQuestions")]
    public class ProductQuestion : BaseEntity
    {
        [Display(Name = "محصول")]
        [Required]
        public int ProductId { get; set; }

        [Display(Name = "کاربر")]
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "پرسش والد")]
        public int? ParentId { get; set; }

        [Display(Name = "متن پرسش")]
        [Required]
        [MaxLength(3000)]
        public string QuestionText { get; set; } = string.Empty;

        [Display(Name = "تایید شده")]
        public bool IsApproved { get; set; }

        [Display(Name = "پاسخ مدیر")]
        public bool IsAdminAnswer { get; set; }

        [Display(Name = "لایک")]
        public int LikeCount { get; set; }

        [Display(Name = "دیسلایک")]
        public int DislikeCount { get; set; }

        [Display(Name = "IP")]
        [MaxLength(50)]
        public string? UserIp { get; set; }

        [Display(Name = "مرورگر")]
        [MaxLength(300)]
        public string? UserAgent { get; set; }

        #region Navigation

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        [ForeignKey(nameof(ParentId))]
        public virtual ProductQuestion? Parent { get; set; }

        public virtual ICollection<ProductQuestion> Children { get; set; }
            = new HashSet<ProductQuestion>();

        #endregion
    }
}
 