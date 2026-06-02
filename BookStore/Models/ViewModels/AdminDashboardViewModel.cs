using BookStore.Models.Entities;
using System.Collections.Generic;

namespace BookStore.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalBooks { get; set; }
        public int PendingOrders { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public List<Order> RecentOrders { get; set; } = new List<Order>();
    }
}
