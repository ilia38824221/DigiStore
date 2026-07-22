using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("ProductComments")]
    public class ProductComment : BaseEntity
    {
        [Display(Name = "کاربر")]
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "محصول")]
        [Required]
        public int ProductId { get; set; }

        [Display(Name = "عنوان نظر")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(300)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "متن نظر")]
        [Required]
        [MaxLength(5000)]
        public string CommentText { get; set; } = string.Empty;

        [Display(Name = "مزایا")]
        [MaxLength(2000)]
        public string? Advantages { get; set; }

        [Display(Name = "معایب")]
        [MaxLength(2000)]
        public string? Disadvantages { get; set; }

        [Display(Name = "امتیاز")]
        [Range(1, 5)]
        public int Rate { get; set; }

        [Display(Name = "خریدار محصول")]
        public bool IsBuyer { get; set; }

        [Display(Name = "تایید شده")]
        public bool IsApproved { get; set; }

        [Display(Name = "تاریخ تایید")]
        public DateTime? ApproveDate { get; set; }

        [Display(Name = "مدیر تایید کننده")]
        public string? ApprovedByUserId { get; set; }

        [Display(Name = "پاسخ مدیر")]
        [MaxLength(3000)]
        public string? AdminReply { get; set; }

        [Display(Name = "تاریخ پاسخ")]
        public DateTime? ReplyDate { get; set; }

        [Display(Name = "تعداد لایک")]
        public int LikeCount { get; set; }

        [Display(Name = "تعداد دیسلایک")]
        public int DislikeCount { get; set; }

        [Display(Name = "IP کاربر")]
        [MaxLength(50)]
        public string? UserIp { get; set; }

        [Display(Name = "مرورگر")]
        [MaxLength(300)]
        public string? UserAgent { get; set; }

        [Display(Name = "تصویر")]
        [MaxLength(300)]
        public string? ImageName { get; set; }

        [Display(Name = "پیشنهاد خرید")]
        public bool Recommend { get; set; }

        [Display(Name = "تعداد بازدید")]
        public int VisitCount { get; set; }

        [Display(Name = "نظر ویژه")]
        public bool IsFeatured { get; set; }

        [Display(Name = "نمایش در صفحه اول نظرات")]
        public bool ShowOnTop { get; set; }
        #region Navigation

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }

        #endregion
    }
}