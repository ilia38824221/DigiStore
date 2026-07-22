using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigiStore.Models
{
    [Table("Products")]
    public class Product : BaseEntity
    {


        [Display(Name = "نام محصول")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(300)]
        public string Title { get; set; } = string.Empty;


        [Display(Name = "کد محصول")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(50)]
        public string ProductCode { get; set; } = string.Empty;

        [Display(Name = "نام انگلیسی")]
        [MaxLength(300)]
        public string? EnglishTitle { get; set; }

        [Display(Name = "اسلاگ")]
        [Required(ErrorMessage = "{0} را وارد کنید.")]
        [MaxLength(350)]
        public string Slug { get; set; } = string.Empty;

        [Display(Name = "دسته بندی")]
        [Required]
        public int CategoryId { get; set; }

        [Display(Name = "برند")]
        [Required]
        public int BrandId { get; set; }


        [Display(Name = "شرح کوتاه")]
        [MaxLength(1000)]
        public string? ShortDescription { get; set; }

        [Display(Name = "شرح کامل")]
        public string? Description { get; set; }

        [Display(Name = "تصویر اصلی")]
        [MaxLength(300)]
        public string? ImageName { get; set; }

        [Display(Name = "وزن")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Weight { get; set; }


        [Display(Name = "نمایش در صفحه اصلی")]
        public bool ShowInHome { get; set; } = false;

        [Display(Name = "محصول ویژه")]
        public bool IsSpecial { get; set; } = false;

        [Display(Name = "تعداد بازدید")]
        public int VisitCount { get; set; } = 0;

        [Display(Name = "تعداد فروش")]
        public int SellCount { get; set; } = 0;

        [Display(Name = "نام نمایشی")]
        [MaxLength(150)]
        public string? ShortTitle { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; } = 0;

        [Display(Name = "برچسب محصول جدید")]
        public bool IsNew { get; set; }

        [Display(Name = "ارسال رایگان")]
        public bool FreeShipping { get; set; }

        [Display(Name = "پرداخت در محل")]
        public bool CashOnDelivery { get; set; }


        [Display(Name = "امتیاز")]
        [Range(0, 5)]
        [Column(TypeName = "decimal(3,2)")]
        public decimal Rate { get; set; } = 0;


        [Display(Name = "تعداد امتیاز")]
        public int RateCount { get; set; } = 0;

        [Display(Name = "تاریخ عرضه")]
        public DateTime? PublishDate { get; set; }

        public virtual ICollection<Discount> Discounts { get; set; }
                       = new HashSet<Discount>();

        public virtual ICollection<Favorite> Favorites { get; set; }
                      = new HashSet<Favorite>();

        public virtual ICollection<ProductComment> ProductComments { get; set; }
                      = new HashSet<ProductComment>();

        public virtual ICollection<ProductQuestion> ProductQuestions { get; set; }
            = new HashSet<ProductQuestion>();



        #region SEO
        [Display(Name = "عنوان سئو")]
        [MaxLength(250)]
        public string? MetaTitle { get; set; }
        [Display(Name = "کلمات کلیدی")]
        [MaxLength(500)]
        public string? MetaKeywords { get; set; }

        [Display(Name = "توضیحات سئو")]
        [MaxLength(1000)]
        public string? MetaDescription { get; set; }


        [Display(Name = "برچسب ها")]
        public virtual ICollection<ProductTag> ProductTags { get; set; }
                       = new HashSet<ProductTag>();
        #endregion

        #region Navigation Properties

        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }

        [ForeignKey(nameof(BrandId))]
        public virtual Brand? Brand { get; set; }


        [Display(Name = "مشخصات فنی")]
        public virtual ICollection<ProductSpecification> ProductSpecifications { get; set; }
               = new HashSet<ProductSpecification>();
        [Display(Name = "تنوع محصول")]
        public virtual ICollection<ProductVariant> ProductVariants { get; set; } = new HashSet<ProductVariant>();

        [Display(Name = "تصاویر")]
        public virtual ICollection<ProductImage> ProductImages { get; set; } = new HashSet<ProductImage>();

        #endregion

    }
}

