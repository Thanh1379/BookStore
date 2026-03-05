using BookStore.Models.Entities;

namespace BookStore.Models.ViewModels
{
    public class UserManagementViewModel
    {
        public List<User>? Users { get; set; }
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;
        public UserManagementViewModel(List<User>? users, int totalCount, int pageIndex, int pageSize)
        {
            Users = users;
            TotalCount = totalCount;
            PageIndex = pageIndex;
            PageSize = pageSize;
        }
    }
}
