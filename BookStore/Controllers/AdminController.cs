using BookStore.Models.Entities;
using BookStore.Models.Enum;
using BookStore.Models.ViewModels;
using BookStore.Models.Wrappers;
using BookStore.Service.Interfaces;
using BookStore.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using BookStore.Authorization;

namespace BookStore.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly IImageService _imageService;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IEmailTemplateService _emailTemplateService;
        private int PageSize = 10;
        
        public AdminController(
            IAdminService adminService, 
            IImageService imageService, 
            IConfiguration configuration,
            IEmailService emailService,
            IEmailTemplateService emailTemplateService)
        {
            _adminService = adminService;
            _imageService = imageService;
            _configuration = configuration;
            _emailService = emailService;
            _emailTemplateService = emailTemplateService;
        }
        [HasPermission("System.Manage")]
        public async Task<IActionResult> Index()
        {
            var viewModel = await _adminService.GetDashboardStatsAsync();
            return View(viewModel);
        }

        [HttpGet]
        [HasPermission("Users.Manage")]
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
        [HasPermission("Users.Manage")]
        public async Task<IActionResult> UserManagementAdd()
        {
            var roles = await _adminService.GetAllRolesAsync();
            var viewModel = new UserManagementAddViewModel
            {
                AllRoles = roles.ToList()
            };
            return View(viewModel);
        }

        [HttpPost]
        [HasPermission("Users.Manage")]
        public async Task<IActionResult> UserManagementAdd(UserManagementAddViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.AllRoles = (await _adminService.GetAllRolesAsync()).ToList();
                return View(viewModel);
            }

            string plainPassword = GenerateRandomPassword(10);
            
            var user = new User
            {
                Email = viewModel.Email,
                Username = viewModel.Email,
                PhoneNumber = viewModel.PhoneNumber,
            };

            var result = await _adminService.AddUserAdminAsync(user, plainPassword, viewModel.SelectedRoleIds);

            if (result.Successed)
            {
                string emailBody = await _emailTemplateService.GetAdminCreatedUserTemplateAsync(viewModel.Email, plainPassword);
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendEmailAsync(viewModel.Email, "Tài khoản Quản trị BookStore của bạn", emailBody);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Lỗi gửi mail: " + ex.Message);
                    }
                });

                TempData["SuccessMessage"] = "Thêm người dùng thành công. Mật khẩu đã được gửi qua email.";
                return RedirectToAction("UserManagement");
            }

            ModelState.AddModelError("", result.Message ?? "Có lỗi xảy ra");
            viewModel.AllRoles = (await _adminService.GetAllRolesAsync()).ToList();
            return View(viewModel);
        }

        private string GenerateRandomPassword(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        [HttpGet]
        [HasPermission("Users.Manage")]
        public async Task<IActionResult> UserManagementUpdate(string id)
        {
            var user = await _adminService.GetUserByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _adminService.GetAllRolesAsync();

            var viewModel = new UserManagementUpdateViewModel
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                IsActive = user.IsActive,
                SelectedRoleIds = user.UserRoles.Select(ur => ur.Role.Id).ToList(),
                AvailableRoles = roles.ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [HasPermission("Users.Manage")]
        public async Task<IActionResult> UserManagementUpdate(UserManagementUpdateViewModel viewModel)
        {
            var roles = await _adminService.GetAllRolesAsync();
            viewModel.AvailableRoles = roles.ToList();

            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var user = await _adminService.GetUserByIdAsync(viewModel.Id);
            if (user == null) return NotFound();

            user.Username = StringNorm.SanitizeInput(viewModel.Username);
            user.Email = StringNorm.SanitizeInput(viewModel.Email);
            user.IsActive = viewModel.IsActive;

            user.UserRoles.Clear();

            if (viewModel.SelectedRoleIds != null)
            {
                foreach (var roleId in viewModel.SelectedRoleIds)
                {
                    var selectedRole = roles.FirstOrDefault(r => r.Id == roleId);
                    if (selectedRole != null)
                    {
                        user.UserRoles.Add(new UserRole { Role = selectedRole, User = user });
                    }
                }
            }

            await _adminService.UpdateUserAsync(user);

            return RedirectToAction("UserManagement");
        }

        [HttpGet]
        [HasPermission("Books.Read")]
        public async Task<IActionResult> BookManagement(string? search, int pageIndex)
        {
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }

            PagedResult<Book> pagedBooks;
            if (string.IsNullOrWhiteSpace(search))
            {
                pagedBooks = await _adminService.GetBooksPagedAsync(pageIndex, PageSize);
            }
            else
            {
                pagedBooks = await _adminService.SearchBooksAdminAsync(search, pageIndex, PageSize);
            }

            BookManagementViewModel viewModel = new BookManagementViewModel(
                pagedBooks.Items,
                pagedBooks.TotalCount,
                pagedBooks.PageIndex,
                pagedBooks.PageSize,
                search
                );
            return View(viewModel);
        }
        [HttpGet]
        [HasPermission("Books.Create")]
        public async Task<IActionResult> BookManagementAdd()
        {
            ViewBag.Categories = await _adminService.GetAllCategoriesAsync();
            return View(new BookManagementAddViewModel());
        }
        [HttpPost]
        [HasPermission("Books.Create")]
        public async Task<IActionResult> BookManagementAdd(BookManagementAddViewModel viewModel)
        {
            IFormFile? uploadImage = viewModel.CoverImage;
            string? coverImageUrl = viewModel.CoverImageUrl;

            if (uploadImage == null && string.IsNullOrWhiteSpace(coverImageUrl))
            {
                ModelState.AddModelError("", "Vui lòng thêm ảnh (tải lên hoặc nhập link) và điền đầy đủ thông tin");
                ViewBag.Categories = await _adminService.GetAllCategoriesAsync();
                return View(viewModel);
            }

            Book book = new Book()
            {
                Title = StringNorm.SanitizeInput(viewModel.Title),
                Description = StringNorm.SanitizeInput(viewModel.Description),
                Trending = viewModel.Trending,
                OldPrice = viewModel.Price,
                NewPrice = viewModel.Price,
                CreatedAt = DateTime.UtcNow,
            };

            if (uploadImage != null)
            {
                string imageName = book.Id;
                string fileExtension = Path.GetExtension(uploadImage.FileName);
                Uri imageEndpoint = new Uri(_configuration["Api:ImageEndPoint"]!);
                Uri imageUrl = new Uri(imageEndpoint, $"{imageName}{fileExtension}");
                book.CoverImage = imageUrl.ToString();

                await _imageService.UploadImageAsync(imageName, uploadImage);
            }
            else if (!string.IsNullOrWhiteSpace(coverImageUrl))
            {
                string? safeUrl = StringNorm.SanitizeUrl(coverImageUrl);
                if (safeUrl == null)
                {
                    ModelState.AddModelError("", "Đường dẫn URL ảnh không hợp lệ. Vui lòng nhập link HTTP/HTTPS đúng định dạng.");
                    ViewBag.Categories = await _adminService.GetAllCategoriesAsync();
                    return View(viewModel);
                }
                
                book.CoverImage = safeUrl;
            }

            List<string> categoryIds = viewModel.SelectedCategoryIds ?? new List<string>();


            await _adminService.AddBookAsync(book, categoryIds);

            return RedirectToAction("BookManagement");
        }

        [HttpGet]
        [HasPermission("Books.Read")]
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
                Categories = book.BookCategories.Select(c => c.Category.DisplayName).ToList(),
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
        [HasPermission("Books.Update")]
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
                SelectedCategoryIds = book.BookCategories.Select(c => c.CategoryId).ToList(),
                Trending = book.Trending,
                OldPrice = book.OldPrice,
                NewPrice = book.NewPrice,
                CreatedAt = book.CreatedAt
            };

            ViewBag.Categories = await _adminService.GetAllCategoriesAsync();
            return View(bookUpdateViewModel);
        }

        [HttpPost]
        [HasPermission("Books.Update")]
        public async Task<IActionResult> BookManagementUpdate(BookManagementUpdateViewModel viewModel)
        {

            Book book = new Book()
            {
                Id = viewModel.Id,
                Title = viewModel.Title,
                Description = viewModel.Description,
                CoverImage = viewModel.CoverImage,
                Trending = viewModel.Trending,
                OldPrice = viewModel.OldPrice,
                NewPrice = viewModel.NewPrice,
                CreatedAt = viewModel.CreatedAt,
            };
            Uri imageEndpoint = new Uri(_configuration["Api:ImageEndPoint"]!);
            try
            {
                IFormFile? uploadImage = viewModel.CoverImageUpdate;
                string? coverImageUrl = viewModel.CoverImageUrl;

                if (uploadImage != null)
                {
                    if (!string.IsNullOrEmpty(viewModel.CoverImage) && viewModel.CoverImage.StartsWith(imageEndpoint.ToString(), StringComparison.OrdinalIgnoreCase))
                    {
                        Uri imageUri = new Uri(viewModel.CoverImage);
                        string oldImageName = imageUri.Segments.LastOrDefault() ?? "";
                        await _imageService.DeleteImageAsync(oldImageName);
                    }

                    string imageName = book.Id;
                    string fileExtension = Path.GetExtension(uploadImage.FileName);
                    Uri imageUrl = new Uri(imageEndpoint, $"{imageName}{fileExtension}");
                    book.CoverImage = imageUrl.ToString();

                    await _imageService.UploadImageAsync(book.Id, uploadImage);
                }
                else if (!string.IsNullOrWhiteSpace(coverImageUrl))
                {
                    if (!string.IsNullOrEmpty(viewModel.CoverImage) && viewModel.CoverImage.StartsWith(imageEndpoint.ToString(), StringComparison.OrdinalIgnoreCase))
                    {
                        Uri imageUri = new Uri(viewModel.CoverImage);
                        string oldImageName = imageUri.Segments.LastOrDefault() ?? "";
                        await _imageService.DeleteImageAsync(oldImageName);
                    }

                    string? safeUrl = StringNorm.SanitizeUrl(coverImageUrl);
                    if (safeUrl == null)
                    {
                        ModelState.AddModelError("", "Đường dẫn URL ảnh không hợp lệ. Vui lòng nhập link HTTP/HTTPS đúng định dạng.");
                        ViewBag.Categories = await _adminService.GetAllCategoriesAsync();
                        return View(viewModel);
                    }

                    book.CoverImage = safeUrl;
                }
                else
                {
                    if (string.IsNullOrEmpty(book.CoverImage))
                    {
                        ModelState.AddModelError("", "Vui lòng cung cấp ảnh bìa mới (tải lên hoặc nhập link)");
                        ViewBag.Categories = await _adminService.GetAllCategoriesAsync();
                        return View(viewModel);
                    }
                }

                List<string> categoryIds = viewModel.SelectedCategoryIds ?? new List<string>();


                bool isSuccesed = await _adminService.UpdateBookAsync(book, categoryIds);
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
        [HasPermission("Books.Delete")]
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

        [HttpGet]
        [HasPermission("Books.Create")]
        public IActionResult BookManagementUpload()
        {
            return View();
        }

        [HttpGet]
        [HasPermission("Books.Create")]
        public IActionResult BookManagementUploadGuide()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [HasPermission("Books.Create")]
        public async Task<IActionResult> BookUploadCsv(IFormFile csvFile)
        {
            if (csvFile == null || csvFile.Length == 0)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn một file CSV hợp lệ.";
                return RedirectToAction(nameof(BookManagement));
            }

            if (!Path.GetExtension(csvFile.FileName).Equals(".csv", StringComparison.OrdinalIgnoreCase))
            {
                TempData["ErrorMessage"] = "Chỉ hỗ trợ upload file có định dạng .csv.";
                return RedirectToAction(nameof(BookManagement));
            }

            try
            {
                int count = await _adminService.UploadBooksFromCsvAsync(csvFile);
                if (count > 0)
                {
                    TempData["SuccessMessage"] = $"Đã upload thành công {count} cuốn sách từ file CSV.";
                }
                else
                {
                    TempData["ErrorMessage"] = "File CSV hợp lệ nhưng không chứa dòng dữ liệu nào mới.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra: " + ex.Message;
            }

            return RedirectToAction(nameof(BookManagement));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [HasPermission("Books.Update")]
        public async Task<IActionResult> SyncElasticSearch()
        {
            try
            {
                int count = await _adminService.SyncAllBooksToElasticSearchAsync();
                TempData["SuccessMessage"] = $"Đã đồng bộ thành công {count} cuốn sách lên Elasticsearch.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi đồng bộ: " + ex.Message;
            }

            return RedirectToAction(nameof(BookManagement));
        }

        [HttpGet]
        [HasPermission("Roles.Manage")]
        public async Task<IActionResult> RoleManagement(int pageIndex)
        {
            if (pageIndex < 1) pageIndex = 1;
            var pagedRoles = await _adminService.GetRolesPagedAsync(pageIndex, PageSize);
            var viewModel = new RoleManagementViewModel(
                pagedRoles.Items,
                pagedRoles.TotalCount,
                pagedRoles.PageIndex,
                pagedRoles.PageSize
            );
            return View(viewModel);
        }

        [HttpGet]
        [HasPermission("Roles.Manage")]
        public IActionResult RoleManagementAdd() => View();

        [HttpPost]
        [HasPermission("Roles.Manage")]
        public async Task<IActionResult> RoleManagementAdd(RoleManagementAddViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var role = new Role
            {
                Name = StringNorm.SanitizeInput(viewModel.Name),
                DisplayName = StringNorm.SanitizeInput(viewModel.DisplayName),
                Description = StringNorm.SanitizeInput(viewModel.Description)
            };

            await _adminService.AddRoleAsync(role);
            return RedirectToAction("RoleManagement");
        }

        [HttpGet]
        [HasPermission("Roles.Manage")]
        public async Task<IActionResult> RoleManagementUpdate(string id)
        {
            var role = await _adminService.GetRoleByIdAsync(id);
            if (role == null) return NotFound();

            var allPermissions = await _adminService.GetAllPermissionsAsync();

            var viewModel = new RoleManagementUpdateViewModel
            {
                Id = role.Id,
                Name = role.Name,
                DisplayName = role.DisplayName,
                Description = role.Description,
                AllPermissions = allPermissions.ToList(),
                SelectedPermissionIds = role.RolePermissions.Select(rp => rp.PermissionId).ToList()
            };
            return View(viewModel);
        }

        [HttpPost]
        [HasPermission("Roles.Manage")]
        public async Task<IActionResult> RoleManagementUpdate(RoleManagementUpdateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                viewModel.AllPermissions = (await _adminService.GetAllPermissionsAsync()).ToList();
                return View(viewModel);
            }

            var role = await _adminService.GetRoleByIdAsync(viewModel.Id);
            if (role == null) return NotFound();

            role.Name = StringNorm.SanitizeInput(viewModel.Name);
            role.DisplayName = StringNorm.SanitizeInput(viewModel.DisplayName);
            role.Description = StringNorm.SanitizeInput(viewModel.Description);

            await _adminService.UpdateRoleAsync(role, viewModel.SelectedPermissionIds ?? new List<string>());
            return RedirectToAction("RoleManagement");
        }
        [HttpGet]
        [HasPermission("Categories.Manage")]
        public async Task<IActionResult> CategoryManagement(int pageIndex = 1, int pageSize = 10)
        {
            var result = await _adminService.GetCategoriesPagedAsync(pageIndex, pageSize);
            var viewModel = new CategoryManagementViewModel(result.Items, result.TotalCount, result.PageIndex, result.PageSize);
            return View(viewModel);
        }

        [HttpGet]
        [HasPermission("Categories.Manage")]
        public IActionResult CategoryManagementAdd() => View();

        [HttpPost]
        [HasPermission("Categories.Manage")]
        public async Task<IActionResult> CategoryManagementAdd(CategoryManagementAddViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);

            var category = new Category
            {
                Name = StringNorm.SanitizeInput(viewModel.Name ?? ""),
                DisplayName = StringNorm.SanitizeInput(viewModel.DisplayName ?? ""),
                Description = StringNorm.SanitizeInput(viewModel.Description ?? "")
            };

            await _adminService.AddCategoryAsync(category);
            return RedirectToAction("CategoryManagement");
        }

        [HttpGet]
        [HasPermission("Categories.Manage")]
        public async Task<IActionResult> CategoryManagementUpdate(string id)
        {
            var category = await _adminService.GetCategoryByIdAsync(id);
            if (category == null) return NotFound();

            var viewModel = new CategoryManagementUpdateViewModel
            {
                Id = category.Id,
                Name = category.Name,
                DisplayName = category.DisplayName,
                Description = category.Description
            };
            return View(viewModel);
        }

        [HttpPost]
        [HasPermission("Categories.Manage")]
        public async Task<IActionResult> CategoryManagementUpdate(CategoryManagementUpdateViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);

            var category = await _adminService.GetCategoryByIdAsync(viewModel.Id);
            if (category == null) return NotFound();

            category.Name = StringNorm.SanitizeInput(viewModel.Name ?? "");
            category.DisplayName = StringNorm.SanitizeInput(viewModel.DisplayName ?? "");
            category.Description = StringNorm.SanitizeInput(viewModel.Description ?? "");

            await _adminService.UpdateCategoryAsync(category);
            return RedirectToAction("CategoryManagement");
        }

        [HttpGet]
        [HasPermission("Orders.Read")]
        public async Task<IActionResult> OrderManagement(int pageIndex = 1, OrderStatus? filterStatus = null)
        {
            if (pageIndex < 1) pageIndex = 1;
            
            var pagedOrders = await _adminService.GetOrdersPagedAsync(pageIndex, PageSize, filterStatus);
            var viewModel = new OrderManagementViewModel(
                pagedOrders.Items,
                pagedOrders.TotalCount,
                pagedOrders.PageIndex,
                pagedOrders.PageSize,
                filterStatus
            );
            
            return View(viewModel);
        }

        [HttpGet]
        [HasPermission("Orders.Read")]
        public async Task<IActionResult> OrderManagementDetail(string id)
        {
            var order = await _adminService.GetOrderByIdAsync(id);
            if (order == null) return NotFound();

            var viewModel = new OrderManagementDetailViewModel
            {
                Id = order.Id,
                TotalPrice = order.TotalPrice,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                UserId = order.UserId,
                Username = order.User?.Username,
                ShippingInfo = order.OrderShippingInfo,
                OrderItems = order.OrderItems.ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [HasPermission("Orders.Update")]
        public async Task<IActionResult> OrderManagementUpdateStatus(string id, OrderStatus newStatus)
        {
            bool result = await _adminService.UpdateOrderStatusAsync(id, newStatus);
            if (!result)
            {
                TempData["ErrorMessage"] = "Không thể cập nhật trạng thái đơn hàng. Vui lòng thử lại.";
            }
            else
            {
                TempData["SuccessMessage"] = "Đã cập nhật trạng thái đơn hàng thành công!";
            }

            return RedirectToAction("OrderManagementDetail", new { id });
        }
    }
}
