using BookStore.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;

        public BooksController(IBookService bookService, ICategoryService categoryService)
        {
            _bookService = bookService;
            _categoryService = categoryService;
        }

        // GET: /Books/Index
        [HttpGet]
        public async Task<IActionResult> Index(string? categoryId, int page = 1)
        {
            int pageSize = 12;
            var result = await _bookService.GetPublicBooksPagedAsync(page, pageSize, categoryId);
            
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.CurrentCategoryId = categoryId;

            return View(result);
        }

        // GET: /Books/Search?query=...&page=1
        [HttpGet]
        public async Task<IActionResult> Search(string query, int page = 1)
        {
            int pageSize = 12;
            var result = await _bookService.SearchBooksAsync(query, page, pageSize);

            ViewBag.Query = query;
            
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null) return NotFound();

            var relatedBooks = await _bookService.GetRelatedBooksAsync(id, 5);
            ViewBag.RelatedBooks = relatedBooks;

            return View(book);
        }

        // GET: /Books/SearchAjax?query=...
        [HttpGet]
        public async Task<IActionResult> SearchAjax(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Json(new { success = true, data = new List<object>() });
            }

            // Lấy top 5 kết quả cho Ajax dropdown
            int pageSize = 5;
            var result = await _bookService.SearchBooksAsync(query, 1, pageSize);

            // Chỉ trả về các trường cần thiết để tiết kiệm băng thông
            var data = result.Items.Select(b => new
            {
                id = b.Id,
                title = b.Title,
                coverImage = b.CoverImage,
                newPrice = b.NewPrice,
                categoryNames = b.CategoryNames
            });

            return Json(new { success = true, data });
        }
    }
}
