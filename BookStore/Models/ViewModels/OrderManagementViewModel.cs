using BookStore.Models.Entities;
using BookStore.Models.Enum;

namespace BookStore.Models.ViewModels
{
    public class OrderManagementViewModel
    {
        public IEnumerable<Order> Orders { get; set; }
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public OrderStatus? StatusFilter { get; set; }

        public OrderManagementViewModel(IEnumerable<Order> orders, int totalCount, int pageIndex, int pageSize, OrderStatus? statusFilter = null)
        {
            Orders = orders;
            TotalCount = totalCount;
            PageIndex = pageIndex;
            PageSize = pageSize;
            StatusFilter = statusFilter;
        }
    }
}
