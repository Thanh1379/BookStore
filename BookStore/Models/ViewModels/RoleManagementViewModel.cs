using BookStore.Models.Entities;

namespace BookStore.Models.ViewModels
{
    public class RoleManagementViewModel
    {
        public IEnumerable<Role> Roles { get; set; }
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }

        public RoleManagementViewModel(IEnumerable<Role> roles, int totalCount, int pageIndex, int pageSize)
        {
            Roles = roles;
            TotalCount = totalCount;
            PageIndex = pageIndex;
            PageSize = pageSize;
        }

        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
