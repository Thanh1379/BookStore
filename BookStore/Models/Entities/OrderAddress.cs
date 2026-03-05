using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace BookStore.Models.Entities
{
    [Owned]
    public class OrderAddress
    {
        // Tên đường và số nhà
        public string Street { get; set; } = string.Empty;
        // Phường/xã
        public string Ward { get; set; } = string.Empty;
        // Quận/huyện
        public string District { get; set; } = string.Empty;
        // Tỉnh/thành phố
        public string Province { get; set; } = string.Empty;
        public string? Zipcode { get; set; }
    }
}
