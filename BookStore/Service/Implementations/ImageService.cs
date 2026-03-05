using BookStore.Models.Common;
using BookStore.Service.Interfaces;
using System.Net.Http;
using System.Net.Http.Headers;

namespace BookStore.Service.Implementations
{
    public class ImageService : IImageService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ImageService> _logger;
        public ImageService(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<ImageService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<ServiceResult> DeleteImageAsync(string name)
        {
            var client = _httpClientFactory.CreateClient();

            Uri imageApi = new Uri(_configuration["Api:Image"]!);
            Uri addImageRequest = new Uri(imageApi, name);

            try
            {
                HttpResponseMessage response = await client.DeleteAsync(addImageRequest.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError($"Cannot Connect To Image Server. Detail: {ex.Message}");
                return ServiceResult.Failure("Cannot Connect To Image Server");
            }
            return ServiceResult.Success();
        }

        public async Task UploadImageAsync(string name, IFormFile imageFile)
        {
            var client = _httpClientFactory.CreateClient();

            Uri imageApi = new Uri(_configuration["Api:Image"]!);
            Uri addImageRequest = new Uri(imageApi, name);

            using (var multipartContent = new MultipartFormDataContent())
            {
                var fileStream = imageFile.OpenReadStream();
                var streamContent = new StreamContent(fileStream);

                streamContent.Headers.ContentType = new MediaTypeHeaderValue(imageFile.ContentType);

                multipartContent.Add(streamContent, "upload", imageFile.FileName);

                try
                {
                    HttpResponseMessage response = await client.PostAsync(addImageRequest.ToString(), multipartContent);
                }
                catch (Exception ex)
                {
                    _logger.LogError ($"Cannot Connect To Image Server. Detail: {ex.Message}");
                }
            }
        }
    }
}
