using BookStore.Models.Enum;

namespace BookStore.Models.Entities
{
    public class UserDetail
    {
        public string UserId { get; set; } = string.Empty;
        public virtual User User { get; set; } = null!;

        public string? FullName { get; set; }
        public Gender? Gender { get; set; }
        public string? AvatarUrl { get; set; }
        public string? DefaultAddress { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
