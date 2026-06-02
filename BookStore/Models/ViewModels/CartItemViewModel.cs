namespace BookStore.Models.ViewModels
{
    public class CartItemViewModel
    {
        public string BookId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string CoverImage { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        
        public decimal TotalPrice => Price * Quantity;
    }
}
