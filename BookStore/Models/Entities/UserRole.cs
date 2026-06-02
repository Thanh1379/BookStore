namespace BookStore.Models.Entities
{
    public class UserRole
    {
        public string UserId { get; set; } = string.Empty;
        public virtual User User { get; set; } = null!;

        public string RoleId { get; set; } = string.Empty;
        public virtual Role Role { get; set; } = null!;
    }
}
