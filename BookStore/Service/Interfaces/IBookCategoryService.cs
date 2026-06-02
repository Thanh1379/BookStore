namespace BookStore.Service.Interfaces
{
    public interface IBookCategoryService
    {
        Task UpdateCategoriesForBookAsync(string bookId, List<string> categoryIds);
        Task AddCategoriesForBookAsync(string bookId, List<string> categoryIds);
    }
}
