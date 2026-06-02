using BookStore.Data;
using BookStore.Models.Entities;
using BookStore.Models.ViewModels;
using BookStore.Models.Wrappers;
using BookStore.Service.DTO;
using BookStore.Service.Interfaces;
using BookStore.Utilities;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace BookStore.Service.Implementations
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _context;
        private readonly IBookCategoryService _bookCategoryService;
        private readonly IElasticSearchService<BookSearchDTO> _elasticSearchService;

        public BookService (
            ApplicationDbContext context, 
            IBookCategoryService bookCategoryService,
            IElasticSearchService<BookSearchDTO> elasticSearchService)
        {
            _context = context;
            _bookCategoryService = bookCategoryService;
            _elasticSearchService = elasticSearchService;
        }

        private async Task<BookSearchDTO> MapToSearchDTOAsync(Book book)
        {
            var categoryInfo = await _context.Books
                .Where(b => b.Id == book.Id)
                .SelectMany(b => b.BookCategories)
                .Select(bc => new { bc.CategoryId, bc.Category.DisplayName })
                .ToListAsync();

            return new BookSearchDTO
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description ?? "",
                OldPrice = book.OldPrice,
                NewPrice = book.NewPrice,
                Trending = book.Trending,
                CoverImage = book.CoverImage ?? "",
                CategoryNames = categoryInfo.Select(c => c.DisplayName).ToList(),
                CategoryIds = categoryInfo.Select(c => c.CategoryId).ToList()
            };
        }

        public async Task<List<BookDTO>> GetTrendingBooksAsync()
        {
            var filters = new Dictionary<string, object>
            {
                { "trending", true }
            };

            var esResult = await _elasticSearchService.SearchAdvancedAsync(null, null, filters, null, false, 1, 20);

            return esResult.Items.Select(b => new BookDTO
            {
                Id = b.Id,
                Title = b.Title,
                Description = b.Description,
                Category = string.Join(", ", b.CategoryNames),
                CoverImage = b.CoverImage,
                OldPrice = b.OldPrice,
                NewPrice = b.NewPrice
            }).ToList();
        }

        public async Task<Dictionary<string, List<BookDTO>>> GetBooksByTopCategoriesAsync(int categoryCount = 10, int booksPerCategory = 10)
        {
            var topCategories = await _context.Categories
                .OrderBy(c => c.DisplayName)
                .Take(categoryCount)
                .ToListAsync();

            var result = new Dictionary<string, List<BookDTO>>();

            foreach (var category in topCategories)
            {
                var filters = new Dictionary<string, object>
                {
                    { "categoryIds", category.Id }
                };

                var esResult = await _elasticSearchService.SearchAdvancedAsync(null, null, filters, "trending", true, 1, booksPerCategory);

                if (esResult.Items.Any())
                {
                    var books = esResult.Items.Select(b => new BookDTO
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Description = b.Description,
                        Category = category.DisplayName,
                        CoverImage = b.CoverImage,
                        OldPrice = b.OldPrice,
                        NewPrice = b.NewPrice
                    }).ToList();

                    result.Add(category.DisplayName, books);
                }
            }

            return result;
        }

        public async Task<PagedResult<BookDTO>> GetPublicBooksPagedAsync(int pageIndex, int pageSize, string? categoryId = null)
        {
            var filters = new Dictionary<string, object>();
            if (!string.IsNullOrEmpty(categoryId))
            {
                filters.Add("categoryIds", categoryId);
            }

            // Using ES for ultra-fast querying and eventual consistency
            var esResult = await _elasticSearchService.SearchAdvancedAsync(null, null, filters, "trending", true, pageIndex, pageSize);

            var books = esResult.Items.Select(b => new BookDTO
            {
                Id = b.Id,
                Title = b.Title,
                Description = b.Description,
                Category = string.Join(", ", b.CategoryNames),
                CoverImage = b.CoverImage,
                OldPrice = b.OldPrice,
                NewPrice = b.NewPrice
            }).ToList();

            return new PagedResult<BookDTO>(books, esResult.TotalCount, pageIndex, pageSize);
        }

        public async Task<PagedResult<Book>> GetBooksPagedAsync(int pageIndex, int pageSize)
        {
            IQueryable<Book> query = _context.Books
                .Include(b => b.BookCategories)
                .ThenInclude(bc => bc.Category)
                .AsQueryable();

            int totalCount = await query.CountAsync();

            List<Book> books = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Book>(books, totalCount, pageIndex, pageSize);
        }

        public async Task<bool> AddBookAsync(Book book, List<string> categoryIds)
        {
            _context.Books.Add(book);
            await _bookCategoryService.AddCategoriesForBookAsync(book.Id, categoryIds);
            var result = await _context.SaveChangesAsync() > 0;
            
            if (result)
            {
                var dto = await MapToSearchDTOAsync(book);
                await _elasticSearchService.IndexDocumentAsync(dto);
            }
            return result;
        }

        public async Task<Book?> GetBookByIdAsync(string id)
        {
            return await _context.Books
                .Include(b => b.BookCategories)
                .ThenInclude(bc => bc.Category)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<BookDTO>> GetRelatedBooksAsync(string currentBookId, int top = 5)
        {
            var categoryNames = await _context.BookCategories
                .Where(bc => bc.BookId == currentBookId)
                .Select(bc => bc.Category.DisplayName)
                .ToListAsync();

            if (!categoryNames.Any())
            {
                return await _context.Books
                    .Where(b => b.Id != currentBookId)
                    .OrderByDescending(b => b.Trending)
                    .Take(top)
                    .Select(b => new BookDTO
                    {
                        Id = b.Id,
                        Title = b.Title,
                        CoverImage = b.CoverImage,
                        OldPrice = b.OldPrice,
                        NewPrice = b.NewPrice,
                        Category = string.Join(", ", b.BookCategories.Select(bc => bc.Category.DisplayName))
                    })
                    .ToListAsync();
            }

            var searchDtos = await _elasticSearchService.GetRelatedDocumentsAsync("categoryNames", categoryNames, "id", currentBookId, top);
            
            return searchDtos.Select(dto => new BookDTO
            {
                Id = dto.Id,
                Title = dto.Title,
                CoverImage = dto.CoverImage,
                OldPrice = dto.OldPrice,
                NewPrice = dto.NewPrice,
                Category = dto.CategoryNames != null ? string.Join(", ", dto.CategoryNames) : ""
            }).ToList();
        }

        public async Task<bool> UpdateBookAsync(Book book, List<string> categoryIds)
        {
            await _bookCategoryService.UpdateCategoriesForBookAsync(book.Id, categoryIds);
            
            _context.Books.Update(book);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                var dto = await MapToSearchDTOAsync(book);
                await _elasticSearchService.UpdateDocumentAsync(book.Id, dto);
            }
            return result;
        }

        public async Task<bool> DeleteBookAsync(string id)
        {
            Book? book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return false;
            
            _context.Books.Remove(book);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _elasticSearchService.DeleteDocumentAsync(id);
            }
            return result;
        }

        public async Task<int> UploadBooksFromCsvAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return 0;

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                HeaderValidated = null
            };

            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, config);

            List<BookUploadCsvModel> records;
            try
            {
                records = csv.GetRecords<BookUploadCsvModel>().ToList();
            }
            catch (CsvHelperException ex)
            {
                throw new Exception("Định dạng file CSV không hợp lệ. Vui lòng kiểm tra lại cấu trúc cột và kiểu dữ liệu. Chi tiết lỗi: " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Đã xảy ra lỗi khi đọc file CSV: " + ex.Message);
            }

            var incomingTitles = records
                .Select(r => StringNorm.SanitizeInput(r.Title))
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct()
                .ToList();

            var existingTitles = await _context.Books
                .Where(b => incomingTitles.Contains(b.Title))
                .Select(b => b.Title)
                .ToListAsync();

            var newBooks = new List<Book>();

            foreach (var record in records)
            {
                var sanitizedTitle = StringNorm.SanitizeInput(record.Title);
                if (string.IsNullOrWhiteSpace(sanitizedTitle)) continue;

                // Bỏ qua nếu sách đã tồn tại trong DB
                if (existingTitles.Contains(sanitizedTitle)) continue;

                // Bỏ qua nếu sách bị trùng lặp ngay trong chính file CSV
                if (newBooks.Any(b => b.Title == sanitizedTitle)) continue;

                newBooks.Add(new Book
                {
                    Title = sanitizedTitle,
                    Description = StringNorm.SanitizeInput(record.Description),
                    OldPrice = record.OldPrice,
                    NewPrice = record.NewPrice,
                    Trending = record.Trending,
                    CoverImage = string.Empty, // Wait for update later
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }

            if (newBooks.Any())
            {
                await _context.Books.AddRangeAsync(newBooks);
                await _context.SaveChangesAsync();

                var dtos = newBooks.Select(b => new BookSearchDTO
                {
                    Id = b.Id,
                    Title = b.Title,
                    Description = b.Description ?? "",
                    NewPrice = b.NewPrice,
                    CoverImage = b.CoverImage ?? "",
                    Trending = b.Trending,
                    CategoryNames = new List<string>(), // CSV currently doesn't map categories directly
                    CategoryIds = new List<string>()
                }).ToList();

                await _elasticSearchService.IndexDocumentsBulkAsync(dtos);
            }

            return newBooks.Count;
        }

        public async Task<int> SyncAllBooksToElasticSearchAsync()
        {
            var books = await _context.Books
                .Include(b => b.BookCategories)
                .ThenInclude(bc => bc.Category)
                .ToListAsync();

            if (!books.Any()) return 0;

            var dtos = books.Select(b => new BookSearchDTO
            {
                Id = b.Id,
                Title = b.Title,
                Description = b.Description ?? "",
                NewPrice = b.NewPrice,
                CoverImage = b.CoverImage ?? "",
                Trending = b.Trending,
                CategoryNames = b.BookCategories.Select(bc => bc.Category.DisplayName).ToList(),
                CategoryIds = b.BookCategories.Select(bc => bc.CategoryId).ToList()
            }).ToList();

            var success = await _elasticSearchService.IndexDocumentsBulkAsync(dtos);
            return success ? dtos.Count : 0;
        }

        public async Task<PagedResult<BookSearchDTO>> SearchBooksAsync(string keyword, int pageIndex, int pageSize)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new PagedResult<BookSearchDTO>(new List<BookSearchDTO>(), 0, pageIndex, pageSize);
            }

            var searchFields = new[] { "title^3", "description^1", "categoryNames^2" };
            return await _elasticSearchService.SearchAsync(keyword, pageIndex, pageSize, searchFields);
        }
    }
}
