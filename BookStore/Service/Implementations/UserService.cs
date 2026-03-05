using BCrypt.Net;
using BookStore.Data;
using BookStore.Models.Common;
using BookStore.Models.Entities;
using BookStore.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Service.Implementations
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ITokenService _tokenService;
        public UserService(ApplicationDbContext applicationDbContext, ITokenService tokenService)
        {
            _applicationDbContext = applicationDbContext;
            _tokenService = tokenService;
        }

        public async Task<ServiceResult<string>> Login(string email, string password)
        {
            User? userLogin = await _applicationDbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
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
    }
}
