using System.ComponentModel.DataAnnotations;

namespace BookStore.Models.ViewModels
{
    public class ValidateOtpViewModel
    {
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Vui lòng nhập mã Otp")]
        public string OtpCode { get; set; } = string.Empty;
        public bool IsLocked { get; set; } = false;
    }
}
