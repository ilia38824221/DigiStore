using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DigiStore.ViewModels
{
    public class CategoryVM
    {
        public int Id { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "عنوان را وارد کنید")]
        [MaxLength(200)]
        public string Title { get; set; }

        [Display(Name = "عنوان انگلیسی")]
        [MaxLength(200)]
        public string? EnglishTitle { get; set; }

        [Display(Name = "Slug")]
        [Required(ErrorMessage = "Slug را وارد کنید")]
        [MaxLength(250)]
        public string Slug { get; set; }

        [Display(Name = "دسته والد")]
        public int? ParentId { get; set; }

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; }

        [Display(Name = "نمایش در منو")]
        public bool ShowInMenu { get; set; } = true;

        [Display(Name = "فعال")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "تصویر")]
        public IFormFile? ImageFile { get; set; }

        public string? ImageName { get; set; }

        [Display(Name = "توضیحات")]
        public string? Description { get; set; }

        [Display(Name = "Meta Title")]
        public string? MetaTitle { get; set; }

        [Display(Name = "Meta Keywords")]
        public string? MetaKeywords { get; set; }

        [Display(Name = "Meta Description")]
        public string? MetaDescription { get; set; }
    }
}