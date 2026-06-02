using System.ComponentModel.DataAnnotations;

namespace BookStore.Models.ViewModels
{
    public class CategoryManagementUpdateViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên danh mục là bắt buộc")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên hiển thị là bắt buộc")]
        public string DisplayName { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
