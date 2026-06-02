using BookStore.Models.Enum;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace BookStore.Models.ViewModels
{
    public class ProfileViewModel
    {
        [Display(Name = "Họ và tên")]
        public string? FullName { get; set; }

        [Display(Name = "Giới tính")]
        public Gender? Gender { get; set; }

        [Display(Name = "Địa chỉ mặc định")]
        public string? DefaultAddress { get; set; }

        [Display(Name = "URL Ảnh đại diện")]
        public string? AvatarUrl { get; set; }

        [Display(Name = "Tải lên ảnh mới")]
        public IFormFile? AvatarFile { get; set; }
    }
}
