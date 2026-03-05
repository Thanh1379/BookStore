using BookStore.Models.Common;

namespace BookStore.Service.Interfaces
{
    public interface IImageService
    {
        Task UploadImageAsync(string name, IFormFile imageFile);
        Task<ServiceResult> DeleteImageAsync(string name);
    }
}
