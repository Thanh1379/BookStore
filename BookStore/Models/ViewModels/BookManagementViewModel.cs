using BookStore.Models.Entities;

namespace BookStore.Models.ViewModels
{
    public class BookManagementViewModel
    {
        public List<Book>? Books { get; set; }
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;
        public string? SearchQuery { get; set; }

        public BookManagementViewModel(List<Book>? books, int totalCount, int pageIndex, int pageSize, string? searchQuery = null)
        {
            Books = books;
            TotalCount = totalCount;
            PageIndex = pageIndex;
            PageSize = pageSize;
            SearchQuery = searchQuery;
        }
    }
}
