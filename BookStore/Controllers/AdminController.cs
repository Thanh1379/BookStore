using BookStore.Models.Entities;
using BookStore.Models.ViewModels;
using BookStore.Models.Wrappers;
using BookStore.Service.Interfaces;
using BookStore.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly IImageService _imageService;
        private readonly IConfiguration _configuration;
        private int PageSize = 10;
        public AdminController(IAdminService adminService, IImageService imageService, IConfiguration configuration)
        {
            _adminService = adminService;
            _imageService = imageService;
            _configuration = configuration;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UserManagement(int pageIndex)
        {
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }
            PagedResult<User> pagedUsers = await _adminService.GetUsersPagedAsync(pageIndex, PageSize);
            UserManagementViewModel viewModel = new UserManagementViewModel(
                pagedUsers.Items,
                pagedUsers.TotalCount,
                pagedUsers.PageIndex,
                pagedUsers.PageSize
                );
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> BookManagement(int pageIndex)
        {
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }
            PagedResult<Book> pagedBooks = await _adminService.GetBooksPagedAsync(pageIndex, PageSize);
            BookManagementViewModel viewModel = new BookManagementViewModel(
                pagedBooks.Items,
                pagedBooks.TotalCount,
                pagedBooks.PageIndex,
                pagedBooks.PageSize
                );
            return View(viewModel);
        }
        [HttpGet]
        public IActionResult BookManagementAdd() => View();
        [HttpPost]
        public async Task<IActionResult> BookManagementAdd(BookManagementAddViewModel viewModel)
        {
            IFormFile? uploadImage = viewModel.CoverImage;
            if (uploadImage == null)
            {
                ModelState.AddModelError("", "Vui thêm ảnh và điền đầy đủ thông tin");
                return View(viewModel);
            }

            Book book = new Book()
            {
                Title = StringNorm.SanitizeInput(viewModel.Title),
                Description = StringNorm.SanitizeInput(viewModel.Description),
                Category = StringNorm.SanitizeInput(viewModel.Category),
                Trending = viewModel.Trending,
                OldPrice = viewModel.Price,
                NewPrice = viewModel.Price,
                CreatedAt = DateTime.UtcNow,
            };

            string imageName = book.Id;
            string fileExtension = Path.GetExtension(uploadImage.FileName);
            Uri imageEndpoint = new Uri(_configuration["Api:ImageEndPoint"]!);
            Uri imageUrl = new Uri(imageEndpoint, $"{imageName}{fileExtension}");
            book.CoverImage = imageUrl.ToString();

            await _imageService.UploadImageAsync(imageName, uploadImage);
            _adminService.AddBookAsync(book);

            return RedirectToAction("BookManagement");
        }

        [HttpGet]
        public async Task<IActionResult> BookManagementDetail(string id)
        {
            Book? book = await _adminService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            BookManagementDetailViewModel viewModel = new BookManagementDetailViewModel()
            {
                Id = book.Id,
                Title = book.Title,
                Category = book.Category,
                Description = book.Description,
                CoverImage = book.CoverImage,
                OldPrice = book.OldPrice,
                NewPrice = book.NewPrice,
                Trending = book.Trending,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt
            };
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> BookManagementUpdate(string id)
        {
            Book? book = await _adminService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            var bookUpdateViewModel = new BookManagementUpdateViewModel()
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                CoverImage = book.CoverImage,
                Category = book.Category,
                Trending = book.Trending,
                OldPrice = book.OldPrice,
                NewPrice = book.NewPrice,
                CreatedAt = book.CreatedAt
            };

            return View(bookUpdateViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> BookManagementUpdate(BookManagementUpdateViewModel viewModel)
        {

            Book book = new Book()
            {
                Id = viewModel.Id,
                Title = viewModel.Title,
                Description = viewModel.Description,
                CoverImage = viewModel.CoverImage,
                Category = viewModel.Category,
                Trending = viewModel.Trending,
                OldPrice = viewModel.OldPrice,
                NewPrice = viewModel.NewPrice,
                CreatedAt = viewModel.CreatedAt,
            };
            Uri imageEndpoint = new Uri(_configuration["Api:ImageEndPoint"]!);
            try
            {
                if (string.IsNullOrEmpty(viewModel.CoverImage))
                {
                    IFormFile? uploadImage = viewModel.CoverImageUpdate;

                    if (uploadImage == null)
                    {
                        ModelState.AddModelError("", "Vui lòng cung cấp ảnh bìa mới");
                        return View(viewModel);
                    }

                    string imageName = book.Id;
                    string fileExtension = Path.GetExtension(uploadImage.FileName);
                    Uri imageUrl = new Uri(imageEndpoint, $"{imageName}{fileExtension}");
                    book.CoverImage = imageUrl.ToString();

                    await _imageService.UploadImageAsync(book.Id, viewModel.CoverImageUpdate!);
                }
                else
                {
                    Uri imageUri = new Uri(viewModel.CoverImage);
                    string imageName = imageUri.Segments.LastOrDefault() ?? "";
                    imageUri = new Uri(imageEndpoint, imageName);
                    if (viewModel.CoverImageUpdate != null)
                    {
                        // Xóa ảnh cũ trước khi tải ảnh mới lên
                        await _imageService.DeleteImageAsync(imageName);
                        await _imageService.UploadImageAsync(book.Id, viewModel.CoverImageUpdate!);
                        //Cập nhập lại đường dẫn đến ảnh
                        book.CoverImage = imageUri.ToString();
                    }
                }


                bool isSuccesed = await _adminService.UpdateBookAsync(book);
                if (!isSuccesed)
                {
                    ModelState.AddModelError("", "Lỗi khi cập nhật sách");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi khi cập nhật ảnh: " + ex.Message);
            }
            return RedirectToAction("BookManagement", new { id = viewModel.Id });
        }
        [HttpPost]
        public async Task<IActionResult> BookManagementDelete(string id)
        {
            try
            {
                bool isDeleted = await _adminService.DeleteBookAsync(id);
                if (!isDeleted)
                {
                    return NotFound();
                }
                await _imageService.DeleteImageAsync(id);
                return RedirectToAction("BookManagement");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Lỗi khi xóa sách: " + ex.Message);
            }
        }
    }
}
