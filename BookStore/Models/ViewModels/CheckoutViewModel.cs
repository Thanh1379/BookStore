using BookStore.Models.Enum;
using System.ComponentModel.DataAnnotations;

namespace BookStore.Models.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số nhà, tên đường")]
        [MaxLength(255)]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập phường/xã")]
        [MaxLength(100)]
        public string Ward { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập quận/huyện")]
        [MaxLength(100)]
        public string District { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tỉnh/thành phố")]
        [MaxLength(100)]
        public string Province { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Zipcode { get; set; }

        public string PaymentMethod { get; set; } = "COD"; // Mặc định là COD

        // Read-only properties for display in the view
        public List<CartItemViewModel> CartItems { get; set; } = new List<CartItemViewModel>();
        public decimal TotalPrice { get; set; }
    }
}
