namespace BookStore.Models.Entities
{
    public class RolePermission
    {
        public string RoleId { get; set; } = string.Empty;
        public virtual Role? Role { get; set; }

        public string PermissionId { get; set; } = string.Empty;
        public virtual Permission? Permission { get; set; }
    }
}
