using BookStore.Models.Enum;

namespace BookStore.Models.ViewModels
{
    public class UserProfileViewModel
    {
        public string? FullName { get; set; }
        public Gender? Gender { get; set; }
        public string? DefaultAddress { get; set; }
        public string? AvatarUrl { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
    }
}
