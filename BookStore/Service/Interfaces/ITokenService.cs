using BookStore.Models.Entities;

namespace BookStore.Service.Interfaces
{
    public interface ITokenService
    {
        public string CreateToken(User user);
    }
}
