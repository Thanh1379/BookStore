using BCrypt.Net;
using BookStore.Data;
using BookStore.Models.Common;
using BookStore.Models.Entities;
using BookStore.Models.Wrappers;
using BookStore.Models.ViewModels;
using BookStore.Service.Interfaces;
using BookStore.Utilities;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace BookStore.Service.Implementations
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ITokenService _tokenService;
        private readonly IImageService _imageService;
        private readonly IConfiguration _configuration;
        public UserService(ApplicationDbContext applicationDbContext, ITokenService tokenService, IImageService imageService, IConfiguration configuration)
        {
            _applicationDbContext = applicationDbContext;
            _tokenService = tokenService;
            _imageService = imageService;
            _configuration = configuration;
        }

        public async Task<ServiceResult<string>> Login(string email, string password)
        {
            User? userLogin = await _applicationDbContext.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r!.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .FirstOrDefaultAsync(u => u.Email == email);
            if (userLogin == null)
            {
                return ServiceResult<string>.Failure("User not found");
            }
            bool verify = BCrypt.Net.BCrypt.Verify(password, userLogin.PasswordHash);
            string jwtToken = _tokenService.CreateToken(userLogin);
            return verify ? ServiceResult<string>.Success(jwtToken) : ServiceResult<string>.Failure("Invalid password");
        }

        public async Task<ServiceResult> Register(User user)
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
            user.CreatedAt = DateTime.UtcNow;

            // Fetch the 'User' role to assign as default
            var defaultRole = await _applicationDbContext.Roles.FirstOrDefaultAsync(r => r.Name == "User");
            if (defaultRole != null)
            {
                user.UserRoles.Add(new UserRole
                {
                    Role = defaultRole,
                    User = user
                });
            }

            _applicationDbContext.Users.Add(user);
            try
            {
                await _applicationDbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                return ServiceResult.Failure(ex.Message);
            }
            return ServiceResult.Success();
        }

        public async Task<User?> GetUserProfileAsync(string username)
        {
            return await _applicationDbContext.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Include(u => u.UserDetail)
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<PagedResult<User>> GetUsersPagedAsync(int pageIndex, int pageSize)
        {
            IQueryable<User> query = _applicationDbContext.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).AsQueryable();

            int totalCount = await query.CountAsync();

            List<User> users = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<User>(users, totalCount, pageIndex, pageSize);
        }

        public async Task<User?> GetUserByIdAsync(string id)
        {
            return await _applicationDbContext.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            _applicationDbContext.Users.Update(user);
            return await _applicationDbContext.SaveChangesAsync() > 0;
        }

        public async Task<ServiceResult> UpdateUserDetailAsync(string userId, ProfileViewModel model)
        {
            var user = await _applicationDbContext.Users
                .Include(u => u.UserDetail)
                .FirstOrDefaultAsync(u => u.Id == userId);
            
            if (user == null) return ServiceResult.Failure("User not found");

            var detail = user.UserDetail;
            if (detail == null)
            {
                detail = new UserDetail { UserId = userId, User = user };
                _applicationDbContext.UserDetails.Add(detail);
            }

            detail.FullName = StringNorm.SanitizeInput(model.FullName ?? "");
            detail.Gender = model.Gender;
            detail.DefaultAddress = StringNorm.SanitizeInput(model.DefaultAddress ?? "");
            detail.UpdatedAt = DateTime.UtcNow;

            if (model.AvatarFile != null && model.AvatarFile.Length > 0)
            {
                try
                {
                    // Resize image using ImageSharp
                    using var image = await SixLabors.ImageSharp.Image.LoadAsync(model.AvatarFile.OpenReadStream());
                    
                    // Crop and resize to 256x256
                    image.Mutate(x => x.Resize(new SixLabors.ImageSharp.Processing.ResizeOptions
                    {
                        Size = new SixLabors.ImageSharp.Size(256, 256),
                        Mode = SixLabors.ImageSharp.Processing.ResizeMode.Crop
                    }));

                    // Save to stream
                    using var ms = new MemoryStream();
                    await image.SaveAsJpegAsync(ms);
                    ms.Position = 0;

                    string imageName = $"avatar_{userId}_{DateTime.UtcNow.Ticks}";
                    
                    // Create a new FormFile from memory stream
                    var formFile = new Microsoft.AspNetCore.Http.FormFile(ms, 0, ms.Length, "AvatarFile", $"{imageName}.jpg")
                    {
                        Headers = new Microsoft.AspNetCore.Http.HeaderDictionary(),
                        ContentType = "image/jpeg"
                    };

                    await _imageService.UploadImageAsync(imageName, formFile);
                    Uri imageEndpoint = new Uri(_configuration["Api:ImageEndPoint"]!);
                    Uri imageUrl = new Uri(imageEndpoint, $"{imageName}.jpg");
                    detail.AvatarUrl = imageUrl.ToString(); 
                }
                catch (Exception ex)
                {
                    return ServiceResult.Failure("Lỗi xử lý ảnh: " + ex.Message);
                }
            }
            else if (!string.IsNullOrWhiteSpace(model.AvatarUrl))
            {
                detail.AvatarUrl = model.AvatarUrl;
            }

            await _applicationDbContext.SaveChangesAsync();
            return ServiceResult.Success();
        }

        public async Task<UserDetail> GetOrCreateUserDetailAsync(string userId)
        {
            var userDetail = await _applicationDbContext.UserDetails.FirstOrDefaultAsync(ud => ud.UserId == userId);
            
            if (userDetail == null)
            {
                var user = await _applicationDbContext.Users.FindAsync(userId);
                if (user == null) throw new Exception("User not found");

                userDetail = new UserDetail { UserId = userId, User = user, UpdatedAt = DateTime.UtcNow };
                _applicationDbContext.UserDetails.Add(userDetail);
                await _applicationDbContext.SaveChangesAsync();
            }
            
            return userDetail;
        }

        public async Task<ServiceResult> ResetPasswordAsync(string email, string newPassword)
        {
            var user = await _applicationDbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return ServiceResult.Failure("Không tìm thấy người dùng với email này");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

            _applicationDbContext.Users.Update(user);
            await _applicationDbContext.SaveChangesAsync();

            return ServiceResult.Success();
        }
    }
}
