using BookStore.Models.ViewModels;

namespace BookStore.Service.Interfaces
{
    public interface ICartService
    {
        Task<List<CartItemViewModel>> GetCartItemsAsync();
        int AddToCart(string bookId, int quantity);
        int UpdateQuantity(string bookId, int quantity);
        int RemoveFromCart(string bookId);
        void ClearCart();
        int GetTotalItemCount();
    }
}
