namespace BookStore.Models.ViewModels
{
    public class CategoryManagementViewModel
    {
        public IEnumerable<BookStore.Models.Entities.Category> Categories { get; set; }
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)System.Math.Ceiling((double)TotalCount / PageSize);

        public CategoryManagementViewModel(IEnumerable<BookStore.Models.Entities.Category> categories, int totalCount, int pageIndex, int pageSize)
        {
            Categories = categories;
            TotalCount = totalCount;
            PageIndex = pageIndex;
            PageSize = pageSize;
        }
    }
}
