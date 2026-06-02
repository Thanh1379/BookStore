namespace BookStore.Models.Enum
{
    public enum OrderStatus
    {
        Pending,        // Chờ xác nhận
        Processing,     // Đang xử lý
        Shipped,        // Đang giao
        Delivered,      // Đã giao thành công
        Cancelled       // Đã hủy
    }
}
